using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Kind = TT.Parcel.Type;
using State = TT.Parcel.State;

namespace TT
{
    public sealed partial class Cargo
    {
        Friday g;
        Transform parent;
        readonly List<Parcel> items = new();
        readonly Parcel[] bags = new Parcel[3], trays = new Parcel[3], drinks = new Parcel[3], pack = new Parcel[3];
        readonly bool[] paid = new bool[3];
        Parcel carried, speaker, chair;
        Collider playerShape;
        int targetOrder, jamSlot, jammed = -1, serial, lastStage = -1;
        string action = "";
        float heldTime, interrupted, impactCooldown, groundInterval;
        bool atKebab, openChair, latch;
        float reach = 1.16f;
        Quaternion grip = Quaternion.identity;
        Transform spit, seat, pilot;
        TextMesh[] display = new TextMesh[2];
        Vector3 K => Friday.Points[1];
        Vector3 V => Friday.Points[2];
        Vector3 P => Friday.Points[3];
        Vector3 Here => g.player.position;
        Vector3 Table => V + new Vector3(-1.6f, .98f, 0);
        Vector3 Station(int i) => V + new Vector3(i == 0 ? .65f : 2.15f, 1, .4f);
        Vector3 Order(int i) => K + new Vector3((i - 1) * 1.65f, 1, 0);
        Vector3 Spot => P + new Vector3(.85f, .35f, 0);
        public string Hint { get; private set; } = "";
        public float Hold01 { get; private set; }
        public string Goal { get; private set; } = "Asia Kebab · recoge el pedido K";
        public Vector3 Target { get; private set; }
        public bool Heavy => carried && carried.body.mass >= 5;
        public Vector3? HeldPosition => carried ? carried.body.position : (Vector3?)null;
        public bool Loaded => carried != null;
        public bool RotateHeld => Loaded && ((Mouse.current != null && Mouse.current.rightButton.isPressed) || g.MobileAimHeld);
        public bool Music { get; private set; }
        public float Progress { get; private set; }
        public int Selected { get; private set; }
        public string Hand => carried ? carried.title : "";
        public string[] Slots { get; } = new[] { "", "", "" };
        public Vector3 SpeakerPos => speaker ? speaker.body.position : V;
        public bool Bonus
        {
            get
            {
                if (g.n.stage < 3 || !speaker) return false;
                if (carried == speaker) return true;
                Vector3 local = SpeakerPos - Friday.Points[0];
                return speaker.Visible && Mathf.Abs(local.x) < 1.34f && Mathf.Abs(local.z - .34f) < .51f &&
                        local.y >= 1.1f && local.y < 1.7f;
            }
        }
        public int Reserve => (paid[0] ? 0 : 2) + (paid[1] ? 0 : 2) + (paid[2] ? 0 : 2);
        public bool RunningOrder => bags[targetOrder] && bags[targetOrder].state == State.Packed &&
            carried == trays[targetOrder] && carried.leftCup != 0 && carried.rightCup != 0;

        public void Build(Friday game, Transform root)
        {
            g = game;
            parent = root;
            playerShape = g.player.GetComponent<Collider>();
            var random = new System.Random(g.n.seed ^ 0x441e5);
            targetOrder = random.Next(3);
            jamSlot = random.Next(-1, 3);
            Target = K;
            BuildStands();
            for (int i = 0; i < 3; ++i)
            {
                string mark = i == targetOrder ? "K" : i == (targetOrder + 1) % 3 ? "M" : "R";
                bags[i] = Make(Kind.Bag, "Bolsa " + mark, mark, Order(i) + new Vector3(-.32f, .24f, 0),
                    new Vector3(.4f, .49f, .29f), 1);
                trays[i] = Make(Kind.Tray, "2 vasos " + mark, mark, Order(i) + new Vector3(.3f, .15f, 0),
                    new Vector3(.54f, .31f, .3f), .8f);
                PaintOrder(i, mark);
                int station = i / 2;
                drinks[i] = Make(Kind.Drink, i == 2 ? "Agua" : "Lata " + (i + 1), i == 2 ? "H₂O" : "TT",
                    Station(station) + new Vector3((i % 2 - .5f) * .28f, i == 2 ? -.43f : -.49f, -.51f),
                    new Vector3(.14f, i == 2 ? .4f : .27f, .14f), i == 2 ? 1f : .35f);
                PaintDrink(drinks[i], i == 2);
                Transfer(drinks[i], State.Missing);
            }
            speaker = Make(Kind.Speaker, "Altavoz", "", Table + new Vector3(.38f, .35f, 0),
                new Vector3(.68f, .7f, .39f), 9);
            chair = Make(Kind.Chair, "Silla", "", P + new Vector3(-1, .54f, 0), new Vector3(.74f, 1.08f, .64f), 6);
            PaintParty();
        }

        static float Flat(Vector3 a, Vector3 b)
        {
            a.y = b.y;
            return (a - b).magnitude;
        }
        bool Near(Vector3 p, float distance = 2.25f) => Flat(Here, p) < distance && Mathf.Abs(Here.y - p.y) < 3f;
        bool InPark(Parcel p)
        {
            if (!p.Visible) return false;
            Vector3 at = p.body.position;
            return Flat(P,at) < 5f && at.y >= P.y-.08f && at.y < P.y+2.2f;
        }
        int Packed()
        {
            int amount = 0;
            foreach (var drink in drinks) if (drink.state == State.Packed) amount++;
            return amount;
        }
        Parcel Make(Kind kind, string title, string mark, Vector3 at, Vector3 size, float kg)
        {
            var obj = new GameObject(title);
            obj.transform.SetParent(parent, false);
            var p = obj.AddComponent<Parcel>();
            p.owner = this;
            p.kind = kind;
            p.mark = mark;
            p.title = title;
            p.stand = p.safe = at;
            p.uid = ++serial;
            if (kind == Kind.Tray) { p.leftCup = ++serial; p.rightCup = ++serial; }
            var box = obj.AddComponent<BoxCollider>();
            box.size = size;
            p.shape = box;
            p.body = obj.AddComponent<Rigidbody>();
            p.body.mass = kg;
            p.body.interpolation = RigidbodyInterpolation.Interpolate;
            p.body.maxAngularVelocity = 10;
            items.Add(p);
            Transfer(p, State.OnStand, at);
            return p;
        }

        // All changes of ownership pass through here, including free replacements.
        void Transfer(Parcel p, State next, Vector3? place = null, int slot = -1)
        {
            if (next == State.Held && carried && carried != p) return;
            if (next == State.Packed && (slot < 0 || slot >= 3 || pack[slot] || !p.Storable)) return;
            if (carried == p) carried = null;
            for (int i = 0; i < 3; ++i)
                if (pack[i] == p) { pack[i] = null; Slots[i] = ""; }

            p.state = next;
            if (next == State.Packed) { pack[slot] = p; Slots[slot] = p.title; Selected = slot; }
            if (next == State.Held) { carried = p; reach = 1.16f; grip = Quaternion.identity; }

            bool active = p.Visible || next == State.Held;
            bool dynamic = next == State.Held || next == State.Free;
            var rb = p.body;
            if (active && !p.gameObject.activeSelf) p.gameObject.SetActive(true);
            if (!rb.isKinematic && (next != State.Free || place.HasValue))
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            if (!dynamic) rb.collisionDetectionMode = CollisionDetectionMode.Discrete;
            rb.isKinematic = !dynamic;
            if (dynamic) rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.useGravity = next == State.Free;
            if (place.HasValue)
            {
                p.transform.SetPositionAndRotation(place.Value, Quaternion.identity);
                rb.position = place.Value;
                rb.rotation = Quaternion.identity;
                p.safe = place.Value;
            }
            p.shape.enabled = active;
            if (active && playerShape) Physics.IgnoreCollision(p.shape, playerShape, true);
            if (!active) p.gameObject.SetActive(false);
        }

        internal void Impact(Parcel p, float speed)
        {
            if (impactCooldown <= 0)
            {
                g.Noise(p.body.position, 15);
                g.Sound("hit");
                impactCooldown = .35f;
            }
            if (p.kind != Kind.Tray || speed <= 6 || p.state == State.Missing) return;
            if (p.leftCup != 0) { p.leftCup = 0; g.Broke(); }
            if (p.rightCup != 0) { p.rightCup = 0; g.Broke(); }
            Transfer(p, State.Missing);
            g.Sound("break");
            g.Say("Se han roto los vasos. Pide otra pareja gratis en Asia Kebab.");
        }

        void Grab(Parcel p)
        {
            if (!p || carried || !p.Visible) return;
            Transfer(p, State.Held);
            if (p == speaker) Music = false;
            g.Sound(p.kind == Kind.Tray ? "glass" : "click");
            if (p.kind == Kind.Bag && p.mark == "K") g.Say("Pulsa F para guardar la bolsa K.");
            else if (p.kind == Kind.Bag || p.kind == Kind.Tray)
            {
                if (p.mark != "K") g.Say("El recibo dice K. Llevas el pedido " + p.mark + ".");
            }
        }

        internal void Drop()
        {
            if (!carried) return;
            Transfer(carried, State.Free);
            g.Sound("click");
        }

        Vector3 GripPoint()
        {
            Transform eye = g.cam.transform;
            if(g.ThirdPerson){
                float at=Mathf.Clamp(.65f+(reach-1.16f)*.38f,.50f,1.05f);
                return Here+Vector3.up*(1.135f+Mathf.Clamp(eye.forward.y*.52f,-.43f,.39f))+g.player.forward*at+g.player.right*.072f;
            }
            // Relative to the player's shoulders even in the optional chase camera.
            return Here + Vector3.up * 1.39f + eye.forward * reach + eye.right * .32f - eye.up * .32f;
        }

        void Inventory()
        {
            if (carried)
            {
                if (!carried.Storable) { g.Say("Esta carga va en la mano."); return; }
                int slot = Selected;
                if (pack[slot]) slot = System.Array.FindIndex(pack, x => !x);
                if (slot < 0) { g.Say("Mochila llena. Suelta la carga antes de sacar otra pieza."); return; }
                Transfer(carried, State.Packed, null, slot);
                g.Sound("zip");
            }
            else if (pack[Selected])
            {
                Transfer(pack[Selected], State.Held, GripPoint());
                g.Sound("zip");
            }
            else g.Say("Selecciona un hueco con 1, 2 o 3.");
        }

        public void FixedTick(float dt)
        {
            if (!carried) return;
            var rb = carried.body;
            if ((rb.position - (Here + Vector3.up)).sqrMagnitude > 9)
            {
                Drop();
                g.Say("Se ha soltado la carga.");
                return;
            }
            // Damped, capped spring. Collisions still act on the body while held.
            Vector3 error = GripPoint() - rb.position;
            Vector3 wanted = Vector3.ClampMagnitude(error * 15, 8.5f);
            rb.AddForce(Vector3.ClampMagnitude((wanted - rb.linearVelocity) * 31, 98), ForceMode.Acceleration);
            Quaternion yaw = Quaternion.Euler(0, g.cam.transform.eulerAngles.y, 0);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, yaw * grip, 1f - Mathf.Exp(-20 * dt)));
        }

        Parcel Aimed()
        {
            Parcel best = null;
            float score = float.PositiveInfinity;
            var cam = g.cam.transform;
            foreach (var p in items)
            {
                if (!p.Visible || !Near(p.body.position, 2.12f)) continue;
                if (p.kind == Kind.Drink && g.n.stage > 2) continue;
                if (p == speaker && g.n.stage < 2 || p == chair && g.n.stage != 2) continue;
                Vector3 v = p.body.position - cam.position;
                if (Vector3.Dot(cam.forward, v) < 0) continue;
                float d = Vector3.Cross(v, cam.forward).magnitude;
                if (d > .45f + (p.body.mass > 5 ? .3f : 0)) continue;
                if (d < score && g.Focus(p.body.position, 2.35f)) { score = d; best = p; }
            }
            return best;
        }

        bool Prompt(string description, float delay, float dt)
        {
            Hint = (delay > 0 ? "Mantén E  ·  " : "E  ·  ") + description;
            if (description != action) { action = description; heldTime = 0; }
            bool pressing = Keyboard.current != null && Keyboard.current.eKey.isPressed;
#if UNITY_EDITOR
            pressing |= testing;
#endif
            if (latch || !pressing) return false;
            heldTime += dt;
            Hold01 = delay > 0 ? Mathf.Clamp01(heldTime / delay) : 1;
            if (Hold01 < 1) return false;
            heldTime = 0;
            latch = true;
            return true;
        }

        void ContextKansas(float dt)
        {
            if (Near(Table, 2.55f))
            {
                if (RunningOrder)
                {
                    if (!Prompt("depositar y comprobar el pedido K", .75f, dt)) return;
                    foreach (var p in bags) Transfer(p, State.Delivered);
                    foreach (var p in trays) Transfer(p, State.Delivered);
                    g.Sound("coin");
                    g.Complete();
                }
                else Hint = "Entrega aquí la bolsa K guardada y los dos vasos K en mano.";
                return;
            }
            int i = Mathf.Clamp(Mathf.RoundToInt((Here.x - K.x) / 1.65f) + 1, 0, 2);
            if (!Near(Order(i), 2.35f)) return;
            Parcel a = bags[i], b = trays[i];
            if (carried == a) { Hint = "F  ·  guardar " + a.title; return; }
            if (carried == b)
            {
                if (Prompt("devolver los vasos " + b.mark, .75f, dt)) Transfer(b, State.OnStand, b.stand);
                return;
            }
            if (carried) return;
            if (a.state != State.Packed)
            {
                if (a.state == State.OnStand)
                {
                    if (Prompt("recoger " + a.title, 0, dt)) Grab(a);
                }
                else if (Prompt("reponer " + a.title + " gratis", .65f, dt)) Transfer(a, State.OnStand, a.stand);
                return;
            }
            if (b.state != State.OnStand)
            {
                if (!Prompt("reponer dos vasos " + b.mark + " gratis", .8f, dt)) return;
                if (b.leftCup == 0) { b.uid = ++serial; b.leftCup = ++serial; b.rightCup = ++serial; }
                Transfer(b, State.OnStand, b.stand);
            }
            else if (Prompt("encajar los dos vasos " + b.mark, .65f, dt)) Grab(b);
        }

        int Unit(int side)
        {
            if (side == 1) return 2;
            if (drinks[0].state == State.OnStand) return 0;
            if (drinks[1].state == State.OnStand) return 1;
            if (!paid[0]) return 0;
            if (!paid[1]) return 1;
            return drinks[0].state == State.Packed ? 1 : 0;
        }

        void ContextMachine(float dt)
        {
            int side = jammed >= 0 ? jammed / 2 : Here.x < V.x + 1.4f ? 0 : 1;
            Vector3 station = Station(side);
            if (!Near(station, 2.4f)) return;
            if (carried) { Hint = carried.Storable ? "F  ·  guardar " + carried.title : "Clic  ·  soltar carga"; return; }
            if (jammed >= 0)
            {
                Vector3 panel = station + Vector3.right * (side == 0 ? -.66f : .66f);
                if (!Near(panel, 1.85f)) { Hint = "Atasco  ·  acércate al lateral naranja."; return; }
                if (!Prompt("quitar atasco", 2, dt)) return;
                Transfer(drinks[jammed], State.OnStand, drinks[jammed].stand);
                jammed = -1;
                display[side].text = "LISTO";
                g.Sound("hit");
                g.Noise(station, 15);
                return;
            }
            int i = Unit(side);
            Parcel p = drinks[i];
            if (p.state == State.Packed)
            {
                Hint = side == 0 ? "Ya tienes dos latas." : "Ya tienes agua.";
                return;
            }
            if (p.state == State.OnStand)
            {
                if (Prompt("recoger " + p.title + " de la bandeja", 0, dt))
                {
                    Grab(p);
                    display[side].text = "2 €";
                }
                return;
            }
            if (!Prompt(paid[i] ? "reponer " + p.title + " gratis" : "comprar " + p.title + " · 2 €", paid[i] ? .65f : 0, dt)) return;
            if (!paid[i])
            {
                if (!g.n.PayDrink()) { g.Say("Faltan 2 €."); return; }
                paid[i] = true;
                g.Sound("coin");
                if (i == jamSlot)
                {
                    jammed = i;
                    display[side].text = "ERROR";
                    g.Say("Atasco. Mantén E dos segundos en el lateral. Ya has pagado.");
                    return;
                }
            }
            Transfer(p, State.OnStand, p.stand);
            display[side].text = "LISTO";
        }

        int AtParty()
        {
            int count = 0;
            foreach (var drink in drinks) if (InPark(drink)) count++;
            return count;
        }

        void Right(Parcel p)
        {
            Vector3 place = p.body.position;
            place.y += .16f;
            if (p == carried) { grip = Quaternion.identity; return; }
            Transfer(p, State.Free, place);
            g.Sound("click");
        }

        void ContextPark(float dt)
        {
            if (g.n.stage == 2 && !carried && Near(V, 4) && Here.x > V.x - .08f && Packed() < 3)
            {
                ContextMachine(dt);
                return;
            }
            if (g.n.stage == 2 && Near(P, 2.7f))
            {
                if (carried == speaker || carried == chair)
                {
                    if (Prompt("colocar " + carried.title, .35f, dt))
                    {
                        Transfer(carried, State.OnStand, carried == speaker ? Spot : chair.stand);
                        g.Sound("hit");
                    }
                    return;
                }
                if (carried && carried.kind == Kind.Drink)
                {
                    Hint = "F  ·  guardar para descargar el lote";
                    return;
                }
                if (Packed() > 0)
                {
                    if (Prompt("descargar las bebidas", .75f, dt))
                    {
                        for (int i = 0; i < 3; ++i)
                            if (drinks[i].state == State.Packed)
                                Transfer(drinks[i], State.OnStand, P + new Vector3(.24f * (i - 1), i == 2 ? .21f : .14f, -.6f));
                        g.Sound("zip");
                    }
                    return;
                }
                if (InPark(chair) && !openChair && Near(chair.body.position, 3.2f))
                {
                    if (!Prompt("desplegar la silla", .7f, dt)) return;
                    openChair = true;
                    seat.localRotation = Quaternion.identity;
                    Transfer(chair, State.OnStand, chair.stand);
                    g.Sound("click");
                    return;
                }
            }
            if (!carried && chair.Visible && Near(chair.body.position) && !chair.Upright && g.n.stage == 2)
            {
                if (Prompt("enderezar silla", .6f, dt)) Right(chair);
                return;
            }
            if (carried || !speaker.Visible || !Near(SpeakerPos, 2.45f)) return;
            if (!speaker.Upright)
            {
                if (Prompt("enderezar altavoz", .6f, dt)) Right(speaker);
            }
            else if (g.n.stage == 2 && InPark(speaker))
            {
                if (Prompt(Music ? "apagar música" : "encender música", 0, dt))
                {
                    Music = !Music;
                    g.Sound("switch");
                }
            }
            else if (Prompt("recoger altavoz", 0, dt)) Grab(speaker);
        }

        public static float AdvanceMusic(float progress, ref float pause, bool playing, float dt)
        {
            if (playing) { pause = 0; return Mathf.Min(180, progress + dt); }
            float previous = pause;
            pause += dt;
            return Mathf.Max(0, progress - Mathf.Max(0, pause - Mathf.Max(15, previous)));
        }

        void Mission(float dt)
        {
            int stage = g.n.stage;
            if (stage == 0)
            {
                bool close = Near(K, 6);
                if (atKebab && !close && !RunningOrder) g.Say("Pedido incompleto. Necesitas la bolsa K guardada y los dos vasos K.");
                atKebab = close;
                var bag = bags[targetOrder];
                Target = RunningOrder ? Table : Order(targetOrder);
                Goal = RunningOrder ? "Lleva el pedido a la mesa de las máquinas" :
                    bag.state == State.Packed ? "Encaja los dos vasos K en el portavasos" :
                    carried == bag ? "Guarda la bolsa K con F" : "Asia Kebab · recoge la bolsa K";
                return;
            }
            if (stage == 1)
            {
                if (Packed() == 3)
                {
                    Target = SpeakerPos;
                    Goal = "Recoge el altavoz de la mesa";
                    g.Complete();
                    return;
                }
                int side = jammed >= 0 ? jammed / 2 : drinks[0].state == State.Packed && drinks[1].state == State.Packed ? 1 : 0;
                Target = Station(side);
                if (jammed >= 0) Target += Vector3.right * (side == 0 ? -.66f : .66f);
                Goal = jammed >= 0 ? "Quita el atasco en el lateral naranja" : 
                    "Guarda dos latas y un agua  ·  " + Packed() + "/3";
                return;
            }
            if (stage == 3)
            {
                Target = Friday.Points[0];
                Goal = Bonus ? "Vuelve a la sede con el altavoz  ·  +40" : "Vuelve a la sede  ·  altavoz opcional +40";
                return;
            }
            Target = P;
            bool active = false;
            int onGround = AtParty();
            if (carried == speaker || carried == chair) Goal = "Lleva " + carried.title.ToLower() + " al círculo del parque";
            else if (!InPark(speaker)) { Target = SpeakerPos; Goal = "Recoge el altavoz"; }
            else if (Packed() > 0) Goal = "Descarga las bebidas en el círculo";
            else if (onGround < 3)
            {
                foreach (var drink in drinks)
                    if (!InPark(drink)) { Target = drink == carried ? P : drink.body.position; break; }
                Goal = "Recupera las bebidas  ·  " + onGround + "/3 en el círculo";
            }
            else if (!InPark(chair)) { Target = chair.body.position; Goal = "Devuelve la silla al círculo"; }
            else if (!openChair) { Target = chair.body.position; Goal = "Despliega la silla en el círculo"; }
            else if (!chair.Upright || !speaker.Upright) Goal = "Endereza la carga caída con R";
            else if (!Music) { Target = SpeakerPos; Goal = "Enciende la música del altavoz"; }
            else if (!Near(P, 20)) Goal = "Vuelve a menos de 20 m de la reunión";
            else { active = true; Goal = "Aguanta junto al estanque"; }
            Progress = AdvanceMusic(Progress, ref interrupted, active, dt);
            if (Progress > 0 || active)
            {
                string notice = active ? "" : interrupted >= 15 ? " · −1/s" : " · pausa " + Mathf.CeilToInt(15 - interrupted) + " s";
                Goal += "  ·  " + Mathf.FloorToInt(Progress) + "/180 s" + notice;
            }
            if (Progress < 180) return;
            Music = false;
            g.Complete();
        }

        public void Tick(float dt, bool acceptInput = true)
        {
            Hint = "";
            Hold01 = 0;
            impactCooldown -= dt;
            if (Near(K, 65)) spit.Rotate(0, 34 * dt, 0);
            pilot.gameObject.SetActive(Music);
            // Only loose items need terrain lookups. The park is over 40 m
            // below La Palla, so abs(y) would wrongly recover every drop there.
            groundInterval -= dt;
            if (groundInterval <= 0)
            {
                groundInterval = .25f;
                foreach (var p in items)
                {
                    if (p.state != State.Free) continue;
                    Vector3 at = p.body.position;
                    float above = at.y - Town.Ground(at);
                    if (above < -3.5f || above > 55 || float.IsNaN(above))
                    {
                        Transfer(p, State.Free, p.safe + Vector3.up * .08f);
                        g.Say("Objeto recuperado en el último suelo firme.");
                    }
                    else if (above >= .025f && above < 2f && p.body.linearVelocity.sqrMagnitude < .04f)
                        p.safe = at;
                }
            }
            var keys = Keyboard.current;
            var mouse = Mouse.current;
            bool ready = acceptInput && !g.busy && (keys != null || g.MobileTouchMode);
            bool holdingAction = (keys != null && keys.eKey.isPressed) || g.MobileActionHeld;
            if (!ready || !holdingAction || lastStage != g.n.stage)
            {
                latch = false;
                heldTime = 0;
            }
            lastStage = g.n.stage;
            if (ready)
            {
                if (keys != null && keys.digit1Key.wasPressedThisFrame) Selected = 0;
                if (keys != null && keys.digit2Key.wasPressedThisFrame) Selected = 1;
                if (keys != null && keys.digit3Key.wasPressedThisFrame) Selected = 2;
                var target = Aimed();
                if ((mouse != null && mouse.leftButton.wasPressedThisFrame) || g.MobileFireHeld && !g.MobileAimHeld)
                {
                    if (carried) Drop();
                    else Grab(target);
                }
                else if ((keys != null && keys.fKey.wasPressedThisFrame) || g.MobileKitDown) Inventory();
                else if (((keys != null && keys.rKey.wasPressedThisFrame) || g.MobileReloadDown) && (carried || target)) Right(carried ? carried : target);
                if (carried)
                {
                    if (mouse != null) reach = Mathf.Clamp(reach + Mathf.Clamp(mouse.scroll.ReadValue().y, -1, 1) * .09f, .76f, 1.8f);
                    if (RotateHeld)
                    {
                        var v = mouse != null ? mouse.delta.ReadValue() : g.MobileLook;
                        grip = Quaternion.Euler(-v.y * .36f, -v.x * .36f, 0) * grip;
                    }
                    Hint = carried.Storable ? "F  ·  guardar     Clic  ·  soltar" : "Clic  ·  soltar     R  ·  enderezar";
                }
                else if (target) Hint = "Clic  ·  coger " + target.title;
                if (g.n.stage == 0) ContextKansas(dt);
                else if (g.n.stage == 1) ContextMachine(dt);
                else ContextPark(dt);
            }
            if (Hold01 == 0) heldTime = 0;
            Mission(dt);
        }
    }
}
