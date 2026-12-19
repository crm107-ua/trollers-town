package main

import (
	"encoding/binary"
	"errors"
	"math"
	"os"
)

// Only the probe uses this route planner. Walk via exported plaza markers
// around street furniture instead of assuming every straight line is open.
type wall struct{ x, z, u, v, low, high float64 }
type plaza []wall

func readPlaza(path string) (plaza, error) {
	data, err := os.ReadFile(path)
	if err != nil {
		return nil, err
	}
	if len(data) == 0 || len(data)%24 != 0 {
		return nil, errors.New("geometría no válida")
	}
	var walls plaza
	for len(data) > 0 {
		v := func(index int) float64 { return .01 * float64(int32(binary.LittleEndian.Uint32(data[4*index:]))) }
		w := wall{v(0), v(1), v(2), v(3), v(4), v(5)}
		if max(w.x, w.u) > -20 && min(w.x, w.u) < 20 && min(w.z, w.v) < 5 && max(w.z, w.v) > -50 {
			walls = append(walls, w)
		}
		data = data[24:]
	}
	return walls, nil
}

func (walls plaza) clear(a, b point, h1, h2 float64) bool {
	dx, dz := b.X-a.X, b.Z-a.Z
	for _, w := range walls {
		ux, uz := w.u-w.x, w.v-w.z
		det := dx*uz - dz*ux
		if math.Abs(det) < 1e-8 {
			continue
		}
		t := ((w.x-a.X)*uz - (w.z-a.Z)*ux) / det
		s := ((w.x-a.X)*dz - (w.z-a.Z)*dx) / det
		height := a.Y + h1 + t*(b.Y+h2-a.Y-h1)
		if t >= 0 && t <= 1 && s >= 0 && s <= 1 && height >= w.low && height <= w.high {
			return false
		}
	}
	return true
}

func (walls plaza) waypoint(a, b point, spots []point) (point, error) {
	if walls.clear(a, b, .84, .84) {
		return b, nil
	}
	best := math.Inf(1)
	var next point
	for _, p := range spots {
		d := distance(a, p)
		if d < .12 || !walls.clear(a, p, .84, .84) {
			continue
		}
		cost := d + distance(p, b)
		if cost >= best {
			continue
		}
		if !walls.clear(p, b, .84, .84) {
			// The direct line and the first turn can both cross the kiosk.
			via := math.Inf(1)
			for _, q := range spots {
				step := d + distance(p, q) + distance(q, b)
				if step < via && walls.clear(p, q, .84, .84) && walls.clear(q, b, .84, .84) {
					via = step
				}
			}
			cost = via
		}
		if cost < best {
			next, best = p, cost
		}
	}
	if math.IsInf(best, 1) {
		return point{}, errors.New("no hay ruta por la plaza")
	}
	return next, nil
}
