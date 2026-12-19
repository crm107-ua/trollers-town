#if UNITY_EDITOR
using System;
using UnityEngine;
using State = TT.Parcel.State;

namespace TT
{
    public sealed partial class Cargo
    {
        bool testing;

        // Play mode only. Exercises the production input handlers and actual
        // spawned parcels. Advances the interaction clocks without real waits.
        // No financial settlement or profile I/O takes place in this check.
        public static string Verify(Friday game, int seed = 23193, int actor = 0)
        {
            if (!Application.isPlaying) throw new InvalidOperationException("Requiere Play Mode.");
            game.StartRun(seed, actor);
            var cargo = game.cargo;
            cargo.testing = true;
            try { return cargo.CheckRoute(); }
            finally { cargo.testing = false; cargo.latch = false; cargo.heldTime = 0; }
        }

        string CheckRoute()
        {
            void Require(bool good, string caption)
            {
                if (!good) throw new InvalidOperationException($"TT {caption} · {g.n.stage} · {Here} · {Hand} · {Goal} · {Hint}");
            }
            void Move(Vector3 p)
            {
                p -= 1.15f * Vector3.forward;
                p.y = Town.Ground(p) + .06f;
                g.Warp(p);
                if (carried) carried.body.position = GripPoint();
                Physics.SyncTransforms();
            }
            void Press(float seconds = 1)
            {
                latch = false;
                heldTime = 0;
                if (g.n.stage == 0) ContextKansas(seconds);
                else if (g.n.stage == 1) ContextMachine(seconds);
                else ContextPark(seconds);
                Mission(0);
            }
            void Choose()
            {
                Require(g.n.choices.Length == 3, "tres cartas");
                string card = Array.Find(g.n.choices, c => c != "E3" && c != "R6");
                Require(card != null, "carta sin puntos");
                g.n.Choose(card);
                g.Resume();
            }

            var n = g.n;
            var bag = bags[targetOrder];
            var tray = trays[targetOrder];
            Move(Order(targetOrder));
            Press();
            Require(carried == bag, "recoger K");
            Inventory();
            Require(bag.state == State.Packed, "guardar K");
            Grab(trays[(targetOrder + 1) % 3]);
            Move(Table);
            Press();
            Require(n.stage == 0 && n.points == 0 && !RunningOrder, "A02 pedido incorrecto");
            Drop();
            Move(Order(targetOrder));
            Press();
            Require(RunningOrder, "encajar");
            int left = tray.leftCup, right = tray.rightCup;
            Impact(tray, 6);
            Require(RunningOrder, "umbral sin rotura");
            Impact(tray, 6.01f);
            Impact(tray, 8);
            Require(!Loaded && n.drift == 10 && tray.state == State.Missing, "A03 rotura única");
            Press(); Press();
            Require(RunningOrder && tray.leftCup != left && tray.rightCup != right && n.cash == 20, "A03 reposición gratis");
            Move(Table);
            Press();
            Require(n.stage == 1 && n.points == 30 && n.cash == 30 && !Loaded, "entrega Kansas");
            Choose();
            for (int i=0; i<3; i++) { Move(Table); Mission(.1f); }
            Require(n.stage == 1 && n.points == 30 && n.choices.Length == 0, "A05 visita repetida");

            // Force a jam independently of the seed to cover both timer edges.
            jamSlot = 0;
            for (int i = 0; i < 3; ++i)
            {
                Move(Station(i / 2));
                int before = n.cash;
                Press();
                if (i == 0)
                {
                    Require(jammed == 0 && n.cash == before-2 && drinks[0].state == State.Missing, "A06 ticket único");
                    Press(1.95f);
                    Require(jammed == 0, "A06 espera completa");
                    Press(2);
                    Require(jammed == -1, "A06 desbloqueo");
                }
                Require(drinks[i].state == State.OnStand && n.cash == before-2, "A06 bandeja");
                Press();
                Require(carried == drinks[i], "recoger bandeja");
                Inventory();
                Mission(0);
                Require(Packed() == i+1, "guardar bebida");
            }
            Require(n.stage == 2 && n.cash == 39 && n.points == 75 && Reserve == 0, "Vodafone");
            Choose();
            // The extra packet uses a non-mission object from the returned sets.
            Transfer(bag, State.Held, GripPoint());
            Inventory();
            Require(Packed() == 3 && carried == bag, "A04 cuarta pieza");
            Transfer(bag, State.Delivered);
            Move(SpeakerPos);
            Press();
            Require(carried == speaker && Heavy, "recoger altavoz");
            Move(P);
            Press();
            Require(!Loaded && InPark(speaker), "colocar altavoz");
            Press();
            Require(AtParty() == 3 && Packed() == 0, "descargar");
            Press();
            Require(openChair && InPark(chair), "desplegar silla");
            Press();
            Require(Music, "encender altavoz");
            Mission(60);
            Press();
            Mission(20);
            Require(!Music && Mathf.Abs(Progress - 55) < .001f, "A07 60 + 20 pausa = 55");
            Press();
            Mission(125);
            Require(n.stage == 3 && n.points == 165 && !Music && !Bonus, "Míchigan");
            Choose();
            Press();
            Require(Bonus && n.Score(Bonus) == 205, "A13 altavoz");
            Move(Friday.Points[0]);
            Mission(0);
            Require(!n.ended && n.paid == 0, "sin escritura de perfil");
            return $"OK A02–A07, A13, A18 · semilla {n.seed} · ministro {n.actor} · 3 encargos · {n.Score(Bonus)} puntos por confirmar.";
        }
    }
}
#endif
