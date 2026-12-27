using UnityEngine;
using UnityEngine.InputSystem;
using static TT.Studio;
using static UnityEngine.Mathf;

namespace TT
{
    // An isolated arcade encounter. The hit list contains only its three
    // generated opponents. Never resolve a target from the scene hierarchy.
    public sealed partial class Friday
    {
        sealed class Rival
        {
            public Walker model;
            public int hp=100;
            public float stun,fall,attack,swing;
            public Vector3 velocity;
        }
        sealed class Encounter
        {
            public readonly Rival[] group=new Rival[3];
            public WeaponView weapon;
            public WeaponMarks marks;
            public int hp=100,hits,gun,bag,ammo,reserve;
            public int[] clips=new int[5],stores=new int[5];
            public float delay,recoil,marker,reload,fade;
            public bool aim,graphic,online;
            public Vector3 rise,velocity;
            public int shots,impulseGun;
            public bool Done=>!online&&(hits==group.Length||hp==0);
        }
        Encounter encounter;

        public void StartEncounter(bool graphicEffects=false)
        {
            StartRun(2712,role,true,true);
            run.name="Combate · La Palla";
            var e=encounter=new Encounter{graphic=graphicEffects};
            toastTime=0;
            Arm(e);
            Give(e,1);Give(e,0);
            Scatter();
            for(int i=0;i<3;i++){
                var a=e.group[i]=new Rival{model=new Walker(run,i,true)};
                var root=a.model.root;
                for(int j=0;j<20;j++){
                    var direction=Quaternion.Euler(0,(i-1)*31+(j%2==0?1:-1)*j*7,0)*player.forward;
                    var point=player.position+direction*(7.3f+1.6f*i-.21f*j);
                    point.y=Town.Ground(point);
                    bool clear=!Physics.CheckCapsule(point+Vector3.up*.39f,point+Vector3.up*1.5f,.28f,1)
                        &&!Physics.Linecast(point+Vector3.up,player.position+Vector3.up,1);
                    for(int k=0;k<i;k++)clear&=(e.group[k].model.root.position-point).sqrMagnitude>2;
                    if(clear||j==19){root.SetPositionAndRotation(point,Quaternion.LookRotation(-direction));break;}
                }
            }
            pitch=2;TrackCamera();ShowWeapon(e);
        }

        Vector3 Grip()=>player.TransformPoint(-.04f,1.35f-Sin(pitch*Deg2Rad)*.36f,.577f-encounter.recoil*.09f);

        void ShowWeapon(Encounter e)
        {
            var c=cam.transform;
            bool outside=third&&avatar.root.gameObject.activeSelf;
            e.weapon.Select(e.gun);
            e.weapon.SetOptic(!outside&&ThroughGlass>.17f);
            Vector3 pose;
            Quaternion rot;
            if(outside){
                pose=Grip()+player.rotation*new Vector3(.169f,.016f,-.087f);
                rot=Quaternion.LookRotation(c.position+c.forward*12-pose);
            }else{
                float align=SmoothStep(0,1,focusWeight);
                float y=e.gun==3?-.19f:e.gun==4?-.176f:-.139f;
                Vector3 free=new Vector3(-.165f,y,.406f);
                if(sway)free+=new Vector3(.0036f*Sin(.5f*gait),.006f*Sin(gait),0);
                Vector3 held=Vector3.Lerp(free,e.weapon.SightPosition,align);
                held.z-=Lerp(.041f,.018f,align)*e.recoil;
                pose=c.TransformPoint(held);
                rot=c.rotation*Quaternion.Slerp(Quaternion.LookRotation(Vector3.forward*12-free),
                    Quaternion.identity,align);
            }
            e.weapon.Pose(pose,rot,e.recoil,e.reload,flash&&e.recoil>.59f,!outside,e.aim);
        }
        // Per-weapon peak angles in degrees and angular spring rates. The
        // closed form survives low frame rates and compound bursts without
        // integrating any changes into the player's look input.
        static readonly float[] climb={.67f,3.8f,1.53f,3.13f,1.24f};
        static readonly float[] spring={25,13,22,12,20};
        static void Shoulder(Encounter e)
        {
            int id=e.impulseGun=e.gun;
            float side=Sin(++e.shots*2.39f+.67f*id);
            float strength=climb[id]*spring[id]*2.71828f;
            e.velocity+=strength*new Vector3(-1,.19f*side+.035f,.235f*side);
        }
        void RecoverAim(float dt)
        {
            var e=encounter;
            if(e==null)return;
            if(!sway||e.hp<=0||endOfWaves){e.velocity=e.rise=Vector3.zero;return;}
            if(e.velocity.sqrMagnitude+e.rise.sqrMagnitude<.000001f)return;
            float k=spring[e.impulseGun],damp=Exp(-k*dt);
            Vector3 step=(e.velocity+e.rise*k)*dt;
            e.rise=(e.rise+step)*damp;
            e.velocity=(e.velocity-k*step)*damp;
        }

        void CombatTick(float elapsed)
        {
            var e=encounter;
            float dt=Min(.12f,elapsed);
            TickMedkitAnimation(dt);
            if(e.online&&e.hp<=0){avatar.root.gameObject.SetActive(false);e.weapon.root.gameObject.SetActive(false);return;}
            var mouse=Mouse.current;
            e.recoil=Max(0,e.recoil-dt*7); e.delay-=dt;e.marker-=dt;
            if(!e.Done){
                Requisition(e);
                WeaponWheelInput(e,dt);
                if(e.reload<=0){
                    // La rueda radial ya procesa las teclas 1–5 y envía el
                    // cambio de arma. Mantener aquí otra ruta duplicaría la
                    // orden en salas online mientras llega el snapshot.
                    int next=-1;
                    if(Down(Key.G)){
                        int d=mouse!=null&&mouse.scroll.ReadValue().y<0?4:1;
                        next=e.gun;
                        for(int j=0;j<5;j++){next=(next+d)%5;if((e.bag&(1<<next))!=0)break;}
                    }
                    if(next>=0&&next!=e.gun){
                        if((e.bag&(1<<next))==0)Say("Busca "+WeaponView.Name(next)+" en el radar");
                        else{
                            if(e.online)SendOrder("equip",next);else Equip(e,next);
                            Sound("switch");e.delay=.23f;
                        }
                    }
                }
                if(e.reload>0){
                    if(!e.online){
                        e.reload=Max(0,e.reload-dt/LoadSeconds[e.gun]);
                        if(e.reload<=0){
                            int n=Min(e.reserve,ClipSize[e.gun]-e.ammo);
                            e.stores[e.gun]-=n;e.clips[e.gun]+=n;Equip(e,e.gun);Sound("switch");
                        }
                    }
                }else if(e.reserve>0&&(e.ammo==0||Down(Key.R)&&e.ammo<ClipSize[e.gun])){
                    if(e.online)SendOrder("reload");
                    e.reload=1;Sound("zip");
                }else if((MobileFireHeld || mouse!=null&&mouse.leftButton.isPressed) &&
                    (mouse==null || !OnInvite(mouse.position.ReadValue())) && e.delay<=0){
                    if(e.ammo==0){Say("Sin munición · Busca las cajas ámbar");e.delay=.48f;Sound("click");}
                    else{
                        e.ammo--;e.clips[e.gun]=e.ammo;
                        e.recoil=1;e.delay=Cadence[e.gun];
                        if(sway)Shoulder(e);
                        audioKit?.ShotSound(e.gun,player.position,true);Noise(player.position,45);
                        ShowWeapon(e);
                        var ray=new Ray(cam.transform.position,cam.transform.forward);
                        if(e.online)FireAcrossRoom(ray);else Strike(ray,e.gun==1||e.gun==3);
                    }
                }
            }else if(Down(Key.Enter)||Down(Key.NumpadEnter)){StartEncounter(e.graphic);return;}
            if(!e.online)foreach(var a in e.group)RivalStep(a,dt);
            ShowWeapon(e);
            if(e.Done)e.fade=Min(1,e.fade+dt*1.7f);
        }

        WeaponMarks EffectsFor(Encounter e)
        {
            if(!e.marks)e.marks=WeaponMarks.Create(run,cam);
            return e.marks;
        }

        // All of this runs after the original ray has selected its distance.
        // Never feed a visual trim into the server packet or offline damage.
        void SurfaceShot(Ray ray,float range,RaycastHit hit)
        {
            var e=encounter;
            if(e==null||!e.weapon.root)return;
            var effects=EffectsFor(e);
            Vector3 end=ray.GetPoint(range);
            Vector3 chest=player.position+Vector3.up*1.48f;
            Vector3 from=e.weapon.Muzzle;
            if((from-chest).sqrMagnitude>4||ThroughGlass>.17f)from=chest+ray.direction*.56f;
            bool surface=hit.collider&&Abs(hit.distance-range)<.004f;
            Vector3 line=end-chest;
            if(line.sqrMagnitude>.16f&&Physics.Raycast(chest,line.normalized,out var wall,
               line.magnitude-.014f,257,QueryTriggerInteraction.Ignore)){
                hit=wall;end=wall.point;surface=true;
            }
            if(Vector3.Dot(end-from,ray.direction)<0)from=chest;
            effects.Launch(e.gun,from,ray.direction,end,true,flash,ThroughGlass>.17f);
            if(surface)WorldContact(effects,hit,ray.direction,e.gun);
        }

        void WorldContact(WeaponMarks effects,RaycastHit hit,Vector3 direction,int id)
        {
            int type=WeaponMarks.Surface(hit.collider);
            effects.Impact(hit,direction,id,type,flash);
            if((hit.point-player.position).sqrMagnitude<53*53)
                audioKit?.ImpactSound(type,hit.point,id==1||id==3?1.31f:id==2?.82f:1);
        }

        void TargetImpact(Vector3 point,Vector3 direction,int gun,bool infected)
        {
            float sq=(point-player.position).sqrMagnitude;
            if(sq>95*95)return;
            EffectsFor(encounter).Contact(point,direction,gun,infected);
            if(sq<24*24)audioKit?.ImpactSound(5,point,.49f);
        }

        // Match HP deltas to an acknowledged shot. The snapshots identify the
        // hit but do not carry a surface point. Estimate it on the visible rig.
        void ConfirmContacts(RoomPacket p,NetState me)
        {
            if(p.Over||endOfWaves||encounter==null||!player)return;
            if(me.Life!=myState.Life)encounter.rise=encounter.velocity=Vector3.zero;
            if(!coOp){
                foreach(var a in p.Players){
                    if(!opponents.TryGetValue(a.Id,out var o)||o.state==null||
                        a.Life!=o.state.Life||a.HP>=o.state.HP)continue;
                    foreach(var shooter in p.Players)if(shooter.Id==a.Last){
                        PlaceContact(shooter,o.pivot.position,false);break;
                    }
                }
                return;
            }
            if(p.Zombies==null&&p.Break<=0)return;
            foreach(var pair in swarm){
                var z=pair.Value;
                if(z.falling||z.last==null||z.last.Spawn<.999f)continue;
                ZombieState current=null;
                if(p.Zombies!=null)foreach(var a in p.Zombies)if(a.Id==pair.Key){current=a;break;}
                if(current!=null&&current.HP>=z.last.HP)continue;
                NetState winner=null;
                float best=float.MaxValue;
                foreach(var shooter in p.Players){
                    var last=shooter.Id==me.Id?myState:
                        opponents.TryGetValue(shooter.Id,out var other)?other.state:null;
                    if(last==null||shooter.Hit<=last.Hit||current==null&&shooter.Score<=last.Score)continue;
                    var aim=new Vector3(shooter.DX,shooter.DY,shooter.DZ).normalized;
                    var diff=z.last.Pos-shooter.Position-Vector3.up*.39f;
                    float score=(diff-aim*Max(0,Vector3.Dot(diff,aim))).sqrMagnitude;
                    if(score<best){best=score;winner=shooter;}
                }
                if(winner!=null)PlaceContact(winner,z.body.root.position,true);
            }
        }

        void PlaceContact(NetState shooter,Vector3 foot,bool infected)
        {
            var origin=shooter.Position+Vector3.up*1.48f;
            var diff=foot+Vector3.up*1.12f-origin;
            var dir=new Vector3(shooter.DX,shooter.DY,shooter.DZ);
            if(dir.sqrMagnitude<.01f)dir=diff;
            dir.Normalize();
            var point=origin+dir*Max(0,Vector3.Dot(diff,dir));
            float height=Clamp(point.y-foot.y,.22f,1.67f);
            var side=Vector3.Cross(Vector3.up,dir).normalized;
            float width=height>1.49f?.092f:.155f;
            var spot=foot+Vector3.up*height+side*Clamp(Vector3.Dot(point-foot,side),-width,width);
            TargetImpact(spot-dir*(width+.063f),dir,Clamp(shooter.Gun,0,4),infected);
        }

        void RemoteShot(NetState actor)
        {
            if(encounter==null||!player||endOfWaves)return;
            int id=Clamp(actor.Gun,0,4);
            var p=actor.Position+Vector3.up*1.48f;
            float distance=(p-player.position).sqrMagnitude;
            if(distance>170*170)return;
            if(distance<80*80)audioKit?.ShotSound(id,p,false);
            var direction=new Vector3(actor.DX,actor.DY,actor.DZ);
            if(direction.sqrMagnitude<.01f)direction=Quaternion.Euler(actor.Pitch,actor.Yaw,0)*Vector3.forward;
            else direction.Normalize();
            var effects=EffectsFor(encounter);
            Ray ray=new Ray(p,direction);
            float length=Ranges[id];
            bool solid=Physics.Raycast(ray,out var wall,length,257,QueryTriggerInteraction.Ignore);
            if(solid)length=wall.distance;
            if(coOp)length=HordeRange(ray,length);
            else{
                // Avatars are render meshes without colliders. Cut off the
                // cosmetic streak in front of one, including the local body.
                void StopAt(Vector3 foot){
                    Vector3 delta=foot-p;
                    float t=Vector3.Dot(delta+Vector3.up,direction);
                    if(t<0||t>=length)return;
                    var separation=t*direction-delta;
                    separation.y-=Clamp(separation.y,.19f,1.66f);
                    if(separation.sqrMagnitude<.128f)length=t;
                }
                StopAt(player.position);
                foreach(var other in opponents.Values)
                    if(other.state!=null&&other.state.Id!=actor.Id&&other.state.HP>0)StopAt(other.state.Position);
            }
            var muzzle=p+direction*Min(.78f,length*.84f)+Vector3.Cross(Vector3.up,direction)*.115f;
            effects.Launch(id,muzzle,direction,ray.GetPoint(length),false,flash,false);
            if(solid&&Abs(length-wall.distance)<.003f&&(wall.point-player.position).sqrMagnitude<58*58)
                WorldContact(effects,wall,direction,id);
        }

        void RivalStep(Rival a,float dt)
        {
            var t=a.model.root;
            if(a.hp<=0){
                a.fall=Min(1,a.fall+dt*1.75f);
                a.model.Animate(dt,Vector3.zero,0,0,SmoothStep(0,1,a.fall));
                return;
            }
            a.stun=Max(0,a.stun-3*dt);
            if(encounter.Done){a.model.Animate(dt,Vector3.zero);return;}
            Vector3 diff=player.position-t.position;diff.y=0;
            Vector3 heading=diff.normalized;
            if(heading.sqrMagnitude>.1f)t.rotation=Quaternion.RotateTowards(t.rotation,Quaternion.LookRotation(heading),dt*250);
            var up=Vector3.up;
            a.attack-=dt;
            if(diff.magnitude<1.38f&&a.attack<=0&&a.stun<=0&&Abs(t.position.y-player.position.y)<1){
                a.attack=1.66f;a.swing=.62f;
            }
            if(a.swing>0){
                a.swing-=dt;
                if(a.swing<=.29f&&a.swing+dt>.29f&&a.stun<=0&&diff.magnitude<1.72f&&
                   !Physics.Linecast(t.position+up,player.position+up,1)&&invTimer<=0){
                    encounter.hp=Max(0,encounter.hp-16);invTimer=.52f;Sound("hit");
                }
            }
            Vector3 target=Vector3.zero;
            if(diff.magnitude>1.08f&&a.swing<=0&&a.stun<.32f){
                target=heading;
                foreach(var other in encounter.group)if(a!=other&&other.hp>0){
                    var sep=t.position-other.model.root.position;sep.y=0;
                    target+=sep.normalized*Clamp01(1-sep.magnitude/1.04f)*1.6f;
                }
                target.Normalize();
                if(Physics.SphereCast(t.position+up*.84f,.30f,target,out var wall,.89f,1)){
                    var side=Vector3.Cross(up,wall.normal);
                    target=side*(Vector3.Dot(side,target)<0?-1:1);
                }
                target*=1.53f+.2f*a.model.style;
            }
            a.velocity=Vector3.MoveTowards(a.velocity,target,dt*11);
            var next=t.position+a.velocity*dt;
            next.y=Town.Ground(next);
            if(Abs(next.y-t.position.y)<.38f&&!Physics.CheckCapsule(next+up*.43f,next+up*1.43f,.265f,1))
                t.position=next;
            else a.velocity=Vector3.zero;
            a.model.Animate(dt,a.velocity,Sin(PI*Clamp01(a.swing/.62f)),a.stun);
        }

        // Test the skull, thorax, hips and both articulated segments on each
        // limb. The nearest wall or ground surface truncates the camera ray.
        void Strike(Ray ray,bool heavy)
        {
            var e=encounter;
            float range=Ranges[e.gun];
            if(Physics.Raycast(ray,out var block,range,257,QueryTriggerInteraction.Ignore))range=block.distance;
            Rival victim=null;
            int region=-1;
            foreach(var a in e.group){
                if(a.hp<=0)continue;
                void Check(Vector3 centre,float radius,int part){
                    var v=centre-ray.origin;
                    float t=Vector3.Dot(v,ray.direction);
                    float d=radius*radius-(v-ray.direction*t).sqrMagnitude;
                    if(t<=0||d<0)return;
                    float entry=t-Sqrt(d);
                    if(entry>=range)return;
                    range=entry;victim=a;region=part;
                }
                var head=a.model.Part(0);
                if(head)Check(head.position,.174f,0);
                for(int j=0;j<4;j++)Check(a.model.root.TransformPoint(0,.91f+j*.14f,0),.204f,-1);
                for(int j=1;j<=4;j++){
                    var limb=a.model.Part(j);
                    if(!limb)continue;
                    for(int k=0;k<2;k++){
                        if(limb.childCount==0)break;
                        var end=limb.GetChild(0);
                        for(int sample=0;sample<4;sample++)Check(Vector3.Lerp(limb.position,end.position,sample*.25f),j<3?.085f:.098f,j);
                        limb=end;
                    }
                }
            }
            SurfaceShot(ray,range,block);
            if(victim==null)return;
            var point=ray.GetPoint(range);
            if(Physics.Linecast(player.position+Vector3.up*1.46f,point,257,QueryTriggerInteraction.Ignore))return;
            e.marker=.18f;
            victim.hp-=heavy?105:Damage[e.gun]*(region==0?2:1);
            victim.stun=1;victim.swing=0;
            TargetImpact(point,ray.direction,e.gun,false);
            if(victim.hp>0)return;
            e.hits++;Sound("hit");
            if(!e.graphic)return;
            int cut=region>=0?region:(Vector3.Dot(point-victim.model.root.position,victim.model.root.right)<0?1:2);
            var part=victim.model.Detach(cut);
            if(!part)return;
            part.SetParent(run,true);
            var ball=part.gameObject.AddComponent<SphereCollider>();ball.radius=cut==0?.147f:.126f;
            ball.center=cut==0?Vector3.zero:Vector3.down*(cut<3?.31f:.433f);
            part.gameObject.layer=2;
            var rb=part.gameObject.AddComponent<Rigidbody>();
            rb.linearVelocity=ray.direction*3.1f+Vector3.up*2.7f;
            rb.angularVelocity=ray.direction*6+Vector3.right*8;
            rb.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
            Shape(part,"6D1625",0,0,0,.128f,.075f,.123f,1);
            for(int i=0;i<12;i++){
                var drop=Shape(run,i%3==0?"551020":"912631",0,0,0,.026f,.017f,.048f,1);
                drop.position=point;drop.gameObject.layer=2;
                var body=drop.gameObject.AddComponent<Rigidbody>();
                body.linearVelocity=ray.direction*.93f+new Vector3(Sin(i*7),.6f+.28f*(i%6),Cos(i*7))*1.36f;
                Destroy(drop.gameObject,.37f+.031f*i);
            }
            var p=victim.model.root.position;p.y=Town.Ground(p)+.015f;
            Shape(run,"4E1320",p.x,p.y,p.z,.68f,.012f,.63f,1);
        }

        void CombatHUD()
        {
            var e=encounter;
            DrawWeaponWheel();
            if(flash&&invTimer>0)Box(0,0,1280,720,Alpha(Red,.26f*invTimer));
            Box(38,34,274,74,Alpha(Ink,.83f));
            Text(55,43,235,26,e.online?"SALA 0"+roomNumber+"    /    "+e.hits+" BAJAS":"LA PALLA     /     "+e.hits+" DE 3",17,Ivory);
            Box(55,80,224,5,Slate);Box(55,80,e.hp*2.24f,5,e.hp<=32?Red:Mint);
            Loadout(e);
            if(e.online)RoomHUD(e);
            if(endOfWaves)return;
            if(e.online&&e.hp<=0)return;
            if(toastTime>0){Box(339,37,602,38,Alpha(Ink,.66f));Center(345,41,590,28,toast,16,Ivory);}
            if(e.Done){
                Box(365,270,550,180,Alpha(Ink,.92f*e.fade));
                Center(380,295,520,62,e.hp==0?"Has caído":"Plaza despejada",38,Peach);
                Center(380,375,520,35,"Intro   Reintentar       Esc   Menú de pausa",17,White);return;
            }
            if(!e.online)foreach(var a in e.group){
                if(a.hp<=0)continue;
                var p=a.model.root.position+Vector3.up*(a.model.height+.19f);
                var screen=PosicionHUD(p);
                if(screen.z<.1f||Physics.Linecast(cam.transform.position,p,257))continue;
                float x=(screen.x-.5f)*Max(1280,720*cam.aspect)+640;
                float y=(.5f-screen.y)*Max(720,1280/cam.aspect)+360;
                Box(x-21,y,42,4,Ink);Box(x-21,y,42*a.hp*.01f,4,Red);
            }
            WeaponReticle(e);
        }
    }
}
