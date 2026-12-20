package main

import (
	"encoding/json"
	"os"
	"testing"
)

func TestFiringPosition(t *testing.T) {
	walls, err := os.ReadFile("../../paredes.bin")
	if err != nil {
		t.Fatal(err)
	}
	data, err := os.ReadFile("../../../Trollers Town/Assets/Trollers/Resources/Armeros.json")
	if err != nil {
		t.Fatal(err)
	}
	var world scene
	if err = json.Unmarshal(data, &world); err != nil || len(world.Spots) < 8 {
		t.Fatalf("apariciones: %v", err)
	}
	for i, a := range world.Spots[:8] {
		b := world.Spots[0]
		for _, candidate := range world.Spots[:8] {
			if distance(a, candidate) > distance(a, b) {
				b = candidate
			}
		}
		a.Y += .05
		b.Y += .05
		pos, ok := firingPosition(walls, a, b)
		if !ok || !clearRoute(walls, a, pos) {
			t.Fatalf("aparición %d sin posición segura", i)
		}
		// Seed 267895948 places players at sites 2 and 6 on opposite sides of the post.
		if i == 2 && pos == a {
			t.Fatal("la visual cruza el obstáculo de la plaza")
		}
		if i != 2 && pos != a {
			t.Errorf("paso innecesario en la aparición %d", i)
		}
	}
}
