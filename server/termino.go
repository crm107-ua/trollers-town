package main

import "math"

// Same convex outline as Runtime/Termino.cs. Keep the original site numbers
// when excluding the unplayable terrain so clients can resolve every drop.
var districtRing = [...][2]float64{
	{-2520, 100}, {-830, -980}, {840, -980}, {1540, -300}, {1540, 1170}, {770, 1970}, {-1830, 2330}, {-2620, 1550},
}

func inTown(p Point, margin float64) bool {
	for i, a := range districtRing {
		b := districtRing[(i+1)%len(districtRing)]
		dx, dz := b[0]-a[0], b[1]-a[1]
		if dx*(p.Z-a[1])-dz*(p.X-a[0]) < margin*math.Hypot(dx, dz) {
			return false
		}
	}
	return true
}
