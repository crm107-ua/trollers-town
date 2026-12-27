package main

import "math"

// Record accepted movement only. Following this bounded ring takes a pursuer
// along the same route as the player when they round a corner or climb a hill.
type trail struct {
	steps [88]Point
	n     int
}

func (t *trail) back(k int) Point { return t.steps[(t.n-1-k)%len(t.steps)] }
func (t *trail) record(v Point) {
	if t.n > 0 && distance(v, t.back(0)) < .8 {
		return
	}
	t.steps[t.n%len(t.steps)] = v
	t.n++
}

func (s *Scene) around(p Point, radius float64) []int {
	var candidates []int
	for x := cell(p.X - radius); x <= cell(p.X+radius); x++ {
		for z := cell(p.Z - radius); z <= cell(p.Z+radius); z++ {
			for _, i := range s.sites[[2]int{x, z}] {
				if distance(p, s.Spots[i]) <= radius {
					candidates = append(candidates, i)
				}
			}
		}
	}
	return candidates
}
func (s *Scene) clear(a, b Point) bool {
	return !s.blocked(plus(a, .48), plus(b, .48)) && !s.blocked(plus(a, .93), plus(b, .93))
}

// The plaza has dense surveyed sites. Elsewhere estimate ground height from
// the road markers nearest the new position and the player's local floor.
func (s *Scene) ground(v, anchor Point, sites []int) float64 {
	dx, dz := anchor.X-v.X, anchor.Z-v.Z
	weight := 1 / (1 + dx*dx + dz*dz)
	sum := anchor.Y * weight
	for _, i := range sites {
		pt := s.Spots[i]
		dx, dz = pt.X-v.X, pt.Z-v.Z
		d2 := dx*dx + dz*dz
		if d2 > 35*35 || math.Abs(pt.Y-anchor.Y) > 10 {
			continue
		}
		w := 1 / (1 + d2)
		sum += pt.Y * w
		weight += w
	}
	return sum / weight
}
func (r *Room) entryPoint(p *Player) (Point, bool) {
	origin := p.position()
	sites := r.scene.around(origin, 46)
	// Prefer a verified site with enough approach distance. Spawning on top of
	// the team is disorienting and makes the first bite unavoidable. The route
	// remains visible from the street so the navigation mesh can converge
	// without ever placing a body inside a wall.
	score := -1e9
	var best Point
	consider := func(v Point, penalty float64) {
		dist := distance(origin, v)
		if !inTown(v, 1) || dist < 8 || dist > 46 {
			return
		}
		nearest := dist
		for _, q := range r.players {
			if q.HP > 0 {
				nearest = min(nearest, distance(q.position(), v))
			}
		}
		// Keep every arrival outside the immediate combat bubble, including
		// players other than the one selected for this spawn.
		if nearest < 8 {
			return
		}
		for i := range r.zombies {
			if distance(v, r.zombies[i].position()) < 3.2 {
				return
			}
		}
		value := r.rng.Float64()*7 - math.Abs(18-dist) - 3*max(0, 12-nearest) - penalty
		if value > score && r.scene.clear(v, origin) {
			best, score = v, value
		}
	}
	for _, i := range sites {
		consider(r.scene.Spots[i], 0)
	}
	if score < -2 {
		angle := r.rng.Float64() * 2 * math.Pi
		for i := 0; i < 32; i++ {
			radius := max(8, 24-4*float64(i/8)) + r.rng.Float64()
			angle += 2.39996323
			v := Point{origin.X + math.Cos(angle)*radius, origin.Y, origin.Z + math.Sin(angle)*radius}
			v.Y = r.scene.ground(v, origin, sites)
			consider(v, 2)
		}
	}
	return best, score > -1e9
}

// entryKind gives the presentation layer a stable source of context. The
// server only has the surveyed collision segments, so the closest tall wall
// is treated as a window or doorway facade while open road sites use a floor
// emergence. This never changes collision or navigation decisions.
func (s *Scene) entryKind(v Point) int {
	best := 2.8
	kind := 0
	for x := cell(v.X - 3); x <= cell(v.X+3); x++ {
		for z := cell(v.Z - 3); z <= cell(v.Z+3); z++ {
			for _, w := range s.walls[[2]int{x, z}] {
				ux, uz := w.EndX-w.X, w.EndZ-w.Z
				length := math.Hypot(ux, uz)
				if length < .01 {
					continue
				}
				t := ((v.X-w.X)*ux + (v.Z-w.Z)*uz) / (length * length)
				t = max(0, min(1, t))
				d := math.Hypot(v.X-(w.X+ux*t), v.Z-(w.Z+uz*t))
				if d >= best {
					continue
				}
				best = d
				if w.High-w.Low > 2.2 {
					kind = 2 // ventana alta o hueco de galería
				} else {
					kind = 1 // puerta o persiana a pie de calle
				}
			}
		}
	}
	return kind
}

func (r *Room) pursue(z *zombie, now, dt float64, search *bool) bool {
	// Give the entry animation time to finish before the creature starts
	// navigating. It emerges from the selected floor, door or window anchor.
	if now-z.spawnAt < .85 {
		return true
	}
	from := z.position()
	var victim *Player
	nearest := math.Inf(1)
	for _, p := range r.players {
		if p.HP == 0 {
			continue
		}
		d := distance(from, p.position())
		if d < nearest {
			victim, nearest = p, d
		}
	}
	if victim == nil {
		return true
	}
	if nearest > 85 {
		return false
	}
	dest := victim.position()
	visible := r.scene.clear(from, dest)
	if !visible {
		// Prefer a reachable target over one closer through a wall.
		rangeLimit := min(50, nearest+12)
		for _, p := range r.players {
			if p == victim || p.HP == 0 {
				continue
			}
			v := p.position()
			if d := distance(from, v); d < rangeLimit && r.scene.clear(from, v) {
				victim, nearest, dest, visible = p, d, v, true
				rangeLimit = d
			}
		}
	}
	if visible {
		z.goal = dest
		z.target = victim.Id
		z.nextPlan = now
		if nearest <= 1.56 {
			z.Yaw = math.Atan2(dest.X-z.X, dest.Z-z.Z) * 180 / math.Pi
			if now >= z.nextAttack && victim.protected <= now {
				z.Attack++
				z.nextAttack = now + r.level().attackDelay
				victim.HP = max(0, victim.HP-r.strikeDamage())
				victim.Last = -z.Id
				if victim.HP == 0 {
					victim.Deaths++
					r.record(now, infectedBite, nil, victim)
					victim.reloading = 0
					victim.protected = 0
					r.updateTeam()
				}
			}
			return true
		}
	} else {
		if nearest > 62 {
			return false
		}
		if z.target != victim.Id || now >= z.nextPlan || (z.stalled == 0 && distance(from, z.goal) < .12) {
			z.target = victim.Id
			z.nextPlan = now + .65
			hadBudget := *search
			z.goal = r.route(from, victim, search)
			// Give another pursuer a chance to search next tick. A pursuer
			// which was only waiting for budget retries sooner.
			if !hadBudget && z.goal == from {
				z.nextPlan = now + .06
			}
		}
	}
	v := sub(z.goal, from)
	length := math.Sqrt(dot(v, v))
	if length < .01 {
		z.stalled += dt
		return z.stalled < 6
	}
	dx, dz := v.X/length, v.Z/length
	// A soft lateral force avoids piling every enemy into a single silhouette.
	sx, sz := dx, dz
	for i := range r.zombies {
		other := &r.zombies[i]
		if z == other {
			continue
		}
		x, y := from.X-other.X, from.Z-other.Z
		d2 := x*x + y*y
		if d2 > .88*.88 || d2 < .00001 {
			continue
		}
		force := min(2, .65*(.88/math.Sqrt(d2)-1))
		sx += x * force
		sz += y * force
	}
	scale := max(1, math.Hypot(sx, sz))
	step := min(z.Speed*dt, length)
	next := Point{from.X + sx*step/scale, from.Y + v.Y*step/length, from.Z + sz*step/scale}
	if !r.scene.clear(from, next) {
		next.X = from.X + dx*step
		next.Z = from.Z + dz*step
		if !r.scene.clear(from, next) {
			z.stalled += dt
			z.nextPlan = now
			return z.stalled < 6
		}
	}
	z.stalled = 0
	z.Yaw = math.Atan2(next.X-from.X, next.Z-from.Z) * 180 / math.Pi
	z.X, z.Y, z.Z = next.X, next.Y, next.Z
	return true
}

// Most detours follow the live player's trail. If no trail is visible, use a
// bounded local search for a point from which the target can be seen. Only one
// search per room and tick, no pathfinding allocations in the common case.
func (r *Room) route(a Point, target *Player, search *bool) Point {
	dest := target.position()
	t := &target.trail
	for i := 0; i < min(t.n, len(t.steps)); i++ {
		v := t.back(i)
		// Once we reach the newest visible breadcrumb, do not choose an
		// older one behind us. Find the next corner instead.
		if distance(a, v) <= .45 {
			break
		}
		if distance(v, dest) < distance(a, dest)+8 && r.scene.clear(a, v) {
			return v
		}
	}
	if !*search {
		return a
	}
	*search = false
	const width = 19
	const middle = width / 2
	type node struct {
		p, first Point
		x, z     int
	}
	var seen [width][width]bool
	var queue [width * width]node
	seen[middle][middle] = true
	queue[0] = node{a, a, middle, middle}
	tail := 1
	for head := 0; head < tail; head++ {
		u := queue[head]
		for _, off := range [8][2]int{{1, 0}, {-1, 0}, {0, 1}, {0, -1}, {1, 1}, {-1, 1}, {-1, -1}, {1, -1}} {
			x, z := u.x+off[0], u.z+off[1]
			if x < 0 || z < 0 || x >= width || z >= width || seen[x][z] {
				continue
			}
			v := Point{a.X + .88*float64(x-middle), a.Y, a.Z + .88*float64(z-middle)}
			v.Y += min(1, distance(v, a)/max(.1, distance(a, dest))) * (dest.Y - a.Y)
			if !r.scene.clear(u.p, v) {
				continue
			}
			seen[x][z] = true
			first := u.first
			if head == 0 || r.scene.clear(a, v) {
				first = v
			}
			if r.scene.clear(v, dest) {
				return first
			}
			queue[tail] = node{v, first, x, z}
			tail++
		}
	}
	return a
}

// Keep the plaza as the normal start. Once the group moves to another
// district, a revived or late-joining partner should not have to cross town.
func (r *Room) teamSpawn(p *Player, plaza Point) Point {
	var ally *Player
	for _, q := range r.players {
		if p == q || q.HP == 0 {
			continue
		}
		if distance(q.position(), plaza) < 55 {
			return plaza
		}
		if ally == nil || q.Id < ally.Id {
			ally = q
		}
	}
	if ally == nil {
		return plaza
	}
	at := ally.position()
	best := math.Inf(1)
	pos := at // valid accepted position if a narrow street has no other spot
	consider := func(v Point) {
		if !inTown(v, .4) || math.Abs(v.Y-at.Y) > 3 || !r.scene.clear(at, v) {
			return
		}
		for _, q := range r.players {
			if p != q && q.HP > 0 && distance(q.position(), v) < 1.15 {
				return
			}
		}
		cost := math.Abs(distance(v, at) - 4)
		for i := range r.zombies {
			cost += max(0, 6-distance(v, r.zombies[i].position()))
		}
		if cost < best {
			best, pos = cost, v
		}
	}
	for _, i := range r.scene.around(at, 20) {
		consider(r.scene.Spots[i])
	}
	t := &ally.trail
	for i := 0; i < min(t.n, 20); i++ {
		v := t.back(i)
		if distance(v, at) < 16 {
			consider(v)
		}
	}
	return pos
}
