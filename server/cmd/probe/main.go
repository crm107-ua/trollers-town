// Command probe verifies the multiplayer protocol through a local QA tunnel.
// From server: go run ./cmd/probe -url ws://127.0.0.1:4644/v1
package main

import (
	"context"
	"encoding/binary"
	"encoding/json"
	"errors"
	"flag"
	"fmt"
	"math"
	"net"
	"net/url"
	"os"
	"slices"
	"time"

	"github.com/gorilla/websocket"
)

// Wire subset of Command, packet, State and Drop. The server is a separate
// package main. All assertions use observations available to a normal client.
type point struct{ X, Y, Z float64 }
type command struct {
	Op                           string
	Room, Actor, Life, Site, Gun int
	point
	Yaw, Pitch, DX, DY, DZ float64
}
type player struct {
	Id, Actor, HP, Score, Deaths, Life, Gun, Shots, Hit, Bag, Ammo, Reserve, Last int
	point
	Yaw, Pitch, Dead, Shield, DX, DY, DZ float64
}
type drop struct{ Site, Kind int }
type snapshot struct {
	Events []struct {
		Seq, Kind, Source, Target, Gun int
		At                             float64
	}
	Op, Error           string
	Room, Id, Seed, Rev int
	Age                 float64
	Rooms               [3]int
	Players             []player
	Loot                []drop
}
type scene struct {
	Central int
	Spots   []point
}
type client struct {
	ws                  *websocket.Conn
	id, room, seed, rev int
	loot                []drop
	last                snapshot
}

func connect(ctx context.Context, address string) (*client, error) {
	dial := websocket.Dialer{HandshakeTimeout: 3 * time.Second}
	socket, _, err := dial.DialContext(ctx, address, nil)
	if err != nil {
		return nil, err
	}
	end, _ := ctx.Deadline()
	socket.SetReadLimit(512 << 10)
	socket.SetReadDeadline(end)
	socket.SetWriteDeadline(end)
	c := &client{ws: socket}
	if err = c.receive(); err != nil || c.last.Op != "lobby" {
		c.close()
		if err != nil {
			return nil, err
		}
		return nil, errors.New("falta la bienvenida del vestíbulo")
	}
	return c, nil
}
func (c *client) close() {
	_ = c.ws.WriteControl(websocket.CloseMessage, websocket.FormatCloseMessage(websocket.CloseNormalClosure, ""), time.Now().Add(150*time.Millisecond))
	_ = c.ws.Close()
}
func (c *client) send(msg command) error { return c.ws.WriteJSON(msg) }
func (c *client) receive() error {
	var frame snapshot // omitted Loot is a delta, never reuse the JSON destination
	if err := c.ws.ReadJSON(&frame); err != nil {
		return err
	}
	switch frame.Op {
	case "lobby":
	case "error":
		return fmt.Errorf("servidor: %s", frame.Error)
	case "state":
		if frame.Room != c.room || frame.Id <= 0 || frame.Seed <= 0 ||
			(c.id != 0 && (frame.Id != c.id || frame.Seed != c.seed)) || len(frame.Players) > 2 {
			return errors.New("sala, identidad o participantes inesperados, prueba cancelada")
		}
		if frame.Rev != c.rev {
			if len(frame.Loot) == 0 || frame.Rev <= c.rev {
				return errors.New("revisión de reparto incoherente")
			}
			c.loot = frame.Loot
			c.rev = frame.Rev
		}
		c.id, c.seed = frame.Id, frame.Seed
	default:
		return fmt.Errorf("operación inesperada %q", frame.Op)
	}
	c.last = frame
	return nil
}
func (c *client) enter(room, actor int, op string) error {
	c.room = room
	if err := c.send(command{Op: op, Room: room, Actor: actor}); err != nil {
		return err
	}
	for c.last.Op != "state" {
		if err := c.receive(); err != nil {
			return err
		}
	}
	return nil
}
func (c *client) leave(remaining int) error {
	if err := c.send(command{Op: "leave"}); err != nil {
		return err
	}
	for {
		if err := c.receive(); err != nil {
			return err
		}
		if c.last.Op != "lobby" {
			continue
		}
		if c.last.Rooms[c.room-1] != remaining {
			return errors.New("ocupación inesperada al salir")
		}
		return nil
	}
}

type pair struct {
	a, b  *client
	p, q  player
	ticks int
}

// Frames from a room have the same server timestamp. Catch up only the
// slower stream, so ordinary network jitter cannot mix two simulation ticks.
func (w *pair) sync() error {
	a, b := w.a, w.b
	for a.last.Age != b.last.Age {
		c := a
		if b.last.Age < a.last.Age {
			c = b
		}
		if err := c.receive(); err != nil {
			return err
		}
		if c.last.Op != "state" {
			return errors.New("sesión interrumpida")
		}
	}
	if a.id == b.id || a.seed != b.seed || a.rev != b.rev ||
		!slices.Equal(a.last.Events, b.last.Events) || !slices.Equal(a.loot, b.loot) || len(a.last.Players) != 2 || !slices.Equal(a.last.Players, b.last.Players) {
		return errors.New("los clientes no comparten la misma instantánea")
	}
	p, q := a.last.Players[0], a.last.Players[1]
	if p.Id == b.id {
		p, q = q, p
	}
	if p.Id != a.id || q.Id != b.id || p.Actor != 0 || q.Actor != 1 {
		return errors.New("hay personas ajenas a la prueba, salida inmediata")
	}
	w.p, w.q = p, q
	w.ticks++
	return nil
}
func (w *pair) until(ready func() bool) error {
	for !ready() {
		if err := w.a.receive(); err != nil {
			return err
		}
		if w.a.last.Op != "state" {
			return errors.New("sala cerrada antes de tiempo")
		}
		if err := w.sync(); err != nil {
			return err
		}
	}
	return nil
}
func distance(a, b point) float64 {
	return math.Hypot(math.Hypot(a.X-b.X, a.Z-b.Z), a.Y-b.Y)
}

// Do not assume the spawn points see each other across plaza furniture.
func firingPosition(walls []byte, a, b point) (point, bool) {
	torso := b
	torso.Y += 1.32
	for radius := 0.; radius <= 8; radius += .5 {
		for _, dir := range [][2]float64{{1, 0}, {-1, 0}, {0, 1}, {0, -1}, {.8, .6}, {-.8, .6}, {.8, -.6}, {-.8, -.6}} {
			pos := a
			pos.X += radius * dir[0]
			pos.Z += radius * dir[1]
			eye := pos
			eye.Y += 1.48
			if clearSegment(walls, eye, torso, 0, 0) && (radius == 0 || clearRoute(walls, a, pos)) {
				return pos, true
			}
			if radius == 0 {
				break
			}
		}
	}
	return point{}, false
}

func (w *pair) combat(walls []byte) error {
	start := w.p.point
	dest, ok := firingPosition(walls, start, w.q.point)
	if !ok {
		return errors.New("sin línea de tiro despejada en la plaza")
	}
	if dest != start {
		steps := int(math.Ceil(distance(start, dest) / .5))
		for i := 1; i <= steps; i++ {
			step := start
			step.X += (dest.X - start.X) * float64(i) / float64(steps)
			step.Z += (dest.Z - start.Z) * float64(i) / float64(steps)
			if err := w.a.send(command{Op: "move", Life: w.p.Life, Actor: w.p.Actor, point: step, Yaw: w.p.Yaw}); err != nil {
				return err
			}
			ready := w.a.last.Age + .18
			if err := w.until(func() bool { return w.a.last.Age >= ready }); err != nil {
				return err
			}
			if distance(w.p.point, step) > .02 {
				return errors.New("el servidor rechazó el desplazamiento")
			}
		}
		fmt.Println("Obstáculo confirmado en el mapa · línea de tiro libre tras el desplazamiento")
	}
	p, q := w.p, w.q
	if p.HP != 100 || q.HP != 100 || p.Gun != 2 || p.Ammo < 4 {
		return errors.New("equipo inicial inesperado")
	}
	// Aim at the torso after both players lose spawn protection.
	dx, dy, dz := q.X-p.X, q.Y+1.32-(p.Y+1.48), q.Z-p.Z
	length := math.Hypot(math.Hypot(dx, dz), dy)
	if length < 1 || length > 65 {
		return errors.New("distancia inicial inadecuada")
	}
	yaw, pitch := math.Atan2(dx, dz)*180/math.Pi, -math.Asin(dy/length)*180/math.Pi
	turn := command{Op: "move", Life: p.Life, Actor: p.Actor, point: p.point, Yaw: yaw, Pitch: pitch}
	if err := w.a.send(turn); err != nil {
		return err
	}
	if err := w.until(func() bool {
		return w.p.Shield == 0 && w.q.Shield == 0 && math.Abs(w.p.Yaw-yaw) < .01 && math.Abs(w.p.Pitch-pitch) < .01
	}); err != nil {
		return err
	}
	shot := command{Op: "fire", Life: p.Life, Gun: p.Gun, DX: dx / length, DY: dy / length, DZ: dz / length}
	health := []int{q.HP}
	for i := 0; i < 4 && w.q.HP > 0; i++ {
		old := w.p
		if err := w.a.send(shot); err != nil {
			return err
		}
		if err := w.until(func() bool { return w.p.Shots > old.Shots }); err != nil {
			return err
		}
		if w.p.Ammo != old.Ammo-1 || w.p.Hit != old.Hit+1 || w.q.HP >= health[i] || w.q.Last != p.Id {
			return errors.New("daño o munición no confirmados")
		}
		health = append(health, w.q.HP)
		if w.q.HP > 0 {
			ready := w.a.last.Age + .32
			if err := w.until(func() bool { return w.a.last.Age >= ready }); err != nil {
				return err
			}
		}
	}
	if w.q.HP != 0 || w.p.Score != p.Score+1 || w.q.Deaths != q.Deaths+1 || w.q.Dead <= 0 {
		return errors.New("baja sin confirmar")
	}
	if e := w.a.last.Events; len(e) != 1 || e[0].Kind != 1 || e[0].Source != p.Id || e[0].Target != q.Id || e[0].Gun != p.Gun || e[0].Seq != 1 {
		return errors.New("aviso de baja ausente o desincronizado")
	}
	if v := w.p; v.DX*v.DX+v.DY*v.DY+v.DZ*v.DZ < .99 {
		return errors.New("dirección de tiro ausente")
	}
	fmt.Printf("Aviso de baja compartido · dirección sincronizada · daño %v · puntuación %d · bajas recibidas %d\n", health, w.p.Score, w.q.Deaths)
	when := w.a.last.Age
	if err := w.until(func() bool { return w.q.Life > q.Life }); err != nil {
		return err
	}
	if w.q.Life != q.Life+1 || w.q.HP != 100 || w.q.Dead != 0 || w.q.Shield <= 0 || w.q.Deaths != q.Deaths+1 {
		return errors.New("reaparición incoherente")
	}
	fmt.Printf("Reaparición en %.2f s · vida %d · salud %d · escudo activo\n", w.a.last.Age-when, w.q.Life, w.q.HP)
	return nil
}

// Choose a test route that does not cross a railing or wall. Game clients
// check this in Unity. The test only has the exported centimetre segments.
func clearRoute(walls []byte, a, b point) bool {
	return clearSegment(walls, a, b, .5, 1.05)
}
func clearSegment(walls []byte, a, b point, low, high float64) bool {
	for i := 0; i+24 <= len(walls); i += 24 {
		val := func(k int) float64 { return float64(int32(binary.LittleEndian.Uint32(walls[i+k*4:]))) * .01 }
		x, z := val(0), val(1)
		dx, dz := b.X-a.X, b.Z-a.Z
		ux, uz := val(2)-x, val(3)-z
		det := dx*uz - dz*ux
		if math.Abs(det) < .000001 {
			continue
		}
		t, q := ((x-a.X)*uz-(z-a.Z)*ux)/det, ((x-a.X)*dz-(z-a.Z)*dx)/det
		if t <= 0 || t >= 1 || q < 0 || q > 1 {
			continue
		}
		y := a.Y + (b.Y-a.Y)*t
		if y+low <= val(5) && y+high >= val(4) {
			return false
		}
	}
	return true
}
func (w *pair) collect(world scene, walls []byte) error {
	a, b := w.a, w.b
	var item drop
	var target point
	best := math.Inf(1)
	collector := a
	for _, v := range a.loot {
		if v.Site < 8 || v.Site >= world.Central {
			continue
		}
		where := world.Spots[v.Site]
		if d := distance(w.p.point, where); d < best && clearRoute(walls, w.p.point, where) {
			best, item, target, collector = d, v, where, a
		}
		if d := distance(w.q.point, where); d < best && clearRoute(walls, w.q.point, where) {
			best, item, target, collector = d, v, where, b
		}
	}
	if best > 24 || item.Kind < 0 || item.Kind > 5 {
		return errors.New("sin objeto cercano en la plaza")
	}
	current := func() player {
		if collector == a {
			return w.p
		}
		return w.q
	}
	// Walk in short steps and require an authoritative position after each.
	for i := 0; i < 19 && distance(current().point, target) > .25; i++ {
		p := current()
		fraction := min(1., .57/distance(p.point, target))
		step := point{p.X + (target.X-p.X)*fraction, p.Y + (target.Y+.05-p.Y)*fraction, p.Z + (target.Z-p.Z)*fraction}
		if err := collector.send(command{Op: "move", Actor: p.Actor, Life: p.Life, point: step, Yaw: p.Yaw}); err != nil {
			return err
		}
		ready := a.last.Age + .18
		if err := w.until(func() bool { return a.last.Age >= ready }); err != nil {
			return err
		}
		if distance(current().point, step) > .02 {
			return errors.New("la ruta directa al objeto está obstruida")
		}
	}
	owner := current()
	if distance(owner.point, target) > 2.65 {
		return errors.New("objeto fuera de alcance")
	}
	oldRev, oldCount := a.rev, len(a.loot)
	if err := collector.send(command{Op: "take", Life: owner.Life, Site: item.Site}); err != nil {
		return err
	}
	if err := w.until(func() bool { return a.rev > oldRev || a.last.Age > 16 }); err != nil {
		return err
	}
	if a.rev != oldRev+1 || len(a.loot) != oldCount-1 || slices.ContainsFunc(a.loot, func(d drop) bool { return d.Site == item.Site }) {
		return errors.New("recogida no reflejada en el reparto")
	}
	after := current()
	if item.Kind == 5 || item.Kind == owner.Gun {
		if after.Reserve <= owner.Reserve {
			return errors.New("faltan reservas tras la recogida")
		}
	} else if after.Gun != item.Kind || after.Bag&(1<<item.Kind) == 0 {
		return errors.New("el arma no aparece en el inventario")
	}
	fmt.Printf("Recogida sincronizada · sitio %d · tipo %d · revisión %d → %d · objetos %d → %d\n", item.Site, item.Kind, oldRev, a.rev, oldCount, len(a.loot))
	return nil
}

func run(address, path string) error {
	u, err := url.Parse(address)
	if err != nil || u.Scheme != "ws" && u.Scheme != "wss" || u.Path != "/v1" || u.User != nil ||
		u.Hostname() != "localhost" && !net.ParseIP(u.Hostname()).IsLoopback() {
		return errors.New("indica -url con el extremo local explícito del túnel de QA y ruta /v1")
	}
	var world scene
	raw, err := os.ReadFile(path)
	if err != nil {
		return err
	}
	if err = json.Unmarshal(raw, &world); err != nil || world.Central < 24 || world.Central > len(world.Spots) {
		return errors.New("Armeros.json no válido")
	}
	walls, err := os.ReadFile("paredes.bin")
	if err != nil {
		return err
	}
	if len(walls) < 12000 || len(walls)%24 != 0 {
		return errors.New("paredes.bin incompleto")
	}
	ctx, cancel := context.WithTimeout(context.Background(), 18*time.Second)
	defer cancel()
	a, err := connect(ctx, address)
	if err != nil {
		return err
	}
	defer a.close()
	room := 0
	for i := len(a.last.Rooms) - 1; i >= 0; i-- {
		if a.last.Rooms[i] == 0 {
			room = i + 1
			break
		}
	}
	if room == 0 {
		return errors.New("sin salas libres, prueba omitida")
	}
	// create is atomic. Never join an existing room on a creation race.
	if err = a.enter(room, 0, "create"); err != nil {
		return err
	}
	if len(a.last.Players) != 1 || a.last.Players[0].Id != a.id {
		return errors.New("la sala no está vacía")
	}
	b, err := connect(ctx, address)
	if err != nil {
		return err
	}
	defer b.close()
	if b.last.Rooms[room-1] != 1 {
		return errors.New("ocupación alterada antes de unir al segundo cliente")
	}
	if err = b.enter(room, 1, "join"); err != nil {
		return err
	}
	w := pair{a: a, b: b}
	if err = w.sync(); err != nil {
		return err
	}
	fmt.Printf("Sala %d creada vacía · dos clientes · semilla %d · revisión %d · objetos %d\n", room, a.seed, a.rev, len(a.loot))
	if err = w.combat(walls); err != nil {
		return fmt.Errorf("combate: %w", err)
	}
	if err = w.collect(world, walls); err != nil {
		return fmt.Errorf("recogida: %w", err)
	}
	if err = b.leave(1); err != nil {
		return err
	}
	if err = a.leave(0); err != nil {
		return err
	}
	fmt.Printf("OK · %d instantáneas cotejadas · sala %d liberada\n", w.ticks, room)
	return nil
}
func main() {
	address := flag.String("url", "", "WebSocket local de QA, obligatorio")
	spots := flag.String("sites", "../Trollers Town/Assets/Trollers/Resources/Armeros.json", "posiciones de la escena")
	flag.Parse()
	if err := run(*address, *spots); err != nil {
		fmt.Fprintln(os.Stderr, err)
		os.Exit(1)
	}
}
