using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    // Cosmetic game props. Friday handles input, hits and inventory separately.
    public sealed class WeaponView
    {
        public readonly Transform root;
        readonly Transform action, spark;
        readonly MeshFilter[] parts=new MeshFilter[4], extras=new MeshFilter[5];
        static readonly string[] labels={"Ráfaga","Martillo","Centella","Bruma","Trueno"};
        static readonly string[] groups={"Cuerpo","Conjunto móvil","Carga","Culata"};
        // Camera-relative anchors of the clear opening or upper sight line.
        // Leave the central pixel of the reticle unobstructed.
        static readonly float[] sight={.092f,.049f,.059f,.092f,.095f};
        static readonly float[] eyeRelief={.336f,.355f,.383f,.387f,.36f};
        static readonly float[] tip={.384f,.514f,.187f,.715f,.522f};
        static readonly float[] front={.202f,.232f,.012f,.254f,.222f};
        static readonly float[] weight={1.27f,.685f,.96f,.79f,1.045f};
        static readonly float[] flashLength={.89f,1.19f,.57f,1.53f,1.28f};
        static readonly float[] settle={34,16,24,14,28};
        static readonly float[] muzzleLift={4.25f,8.85f,9.15f,6.1f,5.48f};
        float impulse,roll,kickAge=10;
        internal Vector3 Muzzle=>action.TransformPoint(0,selected==2?.018f:.01f,tip[selected]);
        const int Core=0, Motion=1, Feed=2, Stock=3;
        const int Right=0, Left=1, ForearmR=2, ForearmL=3, Burst=4;
        int selected=-1, pulses;
        float focus, lift, lastTime, lastFlash;
        bool seen, wasFiring;
        public static string Name(int id)=>labels[Clamp(id,0,4)];
        internal Vector3 SightPosition=>new Vector3(0,-sight[selected],eyeRelief[selected]);

        internal void SetOptic(bool throughGlass)
        {
            // Keep the root alive so network state, reload and recoil do not
            // restart when looking through a magnified view.
            if(action.gameObject.activeSelf==throughGlass)action.gameObject.SetActive(!throughGlass);
        }

        // Shared static GPU payload only, independent of the number of copies.
        public static long BufferBytes=>WeaponLease.Bytes;
        public static int TriangleCount=>WeaponLease.Triangles;

        public WeaponView(Transform parent)
        {
            root=Studio.Group(parent,"Arsenal");
            WeaponLease.Attach(root);
            action=Studio.Group(root,"Movimiento");
            for(int i=0;i<parts.Length;i++)parts[i]=WeaponLease.Part(action,groups[i]);
            var meshes=WeaponLease.HandsAndLight();
            for(int i=0;i<extras.Length;i++){
                string name=i<2?"Guante":i<4?"Manga":"Destello";
                extras[i]=WeaponLease.Part(action,name,false);
                extras[i].sharedMesh=meshes[i];
                extras[i].gameObject.SetActive(false);
            }
            spark=extras[Burst].transform;
            Select(0);
        }

        public static Transform Pickup(Transform parent,int id)
        {
            id=Clamp(id,0,4);
            Transform item=Studio.Group(parent,Name(id));
            WeaponLease.Attach(item);
            var set=WeaponLease.Model(id);
            for(int k=0;k<set.Length;k++)
                if(set[k])WeaponLease.Part(item,groups[k]).sharedMesh=set[k];
            return item;
        }

        public void Select(int id)
        {
            id=Clamp(id,0,4);
            if(id==selected)return;
            bool switching=selected>=0;
            selected=id;lift=switching?.98f:0;
            var set=WeaponLease.Model(id);
            root.name=Name(id);
            for(int k=0;k<set.Length;k++){
                var filter=parts[k];
                filter.sharedMesh=set[k];
                filter.transform.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
                filter.gameObject.SetActive(set[k]!=null);
            }
            spark.gameObject.SetActive(false);
            wasFiring=false;impulse=roll=0;kickAge=10;
        }

        static float Plateau(float t,float a,float b,float c,float d)
        {
            return SmoothStep(0,1,InverseLerp(a,b,t))*(1-SmoothStep(0,1,InverseLerp(c,d,t)));
        }
        static void Pivot(Transform t,Vector3 centre,Quaternion rot,Vector3 translation)
            =>t.SetLocalPositionAndRotation(centre-rot*centre+translation,rot);

        void Hands(int id,float reload,float flex,float kick,bool firstPerson)
        {
            for(int k=0;k<Burst;k++)if(extras[k].gameObject.activeSelf!=firstPerson)
                extras[k].gameObject.SetActive(firstPerson);
            if(!firstPerson)return;
            float time=1-reload;
            var palm=new Vector3(.041f,-.084f,id==2?-.106f:-.117f);
            var support=new Vector3(-.028f,id==2?-.114f:id==1?-.073f:-.068f,front[id]-.068f);
            var wrist=extras[Right].transform;
            wrist.SetLocalPositionAndRotation(palm,Quaternion.Euler(0,0,4));
            float taking=Plateau(time,.072f,.32f,.74f,.95f);
            Vector3 charge=new Vector3(-.047f,-.175f,id==2?-.115f:id==0?.015f:.031f);
            if(id==1){
                charge=new Vector3(-.081f,-.077f,.036f);
                support+=new Vector3(0,-.078f,-.027f)*flex;
            }
            if(id==3)charge=new Vector3(-.044f,-.149f,.014f);
            support=Vector3.Lerp(support,charge,taking);
            support+=new Vector3(-.018f,-.104f,-.039f)*Plateau(time,.31f,.46f,.49f,.65f);
            var second=extras[Left].transform;
            second.SetLocalPositionAndRotation(support,Quaternion.Euler(-3+22*taking,2,-9-11*taking));
            // Flexible forearm length keeps the cuffs connected during a swap.
            Sleeve(ForearmR,palm,new Vector3(.134f,-.246f,-.398f+.024f*kick));
            Sleeve(ForearmL,support,new Vector3(-.363f,-.251f,-.386f));
        }

        void Sleeve(int k,Vector3 wrist,Vector3 elbow)
        {
            var t=extras[k].transform;
            Vector3 along=wrist-elbow;
            t.SetLocalPositionAndRotation(wrist,Quaternion.LookRotation(along,Vector3.up));
            t.localScale=new Vector3(1,1,Max(.2f,along.magnitude)/.44f);
        }

        // position + rotation describe the rest pose. Recoil and remaining
        // reload time are normalised, with reload zero in the ready state.
        public void Pose(Vector3 position,Quaternion rotation,float recoil,float reload,
                         bool firing,bool firstPerson,bool aim)
        {
            int id=selected;
            float clock=Time.time;
            float dt=seen?Clamp(clock-lastTime,0,.1f):0;
            lastTime=clock;
            float desired=aim&&firstPerson?1:0;
            focus=seen?Lerp(focus,desired,1-Exp(-29*dt)):desired;
            seen=true;
            lift=Max(0,lift-dt*4.8f);
            float change=SmoothStep(0,1,lift);
            if(firing&&!wasFiring){pulses++;lastFlash=clock;}
            wasFiring=firing;
            // The action slides back immediately. Wrist rotation peaks later
            // and settles with a small damped counter-motion. Repeated Pose
            // calls in a single frame never advance the response twice.
            if(recoil>.965f){impulse=1;kickAge=0;roll=Sin(pulses*2.39f+.34f);}
            else {kickAge=Min(10,kickAge+dt);impulse*=Exp(-settle[id]*dt);}
            float kick=Clamp01(.72f*impulse+.28f*recoil)*(1-.32f*focus);
            float phase=kickAge*settle[id];
            float flexion=phase<10?(0.31f+2.42f*phase)*impulse:0;
            float recover=phase<10?SmoothStep(0,1,InverseLerp(1.72f,4.36f,phase))*
                (1-SmoothStep(0,1,InverseLerp(4.36f,7.23f,phase))):0;
            float rise=(flexion-.18f*recover)*(1-.66f*focus);
            reload=Clamp01(reload);
            float time=1-reload;
            float tilt=Plateau(time,0,.205f,.744f,1);
            float flex=Plateau(time,.18f,.34f,.65f,.815f);
            float outwards=Plateau(time,.291f,.48f,.52f,.675f);
            float breathing=firstPerson?Sin(clock*1.73f)*(1-focus):0;
            root.SetPositionAndRotation(position,rotation);
            float factor=firstPerson?1:.62f;
            Vector3 shift=new Vector3(roll*rise*.007f,
                .0014f*breathing-.025f*tilt-.12f*change+rise*(id==2?.013f:.007f),
                -.018f*kick/weight[id]-.056f*change+.004f*recover)*factor;
            action.SetLocalPositionAndRotation(shift,Quaternion.Euler(
                (-muzzleLift[id]*rise+11*tilt+27*change+.18f*breathing)*factor,
                -4*tilt+roll*rise*.87f,(-27*tilt+roll*(2.34f*rise-.32f*recover)-12*change)*factor));
            var movable=parts[Motion].transform;
            var feed=parts[Feed].transform;
            if(id==1){
                var hinge=new Vector3(0,-.028f,.078f);
                var bend=Quaternion.Euler(30*flex,0,0);
                Pivot(movable,hinge,bend,Vector3.zero);
                Pivot(feed,hinge,bend,bend*new Vector3(0,0,-.068f*outwards));
            }else{
                float stroke=Plateau(time,.714f,.781f,.84f,.94f);
                float withdraw=Max(kick*kick,stroke);
                float travel=id==2?.048f:id==3?.096f:.051f;
                Pivot(movable,new Vector3(0,.021f,0),Quaternion.Euler(0,0,id==3?31*stroke:0),
                    Vector3.back*(travel*withdraw));
                Pivot(feed,new Vector3(0,-.12f,.064f),Quaternion.Euler(-8*outwards,0,-6*outwards),
                    new Vector3(-.018f,-.145f,-.022f)*outwards);
            }
            if(parts[Stock].sharedMesh && parts[Stock].gameObject.activeSelf==firstPerson)
                parts[Stock].gameObject.SetActive(!firstPerson);
            Hands(id,reload,flex,kick,firstPerson);
            bool lit=firing&&clock-lastFlash<(id==2?.04f:id==0?.045f:.069f);
            if(spark.gameObject.activeSelf!=lit)spark.gameObject.SetActive(lit);
            if(lit){
                float scale=Lerp(1.05f,.53f,Clamp01((clock-lastFlash)*15))*(id==2?.65f:id==1?1.19f:1);
                spark.SetLocalPositionAndRotation(new Vector3(0,id==2?.018f:.01f,tip[id]),
                    Quaternion.Euler(0,0,pulses*137.5f));
                spark.localScale=new Vector3(scale,scale,scale*flashLength[id]*(.95f+.22f*Sin(pulses*13)));
            }
        }
    }
}
