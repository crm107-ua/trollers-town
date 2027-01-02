package main

import (
	"encoding/binary"
	"encoding/json"
	"fmt"
	"math"
	"math/rand"
	"os"
	"time"
)

const maxPlayers = 5
const maxRooms = 3
const tickHz = 16

type Point struct{ X, Y, Z float64 }
type Wall struct{ X, Z, EndX, EndZ, Low, High float64 }
type Scene struct {
	Central int
	Spots   []Point
	walls   map[[2]int][]Wall
	sites   map[[2]int][]int
}

func cell(x float64) int { return int(math.Floor(x / 24)) }
func loadScene(path, walls string) (*Scene, error) {
	data, err := os.ReadFile(path)
	if err != nil {
		return nil, err
	}
	s := &Scene{walls: make(map[[2]int][]Wall)}
	if err = json.Unmarshal(data, s); err != nil || s.Central < 24 || s.Central >= len(s.Spots) {
		return nil, fmt.Errorf("geometría de reparto inválida")
	}
	b, err := os.ReadFile(walls)
	if err != nil {
		return nil, err
	}
	if len(b)%24 != 0 || len(b) < 12000 {
		return nil, fmt.Errorf("muros incompletos")
	}
	for i := 0; i < len(b); i += 24 {
		val := func(k int) float64 { return float64(int32(binary.LittleEndian.Uint32(b[i+4*k:]))) * .01 }
		w := Wall{val(0), val(1), val(2), val(3), val(4), val(5)}
		for x := cell(min(w.X, w.EndX)); x <= cell(max(w.X, w.EndX)); x++ {
			for z := cell(min(w.Z, w.EndZ)); z <= cell(max(w.Z, w.EndZ)); z++ {
				key := [2]int{x, z}
				s.walls[key] = append(s.walls[key], w)
			}
		}
	}
	s.sites = make(map[[2]int][]int)
	for i, p := range s.Spots {
		if !inTown(p, 2) {
			continue
		}
		key := [2]int{cell(p.X), cell(p.Z)}
		s.sites[key] = append(s.sites[key], i)
	}
	return s, nil
}
func (s *Scene) blocked(a, b Point) bool {
	dx, dz := b.X-a.X, b.Z-a.Z
	for x := cell(min(a.X, b.X)); x <= cell(max(a.X, b.X)); x++ {
		for z := cell(min(a.Z, b.Z)); z <= cell(max(a.Z, b.Z)); z++ {
			for _, w := range s.walls[[2]int{x, z}] {
				ux, uz := w.EndX-w.X, w.EndZ-w.Z
				det := dx*uz - dz*ux
				if math.Abs(det) < .000001 {
					continue
				}
				t := ((w.X-a.X)*uz - (w.Z-a.Z)*ux) / det
				q := ((w.X-a.X)*dz - (w.Z-a.Z)*dx) / det
				if t <= 0 || t >= 1 || q < 0 || q > 1 {
					continue
				}
				y := a.Y + (b.Y-a.Y)*t
				if y >= w.Low && y <= w.High {
					return true
				}
			}
		}
	}
	return false
}
func sub(a, b Point) Point          { return Point{a.X - b.X, a.Y - b.Y, a.Z - b.Z} }
func dot(a, b Point) float64        { return a.X*b.X + a.Y*b.Y + a.Z*b.Z }
func distance(a, b Point) float64   { v := sub(a, b); return math.Sqrt(dot(v, v)) }
func plus(a Point, y float64) Point { a.Y += y; return a }

type Command struct {
	Nick                                       string
	Difficulty, Seed                           int
	Op                                         string
	Room, Actor, Life, Site, Gun, Mode, Target int
	X, Y, Z, Yaw, Pitch, DX, DY, DZ            float64
	Vehicle                                      bool
}
type Weapon struct {
	Clip, Damage           int
	Interval, Delay, Range float64
}

var guns = [5]Weapon{
	{24, 21, .117, 1.3, 53}, {5, 72, .72, 1.82, 25}, {12, 32, .265, 1.02, 65}, {6, 82, 1.06, 2.1, 164}, {30, 28, .148, 1.54, 102},
}

type State struct {
	Nick                                                                                                          string
	Id, Actor, HP, Score, Deaths, Life, Gun, Shots, Hit, Bag, Ammo, Reserve, Magazine, Last, Revives, Saves, Kits int
	X, Y, Z, Yaw, Pitch, Reload, Dead, Shield, Energy, DX, DY, DZ                                                 float64
	Vehicle                                                                                                        bool
}
type Player struct {
	State
	clips, reserves                                     [5]int
	moveTime, next, reloading, respawn, protected       float64
	budget, walkBudget, sprintBudget, regenAt, energyAt float64
	exhausted                                           bool
	trail                                               trail
}

func (p *Player) position() Point { return Point{p.X, p.Y, p.Z} }
func (p *Player) equip(g int) {
	if g < 0 || g >= len(guns) || p.Bag&(1<<g) == 0 {
		return
	}
	p.Gun = g
	p.Ammo = p.clips[g]
	p.Reserve = p.reserves[g]
	p.Magazine = guns[g].Clip
}
func (p *Player) grant(g int) {
	if p.Bag&(1<<g) == 0 {
		p.clips[g] = guns[g].Clip
	}
	p.Bag |= 1 << g
	p.reserves[g] = min(guns[g].Clip*5, p.reserves[g]+guns[g].Clip)
	p.equip(g)
}

type Drop struct{ Site, Kind int }
type Room struct {
	feed
	horde
	Mode, Difficulty int
	Code, Seed, Rev  int
	players          map[int]*Player
	birth            time.Time
	scene            *Scene
	rng              *rand.Rand
	loot             map[int]int
	List             []Drop
	pending          []replacement
}
type replacement struct {
	when       float64
	site, kind int
}

func newRoom(code, seed int, s *Scene) *Room {
	r := &Room{Code: code, Seed: seed, scene: s, rng: rand.New(rand.NewSource(int64(seed))), players: map[int]*Player{}, loot: map[int]int{}, birth: time.Now()}
	// The first eight sites are clear spawning positions around the square.
	for i, k := range r.rng.Perm(s.Central - 8)[:14] {
		kind := i % 5
		if i >= 8 {
			kind = 5
		}
		r.loot[k+8] = kind
	}
	// Stratify the rest by neighbourhood so large districts don't starve.
	seen := map[[2]int]bool{}
	for _, i := range r.rng.Perm(len(s.Spots) - s.Central) {
		idx := i + s.Central
		p := s.Spots[idx]
		if !inTown(p, 2) {
			continue
		}
		key := [2]int{int(math.Floor(p.X / 181)), int(math.Floor(p.Z / 181))}
		if seen[key] {
			continue
		}
		seen[key] = true
		r.loot[idx] = r.kind()
	}
	r.rebuild()
	return r
}
func (r *Room) kind() int {
	if r.rng.Intn(100) < 40 {
		return 5
	}
	return r.rng.Intn(5)
}
func (r *Room) rebuild() {
	r.Rev++
	r.List = make([]Drop, 0, len(r.loot))
	for id, kind := range r.loot {
		r.List = append(r.List, Drop{id, kind})
	}
}
func (r *Room) spawn(p *Player, now float64) {
	best := -1.
	var pos Point
	for _, i := range r.rng.Perm(8) {
		spot := r.scene.Spots[i]
		near := 1000.
		for _, other := range r.players {
			if other != p && other.HP > 0 {
				near = min(near, distance(spot, other.position()))
			}
		}
		if near > best {
			best = near
			pos = spot
		}
	}
	if r.Mode == 1 {
		pos = r.teamSpawn(p, pos)
	}
	p.X = pos.X
	p.Y = pos.Y + .05
	p.Z = pos.Z
	p.Yaw = math.Atan2(-pos.X, -14-pos.Z) * 180 / math.Pi
	p.Pitch = 0
	p.beginLife(now, 100)
	if r.Mode == 1 && p.Life > 1 {
		p.Revives++
		return
	}
	p.clips = [5]int{}
	p.reserves = [5]int{}
	p.Bag = 0
	p.grant(2)
}

// Both cooperative rescue paths keep the inventory, weapon selection and
// remaining rounds. Clear timing state and invalidate old commands instead.
func (p *Player) beginLife(now float64, hp int) {
	p.Life++
	p.HP = hp
	p.moveTime = now
	p.budget = .7
	p.Energy = 100
	p.exhausted = false
	p.walkBudget = .45
	p.sprintBudget = .7
	p.energyAt = now
	p.regenAt = now
	p.trail = trail{}
	p.Vehicle = false
	p.trail.record(p.position())
	p.Dead = 0
	p.Shield = 3
	p.Reload = 0
	p.next = now + .2
	p.respawn = 0
	p.reloading = 0
	p.protected = now + 3
}
func (r *Room) tick(now float64) {
	if r.Over {
		return
	}
	if r.Mode == 1 {
		r.tickHorde(now)
	}
	changed := false
	for i := len(r.pending) - 1; i >= 0; i-- {
		d := r.pending[i]
		if now < d.when {
			continue
		}
		index := d.site
		for tries := 0; d.kind != kitKind && tries < 24; tries++ {
			j := r.rng.Intn(len(r.scene.Spots)-r.scene.Central) + r.scene.Central
			if d.site < r.scene.Central {
				j = 8 + r.rng.Intn(r.scene.Central-8)
			} else if !inTown(r.scene.Spots[j], 2) || distance(r.scene.Spots[j], r.scene.Spots[d.site]) > 180 {
				continue
			}
			if _, taken := r.loot[j]; !taken && !r.kitSites[j] {
				index = j
				break
			}
		}
		if _, taken := r.loot[index]; taken {
			continue
		}
		kind := r.kind()
		if d.kind >= 5 {
			kind = d.kind
		} else if kind == 5 {
			kind = r.rng.Intn(5)
		}
		r.loot[index] = kind
		r.pending = append(r.pending[:i], r.pending[i+1:]...)
		changed = true
	}
	if changed {
		r.rebuild()
	}
	for _, p := range r.players {
		if p.HP == 0 && r.Mode == 0 && now >= p.respawn {
			r.spawn(p, now)
		}
		g := p.Gun
		if p.reloading > 0 && now >= p.reloading && p.HP > 0 {
			n := min(guns[g].Clip-p.clips[g], p.reserves[g])
			p.clips[g] += n
			p.reserves[g] -= n
			p.equip(g)
			p.reloading = 0
		}
		p.Reload = max(0, (p.reloading-now)/guns[g].Delay)
		p.Dead = max(0, p.respawn-now)
		if p.HP > 0 {
			p.recoverEnergy(now)
		} else if r.Mode == 1 {
			p.Dead = r.Break
		}
		p.Shield = max(0, p.protected-now)
	}
}
func (r *Room) apply(p *Player, c Command, now float64) {
	if r.Over || p == nil || p.HP == 0 || p.Life != c.Life {
		return
	}
	switch c.Op {
	case "move":
		v := Point{c.X, c.Y, c.Z}
		if !inTown(v, 0) || math.Abs(v.Y) > 900 || math.Abs(c.Yaw) > 1e7 || math.Abs(c.Pitch) > 89 {
			return
		}
		r.move(p, v, now, c.Vehicle)
		p.Vehicle = c.Vehicle
		p.Yaw = c.Yaw
		p.Pitch = c.Pitch
	case "revive":
		r.revive(p, r.players[c.Target], now)
	case "take":
		kind, ok := r.loot[c.Site]
		if !ok {
			return
		}
		place := r.scene.Spots[c.Site]
		if distance(place, p.position()) > 2.65 || r.scene.blocked(plus(p.position(), 1), plus(place, .55)) {
			return
		}
		if kind == kitKind {
			if r.Mode != 1 || p.Kits >= 2 {
				return
			}
			p.Kits++
		} else if kind < 5 {
			p.grant(kind)
			p.reloading = 0
		} else {
			for i, w := range guns {
				if p.Bag&(1<<i) != 0 {
					p.reserves[i] = min(w.Clip*5, p.reserves[i]+w.Clip)
				}
			}
			p.equip(p.Gun)
		}
		delete(r.loot, c.Site)
		if r.extra[c.Site] {
			delete(r.extra, c.Site)
		} else {
			r.pending = append(r.pending, replacement{now + 18 + r.rng.Float64()*12, c.Site, kind})
		}
		r.rebuild()
	case "equip":
		if p.reloading == 0 && c.Gun != p.Gun {
			p.equip(c.Gun)
			p.next = max(p.next, now+.22)
		}
	case "reload":
		if p.reloading == 0 && p.Reserve > 0 && p.Ammo < p.Magazine {
			p.reloading = now + guns[p.Gun].Delay
		}
	case "fire":
		if p.reloading != 0 || p.Ammo == 0 || p.next > now || p.Gun != c.Gun {
			return
		}
		aim := Point{c.DX, c.DY, c.DZ}
		len2 := dot(aim, aim)
		if len2 < .998 || len2 > 1.002 {
			return
		}
		a, b := p.Yaw*math.Pi/180, p.Pitch*math.Pi/180
		if dot(aim, Point{math.Sin(a) * math.Cos(b), -math.Sin(b), math.Cos(a) * math.Cos(b)}) < .74 {
			return
		}
		w := guns[p.Gun]
		p.next = now + w.Interval - .009
		p.clips[p.Gun]--
		p.Ammo--
		p.Shots++
		p.DX, p.DY, p.DZ = aim.X, aim.Y, aim.Z
		if r.Mode == 0 {
			p.protected = 0
		}
		eye := plus(p.position(), 1.48)
		if r.Mode == 1 {
			r.shootZombie(p, eye, aim, w, now)
			return
		}
		var victim *Player
		best := w.Range
		damage := w.Damage
		for _, v := range r.players {
			if v == p || v.HP <= 0 || v.protected > now {
				continue
			}
			for k, h := range []float64{1.62, 1.32, 1.04, .76, .46, .21} {
				center := plus(v.position(), h)
				t := sub(center, eye)
				proj := dot(t, aim)
				if proj < 0 || proj > best {
					continue
				}
				radius := .29
				if k == 0 {
					radius = .185
				}
				if k > 3 {
					radius = .21
				}
				if p.Gun == 1 {
					radius += min(.32, proj*.02)
				}
				if dot(t, t)-proj*proj > radius*radius || r.scene.blocked(eye, center) {
					continue
				}
				victim = v
				best = proj
				damage = w.Damage
				if k == 0 {
					damage *= 2
				} else if k >= 4 {
					damage = damage * 3 / 4
				}
			}
		}
		if victim != nil {
			victim.HP = max(0, victim.HP-damage)
			p.Hit++
			victim.Last = p.Id
			if victim.HP == 0 {
				victim.Deaths++
				p.Score++
				r.record(now, playerKill, p, victim)
				victim.respawn = now + 4
				victim.reloading = 0
			}
		}
	}
}

// A horizontal walking allowance absorbs packet jitter. Faster travel spends
// stamina by distance, without trusting a client-supplied "running" flag.
// The independent 3D allowance also covers the vertical part of a jump.
func (p *Player) recoverEnergy(now float64) {
	if dt := now - max(p.regenAt, p.energyAt); dt > 0 {
		p.Energy = min(100, p.Energy+21*dt)
	}
	p.energyAt = now
	if p.Energy >= 20 {
		p.exhausted = false
	}
}
func (r *Room) move(p *Player, v Point, now float64, vehicle bool) {
	p.recoverEnergy(now)
	dt := max(0, now-p.moveTime)
	p.moveTime = now
	budgetRate := 9.4
	walkRate := 4.25
	budgetMax := 4.5
	walkMax := 1.85
	if vehicle { budgetRate, walkRate, budgetMax, walkMax = 28, 24, 8, 8 }
	p.budget = min(budgetMax, p.budget+dt*budgetRate)
	p.walkBudget = min(walkMax, p.walkBudget+dt*walkRate)
	speed := 7.92
	if vehicle { speed = 24 }
	if p.exhausted {
		speed = 4.25
	}
	sprintMax := 3.95
	if vehicle { sprintMax = 8 }
	p.sprintBudget = min(sprintMax, p.sprintBudget+dt*speed)
	a := p.position()
	d := distance(v, a)
	horizontal := math.Hypot(v.X-a.X, v.Z-a.Z)
	if d > p.budget || horizontal > p.sprintBudget || r.scene.blocked(plus(a, .84), plus(v, .84)) {
		return
	}
	p.budget -= d
	p.sprintBudget -= horizontal
	if excess := horizontal - p.walkBudget; excess > 0 && !p.exhausted && !vehicle {
		p.Energy = max(0, p.Energy-excess*2.35)
		p.regenAt = now + .56
		if p.Energy <= 0 {
			p.exhausted = true
			p.sprintBudget = min(p.sprintBudget, .75)
		}
	}
	p.walkBudget = max(0, p.walkBudget-horizontal)
	p.X, p.Y, p.Z = v.X, v.Y, v.Z
	if r.Mode == 1 {
		p.trail.record(v)
	}
}
