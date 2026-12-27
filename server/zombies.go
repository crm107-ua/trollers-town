package main

import "math"

// The wire format mirrors Unity's serializable ZombieState. Only live enemies
// are included. IDs are monotonically increasing for the life of a room.
type ZombieState struct {
	Id, HP, MaxHP, Style, Attack int
	X, Y, Z, Yaw, Speed, Stun    float64
	// Spawn es la progresión de entrada de la criatura. Entry selecciona una
	// animación contextual en el cliente: suelo, puerta o ventana.
	Spawn float64
	Entry int
}
type zombie struct {
	ZombieState
	nextAttack, stunnedUntil, nextPlan, stalled, spawnAt float64
	goal                                                 Point
	target                                               int
}

func (z *zombie) position() Point { return Point{z.X, z.Y, z.Z} }
func (z *zombie) snapshot(now float64) ZombieState {
	// Keep full precision in the simulation. Centimetres suffice on the wire.
	v := z.ZombieState
	v.X = math.Round(v.X*100) / 100
	v.Y = math.Round(v.Y*100) / 100
	v.Z = math.Round(v.Z*100) / 100
	v.Yaw = math.Round(v.Yaw*10) / 10
	v.Speed = math.Round(v.Speed*100) / 100
	v.Stun = math.Round(v.Stun*100) / 100
	v.Spawn = math.Min(1, math.Max(0, (now-z.spawnAt)/.85))
	return v
}

const maxHorde = 24

// Index 0 selects normal difficulty for clients without Difficulty.
// The active enemy cap, revival rules and pickup budgets are common to all.
type difficultyLevel struct {
	count, health, damage                   int // percentages
	pace, maxSpeed, spawnDelay, attackDelay float64
}

var difficultyLevels = [...]difficultyLevel{
	{100, 100, 100, 1, 5.25, .79, .98},    // normal
	{75, 78, 72, .73, 4.10, 1.15, 1.34},   // fácil
	{125, 118, 129, 1.14, 5.62, .68, .87}, // difícil
	{150, 141, 164, 1.27, 5.92, .57, .77}, // extrema
}

func (r *Room) level() difficultyLevel { return difficultyLevels[r.Difficulty] }
func (r *Room) waveCount() int {
	perPlayer := (4 + 2*max(0, r.Wave-1)) * r.level().count
	return min(160, (perPlayer*len(r.players)+50)/100)
}
func (r *Room) strikeDamage() int {
	return (min(29, 14+(r.Wave-1)/2)*r.level().damage + 50) / 100
}

type horde struct {
	Wave                                  int
	Break                                 float64
	Over                                  bool
	releaseAt                             float64
	kitSites                              map[int]bool
	waiting, serial, eliminated, waveSize int
	ready, lastTick, nextSpawn            float64
	zombies                               []zombie
	extra                                 map[int]bool
}

func (r *Room) prepareWave(now, delay float64) {
	r.Wave++
	r.eliminated, r.waveSize = 0, 0
	if r.Mode == 1 && r.Wave == 1 {
		r.placeKits()
	}
	r.Break = delay
	r.ready = now + delay
	r.nextSpawn = r.ready
	r.updateTeam()
}

func (r *Room) survivors() int {
	n := 0
	for _, p := range r.players {
		if p.HP > 0 {
			n++
		}
	}
	return n
}
func (r *Room) updateTeam() {
	if r.Mode != 1 || r.Over {
		return
	}
	if len(r.players) > 0 && r.survivors() == 0 {
		r.Over = true
		r.releaseAt = r.lastTick + resultGrace
		r.Break = 0
		return
	}
	// Rebudget only on membership changes. Downed players are still
	// members. Never despawn live enemies or forget kills when someone leaves.
	if r.Break > 0 || r.waveSize != len(r.players) {
		r.waveSize = len(r.players)
		r.waiting = max(0, r.waveCount()-r.eliminated-len(r.zombies))
	}
}
func (r *Room) startWave(now float64) {
	r.Break = 0
	for _, p := range r.players {
		if p.HP == 0 {
			r.spawn(p, now)
		} else if r.Wave > 1 {
			p.HP = min(100, p.HP+20)
			p.Energy = min(100, p.Energy+35)
			// A spare magazine also helps a team far from the town centre.
			g := p.Gun
			p.reserves[g] = min(guns[g].Clip*5, p.reserves[g]+guns[g].Clip)
			p.equip(g)
		}
	}
	r.supplies()
}

// Temporary supplies expire on the following wave. They never enter the
// permanent replenishment queue, even in a very long session.
func (r *Room) supplies() {
	changed := len(r.extra) > 0
	for id := range r.extra {
		delete(r.loot, id)
	}
	r.extra = make(map[int]bool)
	// Give every survivor a chance at medical supplies before distributing
	// the remaining wave budget, including teams split across distant streets.
	for _, p := range r.players {
		if p.HP > 0 && r.nearbyKit(p.position()) {
			changed = true
		}
	}
	for _, p := range r.players {
		pos := p.position()
		near := r.scene.around(pos, 47)
		r.rng.Shuffle(len(near), func(i, j int) { near[i], near[j] = near[j], near[i] })
		count := 0
		for _, i := range near {
			if _, ok := r.loot[i]; ok || i < 8 || r.kitSites[i] {
				continue
			}
			v := r.scene.Spots[i]
			if distance(v, pos) < 2.8 || r.scene.blocked(plus(v, .55), plus(pos, 1)) {
				continue
			}
			kind := 5
			if count%3 == 1 {
				kind = r.rng.Intn(5)
			}
			r.loot[i] = kind
			r.extra[i] = true
			count++
			changed = true
			if len(r.extra) >= 24 || count >= 3+min(5, r.Wave/2) {
				break
			}
		}
		if len(r.extra) >= 24 {
			break
		}
	}
	if changed {
		r.rebuild()
	}
}

func (r *Room) tickHorde(now float64) {
	dt := min(.15, max(0, now-r.lastTick))
	r.lastTick = now
	if r.survivors() == 0 {
		r.updateTeam()
		return
	}
	if r.Break > 0 {
		if now < r.ready {
			r.Break = r.ready - now
			return
		}
		r.startWave(now)
	}
	if r.waiting > 0 && len(r.zombies) < maxHorde && now >= r.nextSpawn {
		r.spawnEnemy(now)
		r.nextSpawn = now + max(.21, r.level().spawnDelay*max(.24, .65-float64(r.Wave-1)*.025))
	}
	// Bound the cost of navigating corners on a single-core server. Simple
	// direct pursuit and breadcrumbs need no path search.
	search := true
	for i := len(r.zombies) - 1; i >= 0; i-- {
		z := &r.zombies[i]
		z.Stun = max(0, z.stunnedUntil-now)
		if z.Stun > 0 {
			continue
		}
		if !r.pursue(z, now, dt, &search) {
			// The team moved away behind buildings. Re-enter near it, without
			// awarding a kill or reducing the number remaining.
			r.removeEnemy(i)
			r.waiting++
		}
		if r.Over {
			return
		}
	}
	if r.waiting == 0 && len(r.zombies) == 0 {
		r.prepareWave(now, 7)
	}
}

func (r *Room) spawnEnemy(now float64) {
	// Round-robin fairness is unnecessary, but avoid always selecting the same
	// client as a consequence of map iteration order.
	index := r.rng.Intn(r.survivors())
	for _, p := range r.players {
		if p.HP == 0 {
			continue
		}
		if index > 0 {
			index--
			continue
		}
		v, ok := r.entryPoint(p)
		if !ok {
			return
		}
		level := r.level()
		hp := ((54+min(104, (r.Wave-1)*5))*level.health + 50) / 100
		style := r.rng.Intn(6)
		r.serial++
		speed := min(level.maxSpeed, level.pace*(2.45+.32*float64(r.rng.Intn(4))+.135*float64(r.Wave-1)))
		yaw := math.Atan2(p.X-v.X, p.Z-v.Z) * 180 / math.Pi
		entry := r.scene.entryKind(v)
		r.zombies = append(r.zombies, zombie{
			ZombieState: ZombieState{Id: r.serial, HP: hp, MaxHP: hp, Style: style, X: v.X, Y: v.Y, Z: v.Z, Yaw: yaw, Speed: speed, Entry: entry},
			nextAttack:  now + 1,
			spawnAt:     now,
		})
		r.waiting--
		return
	}
}
func (r *Room) removeEnemy(i int) {
	last := len(r.zombies) - 1
	r.zombies[i] = r.zombies[last]
	r.zombies = r.zombies[:last]
}

func (r *Room) shootZombie(p *Player, eye, aim Point, w Weapon, now float64) {
	best := w.Range
	id, damage := -1, 0
	for i := range r.zombies {
		z := &r.zombies[i]
		for k, h := range [...]float64{1.62, 1.32, 1.03, .76, .46, .21} {
			center := plus(z.position(), h)
			t := sub(center, eye)
			proj := dot(t, aim)
			if proj < 0 || proj > best {
				continue
			}
			radius := .39
			if k == 0 {
				radius = .25
			} else if k >= 4 {
				radius = .24
			}
			if p.Gun == 1 {
				radius += min(.32, proj*.02)
			}
			if dot(t, t)-proj*proj > radius*radius || r.scene.blocked(eye, center) {
				continue
			}
			id, best, damage = i, proj, w.Damage
			if k == 0 {
				damage *= 2
			} else if k >= 4 {
				damage = damage * 3 / 4
			}
			// Overlapping hit spheres should not convert a headshot into a
			// torso hit when the projectile is travelling downwards.
			break
		}
	}
	if id < 0 {
		return
	}
	p.Hit++
	z := &r.zombies[id]
	z.HP -= damage
	if z.HP <= 0 {
		p.Score++
		r.eliminated++
		r.record(now, infectedKill, p, nil)
		r.removeEnemy(id)
		if len(r.zombies) == 0 && r.waiting == 0 {
			r.prepareWave(now, 7)
		}
	} else {
		z.stunnedUntil = now + .16
		z.Stun = .16
	}
}
