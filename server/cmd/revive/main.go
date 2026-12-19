// Command revive checks cooperative first aid through a local QA WebSocket.
// From server: go run ./cmd/revive -url ws://127.0.0.1:4644/v1
package main

import (
	"context"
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
	Op                                    string
	Room, Actor, Life, Site, Target, Mode int
	point
}
type player struct {
	Id, Actor, HP, Score, Deaths, Life, Gun, Shots, Hit, Bag, Ammo, Reserve, Last, Revives, Saves, Kits int
	point
	Yaw, Pitch, Dead, Shield float64
}
type drop struct{ Site, Kind int }
type snapshot struct {
	Events []struct {
		Seq, Kind, Source, Target, Gun int
		At                             float64
	}
	Op, Error                       string
	Room, Id, Seed, Rev, Wave, Mode int
	Over                            bool
	Age                             float64
	Rooms                           [3]int
	Players                         []player
	Loot                            []drop
}
type scene struct {
	Central int
	Spots   []point
	walls   plaza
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
		if frame.Mode != 1 || frame.Room != c.room || frame.Id <= 0 || frame.Seed <= 0 ||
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
	if err := c.send(command{Op: op, Room: room, Actor: actor, Mode: 1}); err != nil {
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

// Give both players a kit. Either one can fall first when the horde approaches.
func (w *pair) aid(world scene) error {
	var down player
	var kits, helper int
	var started float64
	var picked [2]int
	for {
		a := w.a.last
		if a.Over || a.Wave != 1 {
			return errors.New("se terminó la ronda antes de la reanimación")
		}
		if down.Id != 0 {
			target, rescuer := w.p, w.q
			if target.Id != down.Id {
				target, rescuer = rescuer, target
			}
			if target.Life > down.Life {
				if target.Life != down.Life+1 || rescuer.Saves != 1 || target.Revives != down.Revives+1 || target.HP != 65 || target.Shield < 2.6 || target.Shield > 3 || distance(target.point, down.point) > .1 ||
					rescuer.Id != helper || rescuer.Kits != kits-1 || target.Kits != down.Kits || target.Bag != down.Bag || target.Gun != down.Gun ||
					target.Ammo != down.Ammo || target.Reserve != down.Reserve {
					return fmt.Errorf("estado incorrecto al reanimar: antes %+v, después %+v, ayudante %+v", down, target, rescuer)
				}
				if e := a.Events; len(e) == 0 || e[len(e)-1].Kind != 4 || e[len(e)-1].Source != helper || e[len(e)-1].Target != target.Id {
					return errors.New("rescate sin aviso compartido")
				}
				fmt.Printf("Aviso de rescate y reanimación confirmada en ronda 1 · vida %d → %d, salud %d, escudo %.2f s · inventario conservado · ayudante %d gastó un botiquín\n", down.Life, target.Life, target.HP, target.Shield, helper)
				return nil
			}
			if a.Age-started > 1 {
				return errors.New("no llegó la reanimación")
			}
		} else if w.p.HP == 0 || w.q.HP == 0 {
			c, rescuer := w.a, w.p
			down = w.q
			if rescuer.HP == 0 {
				c, rescuer, down = w.b, w.q, w.p
			}
			gap := distance(rescuer.point, down.point)
			if rescuer.HP <= 0 || rescuer.Kits < 1 || down.Last >= 0 || gap > 3.2 || down.Kits < 1 {
				return fmt.Errorf("caída inesperada, distancia %.2f m, ayudante %+v, caído %+v", gap, rescuer, down)
			}
			helper, kits, started = rescuer.Id, rescuer.Kits, a.Age
			fmt.Printf("Caída por infectado %d · jugador %d · ayudante a %.2f m\n", -down.Last, down.Id, gap)
			if err := c.send(command{Op: "revive", Life: rescuer.Life, Target: down.Id}); err != nil {
				return err
			}
		} else {
			for i, p := range [...]player{w.p, w.q} {
				c := [...]*client{w.a, w.b}[i]
				goal := point{X: -1.55 + 1.6*float64(i), Y: .05, Z: -16}
				if p.Kits == 0 {
					site, best := 0, math.Inf(1)
					for _, d := range c.loot {
						if d.Kind != 6 || d.Site < 8 || d.Site >= world.Central {
							continue
						}
						pos := world.Spots[d.Site]
						if dist := distance(pos, p.point); dist < best {
							site, best, goal = d.Site, dist, pos
						}
					}
					if site == 0 {
						return errors.New("no hay botiquín en la plaza")
					}
					if best < 2.25 && world.walls.clear(p.point, goal, 1, .55) {
						if err := c.send(command{Op: "take", Life: p.Life, Site: site}); err != nil {
							return err
						}
						picked[i] = site
						continue
					}
				} else if picked[i] != 0 {
					site := picked[i]
					if p.Kits != 1 || slices.ContainsFunc(c.loot, func(d drop) bool { return d.Site == site && d.Kind == 6 }) {
						return errors.New("recogida sin sincronizar")
					}
					fmt.Printf("Jugador %d recogió Kind=6 en sitio %d · revisión %d\n", p.Id, site, c.rev)
					picked[i] = 0
				}
				goal, err := world.walls.waypoint(p.point, goal, world.Spots[:world.Central])
				if err != nil {
					return err
				}
				d := distance(goal, p.point)
				if d > .15 {
					// Advance at about 5 m/s, one ordinary input per 16 Hz snapshot.
					t := min(1.0, .31/d)
					step := point{p.X + (goal.X-p.X)*t, p.Y + (goal.Y-p.Y)*t, p.Z + (goal.Z-p.Z)*t}
					if err := c.send(command{Op: "move", Life: p.Life, point: step}); err != nil {
						return err
					}
				}
			}
		}
		if err := w.until(func() bool { return w.a.last.Age > a.Age }); err != nil {
			return err
		}
	}
}

func run(address, path, walls string) error {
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
	world.walls, err = readPlaza(walls)
	if err != nil {
		return err
	}
	ctx, cancel := context.WithTimeout(context.Background(), 37*time.Second)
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
	if err = w.aid(world); err != nil {
		return fmt.Errorf("reanimación: %w", err)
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
	walls := flag.String("walls", "paredes.bin", "geometría de la plaza")
	flag.Parse()
	if err := run(*address, *spots, *walls); err != nil {
		fmt.Fprintln(os.Stderr, err)
		os.Exit(1)
	}
}
