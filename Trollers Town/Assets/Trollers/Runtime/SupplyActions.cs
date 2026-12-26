using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using static TT.Studio;

namespace TT
{
    public sealed partial class Friday
    {
        const int LooseLimit = 100;
        sealed class SupplyBody
        {
            public Provision item;
            public Transform root;
            public MeshFilter model;
            public BoxCollider box;
            public Rigidbody body;
            public Vector3 safe, previous;
            public float age;
            public int actor;
            public bool thrown, struck, landed, broken, parked;
        }
        readonly List<SupplyBody> bottles = new List<SupplyBody>(LooseLimit + 1);
        readonly struct DistantItem
        {
            public readonly Provision item;
            public readonly Vector3 position;
            public readonly Quaternion rotation;
            public DistantItem(SupplyBody b){item=b.item;position=b.safe;rotation=b.body.rotation;}
        }
        readonly List<DistantItem> distant=new List<DistantItem>(LooseLimit);
        SupplyModels models;
        SupplyBody inHand, pointed;
        float portionTime, groundCheck;
        bool eating, useFire;
        public Provision HeldSupply => inHand?.item;

        SupplyBody GetBody(Provision item)
        {
            SupplyBody obj = null;
            foreach (var b in bottles) if (b.item == null) { obj = b; break; }
            if (obj == null)
            {
                models ??= new SupplyModels();
                var root = Group(run, "Provisión");
                var visual = Group(root, "Producto");
                var renderer = visual.gameObject.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = models.material;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                obj = new SupplyBody {root=root, model=visual.gameObject.AddComponent<MeshFilter>(),
                    box=root.gameObject.AddComponent<BoxCollider>(), body=root.gameObject.AddComponent<Rigidbody>()};
                obj.body.isKinematic = true;
                obj.body.mass = .22f;
                obj.body.maxAngularVelocity = 6;
                var tracked=obj;
                root.gameObject.AddComponent<SupplyImpact>().hit=c=>Impact(tracked,c);
                bottles.Add(obj);
            }
            obj.parked=false;
            obj.item = item;
            obj.root.gameObject.SetActive(true);
            UpdateModel(obj);
            return obj;
        }

        void UpdateModel(SupplyBody obj)
        {
            var item = obj.item;
            Mesh mesh = models.Get(item);
            obj.model.sharedMesh = mesh;
            Vector3 scale = Vector3.one;
            if (!item.recipe.drink && !item.Empty)
                scale.x = .55f + .45f * item.Left / item.recipe.servings;
            obj.model.transform.localScale = scale;
            var size = Vector3.Scale(mesh.bounds.size, scale);
            obj.box.size = Vector3.Max(size, Vector3.one * .055f);
            obj.box.center = Vector3.Scale(mesh.bounds.center, scale);
        }
        void EndPortion()
        {
            if (!eating) return;
            eating = busy = false;
            portionTime = serviceTime = 0;
            service = prompt = "";
        }
        void StowSupply()
        {
            charge=0;
            EndPortion();
            if (inHand == null) return;
            inHand.root.gameObject.SetActive(false);
            inHand.item = null;
            inHand = null;
            prompt = "";
        }
        void Equip(Provision item, SupplyBody picked = null)
        {
            StowSupply();
            Street.Recover(item);
            inHand = picked ?? GetBody(item);
            inHand.parked=false;
            inHand.body.collisionDetectionMode = CollisionDetectionMode.Discrete;
            inHand.body.isKinematic = true;
            inHand.box.enabled = false;
            PositionSupply();
            Sound("zip");
        }
        void DropHeld(float power=0)
        {
            charge=0;
            EndPortion();
            int loose=distant.Count, active=0;
            foreach(var b in bottles)
                if(b!=inHand && b.item!=null){loose++;if(!b.parked)active++;}
            if(loose>=LooseLimit || active>=12)
            {
                Say(loose>=LooseLimit?"Recoge algo del suelo antes de soltar más.":"Espera a que caiga otro objeto.");
                return;
            }
            var p=player.position+Vector3.up*1.08f;
            var eye=cam.transform;
            Vector3 dir=power>0?(eye.position+eye.forward*12-p).normalized:player.forward;
            if(Physics.SphereCast(p,.16f,dir,out _,.62f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
            {
                Say("Necesitas espacio delante para soltarlo.");
                return;
            }
            if(!n.DropSupply(inHand.item))return;
            var obj=inHand;
            obj.actor=n.actor;
            obj.thrown=power>0;
            obj.age=0;
            obj.landed=obj.broken=obj.struck=false;
            obj.safe=obj.previous=p+dir*.62f;
            obj.body.position=obj.safe;
            obj.body.rotation=player.rotation;
            obj.box.sharedMaterial=obj.item.Material==Packaging.Can?canBounce:null;
            obj.box.enabled=true;
            Physics.IgnoreCollision(obj.box,motor,true);
            obj.body.isKinematic=false;
            obj.body.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;
            float fatigue=Mathf.Clamp01(1-n.energy/100f);
            float error=(fatigue*3+n.Impairment*9)*Mathf.Sin(effectClock*7);
            float speed=(5+power*11)*(1-.32f*fatigue);
            if(obj.item.Waste && obj.item.Material is Packaging.Paper or Packaging.Bag or Packaging.Cardboard)speed*=.56f;
            obj.body.linearVelocity=obj.thrown?Quaternion.Euler(error*.4f,error,0)*dir*speed+Vector3.up*1.3f:dir*1.2f;
            obj.body.angularVelocity=player.right*(2+power*5);
            inHand=null;
            prompt="";
            Sound("zip");
        }

        void ScanSupplies(float dt)
        {
            pointed = null;
            Street.Tick(dt);
            if(phone || n.Incapacitated)charge=0;
            FindBin();
            if (bottles.Count == 0) return;
            groundCheck -= dt;
            bool check = groundCheck <= 0;
            if (check)
            {
                groundCheck=.3f;
                for(int i=distant.Count-1;i>=0;i--)
                {
                    var saved=distant[i];
                    if((saved.position-player.position).sqrMagnitude>26*26)continue;
                    var obj=GetBody(saved.item);
                    obj.body.collisionDetectionMode=CollisionDetectionMode.Discrete;
                    obj.body.isKinematic=true;
                    obj.box.enabled=false;
                    obj.parked=obj.landed=true;
                    obj.broken=false;
                    obj.safe=saved.position;
                    obj.root.SetPositionAndRotation(saved.position,saved.rotation);
                    distant.RemoveAt(i);
                }
            }
            float best = .58f;
            var eye = cam.transform;
            foreach (var obj in bottles)
            {
                if (obj == inHand || obj.item == null) continue;
                if(obj.broken){obj.root.gameObject.SetActive(false);obj.item=null;continue;}
                Vector3 p = obj.parked?obj.safe:obj.body.position;
                obj.age+=dt;
                if(!obj.parked && obj.landed && !obj.item.Empty && obj.item.Material==Packaging.Cup &&
                    (obj.body.rotation*Vector3.up).y<.56f)Spill(obj,p);
                float distance = (p - player.position).sqrMagnitude;
                if (check)
                {
                    if(!obj.parked && p.y < Town.Ground(p) - 1.5f)
                    {
                        obj.body.position = obj.safe;
                        obj.body.linearVelocity = Vector3.zero;
                        continue;
                    }
                    if(!obj.parked && obj.landed && (obj.body.IsSleeping() || obj.age>5 && obj.body.linearVelocity.sqrMagnitude<.25f))
                    {
                        obj.safe=p;
                        obj.parked=true;
                        obj.box.enabled=false;
                        obj.body.collisionDetectionMode=CollisionDetectionMode.Discrete;
                        obj.body.isKinematic=true;
                    }
                    if(obj.parked && distance>900)
                    {
                        distant.Add(new DistantItem(obj));
                        obj.root.gameObject.SetActive(false);
                        obj.item=null;
                        continue;
                    }
                }
                if (distance > 2.45f*2.45f || inHand != null || cargo.Loaded || !Focus(p,2.4f)) continue;
                float aim = Vector3.Cross(p-eye.position,eye.forward).magnitude;
                if(distance<1.6f*1.6f)aim*=.35f;
                if (aim > best) continue;
                Vector3 origin = player.position + Vector3.up * 1.38f;
                if (Physics.Linecast(origin,p,out var hit,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                    && hit.collider != obj.box) continue;
                best = aim;
                pointed = obj;
            }
        }

        float Lift => eating ? Mathf.Sin(Mathf.PI * Mathf.Clamp01(portionTime / PortionDuration)) : 0;
        float PortionDuration => HeldSupply.recipe.id == Product.Water ? 2f : HeldSupply.recipe.drink ? .9f : 2f/3;
        Vector3 SupplyTarget => player.TransformPoint(Vector3.Lerp(new Vector3(-.12f,1.14f,.47f),
            new Vector3(-.06f,1.49f,.31f),Lift));

        void PositionSupply()
        {
            float lift = Lift;
            var eye = cam.transform;
            var pos = third ? SupplyTarget : eye.TransformPoint(Vector3.Lerp(new Vector3(-.21f,-.19f,.46f),
                new Vector3(-.09f,-.115f,.245f), lift));
            var rotation = (third ? player.rotation : eye.rotation) *
                Quaternion.Euler(HeldSupply.recipe.drink ? -48*lift : -12*lift, 7, -9+lift*9);
            inHand.root.SetPositionAndRotation(pos, rotation);
        }

        // Una ración se descuenta solo al terminar el gesto. Una pulsación nunca abre otro envase.
        bool SupplyInput(float dt, bool moving)
        {
            bool click = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
            if (!MobileFireHeld) useFire = false;
            if (useFire) return true;
            if (cargo.Loaded)
            {
                if (Down(Key.C) || Down(Key.Q)) Say("Guarda o suelta primero lo que llevas en la mano.");
                return false;
            }
            if(inHand!=null && (charge>0 || click || mobilePickDown))
            {
                EndPortion();
                if(MobileFireHeld || Mouse.current!=null && Mouse.current.leftButton.isPressed)
                {
                    charge=Mathf.Min(1.25f,charge+dt);
                    prompt="Suelta para lanzar   /   F para guardar";
                    if(Down(Key.F))StowSupply();
                    PositionSupply();
                }
                else DropHeld(Power);
                return true;
            }
            if(inHand!=null && nearest && Down(Key.E))
            {
                if(!nearest.Accepts(HeldSupply))Say(nearest.Hint);
                else if(n.DropSupply(HeldSupply))
                {
                    Street.Disposed++;StowSupply();Sound("zip");Say("Envase depositado.");
                }
                return true;
            }
            if ((click || mobilePickDown) && pointed != null)
            {
                useFire = MobileFireHeld;
                if (n.RecoverSupply(pointed.item)) Equip(pointed.item,pointed);
                else Say("Sin espacio o ya tienes cantimplora.");
                pointed = null;
                return true;
            }
            if (inHand != null && Down(Key.F))
            {
                StowSupply(); Sound("zip"); return true;
            }
            if (Down(Key.E) || Down(Key.B) || Down(Key.H) || Down(Key.G))
            {
                StowSupply(); return false;
            }
            bool sip = Down(Key.Q), bite = Down(Key.C);
            if ((sip || bite) && !moving)
            {
                if (inHand == null || HeldSupply.Empty || HeldSupply.recipe.drink != sip)
                {
                    var next = n.QuickSupply(sip);
                    if (next == null)
                    {
                        Say(sip ? "Rellena agua o elige una bebida en Provisiones." : "Sin comida. Hay cena gratis en la sede.");
                        return false;
                    }
                    Equip(next);
                }
                eating = true;
                portionTime = 0;
            }
            if (inHand == null) return false;
            var item = HeldSupply;
            bool drink = item.recipe.drink;
            if (eating && (moving || !Held(drink ? Key.Q : Key.C))) EndPortion();
            busy = eating;
            if (eating)
            {
                portionTime += dt;
                serviceTime = portionTime / PortionDuration;
                if (serviceTime >= 1)
                {
                    portionTime -= PortionDuration;
                    if (n.Consume(item))
                    {
                        if(item.Waste)Street.Generated++;
                        Sound(drink ? "water" : "bite");
                        UpdateModel(inHand);
                    }
                    if (item.Empty) EndPortion();
                }
            }
            else serviceTime = 0;
            service = eating ? (drink ? "Beber" : "Comer") : "";
            prompt = nearest && item.Waste ? (nearest.Accepts(item) ? (MobileTouchMode?"USA":"E")+"   ·   Depositar residuo" : nearest.Hint) : eating ? item.UsingHint : MobileTouchMode ? item.TouchHint : item.CarryHint;
            PositionSupply();
            return true;
        }
    }
}
