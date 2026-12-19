package main

import (
	"encoding/json"
	"strings"
	"testing"
	"unicode/utf8"
)

func TestWebRoomChat(t *testing.T) {
	for _, mode := range []int{0, 1} {
		a, b, other, lobby := newClient(), newClient(), newClient(), newClient()
		h := &hub{scene: world(t), peers: map[*peer]bool{a: true, b: true, other: true, lobby: true}}
		h.handle(a, Command{Op: "create", Mode: mode, Room: 1, Nick: "Luz"})
		h.handle(b, Command{Op: "join", Room: 1, Actor: 1})
		h.handle(other, Command{Op: "create", Mode: mode, Room: 2})
		h.chat(lobby, "fuera")
		h.chat(a, "   <Ibi>\n¡Qué tal!  ")
		for _, p := range []*peer{a, b} {
			if len(p.out) != 1 {
				t.Fatal("falta la entrega en sala", mode)
			}
			var msg chatLine
			if err := json.Unmarshal(<-p.out, &msg); err != nil {
				t.Fatal(err)
			}
			if msg.Op != "chat" || msg.Text != "‹Ibi› ¡Qué tal!" || msg.Id != a.player.Id || msg.Nick != "Luz" ||
				msg.Room != 1 || msg.Seed != a.room.Seed || msg.Actor != a.player.Actor {
				t.Fatal(msg)
			}
		}
		h.chat(a, "demasiado pronto")
		if reply(t, a).Op != "chatWait" || len(b.out) != 0 || len(other.out) != 0 || len(lobby.out) != 0 {
			t.Fatal("aislamiento o ritmo")
		}
		h.detach(a)
		h.chat(b, "adiós")
		if len(a.out) != 0 || len(b.out) != 1 {
			t.Fatal("entrega a una conexión que salió")
		}
	}
	if utf8.RuneCountInString(cleanChat(strings.Repeat("ñ🍋", 110))) != chatLimit {
		t.Fatal("longitud Unicode")
	}
}

func TestWebDynamicHorde(t *testing.T) {
	h := &hub{scene: world(t)}
	a, b := newClient(), newClient()
	h.handle(a, Command{Op: "create", Room: 1, Mode: 1})
	r := a.room
	r.tick(4)
	if r.waiting != 3 || len(r.zombies) != 1 {
		t.Fatal("primera oleada individual")
	}
	h.handle(b, Command{Op: "join", Room: 1, Actor: 1})
	if r.waiting != 7 || len(r.zombies) != 1 {
		t.Fatal("segundo jugador durante la oleada")
	}
	r.eliminated = 2
	r.waiting -= 2
	b.player.HP = 0
	r.updateTeam()
	if r.waiting != 5 {
		t.Fatal("un jugador caído sigue en la sala")
	}
	h.detach(b)
	if r.waiting != 1 || len(r.zombies) != 1 {
		t.Fatal("salida con bajas e infectados activos")
	}
	r.removeEnemy(0)
	r.prepareWave(5, 7)
	if r.waiting != 6 || r.eliminated != 0 {
		t.Fatal("presupuesto de segunda ronda")
	}
	for _, p := range []Point{{X: -145.24, Z: -968.76}, {X: 68.3, Z: -208.1}, {X: -846, Z: 548}} {
		if !inTown(p, 2) {
			t.Fatal("destino inaccesible", p)
		}
	}
	if inTown(Point{Z: -981}, 0) || inTown(Point{X: 1600}, 0) {
		t.Fatal("perímetro abierto")
	}
}
