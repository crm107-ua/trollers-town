package main

import (
	"encoding/json"
	"flag"
	"fmt"
	"log"
	"math/rand"
	"net"
	"net/http"
	"net/url"
	"os"
	"path/filepath"
	"strings"
	"sync"
	"time"
	"unicode"

	"github.com/gorilla/websocket"
)

type packet struct {
	Difficulty                int
	Difficulties, Seeds       [maxRooms]int
	Op                        string
	Room, Id, Seed, Rev, Host int
	Age                       float64
	Rooms, Modes, Taken       [maxRooms]int
	Mode, Wave, Remaining     int
	Over                      bool
	Break                     float64
	Zombies                   []ZombieState
	Events                    []RoomEvent    `json:",omitempty"`
	Players                   []State        `json:",omitempty"`
	Markers                   []RemoteMarker `json:",omitempty"`
	Loot                      []Drop         `json:",omitempty"`
	Error                     string         `json:",omitempty"`
}

// RemoteMarker is the lightweight representation used for competitive
// players outside the detailed interest radius. It deliberately omits weapon,
// animation and score data so a distant player costs only its position and
// health on the wire. Cooperative rooms keep the full player list because the
// horde simulation consumes every teammate state.
type RemoteMarker struct {
	Id, Actor, HP int
	X, Y, Z       float64
}

const (
	// Scene cells are 24 m wide. The client already hides detailed rivals at
	// roughly 185 m, so eight cells preserve that visual boundary while making
	// the server's interest decision deterministic and cheap.
	detailInterestCells = 8
	// Keep a coarse radar marker for players within 28 cells (672 m). The room
	// capacity is five, so this remains a tiny bounded payload even on a large
	// map and avoids retaining remote avatar objects on mobile.
	markerInterestCells = 28
)

const releaseVersion = "0.11.5"

type peer struct {
	socket       *websocket.Conn
	out          chan []byte
	room         *Room
	player       *Player
	revision     int
	resultSentAt float64
	nextChat     time.Time
	chatWarned   bool
}
type hub struct {
	sync.Mutex
	scene    *Scene
	peers    map[*peer]bool
	rooms    [maxRooms]*Room
	serial   int
	nextSeed int
}

// Public session identifier, never an access credential. Use a random
// starting point and avoid reusing a seed as slots are recycled. Stay
// within nine digits so Unity and the WebGL invite parser agree.
func (h *hub) roomSeed() int {
	if h.nextSeed == 0 {
		h.nextSeed = 100000000 + rand.Intn(900000000)
	}
	seed := h.nextSeed
	h.nextSeed++
	if h.nextSeed == 1000000000 {
		h.nextSeed = 100000000
	}
	return seed
}

func cleanNick(raw string) string {
	var name [16]rune
	n := 0
	space, tag := false, false
	for _, c := range raw {
		if c == '<' {
			tag = true
			continue
		}
		if tag {
			if c == '>' {
				tag = false
			}
			continue
		}
		if unicode.IsSpace(c) {
			space = n > 0
			continue
		}
		if !unicode.IsLetter(c) && !unicode.IsNumber(c) && c != '-' && c != '.' && c != '_' {
			continue
		}
		if space {
			if n >= len(name)-1 {
				break
			}
			name[n] = ' '
			n++
			space = false
		}
		name[n] = c
		n++
		if n == len(name) {
			break
		}
	}
	return string(name[:n])
}

func (h *hub) vacancies() [3]int {
	var values [3]int
	for i, r := range h.rooms {
		if r != nil {
			values[i] = len(r.players)
		}
	}
	return values
}

// All room admission, actor reservations and snapshots share the hub lock.
func (h *hub) status(op string, room *Room) packet {
	b := packet{Op: op, Rooms: h.vacancies(), Zombies: []ZombieState{}}
	for i, r := range h.rooms {
		if r == nil {
			continue
		}
		b.Modes[i] = r.Mode
		b.Difficulties[i] = r.Difficulty
		if !r.Over {
			b.Seeds[i] = r.Seed
		}
		b.Taken[i] = r.taken()
	}
	if room != nil {
		b.Room = room.Code
		// IDs increase on admission. Derive ownership while holding the
		// membership lock, never retaining an ID after its socket leaves.
		for id := range room.players {
			if b.Host == 0 || id < b.Host {
				b.Host = id
			}
		}
		b.Mode = room.Mode
		b.Difficulty = room.Difficulty
		if room.Mode == 1 {
			b.Wave = room.Wave
			b.Over = room.Over
			b.Break = room.Break
			b.Remaining = len(room.zombies) + room.waiting
		}
	}
	return b
}
func (r *Room) taken() int {
	mask := 0
	for _, p := range r.players {
		mask |= 1 << p.Actor
	}
	return mask
}
func (p *peer) send(b packet) bool {
	data, err := json.Marshal(b)
	if err != nil {
		return false
	}
	select {
	case p.out <- data:
		return true
	default:
		return false
	}
}
func (h *hub) detach(p *peer) {
	if p.room != nil {
		r := p.room
		delete(r.players, p.player.Id)
		r.updateTeam()
		if len(r.players) == 0 {
			h.rooms[r.Code-1] = nil
		}
		p.room = nil
		p.player = nil
		p.revision = 0
		p.resultSentAt = 0
	}
}
func (h *hub) handle(p *peer, c Command) {
	h.Lock()
	defer h.Unlock()
	if c.Op == "leave" {
		h.detach(p)
		p.send(h.status("lobby", nil))
		return
	}
	fail := func(reason string) {
		b := h.status("error", p.room)
		b.Error = reason
		p.send(b)
	}
	if p.room != nil {
		if p.room.Over {
			return
		}
		if c.Op == "actor" {
			if c.Actor < 0 || c.Actor >= 18 {
				fail("Personaje fuera de rango")
				return
			}
			if c.Actor == p.player.Actor {
				return
			}
			if p.room.taken()&(1<<c.Actor) != 0 {
				fail("Ya elegido")
				return
			}
			p.player.Actor = c.Actor
			return
		}
		p.room.apply(p.player, c, time.Since(p.room.birth).Seconds())
		return
	}
	if c.Op == "list" {
		p.send(h.status("lobby", nil))
		return
	}
	if c.Op != "join" && c.Op != "create" {
		return
	}
	if c.Room < 1 || c.Room > maxRooms || c.Actor < 0 || c.Actor >= 18 {
		fail("Sala o personaje fuera de rango")
		return
	}
	slot := c.Room - 1
	r := h.rooms[slot]
	if c.Op == "join" && c.Seed != 0 && (r == nil || r.Over || c.Seed != r.Seed) {
		fail("La invitación ha caducado.")
		return
	}
	if r != nil && r.Over {
		fail("Partida terminada.")
		return
	}
	if r != nil && r.taken()&(1<<c.Actor) != 0 {
		fail("Ya elegido")
		return
	}
	if c.Op == "create" {
		if c.Mode != 0 && c.Mode != 1 {
			fail("Modo fuera de rango")
			return
		}
		if r != nil {
			fail("La sala ya existe. Pulsa Unirse.")
			return
		}
		if c.Mode == 1 && (c.Difficulty < 0 || c.Difficulty >= len(difficultyLevels)) {
			fail("Dificultad fuera de rango")
			return
		}
		r = newRoom(c.Room, h.roomSeed(), h.scene)
		r.Mode = c.Mode
		if r.Mode == 1 {
			r.Difficulty = c.Difficulty
			r.prepareWave(0, 4)
		}
		h.rooms[slot] = r
	}
	if r == nil {
		fail("La sala se ha cerrado.")
		return
	}
	if len(r.players) >= maxPlayers {
		fail("Sala completa.")
		return
	}
	h.serial++
	who := &Player{State: State{Id: h.serial, Actor: c.Actor, Nick: cleanNick(c.Nick)}}
	r.spawn(who, time.Since(r.birth).Seconds())
	r.players[who.Id] = who
	r.updateTeam()
	p.room = r
	p.player = who
}
func (h *hub) snapshot(r *Room, t float64) packet {
	s := h.status("state", r)
	s.Age = t
	s.Seed = r.Seed
	s.Rev = r.Rev
	s.Events = r.recent(t)
	s.Players = make([]State, 0, len(r.players))
	for _, p := range r.players {
		s.Players = append(s.Players, p.State)
	}
	if !r.Over && len(r.zombies) > 0 {
		s.Zombies = make([]ZombieState, len(r.zombies))
		for j := range r.zombies {
			s.Zombies[j] = r.zombies[j].snapshot(t)
		}
	}
	return s
}

func withinInterestCells(a, b Point, radius int) bool {
	dx := cell(a.X) - cell(b.X)
	dz := cell(a.Z) - cell(b.Z)
	return dx*dx+dz*dz <= radius*radius
}

// snapshotForPeer applies per-player interest management without changing the
// authoritative room snapshot. Keeping the full snapshot as the source means
// hit detection, score updates and room events remain identical for desktop
// and mobile clients while only the wire representation is reduced. The base
// snapshot is built once per room tick and then filtered per peer.
func snapshotForPeer(base packet, r *Room, p *peer) packet {
	s := base
	if p == nil || p.player == nil || r.Mode == 1 || len(s.Players) == 0 {
		return s
	}
	center := p.player.position()
	players := make([]State, 0, len(s.Players))
	markers := make([]RemoteMarker, 0, len(s.Players))
	for _, actor := range s.Players {
		if actor.Id == p.player.Id {
			players = append(players, actor)
			continue
		}
		point := Point{X: actor.X, Y: actor.Y, Z: actor.Z}
		if withinInterestCells(point, center, detailInterestCells) {
			players = append(players, actor)
			continue
		}
		if withinInterestCells(point, center, markerInterestCells) {
			markers = append(markers, RemoteMarker{
				Id: actor.Id, Actor: actor.Actor, HP: actor.HP,
				X: actor.X, Y: actor.Y, Z: actor.Z,
			})
		}
	}
	s.Players = players
	if len(markers) > 0 {
		s.Markers = markers
	}
	return s
}

// Ended cooperative rooms show the final score briefly, then release all
// character reservations together. The WebSocket stays open in the lobby.
const resultGrace = 50

func (h *hub) expire(r *Room, age float64) bool {
	if r.Mode != 1 || !r.Over || age < r.releaseAt {
		return false
	}
	for p := range h.peers {
		if p.room == r {
			h.detach(p)
		}
	}
	return true
}
func (h *hub) run() {
	ticker := time.NewTicker(time.Second / tickHz)
	defer ticker.Stop()
	counter := 0
	for range ticker.C {
		h.Lock()
		counter = (counter + 1) % tickHz
		h.broadcast(time.Now(), counter == 0)
		h.Unlock()
	}
}

// Advance all rooms before taking the shared lobby / reservation snapshot.
// Called with the hub mutex held.
func (h *hub) broadcast(now time.Time, lobbyDue bool) {
	var snapshots [maxRooms]packet
	for _, r := range h.rooms {
		if r == nil {
			continue
		}
		age := now.Sub(r.birth).Seconds()
		r.tick(age)
		if h.expire(r, age) {
			lobbyDue = true
		}
	}
	for i, r := range h.rooms {
		if r != nil {
			snapshots[i] = h.snapshot(r, now.Sub(r.birth).Seconds())
		}
	}
	for p := range h.peers {
		r := p.room
		if r == nil {
			if lobbyDue {
				p.send(h.status("lobby", nil))
			}
			continue
		}
		if len(p.out) > 2 {
			continue
		}
		b := snapshots[r.Code-1]
		if r.Mode == 0 {
			// Competitive rooms use a per-peer interest view. Cooperative rooms
			// intentionally retain the full player list for horde scoring and
			// revive state.
			b = snapshotForPeer(b, r, p)
		}
		b.Id = p.player.Id
		// Send the result immediately. Keep the end screen alive at one
		// update per second, without streaming combat or supplies.
		if r.Over && p.resultSentAt > 0 && b.Age-p.resultSentAt < 1 {
			continue
		}
		if !r.Over && p.revision != r.Rev {
			b.Loot = r.List
		}
		if p.send(b) {
			p.revision = r.Rev
			if r.Over {
				p.resultSentAt = b.Age
			}
		}
	}
}
func allowOrigin(r *http.Request) bool {
	origin := r.Header.Get("Origin")
	if origin == "" {
		return true
	}
	u, err := url.Parse(origin)
	if err != nil || u.Scheme != "http" && u.Scheme != "https" {
		return false
	}
	if strings.EqualFold(u.Host, r.Host) {
		return true
	}
	return u.Host == "127.0.0.1:8765" || u.Host == "localhost:8765"
}

var sockets = make(chan struct{}, 42)

func (h *hub) websocket(w http.ResponseWriter, r *http.Request) {
	select {
	case sockets <- struct{}{}:
		defer func() { <-sockets }()
	default:
		http.Error(w, "Hay demasiadas conexiones", 503)
		return
	}
	up := websocket.Upgrader{HandshakeTimeout: 4 * time.Second, CheckOrigin: allowOrigin}
	ws, err := up.Upgrade(w, r, nil)
	if err != nil {
		return
	}
	p := &peer{socket: ws, out: make(chan []byte, 6)}
	h.Lock()
	h.peers[p] = true
	p.send(h.status("lobby", nil))
	h.Unlock()
	defer func() {
		h.Lock()
		h.detach(p)
		delete(h.peers, p)
		close(p.out)
		h.Unlock()
		ws.Close()
	}()
	go p.write()
	ws.SetReadLimit(1250)
	const expiry = 25 * time.Second
	ws.SetReadDeadline(time.Now().Add(expiry))
	ws.SetPongHandler(func(string) error { return ws.SetReadDeadline(time.Now().Add(expiry)) })
	start := time.Now()
	messages := 0
	for {
		var c wireCommand
		if ws.ReadJSON(&c) != nil {
			return
		}
		if time.Since(start) > time.Second {
			messages = 0
			start = time.Now()
		}
		messages++
		if messages > 80 {
			return
		}
		if c.Op == "chat" {
			h.chat(p, c.Text)
		} else {
			h.handle(p, c.Command)
		}
	}
}
func (p *peer) write() {
	heartbeat := time.NewTicker(8 * time.Second)
	defer heartbeat.Stop()
	defer p.socket.Close()
	for {
		select {
		case msg, ok := <-p.out:
			if !ok {
				return
			}
			p.socket.SetWriteDeadline(time.Now().Add(4 * time.Second))
			if p.socket.WriteMessage(websocket.TextMessage, msg) != nil {
				return
			}
		case <-heartbeat.C:
			if p.socket.WriteControl(websocket.PingMessage, nil, time.Now().Add(3*time.Second)) != nil {
				return
			}
		}
	}
}

var mimeOf = map[string]string{
	"/": "text/html; charset=utf-8", "/index.html": "text/html; charset=utf-8",
	"/favicon.svg":       "image/svg+xml",
	"/Build/Web.data.gz": "application/gzip", "/Build/Web.loader.js": "application/javascript",
	"/Build/Web.framework.js.gz": "application/javascript", "/Build/Web.wasm.gz": "application/wasm",
	"/CREDITOS.txt": "text/plain; charset=utf-8", "/Apache-2.0.txt": "text/plain; charset=utf-8",
	"/Anton-OFL.txt": "text/plain; charset=utf-8", "/Senales.json": "application/json", "/Callejero-Ibi.geojson": "application/geo+json", "/LEEME.md": "text/plain; charset=utf-8",
}

func (h *hub) handler(public string) http.Handler {
	mux := http.NewServeMux()
	mux.HandleFunc("/v1", h.websocket)
	mux.HandleFunc("/health", func(w http.ResponseWriter, r *http.Request) {
		h.Lock()
		seats := h.vacancies()
		h.Unlock()
		w.Header().Set("Content-Type", "application/json")
		w.Header().Set("Cache-Control", "no-store")
		json.NewEncoder(w).Encode(map[string]any{"version": releaseVersion, "rooms": seats, "capacity": maxPlayers, "limit": maxRooms})
	})
	downloads := make(chan struct{}, 10)
	mux.HandleFunc("/", func(w http.ResponseWriter, r *http.Request) {
		path := r.URL.Path
		typ, ok := mimeOf[path]
		if !ok && strings.HasPrefix(path, "/Map/") {
			name := strings.TrimPrefix(path, "/Map/")
			// Map bundles have no extension. Keep the public surface limited to
			// the generated catalog and bundle names, without exposing arbitrary
			// files below the web root.
			if name == "catalog.json" || name == "map_shared" || (strings.HasPrefix(name, "map_region_") && !strings.Contains(name, "/")) {
				typ, ok = "application/octet-stream", true
				if name == "catalog.json" {
					typ = "application/json"
				}
			}
		}
		if !ok || r.Method != "GET" && r.Method != "HEAD" {
			http.NotFound(w, r)
			return
		}
		if path == "/" {
			path = "/index.html"
		}
		select {
		case downloads <- struct{}{}:
			defer func() { <-downloads }()
		case <-r.Context().Done():
			return
		case <-time.After(45 * time.Second):
			http.Error(w, "Reintenta la descarga", 503)
			return
		}
		f, err := os.Open(filepath.Join(public, path))
		if err != nil {
			http.NotFound(w, r)
			return
		}
		defer f.Close()
		st, err := f.Stat()
		if err != nil || !st.Mode().IsRegular() {
			http.NotFound(w, r)
			return
		}
		w.Header().Set("X-Content-Type-Options", "nosniff")
		w.Header().Set("Content-Type", typ)
		if path == "/index.html" {
			w.Header().Set("Cache-Control", "no-store")
		} else {
			w.Header().Set("Cache-Control", "no-cache")
		}
		w.Header().Set("ETag", fmt.Sprintf("\"%x-%x\"", st.Size(), st.ModTime().UnixNano()))
		if strings.HasSuffix(path, ".gz") {
			w.Header().Set("Content-Encoding", "gzip")
			// These are precompressed files. Unity uses the wire length to
			// size its WebGL download and report progress.
			w.Header().Set("Content-Length", fmt.Sprint(st.Size()))
		}
		http.ServeContent(w, r, path, st.ModTime(), f)
	})
	return mux
}
func main() {
	addr := flag.String("listen", "127.0.0.1:4644", "dirección privada de escucha")
	root := flag.String("web", "../Builds/Web", "directorio de la compilación WebGL")
	sites := flag.String("sites", "../Trollers Town/Assets/Trollers/Resources/Armeros.json", "puntos de reparto")
	walls := flag.String("walls", "paredes.bin", "geometría estática")
	flag.Parse()
	host, _, err := net.SplitHostPort(*addr)
	ip := net.ParseIP(host)
	if err != nil || !ip.IsLoopback() && !ip.IsPrivate() {
		log.Fatal("Se requiere una dirección de red privada o local.")
	}
	scene, err := loadScene(*sites, *walls)
	if err != nil {
		log.Fatal(err)
	}
	h := &hub{scene: scene, peers: map[*peer]bool{}}
	go h.run()
	srv := http.Server{Addr: *addr, Handler: h.handler(*root), ReadHeaderTimeout: 4 * time.Second, IdleTimeout: 30 * time.Second, WriteTimeout: 240 * time.Second, MaxHeaderBytes: 8192}
	log.Printf("Trollers Town %s · %s · %d ubicaciones · máximo %d salas de %d", releaseVersion, *addr, len(scene.Spots), maxRooms, maxPlayers)
	log.Fatal(srv.ListenAndServe())
}
