package main

import "math"

const kitKind = 6

// Reserve one permanent kit site per 181 m district. Preserve the existing
// weapon/ammo spot whenever there is more than one exported position.
func (r *Room) placeKits() {
	r.kitSites = make(map[int]bool)
	s := r.scene
	districts := make(map[[2]int]int)
	for _, index := range r.rng.Perm(len(s.Spots) - s.Central) {
		i := index + s.Central
		v := s.Spots[i]
		if !inTown(v, 2) {
			continue
		}
		key := [2]int{int(math.Floor(v.X / 181)), int(math.Floor(v.Z / 181))}
		if first, found := districts[key]; found {
			if _, occupied := r.loot[first]; !occupied {
				continue
			}
		}
		districts[key] = i
	}
	for _, i := range districts {
		r.kitSites[i] = true
	}
	// Four independent draws near opposite ends and sides of La Palla.
	for _, start := range [...]int{0, 3, 4, 6} {
		from := s.Spots[start]
		best, site := math.Inf(1), -1
		for i := 8; i < s.Central; i++ {
			if _, occupied := r.loot[i]; occupied || r.kitSites[i] {
				continue
			}
			v := s.Spots[i]
			cost := math.Abs(distance(v, from)-4) + r.rng.Float64()*5
			if !s.clear(from, v) {
				cost += 25
			}
			if cost < best {
				best, site = cost, i
			}
		}
		if site >= 0 {
			r.kitSites[site] = true
		}
	}
	for i := range r.kitSites {
		r.loot[i] = kitKind
	}
	r.rebuild()
}

// These kits use the same short-lived slots as other wave supplies. The
// permanent sites remain reserved while waiting for their replacement.
func (r *Room) nearbyKit(pos Point) bool {
	best, site := math.Inf(1), -1
	for _, i := range r.scene.around(pos, 47) {
		if _, occupied := r.loot[i]; occupied || i < 8 || r.kitSites[i] {
			continue
		}
		v := r.scene.Spots[i]
		cost := math.Abs(distance(v, pos)-5) + r.rng.Float64()*6
		if cost < best && r.scene.clear(v, pos) {
			site, best = i, cost
		}
	}
	if site < 0 {
		return false
	}
	r.loot[site] = kitKind
	r.extra[site] = true
	return true
}

// Called with the hub mutex held after validating the rescuer's current life.
// Two rescuers racing to help the same person only consume one kit.
func (r *Room) revive(from, to *Player, now float64) {
	if r.Mode != 1 || r.Over || from.Kits < 1 || from.HP <= 0 || to == nil || to == from || to.HP != 0 {
		return
	}
	a, b := from.position(), to.position()
	if distance(a, b) > 3.2 || !r.scene.clear(a, b) {
		return
	}
	from.Kits--
	from.Saves++
	to.beginLife(now, 65)
	to.Revives++
	r.record(now, rescued, from, to)
}
