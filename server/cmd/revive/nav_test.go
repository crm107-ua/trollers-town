package main

import (
	"encoding/json"
	"os"
	"testing"
)

func TestDetour(t *testing.T) {
	var world scene
	data, err := os.ReadFile("../../../Trollers Town/Assets/Trollers/Resources/Armeros.json")
	if err != nil {
		t.Fatal(err)
	}
	if err = json.Unmarshal(data, &world); err != nil {
		t.Fatal(err)
	}
	geom, err := readPlaza("../../paredes.bin")
	if err != nil {
		t.Fatal(err)
	}
	start := point{-5.672, .022, -9.475}
	for _, goal := range []point{{.05, .05, -16}, {-1.55, .05, -16}} {
		for _, p := range append([]point{start}, world.Spots[:world.Central]...) {
			a := p
			for step := 0; step < 6 && a != goal; step++ {
				b, err := geom.waypoint(a, goal, world.Spots[:world.Central])
				if err != nil || !geom.clear(a, b, .84, .84) {
					t.Errorf("trayecto %v a %v desde %v: %v", p, goal, a, err)
				}
				a = b
			}
			if a != goal {
				t.Errorf("ruta incompleta desde %v", p)
			}
		}
	}
}
