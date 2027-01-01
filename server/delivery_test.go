package main

import (
	"net/http"
	"net/http/httptest"
	"os"
	"path/filepath"
	"testing"
)

func TestWebGL(t *testing.T) {
	public := t.TempDir()
	if err := os.Mkdir(filepath.Join(public, "Build"), 0755); err != nil {
		t.Fatal(err)
	}
	if err := os.Mkdir(filepath.Join(public, "Map"), 0755); err != nil {
		t.Fatal(err)
	}
	for _, name := range []string{"index.html", "Build/Web.wasm.gz", "Build/Web.framework.js.gz", "Build/Web.data.gz", "not-public.txt"} {
		if err := os.WriteFile(filepath.Join(public, name), []byte("test"), 0600); err != nil {
			t.Fatal(err)
		}
	}
	for _, name := range []string{"catalog.json", "map_shared", "map_region_0_0"} {
		if err := os.WriteFile(filepath.Join(public, "Map", name), []byte("test"), 0600); err != nil {
			t.Fatal(err)
		}
	}
	api := (&hub{}).handler(public)
	for _, sample := range []struct {
		path, mime, encoding string
		code                 int
	}{
		{"/", "text/html; charset=utf-8", "", 200},
		{"/health", "application/json", "", 200},
		{"/Build/Web.framework.js.gz", "application/javascript", "gzip", 200},
		{"/Build/Web.wasm.gz", "application/wasm", "gzip", 200},
		{"/Build/Web.data.gz", "application/gzip", "gzip", 200},
		{"/Map/catalog.json", "application/json", "", 200},
		{"/Map/map_shared", "application/octet-stream", "", 200},
		{"/Map/map_region_0_0", "application/octet-stream", "", 200},
		{"/Map/private/file", "", "", 404},
		{"/not-public.txt", "", "", 404},
	} {
		req := httptest.NewRequest(http.MethodGet, sample.path, nil)
		res := httptest.NewRecorder()
		api.ServeHTTP(res, req)
		if sample.encoding == "gzip" {
			if res.Header().Get("Content-Length") != "4" {
				t.Errorf("%s: falta longitud comprimida", sample.path)
			}
			req = httptest.NewRequest(http.MethodGet, sample.path, nil)
			req.Header.Set("Range", "bytes=1-2")
			part := httptest.NewRecorder()
			api.ServeHTTP(part, req)
			if part.Code != 206 || part.Header().Get("Content-Length") != "2" || part.Body.String() != "es" {
				t.Errorf("%s: rango incorrecto", sample.path)
			}
		}
		if res.Code != sample.code || (sample.code == 200 && (res.Header().Get("Content-Type") != sample.mime || res.Header().Get("Content-Encoding") != sample.encoding)) {
			t.Errorf("%s: %d %v", sample.path, res.Code, res.Header())
		}
	}
}

func TestAllSeats(t *testing.T) {
	h := &hub{scene: world(t)}
	var peers []*peer
	for room := 1; room <= 3; room++ {
		for i := 0; i < 5; i++ {
			p := &peer{out: make(chan []byte, 2)}
			op := "join"
			if i == 0 {
				op = "create"
			}
			h.handle(p, Command{Op: op, Room: room, Actor: i})
			if p.room == nil || p.room.Code != room || p.player == nil || p.player.Gun != 2 {
				t.Fatal("plaza o inventario inicial")
			}
			peers = append(peers, p)
		}
	}
	if h.vacancies() != [3]int{5, 5, 5} {
		t.Fatal("aforo")
	}
	for i := 1; i <= 4; i++ {
		overflow := &peer{out: make(chan []byte, 2)}
		h.handle(overflow, Command{Op: "join", Room: i, Actor: 5})
		if overflow.room != nil {
			t.Fatal("exceso de aforo")
		}
	}
	for _, p := range peers {
		h.handle(p, Command{Op: "leave"})
	}
	if h.vacancies() != [3]int{} {
		t.Fatal("salas sin liberar")
	}
}

func TestReplenish(t *testing.T) {
	r := newRoom(1, 1111, world(t))
	p := &Player{State: State{Id: 1}}
	r.players[1] = p
	r.spawn(p, 0)
	var ammo Drop
	for _, d := range r.List {
		if d.Site < r.scene.Central && d.Kind == 5 {
			ammo = d
			break
		}
	}
	if ammo.Site == 0 {
		t.Fatal("sin munición en la plaza")
	}
	pos := r.scene.Spots[ammo.Site]
	p.X = pos.X
	p.Y = pos.Y
	p.Z = pos.Z
	count := len(r.List)
	original := p.Reserve
	r.apply(p, Command{Op: "take", Site: ammo.Site, Life: 0}, 1)
	if len(r.List) != count || p.Reserve != original {
		t.Fatal("se aceptó una orden atrasada")
	}
	r.apply(p, Command{Op: "take", Site: ammo.Site, Life: p.Life}, 2)
	if len(r.List) != count-1 || p.Reserve != original+guns[p.Gun].Clip {
		t.Fatal("munición")
	}
	r.tick(19)
	if len(r.List) != count-1 {
		t.Fatal("reposición prematura")
	}
	r.tick(33)
	if len(r.List) != count || len(r.pending) != 0 {
		t.Fatal("reposición pendiente")
	}
}
