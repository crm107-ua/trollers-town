package main

import (
	"github.com/gorilla/websocket"
	"net/http/httptest"
	"strings"
	"sync"
	"testing"
	"time"
)

func world(t *testing.T) *Scene {
	t.Helper()
	s, err := loadScene("../Trollers Town/Assets/Trollers/Resources/Armeros.json", "paredes.bin")
	if err != nil {
		t.Fatal(err)
	}
	return s
}
func TestRooms(t *testing.T) {
	h := &hub{scene: world(t), peers: map[*peer]bool{}}
	first := &peer{out: make(chan []byte, 10)}
	for i := 1; i <= 3; i++ {
		h.handle(&peer{out: make(chan []byte, 2)}, Command{Op: "create", Room: i})
	}
	h.handle(first, Command{Op: "create", Room: 4})
	if first.room != nil {
		t.Fatal("cuarta sala")
	}
	h.handle(first, Command{Op: "create", Room: 1})
	if first.room != nil {
		t.Fatal("sala duplicada")
	}
	for i := 0; i < maxPlayers-1; i++ {
		h.handle(&peer{out: make(chan []byte, 2)}, Command{Op: "join", Room: 1, Actor: i + 1})
	}
	h.handle(first, Command{Op: "join", Room: 1, Actor: 8})
	if first.room != nil || h.vacancies() != [3]int{5, 1, 1} {
		t.Fatal("tope")
	}
	h.handle(first, Command{Op: "join", Room: 3, Actor: 8})
	if first.room == nil || first.room.Code != 3 {
		t.Fatal("unión")
	}
	h.detach(first)
	if h.vacancies() != [3]int{5, 1, 1} {
		t.Fatal("salida")
	}
	for _, p := range h.rooms[2].players {
		h.detach(&peer{room: h.rooms[2], player: p})
	}
	if h.rooms[2] != nil {
		t.Fatal("reciclar")
	}
}
func TestWorld(t *testing.T) {
	s := world(t)
	r := newRoom(1, 1111, s)
	t.Log(len(s.Spots), "sitios", len(s.walls), "sectores", len(r.List), "objetos")
	if len(r.List) < 100 || len(r.List) > 950 {
		t.Fatal("objetos")
	}
	a, b := &Player{State: State{Id: 1}}, &Player{State: State{Id: 2}}
	r.players = map[int]*Player{1: a, 2: b}
	r.spawn(a, 0)
	r.spawn(b, 0)
	old := a.position()
	r.apply(a, Command{Op: "move", X: 1111, Life: 1}, .1)
	if old != a.position() {
		t.Fatal("teletransporte")
	}
	var d Drop
	for _, i := range r.List {
		if i.Kind == 3 {
			d = i
			break
		}
	}
	if d.Kind != 3 {
		t.Fatal("reparto")
	}
	x := r.scene.Spots[d.Site]
	a.X = x.X
	a.Y = x.Y
	a.Z = x.Z
	b.X = x.X
	b.Y = x.Y
	b.Z = x.Z
	h := &hub{}
	var wg sync.WaitGroup
	for _, p := range []*Player{a, b} {
		wg.Add(1)
		go func(p *Player) {
			defer wg.Done()
			h.handle(&peer{room: r, player: p}, Command{Op: "take", Site: d.Site, Life: 1})
		}(p)
	}
	wg.Wait()
	if (a.Gun == 3) == (b.Gun == 3) || len(r.pending) != 1 {
		t.Fatal("recogida duplicada")
	}
	r.tick(31)
	if len(r.pending) != 0 {
		t.Fatal("reposición")
	}
	a.X = 400
	a.Y = 0
	a.Z = 0
	a.Yaw = 0
	a.Pitch = 0
	b.X = 400
	b.Y = 0
	b.Z = 6
	r.scene = &Scene{}
	a.grant(3)
	shot := Command{Op: "fire", Life: 1, Gun: 3, DZ: 1}
	r.apply(a, shot, 31)
	if b.HP == 100 {
		t.Fatal("impacto")
	}
	if len(r.recent(31)) != 0 || a.DZ != 1 {
		t.Fatal("impacto no letal o dirección incorrectos")
	}
	first := b.HP
	r.apply(a, shot, 31.01)
	if b.HP != first {
		t.Fatal("cadencia")
	}
	a.Nick = "Álex"
	b.Actor = 8
	r.apply(a, shot, 33)
	a.Nick = "Otro"
	b.Actor = 9
	events := h.snapshot(r, 33.05).Events
	if len(events) != 1 || events[0] != (RoomEvent{Seq: 1, Kind: playerKill, At: 33, Gun: 3, Source: a.Id, Target: b.Id, FromNick: "Álex", FromActor: a.Actor, ToActor: 8}) {
		t.Fatal("identidades de baja cambiantes", events)
	}
	if len(h.snapshot(r, 39.1).Events) != 0 {
		t.Fatal("baja sin caducar")
	}
	if b.HP != 0 || a.Score != 1 {
		t.Fatal("baja")
	}
	r.apply(a, Command{Op: "reload", Life: 1}, 34)
	r.scene = s
	r.tick(38)
	if a.Ammo != guns[3].Clip || b.Life != 2 || b.HP != 100 {
		t.Fatal("reaparición, recarga")
	}
	wall := Wall{-2, 3, 2, 3, 0, 3}
	m := Scene{walls: map[[2]int][]Wall{{0, 0}: {wall}}}
	if !m.blocked(Point{0, 1, 0}, Point{0, 1, 5}) || m.blocked(Point{0, 4, 0}, Point{0, 4, 5}) {
		t.Fatal("pared")
	}
}
func TestSocket(t *testing.T) {
	h := &hub{scene: world(t), peers: map[*peer]bool{}}
	srv := httptest.NewServer(h.handler(t.TempDir()))
	defer srv.Close()
	address := "ws" + strings.TrimPrefix(srv.URL, "http") + "/v1"
	var clients []*websocket.Conn
	for i := 0; i < 2; i++ {
		c, _, e := websocket.DefaultDialer.Dial(address, nil)
		if e != nil {
			t.Fatal(e)
		}
		clients = append(clients, c)
		c.SetReadDeadline(time.Now().Add(2 * time.Second))
		var msg packet
		if c.ReadJSON(&msg) != nil || msg.Op != "lobby" {
			t.Fatal("saludo")
		}
		op := "join"
		if i == 0 {
			op = "create"
		}
		c.WriteJSON(Command{Op: op, Room: 1, Actor: i})
		for tries := 0; tries < 100; tries++ {
			h.Lock()
			n := h.vacancies()[0]
			h.Unlock()
			if n == i+1 {
				break
			}
			time.Sleep(time.Millisecond)
		}
	}
	h.Lock()
	count := h.vacancies()[0]
	h.Unlock()
	if count != 2 {
		t.Fatal("sincronización")
	}
	for _, c := range clients {
		c.Close()
	}
	for i := 0; i < 100; i++ {
		h.Lock()
		empty := h.rooms[0] == nil
		h.Unlock()
		if empty {
			return
		}
		time.Sleep(time.Millisecond)
	}
	t.Fatal("la sala sigue abierta")
}

func TestEventWindow(t *testing.T) {
	var r Room
	a := &Player{State: State{Id: 42, Actor: 7, Nick: "🦉"}}
	for i := 0; i < 20; i++ {
		r.record(1+float64(i)/10, infectedKill, a, nil)
	}
	v := r.recent(3)
	if len(v) != 6 || v[0].Seq != 15 || v[5].Seq != 20 || v[5].Source != 42 || v[5].FromNick != "🦉" {
		t.Fatal(v)
	}
	if len(r.recent(9)) != 0 {
		t.Fatal("la sala conserva avisos caducados")
	}
}

func TestPlazaCover(t *testing.T) {
	scene := world(t)
	if !scene.clear(Point{-.2, 0, -18}, Point{4.9, 0, -18}) {
		t.Fatal("queda una colisión en la antigua fuente")
	}
	for _, pair := range [][2]Point{
		{{1.25, 0, -31.44}, {2.85, 0, -31.44}},
		{{6.37, 0, -28.44}, {6.37, 0, -32.44}},
		{{-4.60, 0, -27.1}, {-1.6, 0, -27.1}},
	} {
		if scene.clear(pair[0], pair[1]) {
			t.Fatal("acceso al pretil o al quiosco", pair)
		}
	}
	if !scene.blocked(Point{4.45, 1.48, -29.45}, Point{4.45, 1.48, -33.44}) || scene.blocked(Point{3.15, 1.48, -29.45}, Point{3.15, 1.48, -33.44}) {
		t.Fatal("la columna bloquea el tiro, el pretil permite tirar por encima")
	}
	for i, p := range scene.Spots[:scene.Central] {
		x, z := (p.X-4.45)/2.37, (p.Z+31.44)/1.8
		if x*x+z*z < 1 {
			t.Fatal("suministro en el agua", i, p)
		}
	}
}

// A network disconnect must use the same path as an explicit departure.
// The remaining peers can see only the oldest still-attached player as host.
func TestHostSocketLoss(t *testing.T) {
	for _, mode := range []int{0, 1} {
		h := &hub{scene: world(t), peers: map[*peer]bool{}}
		srv := httptest.NewServer(h.handler(t.TempDir()))
		defer srv.Close()
		url := "ws" + strings.TrimPrefix(srv.URL, "http") + "/v1"
		var peers []*websocket.Conn
		var members []int
		check := func(count int, host int) {
			t.Helper()
			deadline := time.Now().Add(2 * time.Second)
			for time.Now().Before(deadline) {
				h.Lock()
				r := h.rooms[0]
				ok := count == 0 && r == nil
				if count > 0 && r != nil && len(r.players) == count {
					got := h.snapshot(r, 0)
					ok = got.Host == host && r.players[got.Host] != nil && got.Mode == mode
				}
				h.Unlock()
				if ok {
					return
				}
				time.Sleep(time.Millisecond)
			}
			t.Fatalf("modo %d, esperados %d jugadores y anfitrión %d", mode, count, host)
		}
		for i := 0; i < 3; i++ {
			ws, _, err := websocket.DefaultDialer.Dial(url, nil)
			if err != nil {
				t.Fatal(err)
			}
			defer ws.Close()
			var state packet
			ws.SetReadDeadline(time.Now().Add(time.Second))
			if err = ws.ReadJSON(&state); err != nil || state.Op != "lobby" {
				t.Fatal("saludo", err)
			}
			op := "join"
			if i == 0 {
				op = "create"
			}
			if err = ws.WriteJSON(Command{Op: op, Room: 1, Actor: 7 - i, Mode: mode}); err != nil {
				t.Fatal(err)
			}
			peers = append(peers, ws)
			members = append(members, i+1)
			check(i+1, members[0])
		}
		peers[1].Close()
		check(2, members[0])
		peers[0].Close()
		check(1, members[2])
		peers[2].Close()
		check(0, 0)
	}
}
