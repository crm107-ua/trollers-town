package main

import (
	"net/http/httptest"
	"strings"
	"testing"
	"time"
	"unicode/utf8"

	"trollers-town/server/internal/invite"
)

func TestNickname(t *testing.T) {
	for raw, want := range map[string]string{
		"  ":                       "",
		"\x00\n<sprite=9>✨\u202e":  "",
		"  Ána\t María\n   2 ":     "Ána María 2",
		"<b>Víctor</b>_ángel!?":    "Víctor_ángel",
		"hola\u00a0mundo\u200b.-_": "hola mundo.-_",
		"日本._-123456789012345":     "日本._-12345678901",
		"123456789012345 B":        "123456789012345",
		"aaaaaaaaaaaaaaa𐐀Z":        "aaaaaaaaaaaaaaa𐐀",
	} {
		got := cleanNick(raw)
		if got != want || utf8.RuneCountInString(got) > 16 {
			t.Errorf("%q => %q, se esperaba %q", raw, got, want)
		}
	}
}

func TestDifficultyLevels(t *testing.T) {
	h := &hub{scene: world(t)}
	for _, idx := range []int{-1, 4, 999} {
		c := newClient()
		h.handle(c, Command{Op: "create", Room: 3, Mode: 1, Difficulty: idx})
		if c.room != nil || reply(t, c).Op != "error" || h.rooms[2] != nil {
			t.Fatal("dificultad inválida", idx)
		}
	}
	for i, expect := range [4]struct{ waiting, hp, damage int }{{4, 54, 14}, {3, 42, 10}, {5, 64, 18}, {6, 76, 23}} {
		a := newClient()
		h.handle(a, Command{Op: "create", Room: 3, Mode: 1, Difficulty: i, Nick: "  Lola  "})
		r := a.room
		if r == nil || r.Difficulty != i || r.waiting != expect.waiting || r.strikeDamage() != expect.damage {
			t.Fatal("oleada o fuerza incorrecta", i)
		}
		r.tick(4)
		if len(r.zombies) != 1 || r.zombies[0].MaxHP != expect.hp {
			t.Fatal("salud inicial", i)
		}
		z := &r.zombies[0]
		z.X, z.Y, z.Z = a.player.X, a.player.Y, a.player.Z
		r.tick(5.1)
		if a.player.HP != 100-expect.damage {
			t.Fatal("daño real", i, a.player.HP)
		}
		h.handle(a, Command{Op: "actor", Actor: 12, Nick: "Cambio", Difficulty: 99})
		if a.player.Nick != "Lola" || r.Difficulty != i {
			t.Fatal("alteración en actor")
		}
		b := newClient()
		h.handle(b, Command{Op: "join", Room: 3, Actor: 0, Mode: 0, Difficulty: 99})
		if b.room != r || b.player.Nick != "" || r.Difficulty != i {
			t.Fatal("join sin semilla o con otra dificultad")
		}
		r.Wave = 100000
		if r.waveCount() > 160 || r.level().maxSpeed >= 6 {
			t.Fatal("tope de enemigos o velocidad", i)
		}
		h.detach(a)
		h.detach(b)
	}
	p := newClient()
	h.handle(p, Command{Op: "create", Room: 1, Mode: 0, Difficulty: 3})
	if p.room.Difficulty != 0 || p.room.Mode != 0 || p.room.Wave != 0 {
		t.Fatal("dificultad cooperativa aplicada en competitiva")
	}
}

func TestClosedInvitation(t *testing.T) {
	h := &hub{scene: world(t), peers: map[*peer]bool{}}
	a, b := newClient(), newClient()
	h.peers[a] = true
	h.handle(a, Command{Op: "create", Room: 3, Mode: 1, Difficulty: 2, Actor: 1})
	r := a.room
	a.player.HP = 0
	h.broadcast(r.birth.Add(time.Second), false)
	final := reply(t, a)
	if !final.Over || final.Seeds[2] != 0 || len(final.Loot) != 0 || len(final.Zombies) != 0 {
		t.Fatal("estado final incorrecto")
	}
	h.broadcast(r.birth.Add(1500*time.Millisecond), false)
	if len(a.out) != 0 {
		t.Fatal("sigue el flujo de juego tras la derrota")
	}
	h.handle(a, Command{Op: "actor", Actor: 2})
	if a.player.Actor != 1 {
		t.Fatal("cambio de personaje tras el fin")
	}
	join := Command{Op: "join", Room: 3, Seed: r.Seed}
	h.handle(b, join)
	if m := reply(t, b); b.room != nil || m.Op != "error" || len(m.Players) != 0 || m.Seeds[2] != 0 {
		t.Fatal("aceptó o mostró una partida terminada")
	}
	h.detach(a)
	h.handle(b, join)
	if m := reply(t, b); b.room != nil || m.Op != "error" || m.Rooms[2] != 0 || m.Seeds[2] != 0 {
		t.Fatal("se recreó una sala por invitación")
	}
}

func TestInvitationSocket(t *testing.T) {
	h := &hub{scene: world(t), peers: map[*peer]bool{}}
	srv := httptest.NewServer(h.handler(t.TempDir()))
	defer srv.Close()
	stop := make(chan struct{})
	done := make(chan struct{})
	go func() {
		defer close(done)
		ticker := time.NewTicker(time.Second / tickHz)
		defer ticker.Stop()
		frames := 0
		for {
			select {
			case <-stop:
				return
			case <-ticker.C:
				h.Lock()
				frames++
				h.broadcast(time.Now(), frames%tickHz == 0)
				h.Unlock()
			}
		}
	}()
	defer func() { close(stop); <-done }()
	if err := invite.Run("ws" + strings.TrimPrefix(srv.URL, "http") + "/v1"); err != nil {
		t.Fatal(err)
	}
	h.Lock()
	defer h.Unlock()
	if h.vacancies() != [3]int{} {
		t.Fatal("la sonda dejó ocupada una sala")
	}
}
