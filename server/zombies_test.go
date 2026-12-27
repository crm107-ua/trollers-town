package main

import (
	"encoding/json"
	"math"
	"sync"
	"testing"
)

func newClient() *peer { return &peer{out: make(chan []byte, 8)} }
func reply(t *testing.T, p *peer) packet {
	t.Helper()
	select {
	case data := <-p.out:
		var b packet
		if err := json.Unmarshal(data, &b); err != nil {
			t.Fatal(err)
		}
		return b
	default:
		t.Fatal("sin respuesta")
		return packet{}
	}
}

func TestReservations(t *testing.T) {
	h := &hub{scene: world(t)}
	for _, mode := range []int{0, 1} {
		a, b := newClient(), newClient()
		h.handle(a, Command{Op: "create", Room: 1, Actor: 17, Mode: mode})
		if a.room == nil || a.room.Mode != mode {
			t.Fatal("modo")
		}
		for _, op := range []string{"create", "join"} {
			h.handle(b, Command{Op: op, Room: 1, Actor: 17})
			m := reply(t, b)
			if m.Op != "error" || m.Error != "Ya elegido" || m.Taken[0] != 1<<17 || m.Modes[0] != mode || b.room != nil {
				t.Fatal("reserva", m)
			}
		}
		h.handle(b, Command{Op: "join", Room: 1, Actor: 2, Mode: 1 - mode})
		if b.room != a.room || b.room.Mode != mode {
			t.Fatal("cambio de modo en join")
		}
		h.handle(b, Command{Op: "move", Life: b.player.Life, Actor: 4})
		if b.player.Actor != 2 {
			t.Fatal("move modificó el personaje")
		}
		h.handle(b, Command{Op: "actor", Actor: 17})
		if m := reply(t, b); m.Error != "Ya elegido" || b.player.Actor != 2 {
			t.Fatal("personaje ocupado")
		}
		var wg sync.WaitGroup
		for _, p := range []*peer{a, b} {
			wg.Add(1)
			go func(p *peer) { defer wg.Done(); h.handle(p, Command{Op: "actor", Actor: 6}) }(p)
		}
		wg.Wait()
		if (a.player.Actor == 6) == (b.player.Actor == 6) {
			t.Fatal("doble reserva")
		}
		winner, loser := a, b
		if b.player.Actor == 6 {
			winner, loser = b, a
		}
		if m := reply(t, loser); m.Error != "Ya elegido" || m.Taken[0]&(1<<6) == 0 {
			t.Fatal("concurrencia")
		}
		s := h.snapshot(a.room, 1)
		if s.Taken[0] != 1<<6|1<<loser.player.Actor || s.Rooms[0] != 2 || s.Mode != mode || s.Modes[0] != mode || s.Zombies == nil {
			t.Fatal("estado")
		}
		h.handle(winner, Command{Op: "leave"})
		if m := reply(t, winner); m.Op != "lobby" || m.Taken[0]&(1<<6) != 0 {
			t.Fatal("personaje retenido tras salir")
		}
		h.handle(loser, Command{Op: "actor", Actor: 6})
		if loser.player.Actor != 6 {
			t.Fatal("reserva no liberada")
		}
		h.detach(loser)
	}
	h.handle(newClient(), Command{Op: "create", Room: 2, Mode: 2})
	if h.rooms[1] != nil {
		t.Fatal("modo inválido")
	}
}

func TestSprint(t *testing.T) {
	r := newRoom(1, 1111, world(t))
	r.scene = &Scene{}
	p := &Player{}
	p.Life = 1
	p.HP = 100
	p.Energy = 100
	r.players[1] = p
	dt := 1. / tickHz
	var now float64
	walk := func(frames int, speed float64) {
		for i := 0; i < frames; i++ {
			now += dt
			r.apply(p, Command{Op: "move", Life: 1, X: p.X + speed*dt}, now)
			r.tick(now)
		}
	}
	walk(5*tickHz, 4.1)
	if p.Energy != 100 || math.Abs(p.X-20.5) > .01 {
		t.Fatal("andar", p.State)
	}
	walk(13*tickHz+8, 7.6)
	if !p.exhausted || p.Energy >= 20 {
		t.Fatal("esprint sin límite", p.State)
	}
	x := p.X
	walk(tickHz, 7.6)
	if p.X-x >= 5.25 {
		t.Fatal("velocidad agotada")
	}
	walk(8*tickHz, 4.1)
	if p.exhausted || p.Energy != 100 {
		t.Fatal("no se recuperó", p.State)
	}
}

func coop(s *Scene, n int) *Room {
	r := newRoom(1, 1234, s)
	r.Mode = 1
	for id := 1; id <= n; id++ {
		p := &Player{State: State{Id: id, Actor: id - 1}}
		r.spawn(p, 0)
		r.players[id] = p
	}
	r.prepareWave(0, 4)
	return r
}
func TestCoop(t *testing.T) {
	s := world(t)
	r := coop(s, 2)
	a, b := r.players[1], r.players[2]
	base := len(r.List)
	r.tick(3)
	if r.Break != 1 || r.waiting != 8 || r.Wave != 1 || len(r.zombies) != 0 {
		t.Fatal("cuenta atrás")
	}
	r.tick(4)
	if r.Break != 0 || len(r.zombies) != 1 || r.waiting != 7 || len(r.List) <= base || len(r.extra) > 24 {
		t.Fatal("inicio")
	}
	// Deliberate shot through a partner cannot harm them.
	r.scene = &Scene{}
	a.X, a.Y, a.Z, a.Yaw = 0, 0, 0, 0
	b.X, b.Y, b.Z = 0, 0, 3
	z := &r.zombies[0]
	z.X, z.Y, z.Z = 0, 0, 6
	r.waiting = 0
	shot := Command{Op: "fire", Life: 1, Gun: 2, DZ: 1}
	r.scene.walls = map[[2]int][]Wall{{0, 0}: {{-2, 4, 2, 4, 0, 3}}}
	r.apply(a, shot, 5)
	if b.HP != 100 || z.HP != 54 || a.Hit != 0 {
		t.Fatal("pared o fuego amigo")
	}
	r.scene.walls = nil
	shot.DY = -.08
	shot.DZ = math.Sqrt(1 - shot.DY*shot.DY)
	r.apply(a, shot, 6)
	if b.HP != 100 || z.HP != 22 || z.Stun <= 0 || a.Hit != 1 {
		t.Fatal("daño en el torso")
	}
	b.HP = 10
	z.Z = 3.9
	r.tick(7)
	if b.HP != 0 || b.Deaths != 1 || z.Attack != 1 || r.Over {
		t.Fatal("caído", b.State, *z)
	}
	r.tick(12)
	if b.HP != 0 || b.Life != 1 {
		t.Fatal("reaparición prematura")
	}
	shot.DY, shot.DZ = 0, 1
	r.apply(a, shot, 13)
	if r.Wave != 2 || r.Break != 7 || len(r.zombies) != 0 || a.Hit != 2 || a.Score != 1 {
		t.Fatal("oleada superada")
	}
	events := r.recent(13)
	if len(events) != 2 || events[0].Kind != infectedBite || events[0].Target != b.Id || events[0].Source != 0 ||
		events[1].Kind != infectedKill || events[1].Source != a.Id || events[1].Target != 0 || events[1].Gun != 2 {
		t.Fatal("orden de bajas de la oleada", events)
	}
	r.scene = s
	a.X, a.Y, a.Z = -1, 0, -13
	r.tick(19)
	if b.HP != 0 || b.Life != 1 || b.Dead != 1 {
		t.Fatal("espera aliado")
	}
	r.tick(20)
	if b.HP != 100 || b.Life != 2 || b.Revives != 1 || r.Break != 0 || b.Shield <= 0 {
		t.Fatal("reanimación", b.State)
	}
	if r.zombies[0].MaxHP <= 54 || r.waiting+len(r.zombies) != 12 {
		t.Fatal("dificultad")
	}
	for k := 0; k < 200; k++ {
		r.Wave++
		r.supplies()
		if len(r.List) > base+24 || len(r.pending) != 0 {
			t.Fatal("acumulación de suministros")
		}
	}
}
func TestHordeDefeat(t *testing.T) {
	s := world(t)
	for _, n := range []int{1, 2, 5} {
		r := coop(s, n)
		for frame := 1; frame < tickHz*65 && !r.Over; frame++ {
			r.tick(float64(frame) / tickHz)
		}
		if !r.Over || r.survivors() != 0 {
			t.Fatal("equipo sin atacar no ha caído", n, r.survivors())
		}
		r.tick(1000)
		for _, p := range r.players {
			if p.Life != 1 || p.HP != 0 || p.Deaths != 1 {
				t.Fatal("reapareció tras derrota", p.State)
			}
		}
		h := &hub{scene: s}
		h.rooms[0] = r
		in := newClient()
		h.handle(in, Command{Op: "join", Room: 1, Actor: 17})
		if in.room != nil || reply(t, in).Error != "Partida terminada." {
			t.Fatal("entrada tras derrota")
		}
	}
}

func TestHordeNavigation(t *testing.T) {
	r := coop(world(t), 1)
	p := r.players[1]
	// Aim through a wall. The detour must go around, not through, the wall.
	r.scene = &Scene{walls: map[[2]int][]Wall{{0, 0}: {{3, 5, 7, 5, 0, 4}}}}
	p.X, p.Y, p.Z = 5, 0, 9
	p.trail = trail{}
	z := zombie{ZombieState: ZombieState{Id: 1, HP: 54, X: 5, Z: 2, Speed: 2}}
	for frame := 1; frame <= tickHz*16 && z.Attack == 0; frame++ {
		before := z.position()
		search := true
		if !r.pursue(&z, float64(frame)/tickHz, 1./tickHz, &search) || !r.scene.clear(before, z.position()) {
			t.Fatal("atravesó el muro o se atascó")
		}
	}
	if z.Attack == 0 {
		t.Fatal("sin rodeo", z)
	}
}
func TestHordeDistricts(t *testing.T) {
	s := world(t)
	r := coop(s, 1)
	p := r.players[1]
	for i := s.Central; i < len(s.Spots); i += 59 {
		place := s.Spots[i]
		if !inTown(place, 2) {
			if _, ok := r.loot[i]; ok {
				t.Fatal("reparto fuera de la zona jugable", i)
			}
			continue
		}
		p.X, p.Y, p.Z = place.X, place.Y, place.Z
		spawn, ok := r.entryPoint(p)
		if !ok || !inTown(spawn, 1) || !s.clear(place, spawn) || math.Abs(spawn.Y-place.Y) > 9 {
			t.Fatal("sin acceso desde la calle", i, place, spawn)
		}
	}
	r.Wave = 10000
	r.Break = 0
	r.waiting = 99
	p.protected = 1000
	for i := 1; i < tickHz*30; i++ {
		r.tick(float64(i) / tickHz)
	}
	if len(r.zombies) > maxHorde || len(r.zombies) == 0 || len(r.zombies)+r.waiting != 99 {
		t.Fatal("tope de enemigos")
	}
	for _, z := range r.zombies {
		if z.Speed >= 6 || z.HP > 158 {
			t.Fatal("escalado excesivo")
		}
	}
}

// Simulate one 16 Hz update for all three rooms at maximum occupancy,
// including independent JSON snapshots for all 15 clients but no socket I/O.
func BenchmarkFullRooms(b *testing.B) {
	s, err := loadScene("../Trollers Town/Assets/Trollers/Resources/Armeros.json", "paredes.bin")
	if err != nil {
		b.Fatal(err)
	}
	h := &hub{scene: s}
	for slot := range h.rooms {
		r := coop(s, maxPlayers)
		h.rooms[slot] = r
		r.Code = slot + 1
		r.Wave = 50
		r.Break = 0
		r.waiting = maxHorde
		for _, p := range r.players {
			p.protected = 1e9
		}
		for j := 0; j < maxHorde; j++ {
			r.spawnEnemy(0)
		}
		if len(r.zombies) != maxHorde {
			b.Fatalf("solo %d enemigos", len(r.zombies))
		}
	}
	b.ReportAllocs()
	b.ResetTimer()
	for i := 0; i < b.N; i++ {
		now := float64(i) / tickHz
		for _, r := range h.rooms {
			r.tick(now)
			s := h.snapshot(r, now)
			for id := range r.players {
				s.Id = id
				if _, err := json.Marshal(s); err != nil {
					b.Fatal(err)
				}
			}
		}
	}
}

func TestCoopAwayFromPlaza(t *testing.T) {
	s := world(t)
	r := coop(s, 2)
	a, b := r.players[1], r.players[2]
	var remote Point
	for _, p := range s.Spots {
		if inTown(p, 30) && math.Hypot(p.X, p.Z) > 600 {
			remote = p
			break
		}
	}
	a.X, a.Y, a.Z = remote.X, remote.Y, remote.Z
	b.HP = 0
	r.tick(4)
	if b.Revives != 1 || distance(b.position(), remote) > 21 || !s.clear(b.position(), remote) {
		t.Fatal("reanimación lejos del compañero")
	}
	if len(r.zombies) != 1 || distance(r.zombies[0].position(), remote) > 55 {
		t.Fatal("enemigos en la plaza sin objetivo")
	}
	h := &hub{}
	h.rooms[0] = r
	h.detach(&peer{room: r, player: a})
	b.HP = 0
	r.updateTeam()
	if !r.Over {
		t.Fatal("último caído tras salir el compañero")
	}
}

func TestHordeStyles(t *testing.T) {
	r := coop(world(t), 1)
	mask := 0
	for i := 0; i < 100; i++ {
		r.zombies = r.zombies[:0]
		r.waiting = 1
		r.spawnEnemy(4)
		if len(r.zombies) != 1 {
			t.Fatal("sin enemigo")
		}
		z := r.zombies[0]
		if z.Style < 0 || z.Style > 5 || z.Speed < 2.45 || z.Speed > 3.411 || z.HP != 54 {
			t.Fatal("estilo o dificultad", z)
		}
		for _, player := range r.players {
			if player.HP > 0 && distance(z.position(), player.position()) < 8 {
				t.Fatal("aparición demasiado cercana", z.position(), player.position())
			}
		}
		progress := z.snapshot(4.2).Spawn
		if progress <= 0 || progress >= 1 {
			t.Fatal("animación de entrada sin progreso", progress)
		}
		mask |= 1 << z.Style
	}
	if mask != 63 {
		t.Fatal("faltan estilos", mask)
	}
}

func TestHordeSpawnPresentation(t *testing.T) {
	r := coop(world(t), 1)
	p := r.players[1]
	r.Wave = 1
	r.waiting = 1
	r.spawnEnemy(10)
	if len(r.zombies) != 1 {
		t.Fatal("sin enemigo")
	}
	z := r.zombies[0]
	if d := distance(z.position(), p.position()); d < 8 {
		t.Fatalf("aparición demasiado cercana: %.2f m", d)
	}
	if z.Entry < 0 || z.Entry > 2 {
		t.Fatal("entrada inválida", z.Entry)
	}
	if got := z.snapshot(10).Spawn; got != 0 {
		t.Fatal("la entrada no empieza en cero", got)
	}
	if got := z.snapshot(11).Spawn; got != 1 {
		t.Fatal("la entrada no termina", got)
	}
}
