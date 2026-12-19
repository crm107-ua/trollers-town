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
            public Transform item,longBarrel,shortBarrel,spark;
            public int hp=100,hits,ammo=8;
            public float delay,recoil,marker,reload,fade;
            public bool aim,heavy,graphic;
            public bool Done=>hits==group.Length||hp==0;
        }
        Encounter encounter;

        public void StartEncounter(bool graphicEffects=false)
        {
            StartRun(2712,role,true,true);
            run.name="Combate · La Palla";
            var e=encounter=new Encounter{graphic=graphicEffects};
            toastTime=0;
            e.item=Group(run,"Pulso");
            Shape(e.item,"2F363D",0,0,0,.082f,.108f,.355f);
            Shape(e.item,"13171E",0,-.116f,-.062f,.068f,.15f,.091f).localRotation=Quaternion.Euler(-14,0,0);
            Shape(e.item,"16191F",0,.021f,-.21f,.065f,.068f,.111f);
            Shape(e.item,"453829",0,.013f,-.309f,.082f,.106f,.129f);
            Shape(e.item,"A86C3C",0,.048f,.025f,.09f,.033f,.268f);
            Shape(e.item,"88FED8",0,.073f,-.03f,.016f,.017f,.025f,0,true);
            for(int i=0;i<5;i++)Shape(e.item,"161D27",0,.01f,.018f*i,.091f,.081f,.01f);
            e.longBarrel=Group(e.item,"Martillo");
            e.shortBarrel=Group(e.item,"Ráfaga");
            for(int i=-1;i<=1;i+=2)
                Shape(e.longBarrel,"4C545C",.028f*i,0,.293f,.052f,.291f,.052f,2).localRotation=Quaternion.Euler(90,0,0);
            Shape(e.longBarrel,"945734",0,-.048f,.23f,.096f,.044f,.19f);
            Shape(e.shortBarrel,"1B2229",0,0,.218f,.064f,.19f,.064f,2).localRotation=Quaternion.Euler(90,0,0);
            Shape(e.shortBarrel,"268088",0,0,.258f,.068f,.018f,.068f,2).localRotation=Quaternion.Euler(90,0,0);
            e.spark=Shape(e.item,"FFD98A",0,0,.415f,.089f,.089f,.25f,1,true);
            e.spark.gameObject.SetActive(false);
            e.longBarrel.gameObject.SetActive(false);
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
            var kind=third&&avatar.root.gameObject.activeSelf;
            var pose=kind?Grip()+player.rotation*new Vector3(.169f,.016f,-.087f)
                :c.TransformPoint(e.aim?.057f:.165f,-.139f+.007f*Sin(gait),.406f-.041f*e.recoil);
            var rot=Quaternion.LookRotation(c.position+c.forward*12-pose);
            e.item.SetPositionAndRotation(pose,rot*Quaternion.Euler(-6*e.recoil+19*e.reload,0,-34*e.reload));
            e.spark.gameObject.SetActive(flash&&e.recoil>.59f);
        }
        void CombatTick(float elapsed)
        {
            var e=encounter;
            float dt=Min(.12f,elapsed);
            var mouse=Mouse.current;
            e.recoil=Max(0,e.recoil-dt*7); e.delay-=dt;e.marker-=dt;
            e.aim=mouse!=null&&mouse.rightButton.isPressed;
            if(!e.Done){
                if(Down(Key.G)||Down(Key.Digit4)||Down(Key.Digit5)){
                    e.heavy=Down(Key.G)?!e.heavy:Down(Key.Digit5);
                    e.longBarrel.gameObject.SetActive(e.heavy); e.shortBarrel.gameObject.SetActive(!e.heavy);
                    Sound("switch");
                }
                if(e.reload>0){
                    e.reload=Max(0,e.reload-dt);
                    if(e.reload<=0){e.ammo=8;Sound("switch");}
                }else if(e.ammo<(e.heavy?2:1)||(Down(Key.R)&&e.ammo<8)){
                    e.reload=1.28f;Sound("zip");
                }else if(mouse!=null&&mouse.leftButton.isPressed&&e.delay<=0){
                    e.ammo-=e.heavy?2:1;e.recoil=1;e.delay=e.heavy?.76f:.205f;
                    Sound("pulse");Noise(player.position,45);
                    var ray=new Ray(cam.transform.position,cam.transform.forward);
                    Strike(ray,e.heavy);
                }
            }else if(Down(Key.Enter)||Down(Key.NumpadEnter)){StartEncounter(e.graphic);return;}
            foreach(var a in e.group)RivalStep(a,dt);
            ShowWeapon(e);
            if(e.Done)e.fade=Min(1,e.fade+dt*1.7f);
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
            float range=heavy?23:68;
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
            if(victim==null)return;
            var point=ray.GetPoint(range);
            if(Physics.Linecast(player.position+Vector3.up*1.46f,point,257,QueryTriggerInteraction.Ignore))return;
            e.marker=.18f;
            victim.hp-=heavy||region==0?105:region<0?51:36;
            victim.stun=1;victim.swing=0;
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
            if(flash&&invTimer>0)Box(0,0,1280,720,Alpha(Red,.26f*invTimer));
            Box(38,34,264,74,Alpha(Ink,.83f));
            Text(55,43,235,26,"LA PALLA     /     "+e.hits+" DE 3",17,Ivory);
            Box(55,80,224,5,Slate);Box(55,80,e.hp*2.24f,5,e.hp<=32?Red:Mint);
            Box(979,611,264,73,Alpha(Ink,.83f));
            Text(996,616,224,34,e.reload>0?"Recargando…":(e.heavy?"Martillo":"Ráfaga")+"     "+e.ammo+" / 8",22,Peach);
            Text(996,651,235,24,"G   Cambiar      R   Recargar",14,Ivory);
            Text(43,636,770,30,"Clic   Disparar       Botón derecho   Apuntar       V   Cámara       P   Personaje",16,White);
            if(toastTime>0)Center(345,41,590,28,toast,18,Ivory);
            if(e.Done){
                Box(365,270,550,180,Alpha(Ink,.92f*e.fade));
                Center(380,295,520,62,e.hp==0?"Has caído":"Plaza despejada",38,Peach);
                Center(380,375,520,35,"Intro   Reintentar       Esc   Menú de pausa",17,White);return;
            }
            foreach(var a in e.group){
                if(a.hp<=0)continue;
                var p=a.model.root.position+Vector3.up*(a.model.height+.19f);
                var screen=cam.WorldToViewportPoint(p);
                if(screen.z<.1f||Physics.Linecast(cam.transform.position,p,257))continue;
                float x=(screen.x-.5f)*Max(1280,720*cam.aspect)+640;
                float y=(.5f-screen.y)*Max(720,1280/cam.aspect)+360;
                Box(x-21,y,42,4,Ink);Box(x-21,y,42*a.hp*.01f,4,Red);
            }
            for(int i=-1;i<=1;i+=2){
                float gap=e.aim?4:8+6*e.recoil;
                Box(639,359+gap*i,2,4,White);Box(638+gap*i,359,4,2,White);
                if(e.marker>0)Line(new Vector2(634,360+i*6),new Vector2(646,360-i*6),Red,2);
            }
        }
    }
}
