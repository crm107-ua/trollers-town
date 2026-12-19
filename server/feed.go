package main

// Copy the two identities at the instant of the event. An actor can change
// character or disconnect before a delayed client receives its next state.
type RoomEvent struct {
	Seq, Kind, Source, Target, Gun, FromActor, ToActor int
	At                                                 float64
	FromNick, ToNick                                   string `json:",omitempty"`
}

const (
	playerKill = iota + 1
	infectedKill
	infectedBite
	rescued
)

type feed struct {
	sequence int
	log      [6]RoomEvent
	count    int
}

func (f *feed) record(age float64, kind int, source, target *Player) {
	f.sequence++
	item := RoomEvent{Seq: f.sequence, Kind: kind, At: age, Gun: -1}
	if source != nil {
		item.Source, item.FromActor, item.FromNick = source.Id, source.Actor, source.Nick
		if kind == playerKill || kind == infectedKill {
			item.Gun = source.Gun
		}
	}
	if target != nil {
		item.Target, item.ToActor, item.ToNick = target.Id, target.Actor, target.Nick
	}
	if f.count == len(f.log) {
		copy(f.log[:], f.log[1:])
	} else {
		f.count++
	}
	f.log[f.count-1] = item
}

// Snapshots are encoded under the room lock. Repeating the six most recent
// events survives skipped updates without a new reliable queue per player.
func (f *feed) recent(age float64) []RoomEvent {
	first := 0
	for first < f.count && age-f.log[first].At > 6 {
		first++
	}
	return f.log[first:f.count]
}
