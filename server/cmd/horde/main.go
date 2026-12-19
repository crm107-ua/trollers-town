// Command horde exercises both room modes with two ordinary local clients.
// From server: go run ./cmd/horde -url ws://127.0.0.1:4699/v1
package main

import (
	"context"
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

const (
	first       = 17 // also exercise the high bit of the 18-character mask
	second      = 0
	replacement = 7
	coop        = 1
)

type position struct{ X, Y, Z float64 }
type command struct {
	Op                           string
	Room, Mode, Actor, Life, Gun int
	position
	Yaw, Pitch, DX, DY, DZ float64
}
type player struct {
	Id, Actor, HP, Score, Life, Gun, Shots, Hit, Ammo, Reserve int
	position
	Energy, Yaw, Pitch, Reload float64
}
type zombie struct {
	Id, HP, MaxHP, Style, Attack int
	position
	Yaw, Speed, Stun float64
}
type packet struct {
	Events []struct {
		Seq, Kind, Source, Target, Gun int
		At                             float64
	}
	Op, Error                             string
	Room, Mode, Id, Seed, Wave, Remaining int
	Age, Break                            float64
	Over                                  bool
	Rooms, Modes, Taken                   [3]int
	Players                               []player
	Zombies                               []zombie
}
type client struct {
	ws   *websocket.Conn
	id   int
	last packet
}

func dial(ctx context.Context, address string) (*client, error) {
	d := websocket.Dialer{HandshakeTimeout: 3 * time.Second}
	ws, _, err := d.DialContext(ctx, address, nil)
	if err != nil {
		return nil, err
	}
	end, _ := ctx.Deadline()
	ws.SetReadLimit(512 << 10)
	ws.SetReadDeadline(end)
	ws.SetWriteDeadline(end)
	c := &client{ws: ws}
	if err = c.receive(); err != nil || c.last.Op != "lobby" {
		c.close()
		if err != nil {
			return nil, err
		}
		return nil, errors.New("sin vestíbulo inicial")
	}
	return c, nil
}
func (c *client) close() {
	_ = c.ws.WriteControl(websocket.CloseMessage, websocket.FormatCloseMessage(websocket.CloseNormalClosure, ""), time.Now().Add(150*time.Millisecond))
	_ = c.ws.Close()
}
func (c *client) receive() error {
	var frame packet
	if err := c.ws.ReadJSON(&frame); err != nil {
		return err
	}
	if frame.Op == "state" && (len(frame.Players) > 2 || c.id != 0 && frame.Id != c.id) {
		return errors.New("participantes inesperados, cancelando la prueba")
	}
	c.last = frame
	return nil
}

// The requested reply can be preceded by already queued lobby/state packets.
func (c *client) exchange(msg command, expect string) error {
	if err := c.ws.WriteJSON(msg); err != nil {
		return err
	}
	for {
		if err := c.receive(); err != nil {
			return err
		}
		p := c.last
		if p.Op == expect {
			if expect == "error" && p.Error != "Ya elegido" {
				return fmt.Errorf("%s: rechazo incorrecto %q", msg.Op, p.Error)
			}
			if expect == "state" {
				c.id = p.Id
			}
			return nil
		}
		if p.Op == "error" {
			return fmt.Errorf("%s: %s", msg.Op, p.Error)
		}
		if p.Op == "state" && c.id == 0 {
			return fmt.Errorf("%s admitió un personaje reservado", msg.Op)
		}
		if p.Op != "state" && p.Op != "lobby" {
			return fmt.Errorf("mensaje inesperado %q", p.Op)
		}
	}
}

type session struct {
	peers                   [2]*client
	members                 [2]player
	room, mode, seed, ticks int
}

func (s *session) roster(p packet, n, mask int) error {
	k := s.room - 1
	if p.Taken[k] != mask || n > 0 && p.Modes[k] != s.mode || p.Rooms[k] != n {
		return fmt.Errorf("%s: sala %d, ocupación %d, modo %d, máscara %x, se esperaban %d personas y máscara %x",
			p.Op, s.room, p.Rooms[k], p.Modes[k], p.Taken[k], n, mask)
	}
	return nil
}

// Match the server tick before comparing. One peer may have just consumed an
// asynchronous rejection, or an earlier snapshot might be waiting in its queue.
func (s *session) next() error {
	a, b := s.peers[0], s.peers[1]
	read := func(c *client) error {
		if err := c.receive(); err != nil {
			return err
		}
		p := c.last
		if p.Op != "state" || p.Room != s.room || p.Seed != s.seed || p.Mode != s.mode {
			return fmt.Errorf("sesión cambiada: %s %s", p.Op, p.Error)
		}
		return nil
	}
	if err := read(a); err != nil {
		return err
	}
	if err := read(b); err != nil {
		return err
	}
	for a.last.Age != b.last.Age {
		earlier := a
		if a.last.Age > b.last.Age {
			earlier = b
		}
		if err := read(earlier); err != nil {
			return err
		}
	}
	x, y := a.last, b.last
	if len(x.Players) != 2 || !slices.Equal(x.Events, y.Events) || !slices.Equal(x.Players, y.Players) ||
		x.Remaining != y.Remaining || x.Wave != y.Wave || x.Over != y.Over || x.Break != y.Break || !slices.Equal(x.Zombies, y.Zombies) {
		return fmt.Errorf("instantáneas distintas a los %.3f s", x.Age)
	}
	p, q := x.Players[0], x.Players[1]
	if p.Id == b.id {
		p, q = q, p
	}
	if p.Id != a.id || q.Id != b.id || p.Id == q.Id || p.Actor == q.Actor {
		return errors.New("ocupantes inesperados o personaje duplicado")
	}
	for _, v := range x.Players {
		if v.Life < 1 || v.Energy < 0 || v.Energy > 100 {
			return errors.New("identificador de vida o energía fuera de rango")
		}
	}
	mask := 1<<p.Actor | 1<<q.Actor
	if err := s.roster(x, 2, mask); err != nil {
		return err
	}
	if err := s.roster(y, 2, mask); err != nil {
		return err
	}
	if s.mode == 0 && (len(x.Zombies) != 0 || x.Wave != 0 || x.Over) {
		return errors.New("la sala competitiva recibió una oleada")
	}
	s.members = [2]player{p, q}
	s.ticks++
	return nil
}
func (s *session) actors() error {
	a, b := s.peers[0], s.peers[1]
	// Joining never chooses the room mode. Intentionally request the opposite.
	for _, op := range []string{"create", "join"} {
		if err := b.exchange(command{Op: op, Room: s.room, Mode: 1 - s.mode, Actor: first}, "error"); err != nil {
			return err
		}
		if err := s.roster(b.last, 1, 1<<first); err != nil {
			return err
		}
	}
	if err := b.exchange(command{Op: "join", Room: s.room, Mode: 1 - s.mode, Actor: second}, "state"); err != nil {
		return err
	}
	if err := s.next(); err != nil {
		return err
	}
	if s.members[0].Actor != first || s.members[1].Actor != second || s.members[0].Energy <= 0 || s.members[1].Energy <= 0 {
		return errors.New("selección o energía inicial incorrecta")
	}
	if err := b.exchange(command{Op: "actor", Actor: first}, "error"); err != nil {
		return err
	}
	if err := s.roster(b.last, 2, 1<<first|1<<second); err != nil {
		return err
	}
	// Observe the movement's yaw before asserting it could not change actor.
	p := s.members[1]
	yaw := p.Yaw + 11
	if err := b.ws.WriteJSON(command{Op: "move", Life: p.Life, Actor: replacement, position: p.position, Yaw: yaw}); err != nil {
		return err
	}
	stop := a.last.Age + 2
	for {
		if err := s.next(); err != nil {
			return err
		}
		if s.members[0].Actor != first || s.members[1].Actor != second {
			return errors.New("move o actor rechazado cambió el personaje")
		}
		if math.Abs(s.members[1].Yaw-yaw) < .01 {
			break
		}
		if a.last.Age > stop {
			return errors.New("no llegó la confirmación de move")
		}
	}
	// A normal switch must release the old slot for the other client.
	for i, want := range []int{replacement, second} {
		c := s.peers[1-i]
		if err := c.ws.WriteJSON(command{Op: "actor", Actor: want}); err != nil {
			return err
		}
		for s.members[1-i].Actor != want {
			if err := s.next(); err != nil {
				return err
			}
			if a.last.Age > stop+2 {
				return errors.New("no se pudo reservar el personaje libre")
			}
		}
	}
	fmt.Printf("Modo %d · sala %d · create, join y actor duplicados: Ya elegido · move conserva el personaje · reserva y liberación correctas\n", s.mode, s.room)
	return nil
}

// Only ordinary player inputs: remain at the assigned spawn, orient to a live
// zombie and fire the starting pistol at its normal cadence, reloading if needed.
func defend(c *client, p player, zombies []zombie) error {
	if p.HP == 0 || p.Reload > 0 {
		return nil
	}
	if p.Ammo == 0 {
		if p.Reserve == 0 {
			return nil
		}
		return c.ws.WriteJSON(command{Op: "reload", Life: p.Life})
	}
	nearest := 65.
	var aim command
	for _, z := range zombies {
		x, y, d := z.X-p.X, z.Y+1.62-(p.Y+1.48), z.Z-p.Z
		length := math.Hypot(math.Hypot(x, d), y)
		if z.HP <= 0 || length >= nearest || length < .1 {
			continue
		}
		nearest = length
		aim = command{Op: "fire", Life: p.Life, Gun: p.Gun, DX: x / length, DY: y / length, DZ: d / length}
	}
	if aim.Op == "" {
		return nil
	}
	turn := command{Op: "move", position: p.position, Life: p.Life, Actor: p.Actor,
		Yaw: math.Atan2(aim.DX, aim.DZ) * 180 / math.Pi, Pitch: -math.Asin(aim.DY) * 180 / math.Pi}
	if err := c.ws.WriteJSON(turn); err != nil {
		return err
	}
	return c.ws.WriteJSON(aim)
}
func (s *session) waves(idle time.Duration) error {
	seen := map[int]bool{}
	expected := s.peers[0].last.Remaining
	nextShot, rest := 0., false
	if s.peers[0].last.Wave != 1 || expected <= 0 {
		return errors.New("no se anunció la primera oleada")
	}
	for {
		if err := s.next(); err != nil {
			return err
		}
		p := s.peers[0].last
		if p.Over || p.Age > 38 {
			return fmt.Errorf("no se superó la primera oleada, quedan %d", p.Remaining)
		}
		if p.Remaining < len(p.Zombies) || p.Break < 0 {
			return errors.New("recuento o descanso incoherente")
		}
		for _, z := range p.Zombies {
			if z.HP <= 0 || z.HP > z.MaxHP || z.Style < 0 || z.Style > 5 || z.Speed <= 0 || z.Stun < 0 || z.Attack < 0 {
				return fmt.Errorf("estado de zombi incoherente: %+v", z)
			}
		}
		switch p.Wave {
		case 1:
			for _, z := range p.Zombies {
				seen[z.Id] = true
			}
			if len(p.Zombies) == 0 || p.Age < nextShot {
				continue
			}
			nextShot = p.Age + .31
			for i, c := range s.peers {
				if err := defend(c, s.members[i], p.Zombies); err != nil {
					return err
				}
			}
		case 2:
			if p.Break > 0 {
				if !rest && (len(p.Events) == 0 || p.Events[len(p.Events)-1].Kind != 2) {
					return errors.New("sin aviso compartido de último infectado")
				}
				rest = true
				continue
			}
			if len(p.Zombies) == 0 {
				continue
			}
			score := s.members[0].Score + s.members[1].Score
			// An enemy may leave behind a wall and re-enter under a new ID.
			// Count credited eliminations, not just unique appearances.
			if !rest || len(seen) < expected || score != expected {
				return fmt.Errorf("oleada incompleta: %d de %d vistos, puntuación %d, descanso %t", len(seen), expected, score, rest)
			}
			fmt.Printf("Oleada 1 superada · %d zombis · puntuación conjunta %d · descanso confirmado · oleada 2 con %d restantes a %.2f s\n", expected, score, p.Remaining, p.Age)
			return s.waitForDefeat(p.Age, idle)
		default:
			return fmt.Errorf("oleada inesperada %d", p.Wave)
		}
	}
}
func (s *session) waitForDefeat(start float64, idle time.Duration) error {
	for s.peers[0].last.Age-start < idle.Seconds() {
		if err := s.next(); err != nil {
			return err
		}
		p := s.peers[0].last
		if p.Over {
			if len(p.Events) == 0 || p.Events[len(p.Events)-1].Kind != 3 {
				return errors.New("derrota sin aviso de caída")
			}
			if s.members[0].HP != 0 || s.members[1].HP != 0 {
				return errors.New("derrota con supervivientes")
			}
			fmt.Printf("Derrota compartida en oleada %d · ambos sin salud tras %.2f s quietos\n", p.Wave, p.Age-start)
			return nil
		}
	}
	if idle > 0 {
		return fmt.Errorf("sin derrota tras %s de espera", idle)
	}
	fmt.Println("Derrota no solicitada (-idle 0)")
	return nil
}
func run(ctx context.Context, address string, mode int, idle time.Duration) error {
	a, err := dial(ctx, address)
	if err != nil {
		return err
	}
	defer a.close()
	s := session{mode: mode}
	for k := len(a.last.Rooms) - 1; k >= 0; k-- {
		if a.last.Rooms[k] == 0 && a.last.Taken[k] == 0 {
			s.room = k + 1
			break
		}
	}
	if s.room == 0 {
		return errors.New("no hay una sala vacía")
	}
	if err = a.exchange(command{Op: "create", Room: s.room, Actor: first, Mode: mode}, "state"); err != nil {
		return err
	}
	if a.last.Mode != mode || a.last.Room != s.room || len(a.last.Players) != 1 || a.last.Players[0].Id != a.id {
		return errors.New("la sala no está vacía o cambió de modo")
	}
	s.seed = a.last.Seed
	b, err := dial(ctx, address)
	if err != nil {
		return err
	}
	defer b.close()
	s.peers = [2]*client{a, b}
	if err = s.roster(b.last, 1, 1<<first); err != nil {
		return err
	}
	if err = s.actors(); err != nil {
		return err
	}
	if mode == coop {
		if err = s.waves(idle); err != nil {
			return err
		}
	}
	for i := 1; i >= 0; i-- {
		c := s.peers[i]
		if err = c.exchange(command{Op: "leave"}, "lobby"); err != nil {
			return err
		}
		mask := 0
		if i == 1 {
			mask = 1 << s.members[0].Actor
		}
		if err = s.roster(c.last, i, mask); err != nil {
			return err
		}
	}
	fmt.Printf("Modo %d · %d instantáneas cotejadas · sala %d liberada\n", mode, s.ticks, s.room)
	return nil
}
func main() {
	address := flag.String("url", "", "WebSocket de QA local, obligatorio")
	idle := flag.Duration("idle", 35*time.Second, "espera máxima de derrota en la segunda oleada, 0 para omitir")
	flag.Parse()
	u, err := url.Parse(*address)
	if err != nil || u.Scheme != "ws" && u.Scheme != "wss" || u.Path != "/v1" || u.User != nil ||
		u.Hostname() != "localhost" && !net.ParseIP(u.Hostname()).IsLoopback() || *idle < 0 || *idle > 60*time.Second {
		fmt.Fprintln(os.Stderr, "indica -url con extremo local /v1 de QA y -idle entre 0 y 60s")
		os.Exit(2)
	}
	ctx, cancel := context.WithTimeout(context.Background(), 45*time.Second+*idle)
	defer cancel()
	for _, mode := range []int{0, coop} {
		if err := run(ctx, *address, mode, *idle); err != nil {
			fmt.Fprintf(os.Stderr, "Modo %d: %v\n", mode, err)
			os.Exit(1)
		}
	}
	fmt.Println("OK · dos clientes en ambos modos")
}
