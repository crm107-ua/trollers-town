using UnityEngine;
using static TT.Studio;
namespace TT
{
    // Hearing and sight have separate origins. Noise only updates an investigation.
    public sealed class Shadows
    {
        readonly Friday g;
        Figure other;
        readonly Transform bird, neck, water;
        readonly Transform[] wings=new Transform[2],feet=new Transform[2];
        readonly Vector3 park=Friday.Points[3], pond=Friday.Points[3]+new Vector3(14,0,10);
        readonly System.Random random;
        float next, exposure, age, warn, lost, retreat, interest, falseStep, signal;
        bool active, hadMusic, alert, called;
        Vector3 investigate, last;
        public bool chasing {get; private set;}
        public bool warning => warn>0;
        public bool seen => other.root.gameObject.activeSelf;
        public Vector3 duck => bird.position;
        public float beam => exposure*.5f;
        public Shadows(Friday game,Transform root)
        {
            g=game; random=new System.Random(g.n.seed ^ 67903);
            other=new Figure(root,g.n.actor,false,false,true);
            other.root.gameObject.SetActive(false);
            bird=Group(root,"El Pato",pond+Vector3.left*5);
            Shape(bird,"67534D",0,.53f,0,.94f,.7f,1.36f,1);
            Shape(bird,"382B34",0,.68f,-.5f,.54f,.31f,.8f,1).localEulerAngles=new Vector3(25,0,0);
            Shape(bird,"9C492B",0,.61f,.31f,.8f,.77f,.81f,1);
            neck=Group(bird,"Graznido",new Vector3(0,.71f,.38f));
            Shape(neck,"1A4D49",0,.27f,0,.394f,.65f,.405f,2);
            Shape(neck,"FFF6DF",0,.24f,0,.435f,.1f,.429f,2);
            Shape(neck,"145248",0,.59f,.085f,.68f,.643f,.672f,1);
            Shape(neck,"F18B25",0,.49f,.421f,.446f,.147f,.469f,1);
            Shape(neck,"432226",0,.463f,.436f,.439f,.041f,.465f,1);
            for(int i=0;i<2;i++){
                float s=i*2-1;
                Shape(neck,"132034",.2f*s,.65f,.32f,.16f,.14f,.12f,1);
                Shape(neck,"FF5B41",.193f*s,.64f,.365f,.081f,.087f,.073f,1,true);
                Shape(neck,"132034",.191f*s,.713f,.334f,.208f,.048f,.098f,0,false,false,s*21);
                var w=wings[i]=Group(bird,"Ala",new Vector3(.35f*s,.68f,0));
                Shape(w,"544847",s*.088f,-.066f,-.125f,.227f,.54f,1.05f,1);
                Shape(w,"526DB8",s*.172f,-.074f,-.248f,.088f,.148f,.54f,1);
                feet[i]=Shape(bird,"DF721E",.223f*s,.099f,.097f,.274f,.136f,.47f,1);
            }
            water=Group(root,"Onda",pond+Vector3.up*.17f);
            for(int i=0;i<32;i++){
                float a=i*Mathf.PI/16;
                Shape(water,"97E0CF",Mathf.Sin(a),0,Mathf.Cos(a),.193f,.012f,.02f,0,true).localEulerAngles=new Vector3(0,i*11.25f,0);
            }
            water.gameObject.SetActive(false);
        }
        public void Recast(){
            var old=other.root;
            other=new Figure(old.parent,g.n.actor,false,false,true);
            other.root.SetPositionAndRotation(old.position,old.rotation);
            other.root.gameObject.SetActive(old.gameObject.activeSelf);
            old.gameObject.SetActive(false);Object.Destroy(old.gameObject);
        }
        public void Double(bool force=false)
        {
            if(seen)return;
            for(int i=0;i<18;i++){
                var dir=Quaternion.Euler(0,force?0:random.Next(105,256),0)*g.player.forward;
                var p=g.player.position+dir*(force?8:random.Next(12,21)); p.y=Town.Ground(p);
                if(p.magnitude<11 || Physics.CheckCapsule(p+Vector3.up*.35f,p+Vector3.up*1.6f,.31f,1,QueryTriggerInteraction.Ignore)) continue;
                other.root.position=p; other.root.rotation=Quaternion.LookRotation(-dir);
                other.root.gameObject.SetActive(true); exposure=age=0;
                g.Sound("double");g.Say("Dos chasquidos. Hay alguien más. Ilumínalo 2 s con L.");return;
            }
            next=3;
        }
        public void Hear(Vector3 at,float radius){
            if(!active || chasing || retreat>0 || warn>0 || (at-park).magnitude>35)return;
            if((bird.position-at).magnitude>radius*(g.n.decree==4?.5f:1))return;
            investigate=at; investigate.y=park.y; interest=8;
            if(!alert)Warn();
        }
        void Warn()
        {
            warn=g.n.actor==0?5:3; alert=true; called=false;
            if(warn>3)g.Say("Interior · Algo se mueve junto al agua.");
        }
        void Advance(Vector3 goal,float speed,float dt)
        {
            Vector3 travel=goal-bird.position; travel.y=0;
            if(travel.magnitude<.22f)return;
            Vector3 step=travel.normalized;
            for(int j=0;j<9;j++){
                var dir=Quaternion.Euler(0,((j+1)/2)*(j%2==1?-1:1)*27,0)*step;
                var end=bird.position+dir*dt*speed;
                if(Vector3.Distance(park,end)>31 || Physics.SphereCast(bird.position+Vector3.up*.49f,.37f,dir,out _,.12f+speed*dt,1,QueryTriggerInteraction.Ignore))continue;
                bird.rotation=Quaternion.Slerp(bird.rotation,Quaternion.LookRotation(dir),dt*8);
                bird.position=end; break;
            }
        }
        public void Tick(float dt){
            var n=g.n; var pos=g.player.position; var up=Vector3.up;
            if(n.sanity<35 && (falseStep-=dt)<0){
                falseStep=random.Next(14,30);g.Sound("step");g.Say("Pasos que no coinciden con los tuyos…");
            }
            next-=dt;
            if(n.stage>0 && (n.minutes>=240 || n.stage>=2) && !seen && next<=0 && pos.magnitude>13)Double();
            if(seen){
                age+=dt;other.Animate(dt*.62f,0);
                var d=(other.root.position+up*1.35f)-g.cam.transform.position;
                bool lit=g.lamp.enabled && d.magnitude<25 && Vector3.Dot(d.normalized,g.cam.transform.forward)>.955f &&
                    !Physics.Raycast(g.cam.transform.position,d.normalized,d.magnitude,1,QueryTriggerInteraction.Ignore);
                exposure=lit?exposure+dt:0;
                bool contact=(other.root.position-pos).magnitude<2;
                if(exposure>=2 || contact || age>52 || d.magnitude>65){
                    if(exposure>=2){g.Say("La luz atraviesa al Suplente.");g.Sound("coin");}
                    else if(contact){n.sanity-=20;g.Say("El Suplente lleva tu cara.  −20 de cordura");g.Sound("double");}
                    other.root.gameObject.SetActive(false); next=n.drift>=80?60:120; exposure=0;
                }
            }
            if((park-pos).sqrMagnitude>75*75){chasing=false; active=false;alert=false;warn=0;interest=0;return;}
            active=n.stage>0 && (g.cargo.Music || n.drift>=40 || n.minutes>=360 || hadMusic);
            bool playing=g.cargo.Music;
            if(playing){hadMusic=true; signal-=dt;if(signal<=0){Hear(g.cargo.SpeakerPos,n.actor==2?18:25);signal=1;}}
            else signal=0;
            var rel=pos-bird.position;
            bool line=active && rel.magnitude<=12 && (park-pos).magnitude<31 &&
                !Physics.Linecast(bird.position+up*.74f,pos+up*.74f,1,QueryTriggerInteraction.Ignore);
            if(retreat>0){retreat-=dt; Advance(pond,3.8f,dt);}
            else if(line && !alert)Warn();
            water.gameObject.SetActive(warn>0);
            if(warn>0){
                if(!called && warn-dt<=3){
                    called=true;
                    g.Sound("quack");g.Say("Graznido grave. Escóndete tras un banco o corre.");
                }
                warn=Mathf.Max(0,warn-dt); water.localScale=Vector3.one*(1+4*Mathf.Repeat(warn,1));
            }else if(retreat<=0){
                if(line && alert){chasing=true;last=pos;lost=0;}
                if(chasing){
                    if(!line)lost+=dt;
                    if(lost>5){chasing=alert=false;interest=0;retreat=4;}
                    else if(line && rel.magnitude<1.17f){
                        n.Hit(); g.Sound("hit");retreat=3;interest=0;chasing=alert=false;
                    }else Advance(last,4,dt);
                }else if(interest>0){interest-=dt;Advance(investigate,2.4f,dt);}
                else{
                    alert=false;float a=Time.time*.245f;
                    Advance(pond+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*5.2f,1.5f,dt);
                }
            }
            float waddle=Mathf.Sin(Time.time*(chasing?19:8));
            for(int i=0;i<2;i++){
                feet[i].localPosition=new Vector3((i*2-1)*.223f,.089f+Mathf.Max(0,waddle*(i*2-1))*.13f,waddle*(i*2-1)*.15f+.09f);
                wings[i].localRotation=Quaternion.Euler(0,0,(i*2-1)*(chasing?65+waddle*24:6));
            }
            neck.localRotation=Quaternion.Euler(warn>0?-32:5*waddle,0,0);
        }
    }
}
