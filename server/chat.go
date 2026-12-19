package main

import (
	"encoding/json"
	"strings"
	"time"
	"unicode"
)

// Text is specific to the socket protocol. It never enters the game command,
// state snapshot, event log or a subsequent player's welcome packet.
type wireCommand struct {
	Command
	Text string
}

type chatLine struct {
	Op, Nick, Text        string
	Room, Seed, Id, Actor int
}

const chatLimit = 96 // Unicode code points, even when JSON escapes surrogate pairs

func cleanChat(raw string) string {
	var b strings.Builder
	n := 0
	for _, r := range raw {
		if unicode.IsSpace(r) {
			r = ' '
		}
		if !unicode.IsPrint(r) || r == '\uFFFD' {
			continue
		}
		// Literal comparisons stay readable. No formatting markup goes out.
		switch r {
		case '<':
			r = '‹'
		case '>':
			r = '›'
		}
		if n == 0 && r == ' ' {
			continue
		}
		b.WriteRune(r)
		n++
		if n == chatLimit {
			break
		}
	}
	return strings.TrimSpace(b.String())
}

// Determine channel, identity and membership exclusively from the live socket.
// The rate limit survives leaving/rejoining a room on the same connection.
func (h *hub) chat(p *peer, text string) {
	h.Lock()
	defer h.Unlock()
	r := p.room
	if r == nil || r.Over || p.player == nil || r.players[p.player.Id] != p.player {
		return
	}
	now := time.Now()
	if now.Before(p.nextChat) {
		if !p.chatWarned {
			p.chatWarned = true
			p.send(packet{Op: "chatWait", Room: r.Code, Seed: r.Seed})
		}
		return
	}
	text = cleanChat(text)
	if text == "" {
		return
	}
	p.nextChat, p.chatWarned = now.Add(time.Second), false
	who := p.player
	data, err := json.Marshal(chatLine{
		Op: "chat", Room: r.Code, Seed: r.Seed, Id: who.Id,
		Actor: who.Actor, Nick: who.Nick, Text: text,
	})
	if err != nil {
		return
	}
	for recipient := range h.peers {
		if recipient.room != r {
			continue
		}
		select {
		case recipient.out <- data:
		default: // Never block the simulation waiting for a slow client.
		}
	}
}
