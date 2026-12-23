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
		eye, torso := a, b
		eye.Y += 1.48
		torso.Y += 1.32
		if (pos == a) != clearSegment(walls, eye, torso, 0, 0) {
			t.Errorf("desplazamiento incorrecto en la aparición %d", i)
		}
		eye = pos
		eye.Y += 1.48
		if !clearSegment(walls, eye, torso, 0, 0) {
			t.Fatalf("tiro obstruido desde %v", pos)
		}
	}
}
