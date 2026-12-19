// Package invite is a multiplayer black-box check shared by go test and
// cmd/invite. Only a fresh game created in the empty third slot is joined.
package invite

import (
	"context"
	"errors"
	"fmt"
	"net"
	"net/url"
	"time"

	"github.com/gorilla/websocket"
)

type command struct {
	Op, Nick                            string
	Room, Actor, Mode, Difficulty, Seed int
}
type frame struct {
	Op, Error                                               string
	Room, Id, Host, Mode, Difficulty, Seed, Wave, Remaining int
	Rooms, Modes, Difficulties, Seeds, Taken                [3]int
	Over                                                    bool
	Players                                                 []struct {
		Id, Actor, Kits int
		Nick            string
	}
	Loot []struct{ Kind int }
}

// Replies may be preceded by already queued lobby or game snapshots.
func exchange(c *websocket.Conn, action command, expected string) (frame, error) {
	if action.Op != "" {
		if err := c.WriteJSON(action); err != nil {
			return frame{}, err
		}
	}
	for {
		var m frame
		if err := c.ReadJSON(&m); err != nil {
			return frame{}, err
		}
		if m.Op == expected {
			return m, nil
		}
		if m.Op == "lobby" && (expected == "state" || expected == "error") {
			continue
		}
		if m.Op == "state" && action.Op == "leave" {
			continue
		}
		return frame{}, fmt.Errorf("tras %q, se esperaba %q y llegó %q (%s)", action.Op, expected, m.Op, m.Error)
	}
}

func connect(ctx context.Context, address string) (*websocket.Conn, frame, error) {
	d := websocket.Dialer{HandshakeTimeout: 3 * time.Second}
	c, _, err := d.DialContext(ctx, address, nil)
	if err != nil {
		return nil, frame{}, err
	}
	until, _ := ctx.Deadline()
	c.SetReadLimit(512 << 10)
	c.SetReadDeadline(until)
	c.SetWriteDeadline(until)
	m, err := exchange(c, command{}, "lobby")
	if err != nil {
		c.Close()
		return nil, frame{}, err
	}
	return c, m, nil
}

func verify(m frame, seed, host, guest int) error {
	if m.Host != host || m.Room != 3 || m.Mode != 1 || m.Difficulty != 3 || m.Seed != seed || m.Over ||
		m.Seeds[2] != seed || m.Difficulties[2] != 3 || m.Modes[2] != 1 || m.Taken[2] != (1<<17|1) ||
		m.Rooms[2] != 2 || m.Wave != 1 || m.Remaining != 12 || len(m.Players) != 2 {
		return errors.New("la sala, los personajes o la primera oleada en extrema no coinciden")
	}
	want := map[int]string{host: "Ángela de Ibi", guest: "日本._-12345678901"}
	for _, p := range m.Players {
		if want[p.Id] != p.Nick || p.Nick == "" || p.Kits != 0 {
			return fmt.Errorf("apodo o inventario de %d inválido: %q", p.Id, p.Nick)
		}
		delete(want, p.Id)
	}
	if len(want) != 0 {
		return errors.New("falta un jugador")
	}
	return nil
}

// Run verifies slot reuse, nickname filtering and invitation matching.
// The caller supplies an explicit local server or QA tunnel endpoint.
func Run(address string) error {
	u, err := url.Parse(address)
	if err != nil || (u.Scheme != "ws" && u.Scheme != "wss") || u.Path != "/v1" ||
		u.User != nil || u.RawQuery != "" || u.Fragment != "" ||
		(u.Hostname() != "localhost" && !net.ParseIP(u.Hostname()).IsLoopback()) {
		return errors.New("indica el WebSocket local con -url ws://127.0.0.1:4644/v1")
	}
	ctx, cancel := context.WithTimeout(context.Background(), 12*time.Second)
	defer cancel()
	a, first, err := connect(ctx, address)
	if err != nil {
		return err
	}
	defer a.Close()
	if first.Rooms[2] != 0 || first.Taken[2] != 0 || first.Seeds[2] != 0 {
		return errors.New("sala 3 ocupada, prueba omitida")
	}
	old, err := exchange(a, command{Op: "create", Room: 3, Actor: 17}, "state")
	if err != nil {
		return err
	}
	if old.Seed <= 0 || old.Mode != 0 || len(old.Players) != 1 {
		return errors.New("partida inicial inesperada")
	}
	empty, err := exchange(a, command{Op: "leave"}, "lobby")
	if err != nil {
		return err
	}
	if empty.Rooms[2] != 0 || empty.Seeds[2] != 0 {
		return errors.New("la sala 3 no se liberó")
	}
	host, err := exchange(a, command{Op: "create", Room: 3, Actor: 17, Mode: 1, Difficulty: 3, Nick: "  <b>Ángela</b>   de\tIbi! "}, "state")
	if err != nil {
		return err
	}
	if host.Seed == old.Seed || host.Seed <= 0 || host.Difficulty != 3 || len(host.Players) != 1 {
		return errors.New("semilla o dificultad incorrecta")
	}
	b, lobby, err := connect(ctx, address)
	if err != nil {
		return err
	}
	defer b.Close()
	if lobby.Seeds[2] != host.Seed || lobby.Rooms[2] != 1 || lobby.Modes[2] != 1 || lobby.Difficulties[2] != 3 {
		return errors.New("la nueva partida no aparece en el vestíbulo")
	}
	join := command{Op: "join", Room: 3, Seed: old.Seed, Difficulty: 1, Nick: " 日本._-123456789012345 "}
	reject, err := exchange(b, join, "error")
	if err != nil {
		return err
	}
	if reject.Error != "La invitación ha caducado." || reject.Rooms[2] != 1 || reject.Seeds[2] != host.Seed {
		return errors.New("se aceptó una invitación caducada")
	}
	join.Seed = host.Seed
	guest, err := exchange(b, join, "state")
	if err != nil {
		return err
	}
	if err = verify(guest, host.Seed, host.Id, guest.Id); err != nil {
		return err
	}
	kit := false
	for _, drop := range guest.Loot {
		if drop.Kind == 6 {
			kit = true
			break
		}
	}
	if !kit {
		return errors.New("sin botiquines al entrar por invitación")
	}
	for {
		s, err := exchange(a, command{}, "state")
		if err != nil {
			return err
		}
		if len(s.Players) == 1 {
			continue
		}
		if err = verify(s, host.Seed, host.Id, guest.Id); err != nil {
			return err
		}
		break
	}
	if _, err = exchange(b, command{Op: "leave"}, "lobby"); err != nil {
		return err
	}
	final, err := exchange(a, command{Op: "leave"}, "lobby")
	if err != nil {
		return err
	}
	if final.Rooms[2] != 0 || final.Seeds[2] != 0 || final.Difficulties[2] != 0 || final.Taken[2] != 0 {
		return errors.New("sala 3 sin liberar")
	}
	for _, mode := range []int{0, 1} {
		if err := checkCapacity(ctx, address, mode); err != nil {
			return fmt.Errorf("aforo, modo %d: %w", mode, err)
		}
	}
	return nil
}

// Always pin a join to the seed we created, even if a slot is reused.
func checkCapacity(ctx context.Context, address string, mode int) error {
	var clients [6]*websocket.Conn
	var seed int
	var ids [6]int
	leave := command{Op: "leave"}
	for i := range clients {
		c, lobby, err := connect(ctx, address)
		if err != nil {
			return err
		}
		defer c.Close()
		clients[i] = c
		req := command{Op: "join", Room: 3, Mode: mode, Actor: i, Seed: seed}
		if i == 0 {
			if lobby.Rooms[2] != 0 {
				return errors.New("sala 3 ocupada")
			}
			req.Op = "create"
		}
		if i == 5 {
			rejected, err := exchange(c, req, "error")
			if err != nil {
				return err
			}
			if rejected.Error != "Sala completa." || rejected.Rooms[2] != 5 {
				return errors.New("sexto jugador sin bloqueo de aforo")
			}
			if _, err = exchange(clients[4], leave, "lobby"); err != nil {
				return err
			}
		}
		state, err := exchange(c, req, "state")
		if err != nil {
			return err
		}
		if i == 0 {
			seed = state.Seed
		}
		ids[i] = state.Id
		if state.Host != ids[0] {
			return errors.New("anfitrión inicial incorrecto")
		}
		if seed == 0 || state.Seed != seed || state.Mode != mode || len(state.Players) != min(i+1, 5) || state.Taken[2]&(1<<i) == 0 {
			return fmt.Errorf("estado incorrecto al entrar el jugador %d", i+1)
		}
	}
	// Each current host leaves. Verify the survivor receives a live
	// snapshot of the same session and is promoted exactly once.
	order := []int{0, 1, 2, 3, 5}
	for pos, i := range order {
		lobby, err := exchange(clients[i], leave, "lobby")
		if err != nil {
			return err
		}
		if pos+1 < len(order) {
			next := order[pos+1]
			for {
				s, err := exchange(clients[next], command{}, "state")
				if err != nil {
					return err
				}
				// The socket can still have frames from before the sixth
				// client entered. Match the exact post-leave reservation set.
				if s.Taken[2] != lobby.Taken[2] || len(s.Players) != len(order)-pos-1 {
					continue
				}
				if s.Seed != seed || s.Host != ids[next] || s.Mode != mode || s.Rooms[2] != len(order)-pos-1 {
					return fmt.Errorf("relevo del anfitrión %d → %d", ids[i], s.Host)
				}
				break
			}
		} else if lobby.Rooms[2] != 0 || lobby.Seeds[2] != 0 || lobby.Host != 0 {
			return errors.New("quedan jugadores tras salir")
		}
	}
	return nil
}
