package main

import (
	"math"
	"sync"
	"testing"
	"time"
)

func TestKitDistribution(t *testing.T) {
	s := world(t)
	competitive := newRoom(1, 1111, s)
	for _, d := range competitive.List {
		if d.Kind == kitKind {
			t.Fatal("botiquín en competitiva")
		}
	}
	r := coop(s, 2)
	var plaza []int
	districts := map[[2]int]bool{}
	for i, v := range s.Spots {
		if i < s.Central {
			if r.loot[i] == kitKind {
				if i < 8 {
					t.Fatal("botiquín bajo el jugador")
				}
				plaza = append(plaza, i)
			}
			continue
		}
		if !inTown(v, 2) {
			if _, ok := r.loot[i]; ok {
				t.Fatal("suministro fuera de Ibi", i)
			}
			continue
		}
		key := [2]int{int(math.Floor(v.X / 181)), int(math.Floor(v.Z / 181))}
		districts[key] = districts[key] || r.loot[i] == kitKind
	}
	if len(plaza) != 4 {
		t.Fatal("reparto en la plaza", plaza)
	}
	for key, present := range districts {
		if !present {
			t.Fatal("barrio sin botiquín", key)
		}
	}
	t.Log(len(districts), "sectores con botiquín y", len(plaza), "botiquines en La Palla")
	p := r.players[1]
	ammo := p.Reserve
	for j, site := range plaza[:3] {
		v := s.Spots[site]
		p.X, p.Y, p.Z = v.X, v.Y, v.Z
		rev := r.Rev
		r.apply(p, Command{Op: "take", Life: p.Life, Site: site}, 1)
		if p.Kits != min(2, j+1) || p.Reserve != ammo {
			t.Fatal("inventario de botiquines", p.State)
		}
		if j == 2 && (r.loot[site] != kitKind || rev != r.Rev) {
			t.Fatal("se consumió un botiquín con inventario lleno")
		}
	}
	if len(r.pending) != 2 {
		t.Fatal("reposiciones pendientes")
	}
	r.tick(4)
	count := 0
	for i := range r.extra {
		if r.loot[i] == kitKind {
			count++
		}
	}
	if count < 2 {
		t.Fatal("faltan botiquines de oleada")
	}
	r.tick(32)
	for _, site := range plaza {
		if r.loot[site] != kitKind {
			t.Fatal("reposición incompleta", site)
		}
	}
	if len(r.pending) != 0 {
		t.Fatal("reposiciones no liberadas")
	}
}

func TestReviveRequirements(t *testing.T) {
	r := coop(world(t), 3)
	a, b, c := r.players[1], r.players[2], r.players[3]
	r.scene = &Scene{}
	a.X, a.Y, a.Z = 0, 0, 0
	c.X, c.Y, c.Z = 0, 0, .2
	b.X, b.Y, b.Z = 0, 0, 3.2
	b.Yaw = 0
	b.grant(3)
	b.clips[3]--
	b.equip(3)
	b.Kits = 2
	b.HP = 0
	targetPos := b.position()
	before := b.State
	cmd := Command{Op: "revive", Life: a.Life, Target: b.Id}
	r.apply(a, cmd, 1) // no kit
	if b.HP != 0 {
		t.Fatal("sin botiquín")
	}
	a.Kits = 1
	r.Mode = 0
	r.apply(a, cmd, 1)
	r.Mode = 1
	r.apply(a, Command{Op: "revive", Target: 1234, Life: a.Life}, 1)
	r.apply(a, Command{Op: "revive", Target: c.Id, Life: a.Life}, 1)
	r.apply(a, Command{Op: "revive", Target: b.Id, Life: a.Life - 1}, 1)
	b.Z = 3.21
	r.apply(a, cmd, 1)
	b.Z = 3.2
	r.scene.walls = map[[2]int][]Wall{{0, 0}: {{-2, 1.5, 2, 1.5, -1, 3}}}
	r.apply(a, cmd, 1)
	if b.State != before || a.Kits != 1 || c.Life != 1 {
		t.Fatal("rescate no autorizado")
	}
	r.scene.walls = nil
	c.Kits = 1
	h := &hub{}
	var wg sync.WaitGroup
	for _, p := range []*Player{a, c} {
		wg.Add(1)
		go func(p *Player) { defer wg.Done(); h.handle(&peer{room: r, player: p}, cmd) }(p)
	}
	wg.Wait()
	if a.Kits+c.Kits != 1 || a.Saves+c.Saves != 1 || b.Saves != 0 || b.Revives != 1 || b.HP != 65 || b.Life != 2 || b.Shield != 3 || b.position() != targetPos {
		t.Fatal("doble gasto o recuperación incorrecta", b.State)
	}
	if events := r.recent(1); len(events) != 1 || events[0].Kind != rescued || events[0].Target != b.Id || events[0].Gun != -1 || (events[0].Source != a.Id && events[0].Source != c.Id) {
		t.Fatal("aviso doble o rescate sin atribuir", events)
	}
	if b.Kits != before.Kits || b.Bag != before.Bag || b.Gun != before.Gun || b.Ammo != before.Ammo || b.Reserve != before.Reserve {
		t.Fatal("inventario perdido", b.State)
	}
	r.apply(b, Command{Op: "fire", Life: 1, Gun: b.Gun, DZ: 1}, 2)
	if b.Ammo != before.Ammo {
		t.Fatal("acción de la vida anterior")
	}
	r.apply(b, Command{Op: "fire", Life: 2, Gun: b.Gun, DZ: 1}, 2)
	if b.Ammo != before.Ammo-1 || b.protected < 3 {
		t.Fatal("no disparó o perdió la protección")
	}
}

func TestWaveRescueInventory(t *testing.T) {
	r := coop(world(t), 2)
	p := r.players[2]
	p.Kits = 2
	p.grant(4)
	p.HP = 0
	r.tick(4)
	if p.Kits != 2 || p.Gun != 4 || p.Bag != 1<<4|1<<2 || p.HP != 100 || p.Life != 2 || p.Revives != 1 {
		t.Fatal("inventario tras reanimación automática", p.State)
	}
}

func TestDefeatRelease(t *testing.T) {
	h := &hub{scene: world(t), peers: map[*peer]bool{}}
	a, b, c, d := newClient(), newClient(), newClient(), newClient()
	for _, p := range []*peer{a, b, c, d} {
		h.peers[p] = true
	}
	h.handle(a, Command{Op: "create", Room: 1, Mode: 1, Actor: 1})
	h.handle(b, Command{Op: "join", Room: 1, Actor: 2})
	h.handle(c, Command{Op: "create", Room: 2, Mode: 1, Actor: 1})
	h.handle(d, Command{Op: "create", Room: 3, Mode: 0, Actor: 1})
	r := a.room
	r.Break = 0
	r.waiting = 0
	a.player.Kits, b.player.Kits = 2, 2
	a.player.HP = 0
	b.player.HP = 1
	b.player.protected = 0
	r.zombies = []zombie{{ZombieState: ZombieState{Id: 1, HP: 100, X: b.player.X, Y: b.player.Y, Z: b.player.Z}}}
	when := r.birth.Add(time.Second * 10)
	h.broadcast(when, false)
	if !r.Over || r.survivors() != 0 || r.Break != 0 {
		t.Fatal("fin de partida tardío")
	}
	h.handle(a, Command{Op: "revive", Life: a.player.Life, Target: b.player.Id})
	if a.player.Kits != 2 || b.player.HP != 0 {
		t.Fatal("reanimación tras derrota")
	}
	for _, p := range []*peer{a, b, c, d} {
		m := reply(t, p)
		if m.Op != "state" || m.Over != (p == a || p == b) {
			t.Fatal("resultado de sala")
		}
	}
	h.broadcast(when.Add((resultGrace-1)*time.Second), false)
	for _, p := range []*peer{a, b, c, d} {
		if m := reply(t, p); m.Op != "state" {
			t.Fatal("liberación prematura")
		}
	}
	h.broadcast(when.Add(resultGrace*time.Second), false)
	for _, p := range []*peer{a, b, c, d} {
		m := reply(t, p)
		if m.Rooms != [3]int{0, 1, 1} || m.Taken[0] != 0 {
			t.Fatal("plaza no liberada")
		}
		if p == a || p == b {
			if p.room != nil || p.player != nil || p.revision != 0 || m.Op != "lobby" {
				t.Fatal("no regresó al vestíbulo")
			}
		} else if m.Op != "state" || p.room == nil {
			t.Fatal("se expulsó una partida activa")
		}
	}
	h.handle(a, Command{Op: "create", Room: 1, Mode: 1, Actor: 1})
	if a.room == r || a.room == nil || a.room.Over || a.player.HP != 100 {
		t.Fatal("no pudo volver a jugar")
	}
}
