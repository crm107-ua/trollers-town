#if UNITY_EDITOR
using System;
using UnityEngine;

namespace TT
{
    public sealed partial class Cargo
    {
        // Integration test for the *physical* route, loads and clock. No warp
        // after spawning, no artificial item positioning or score settlement.
        // AI and player input are deliberately outside this deterministic check.
        public static string Hike(Friday game, int actor,bool third=false)
        {
            if (!Application.isPlaying || !game) throw new InvalidOperationException("Requiere Play Mode.");
            game.StartRun(2712 + actor, actor,false,third);
            var cargo = game.cargo;
            var mode = Physics.simulationMode;
            var announce = game.n.announce;
            try
            {
                Physics.simulationMode = SimulationMode.Script;
                game.n.announce = null; // Read decrees immediately.
                cargo.testing = true;
                Physics.SyncTransforms();
                return cargo.WalkRoute();
            }
            finally
            {
                Physics.simulationMode = mode;
                game.n.announce = announce;
                cargo.testing = false;
                cargo.latch = false;
                cargo.heldTime = 0;
            }
        }

        string WalkRoute()
        {
            const float dt = .02f, speed = 3.34f, apron = 1.94f;
            var motor = g.player.GetComponent<CharacterController>();
            var n = g.n;
            var face = g.player.rotation;
            float metres = 0, loadedMetres = 0, gravity = -2;
            float startY = Here.y, minY = Here.y, maxY = Here.y;
            int frames = 0;
            bool outside = false;
            void Check(bool success, string why)
            {
                if (!success) throw new InvalidOperationException(
                    $"Ruta {n.actor} · {why} · {n.clock} · {Here:F2} · {Hand} · {Goal} · {Hint} · {metres:F1} m");
            }
            void Step(Vector3 motion, Vector3 aim)
            {
                Vector3 before = Here;
                face = Quaternion.RotateTowards(face, Quaternion.LookRotation(aim), 3.2f);
                g.player.rotation = face;
                gravity = motor.isGrounded ? -2 : Mathf.Max(-30,gravity - 18*dt);
                motor.Move(motion + Vector3.up*(gravity*dt));
                g.cam.transform.SetPositionAndRotation(Here + Vector3.up*1.577f, face * Quaternion.Euler(-5f,0,0));
                var held = carried;
                var travel = Flat(before, Here);
                metres += travel;
                if (held) loadedMetres += travel;
                FixedTick(dt);
                Physics.Simulate(dt);
                ++frames;
                if (held && held != carried) Check(false, "carga perdida " + held.title);
                bool home = (Here - Friday.Points[0]).sqrMagnitude < 8.5f * 8.5f;
                outside |= !home;
                if (outside) n.Tick(dt, false, travel > 0, home, false, true, false);
                minY = Mathf.Min(minY, Here.y);
                maxY = Mathf.Max(maxY, Here.y);
                if (frames % 25 == 0 || gravity < -11)
                    Check(Mathf.Abs(Here.y - Town.Ground(Here)) < 1.25f, "sin apoyo en el terreno");
                Check(!n.ended, "límite de tiempo");
                Mission(dt);
            }
            void Walk(Vector3 to)
            {
                int limit = 75 + Mathf.CeilToInt(Flat(Here,to)*1.12f/(speed*dt));
                while (Flat(Here,to) > .048f)
                {
                    if (--limit <= 0) Check(false, $"paso bloqueado hacia {to:F2}");
                    var delta = to-Here;
                    delta.y = 0;
                    Step(Vector3.ClampMagnitude(delta,speed*dt), delta.normalized);
                }
            }
            void FaceCounter()
            {
                for (int i=0; i<68; ++i) Step(Vector3.zero, Vector3.forward);
            }
            void Travel(int from, int to)
            {
                var path = Town.Route(from,to);
                var front = Vector3.back*apron;
                // Remain on the mapped centreline up to the plaza. The final
                // metres avoid the occupied counter and the park gateposts.
                void ParkGate(Vector3 neighbor, bool entering)
                {
                    Vector3 direction = neighbor - P;
                    direction.y = 0;
                    if (direction.magnitude < 25) return;
                    Vector3 join = P + direction.normalized * Mathf.Min(31.5f, direction.magnitude);
                    Vector3 gate = P + direction.normalized * 22;
                    Walk(entering ? join : gate);
                    Walk(entering ? gate : join);
                }
                if (from==3) ParkGate(path[1], false);
                for (int i=1; i<path.Length-1; ++i) Walk(path[i]);
                var end = path[path.Length-1];
                var previous = path[path.Length-2];
                if (to==3) ParkGate(previous, true);
                if (to==2 && previous.z > end.z)
                {
                    // Enter from the southeast on Reis Catòlics. A diagonal
                    // through the centre would clip both vending machines.
                    Vector3 approach = previous - end;
                    approach.y=0;
                    Walk(end + approach.normalized * Mathf.Min(5.8f, approach.magnitude));
                    Walk(end + new Vector3(4.63f,0,2.77f));
                    Walk(end + new Vector3(4.63f,0,-apron));
                }
                Walk(end+front);
                Check(Mathf.Abs(Here.y-end.y)<.38f, "cota de destino " + to);
            }
            void Press()
            {
                heldTime=0;
                latch=false;
                for (int i=0; i<115 && !latch; ++i)
                {
                    if (n.stage == 0) ContextKansas(dt);
                    else if (n.stage == 1) ContextMachine(dt);
                    else ContextPark(dt);
                    if (n.choices.Length == 0) Step(Vector3.zero,Vector3.forward);
                }
                Check(latch,"acción E sin resolver");
                // Let the held body move under spring force before the next action.
                for (int i=0; i<23 && n.choices.Length==0; ++i) Step(Vector3.zero,Vector3.forward);
                latch=false;
                heldTime=0;
            }
            void Choose(int stage)
            {
                Check(n.choices.Length==3 && n.stage==stage, "carta de encargo " + stage);
                n.Choose(Array.Find(n.choices,k=>k!="E3" && k!="R6"));
                g.Resume();
            }

            Walk(Friday.Points[0] + Vector3.back*apron);
            Travel(0,1);
            Walk(Order(targetOrder)+Vector3.back*apron);
            FaceCounter();
            Press();
            Check(carried == bags[targetOrder],"bolsa K");
            Inventory();
            Press();
            Check(RunningOrder,"portavasos K");
            Travel(1,2);
            Walk(Table + Vector3.back*apron);
            FaceCounter();
            Check(RunningOrder && n.drift==0,"transporte de los vasos");
            Press();
            Choose(1);
            for (int i=0; i<3; ++i)
            {
                var station = Station(i/2);
                Walk(station + Vector3.back*1.55f);
                FaceCounter();
                Press();
                if (jammed>=0) Press();
                Press();
                Check(carried==drinks[i],"bandeja " + i);
                Inventory();
                Mission(0);
            }
            Check(Packed()==3 && Reserve==0 && n.cash==39,"lote Vodafone");
            Choose(2);
            Walk(SpeakerPos+Vector3.back*apron);
            FaceCounter();
            Press();
            Check(Heavy && carried==speaker,"altavoz");
            Travel(2,3);
            FaceCounter();
            Press(); // speaker
            Press(); // drinks
            Press(); // chair
            Press(); // music
            Check(Music && openChair && InPark(speaker) && AtParty()==3,"montaje del parque");
            for (int i=0; i<9050 && n.stage==2; ++i) Step(Vector3.zero,Vector3.forward);
            Choose(3);
            Press();
            Check(Bonus && carried==speaker,"carga de regreso");
            Travel(3,0);
            FaceCounter();
            Check(Near(Friday.Points[0],2.1f) && Bonus && n.Score(true)==205 && n.paid==0,"regreso sin cobro");
            return $"OK A18 · ministro {n.actor} · semilla {n.seed} · {metres:F1} m, {loadedMetres:F1} m con carga · " +
                   $"cotas {minY-startY:F1} a {maxY-startY:F1} m · {frames} pasos a 50 Hz · " +
                   $"reloj {n.clock} · música {Progress:F0} s · 205 puntos sin cobrar · sin IA.";
        }
    }
}
#endif
