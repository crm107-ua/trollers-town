using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    // One mesh and one palette material per haircut. Units below are millimetres
    // around the head joint. Hairline samples follow the skull, not the camera.
    public sealed class Hair : MonoBehaviour
    {
        sealed class Style
        {
            public Mesh mesh;
            public Material material;
            public Texture2D tones;
            public int uses;
        }
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
        static class Wardrobe
        {
            public static readonly Dictionary<int,Style> Styles=new Dictionary<int,Style>();
        }
        Style style;
        Transform tips;
        Vector3 velocity,last,lag;
        bool tracked;

        // Only free ends of the long hairstyles receive a second bone.
        // Follow angular motion and acceleration with a damped return.
        void OnEnable(){tracked=false;}
        void LateUpdate()
        {
            if(!tips)return;
            float dt=Min(Time.unscaledDeltaTime,.05f);
            if(dt<.0001f)return;
            Vector3 at=transform.TransformPoint(new Vector3(0,-.165f,-.048f));
            var delta=tracked?at-last:Vector3.zero;
            if(delta.sqrMagnitude>.36f)delta=Vector3.zero;
            Vector3 v=transform.InverseTransformDirection(delta/dt);
            float blend=1-Exp(-14*dt);
            var inertial=Vector3.ClampMagnitude(velocity-v,1.3f);
            velocity=Vector3.Lerp(velocity,v,blend);
            var target=new Vector3(-inertial.z*5.7f,0,inertial.x*6.2f);
            lag=Vector3.Lerp(lag,target,1-Exp(-11*dt));
            tips.localRotation=Quaternion.Euler(lag);
            last=at;tracked=true;
        }

        int key;

        public static void Fit(Transform head,int who,bool phantom)
        {
            who=Clamp(who,0,17);
            int index=who+(phantom?18:0);
            if(!Wardrobe.Styles.TryGetValue(index,out var item) || !item.mesh || !item.material){
                item=new Sculpt(who).Bake(phantom);
                Wardrobe.Styles[index]=item;
            }
            var go=Studio.Group(head,"Peinado · "+(who+1)).gameObject;
            go.layer=head.gameObject.layer;
            var hair=go.AddComponent<Hair>();hair.key=index;hair.style=item;
            ++item.uses;
            if(who==11||who==13){
                hair.tips=Studio.Group(go.transform,"Puntas",Vector3.zero);
                var r=go.AddComponent<SkinnedMeshRenderer>();
                r.sharedMesh=item.mesh;r.rootBone=go.transform;
                r.bones=new[]{go.transform,hair.tips};
                r.sharedMaterial=item.material;
                r.localBounds=new Bounds(Vector3.down*.087f,new Vector3(.65f,.73f,.65f));
            }else{
                go.AddComponent<MeshFilter>().sharedMesh=item.mesh;
                var renderer=go.AddComponent<MeshRenderer>();
                renderer.sharedMaterial=item.material;
                if(index==0)go.AddComponent<Puro>().Attach(renderer);
            }
        }
        void OnDestroy()
        {
            if(style==null || --style.uses>0)return;
            if(Wardrobe.Styles.TryGetValue(key,out var found) && found==style)Wardrobe.Styles.Remove(key);
            if(style.mesh)Destroy(style.mesh);
            if(style.material)Destroy(style.material);
            if(style.tones)Destroy(style.tones);
        }

        sealed class Sculpt
        {
            const float Circle=2*PI;
            readonly List<Vector3> pos=new List<Vector3>(1700);
            readonly List<Vector2> uv=new List<Vector2>(1700);
            readonly List<int> tri=new List<int>(7200);
            readonly List<string> palette=new List<string>();
            readonly int who;
            readonly System.Random dice;
            int shade,baseTone,midTone,sheen,hairEnd,glassTone=-1;
            readonly System.Random fibre=new System.Random(4792);
            float Scatter()=> (float)fibre.NextDouble();
            static Vector2 UV(int ink,float x,float y)=>new Vector2((ink+.05f+.90f*x)/32f,.03f+.94f*y);
            float J(float lo,float hi)=>Lerp(lo,hi,(float)dice.NextDouble());
            static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
            int Tone(string hex)
            {
                int i=palette.IndexOf(hex);
                if(i>=0)return i;
                palette.Add(hex);return palette.Count-1;
            }
            void Colours(string dark,string main,string body,string light)
            {
                shade=Tone(dark); baseTone=Tone(main); midTone=Tone(body); sheen=Tone(light);
            }
            int Ink(int i)=>i%6==0?sheen:i%4==1?midTone:i%5==2?shade:baseTone;
            int Vertex(Vector3 p,int ink,float x=.5f,float y=.5f)
            {
                pos.Add(p*.001f);uv.Add(UV(ink,x,y));return pos.Count-1;
            }
            void Q(int a,int b,int c,int d)
            {
                tri.Add(a);tri.Add(b);tri.Add(c);
                tri.Add(c);tri.Add(d);tri.Add(a);
            }
            void Connect(int prev,int next,int n)
            {
                for(int i=0;i<n;i++){
                    int j=(i+1)%n; Q(prev+i,prev+j,next+j,next+i);
                }
            }
            void Band(Vector3[] lower,Vector3[] upper,int ink)
            {
                int a=pos.Count;
                foreach(var p in lower)Vertex(p,ink);
                int b=pos.Count;
                foreach(var p in upper)Vertex(p,ink);
                Connect(a,b,lower.Length);
            }
            static Vector3[] Ring(float rx,float rz,float y,int n=24,float z=-8,float slope=0,float roll=0)
            {
                var pts=new Vector3[n];
                for(int i=0;i<n;i++){
                    float a=Circle*i/n;
                    pts[i]=V(rx*Sin(a),y+slope*Cos(a)+roll*Sin(a),z+rz*Cos(a));
                }
                return pts;
            }
            void Bead(Vector3 centre,float x,float y,float z,int ink,int n=7,int rows=5)
            {
                int prev=-1;
                for(int j=0;j<=rows;j++){
                    float lat=PI*(j/(float)rows-.5f);
                    int start=pos.Count;
                    for(int i=0;i<n;i++){
                        float a=Circle*i/n;
                        Vertex(centre+V(x*Cos(lat)*Sin(a),y*Sin(lat),z*Cos(lat)*Cos(a)),ink);
                    }
                    if(prev>=0)Connect(prev,start,n);
                    prev=start;
                }
            }
            // Parallel transport keeps a swept lock's cross-section stable at bends.
            void Strand(Vector3[] path,float[] widths,int ink,int sides=5,float flat=.8f)
            {
                int prev=-1;
                Vector3 normal=Vector3.up;
                bool lockOfHair=ink<=sheen && widths.Length>3 && widths[1]>2;
                if(lockOfHair)sides=Max(sides,8);
                for(int k=0;k<path.Length;k++){
                    var t=(path[Min(k+1,path.Length-1)]-path[Max(0,k-1)]).normalized;
                    if(Abs(Vector3.Dot(t,normal))>.985f)
                        normal=Abs(t.z)<.87f?Vector3.forward:Vector3.right;
                    var a=Vector3.Cross(t,normal).normalized;
                    normal=Vector3.Cross(a,t).normalized;
                    int first=pos.Count;
                    for(int i=0;i<sides;i++){
                        float theta=Circle*i/sides;
                        float ridge=lockOfHair?1+.049f*Sin(theta*3+k*.8f):1;
                        Vertex(path[k]+ridge*widths[k]*(Sin(theta)*a+Cos(theta)*normal*flat),
                            ink,(float)i/sides,(float)k/(path.Length-1));
                    }
                    if(prev>=0)Connect(prev,first,sides);
                    prev=first;
                }
            }
            // Narrow tapered fibres sit in irregular bundles around each lock.
            // Their widths are in millimetres. They use the same draw as the cap.
            void Filaments(Vector3[] path,float[] widths,int count)
            {
                for(int j=0;j<count;j++){
                    float a=Circle*((j+Scatter())/count);
                    float wobble=Scatter()*2-1;
                    float thick=.15f+.26f*Scatter();
                    int tint=Scatter()>.87f?sheen:Scatter()>.61f?midTone:Scatter()>.45f?baseTone:shade;
                    var axis=Vector3.up;
                    for(int k=0;k<path.Length;k++){
                        float f=(float)k/(path.Length-1);
                        var t=(path[Min(k+1,path.Length-1)]-path[Max(0,k-1)]).normalized;
                        if(Abs(Vector3.Dot(axis,t))>.96f)axis=Abs(t.z)<.87f?Vector3.forward:Vector3.right;
                        axis=Vector3.ProjectOnPlane(axis,t).normalized;
                        var right=Vector3.Cross(t,axis).normalized;
                        float ang=a+.45f*wobble*f;
                        var radial=axis*Cos(ang)+right*Sin(ang);
                        var across=Vector3.Cross(t,radial);
                        var centre=path[k]+radial*(widths[k]*(.94f+.16f*wobble)
                            +(.6f+1.6f*Sin(PI*f))+wobble*Sin(7*f+a)*2.1f);
                        float r=thick*(1-f*f*.95f);
                        int current=pos.Count;
                        Vertex(centre-across*r,tint,.35f,f);
                        Vertex(centre+across*r,tint,.65f,f);
                        if(k>0)Q(current-2,current-1,current+1,current);
                    }
                }
            }
            static Vector3 Curve(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float t)
            {
                float u=1-t;
                return (u*u*u)*a+(3*u*u*t)*b+(3*u*t*t)*c+(t*t*t)*d;
            }
            void Lock(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float radius,int ink,int steps=6,float thickness=.8f)
            {
                var pts=new Vector3[steps+1];var widths=new float[steps+1];
                for(int i=0;i<=steps;i++){
                    float t=(float)i/steps;
                    pts[i]=Curve(a,b,c,d,t);
                    widths[i]=radius*(.54f*(1-t)+.7f*Sin(PI*Pow(t,.92f))+.018f);
                }
                Strand(pts,widths,ink,5,thickness);
                Filaments(pts,widths,radius>10?11:6);
            }
            void Cord(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int ink,float radius,int steps=6)
            {
                var path=new Vector3[steps+1];var widths=new float[steps+1];
                for(int i=0;i<=steps;i++){
                    path[i]=Curve(a,b,c,d,(float)i/steps);widths[i]=radius;
                }
                Strand(path,widths,ink,4,1);
            }
            // Continuous cap closes behind both ears and under the lower edge.
            void Scalp(float front,float volume=3,float nape=-65,bool taper=true)
            {
                const int N=108;
                float[] line={front,front+4,front+1,front-3,front-8,43,20,-7,15,20,10,-16,-35,
                    nape*.73f,nape*.88f,nape*.93f,nape,nape+2,nape};
                int prev=-1;
                for(int row=-1;row<=12;row++){
                    int first=pos.Count;
                    for(int i=0;i<N;i++){
                        float theta=Circle*i/N;
                        float sample=Min(i,N-i)/3f;
                        int k=FloorToInt(sample);
                        float hairline=Lerp(line[k],line[Min(18,k+1)],sample-k)+1.2f*Sin(theta*31)+.87f*Sin(theta*43);
                        float low=Asin(Clamp(hairline/120f,-.89f,.96f));
                        float a=Lerp(low,PI*.5f,Max(0,row)/12f);
                        float fade=taper?SmoothStep(0,1,Clamp01(row/3f)):1;
                        float f=row<0?-2f:1.75f+1.6f*fade+volume*Max(0,Sin(a))*Max(0,Sin(a));
                        f+=.54f*Sin(theta*27+a*5)+.28f*Cos(theta*39-a*7);
                        float weight=Cos(a);
                        float depth=103+f+Max(0,-Cos(theta))*5+Max(0,Cos(theta))*10;
                        var p=V((90+f)*Sin(theta)*weight,(120+f)*Sin(a),-8+depth*Cos(theta)*weight);
                        Vertex(p,row<1&&taper?shade:baseTone,(i%7)/6f,Max(0,row)/12f);
                    }
                    if(prev>=0)Connect(prev,first,N);
                    prev=first;
                }
                // Break up the hard boundary of the cap. The tapered strips
                // run along the skull, from the dark root to the temple.
                if(!taper)return;
                for(int j=0;j<258;j++){
                    float a=Circle*(j+.81f*Scatter())/258;
                    float at=Min(a,Circle-a)*18/PI;
                    int l=FloorToInt(at);
                    float y=Lerp(line[l],line[Min(18,l+1)],at-l)+1.4f*Sin(31*a);
                    float angle=Asin(Clamp(y/120,-.87f,.95f));
                    float sweep=(.016f+.067f*Scatter())*Sign(Sin(a));
                    float span=.065f+.21f*Scatter();
                    float thick=.29f+.36f*Scatter();
                    float uneven=.073f*Scatter();
                    for(int t=0;t<=4;t++){
                        float q=t*.25f;
                        float lat=angle+span*(1-q)-uneven*q;
                        float lon=a-sweep*q;
                        float reach=(4.5f+.9f*Sin(PI*q));
                        float depth=103+reach+Max(0,-Cos(lon))*5+Max(0,Cos(lon))*10;
                        var p=V((90+reach)*Sin(lon)*Cos(lat),(120+reach)*Sin(lat),-8+depth*Cos(lon)*Cos(lat));
                        var axis=V(Cos(lon),0,-Sin(lon))*thick*(1-.954f*q*q);
                        int idx=pos.Count;
                        Vertex(p+axis,j%7==0?midTone:baseTone,.37f,q);
                        Vertex(p-axis,j%7==0?midTone:baseTone,.63f,q);
                        if(t>0)Q(idx-2,idx-1,idx+1,idx);
                    }
                }
            }

            // Layers run from the hairline over the forehead to the crown. Each
            // profile controls the lift, part, length of the fringe and direction.
            void Quiff(float lift,float side,float front,float depth,float width=1,bool fringe=false)
            {
                Scalp(front,Max(1,lift*.2f));
                int sign=side<0?-1:1;
                // Uneven, overlapping layers share a direction of growth.
                // Use wider flattened locks at the crown and a broken edge
                // of narrow, off-axis wisps just above the temples.
                const int fans=22;
                for(int i=0;i<fans;i++){
                    float f=2f*(i+J(-.32f,.32f))/(fans-1)-1,edge=Abs(f);
                    float x=f*69*width;
                    float h=lift*(1-.5f*edge*edge)-edge*edge*25+f*side*.27f;
                    float y=front+J(-3,4)-edge*edge*18;
                    float z=76-26*edge*edge;
                    float drift=side*(1-.43f*edge)-x*.21f+7.86f*Sin(i*1.12f)+J(-2,3);
                    var root=V(x,y+J(-9,6),z+J(-1,5));
                    var fore=V(x+drift*.34f+J(-4,4),110+h*.71f+J(-4,4),100+depth-31*edge*edge);
                    var crown=V(x*.90f+drift,140+h+J(-5,5),27-depth*.2f);
                    var end=V(x*.84f+drift*.77f,98-edge*18,-69);
                    if(fringe){
                        root=V(x*.84f,96,-30);
                        fore=V(x+drift*.1f,147+h*.61f,15);
                        crown=V(x+drift*.63f,128+h*.28f,111-edge*23);
                        end=V(x*.91f+drift,Max(42,front+J(-23,5)+7*edge),96-edge*24);
                    }
                    int tone=Scatter()<.24f?midTone:baseTone;
                    var loose=V(J(-10,6),J(1,6),J(-5,5));
                    Lock(root,fore+loose,crown-loose*.38f,end,J(6.6f,12.1f),tone,11,J(.49f,.69f));
                    if(i%3!=0){
                        Vector3 trace=V(sign*J(3,14),J(4,10),J(1,6));
                        Lock(root+trace*.24f,fore+trace,crown+trace*.54f,end,
                            J(1.35f,3.54f),Scatter()<.32f?midTone:baseTone,9,.52f);
                    }
                }
                if(fringe)for(int j=0;j<20;j++){
                    float q=J(-52,61);
                    Lock(V(q*.74f,102,24),V(q,137,61),V(q+14,105,109),V(q+22,48+J(-11,7),95-Abs(q)*.23f),J(2,5),Ink(j),9,.68f);
                }
                for(int j=-1;j<=1;j+=2){
                    for(int i=0;i<12;i++){
                        float t=i*4.12f+J(-1,2);
                        Lock(V(j*(77-t*.27f),39+t,36),V(j*(94-t*.48f),59+t,15),
                            V(j*(80-t*.39f),61+t,-65),V(j*(48-t*.3f),15+t,-94),
                            J(2.4f,4.7f),i==0?shade:i==5?midTone:baseTone,7,.54f);
                    }
                }
            }
            void Buzz(float front,bool swept)
            {
                Scalp(front,0,-55,true);
                // Short tapered hairs hug an ellipsoid, gradually thinning
                // towards the temples. No upright quiff on the cropped cut.
                for(int i=0;i<580;i++){
                    float a=J(-1.48f,1.48f);
                    float low=Asin(Clamp((front+4*Cos(a*4)-31*Abs(a)+J(-5,6))/120f,.28f,.91f));
                    float t=Lerp(low,1.66f,Scatter());
                    Vector3 Surface(float u,float f)=>V(94*Sin(u)*Cos(f),124*Sin(f),-8+(107+10*Cos(u))*Cos(u)*Cos(f));
                    float length=J(.066f,.17f);
                    var v=Surface(a,t);
                    var q=Surface(a+(swept?.025f:0),t+length)+V(J(-1,1),J(1,3),J(-1,1));
                    var m=Vector3.Lerp(v,q,.45f)+V(0,J(.6f,2),1.2f);
                    Strand(new[]{v,m,q},new[]{.73f,.68f,.05f},i%9==0?midTone:i%2==0?shade:baseTone,3,1);
                }
            }
            void Curls()
            {
                Scalp(83,6);
                // Short cut, blond curls concentrated above the temples.
                for(int row=0;row<4;row++){
                    int count=row==3?8:10;
                    for(int i=0;i<count;i++){
                        float x=(i-(count-1)*.5f)*14+J(-3,4);
                        float z=77-32*row+J(-4,4);
                        float top=133-Abs(x)*.27f-(row==0?34:row==1?9:row==2?0:8)+J(-5,5);
                        float r=J(9,14);
                        Vector3 c=V(x,top,z);
                        Bead(c,r*1.01f,r*.96f,r*.91f,i%4==0?midTone:baseTone,9,6);
                        var loop=new Vector3[8];var widths=new float[8];
                        for(int k=0;k<8;k++){
                            float ang=k*.88f+x;
                            loop[k]=c+V(r*.83f*Cos(ang),r*.78f*Sin(ang)+k*.86f,r*.54f+3*Cos(ang*.5f));
                            widths[k]=k==7?1.1f:4.7f;
                        }
                        Strand(loop,widths,i%3==1?midTone:baseTone,5);
                        Filaments(loop,widths,10);
                    }
                }
            }
            void LongHair(bool curly)
            {
                Scalp(77,8,-78,false);
                // Back curtain, lateral layers and tapered ends. The central locks
                // sit behind the neck; only the outer locks sweep over the shoulders.
                int count=curly?24:18;
                for(int i=0;i<count;i++){
                    float s=i/(count-1f),a=Lerp(1.11f,Circle-1.11f,s);
                    float side=Sin(a),back=Cos(a);
                    float extent=curly?J(246,342):J(170,215);
                    float seed=J(0,6);int steps=curly?31:16;
                    var path=new Vector3[steps+1];var widths=new float[steps+1];
                    for(int k=0;k<=steps;k++){
                        float t=(float)k/steps;
                        float bend=Min(1,t*3.8f);
                        float ang=t*(curly?24:10)+seed;
                        float wave=(curly?7:4)*(1+t);
                        float wing=curly?35:13;
                        float reach=72+32*bend+wing*t;
                        float towards=Pow(Abs(2*s-1),5)*t*(curly?114:69);
                        float x=side*reach+Cos(ang)*wave;
                        float z=back*(reach+5)-10+Sin(ang)*wave+towards;
                        path[k]=V(x,Lerp(91,-extent,t),z);
                        widths[k]=(curly?17:15)*(k==steps?.06f:1-.57f*t*t);
                    }
                    Strand(path,widths,Ink(i),6,.92f);
                    Filaments(path,widths,curly?13:11);
                    if(i%2==0){
                        for(int j=0;j<=steps;j++){path[j]+=V(side*14,4,back*15);widths[j]*=.34f;}
                        Strand(path,widths,i%4==0?sheen:midTone,4);
                    }
                }
                for(int side=-1;side<=1;side+=2)
                for(int i=0;i<7;i++){
                    float z=59-i*16;
                    var a=V(-9,100+J(-4,5),z);
                    var b=V(side*35,149+J(-6,4),z+16);
                    var c=V(side*108,109+J(-7,8),z+7);
                    var d=V(side*98,5,z-9);
                    Lock(a,b,c,d,15,Ink(i+2),7,.98f);
                }
                if(curly){
                    for(int i=0;i<12;i++){
                        float a=i*Circle/12;
                        Vector3 q=V(68*Sin(a),97+J(-6,14),66*Cos(a)-5);
                        Bead(q,17,20,17,Ink(i),6,4);
                        Lock(q+V(-14,-3,6),q+V(-7,32,14),q+V(18,19,18),q+V(10,-6,9),5,sheen);
                    }
                } else {
                    // Small gold hoop earrings.
                    foreach(int s in new[]{-1,1}){
                        var circle=new Vector3[13];var gauge=new float[13];
                        for(int i=0;i<=12;i++){
                            float a=Circle*i/12;
                            circle[i]=V(s*(97+6*Sin(a)),-48+13*Cos(a),12+11*Sin(a));
                            gauge[i]=1.7f;
                        }
                        Strand(circle,gauge,Tone("DDAE64"),5,1);
                    }
                }
            }
            // Ring stacks describe fabric with a real underside and folded rims.
            void Garrison()
            {
                Scalp(82,0);
                int main=Tone("60673A"), dark=Tone("3D452C"), hem=Tone("82854C");
                int braid=Tone("A32930"), ruby=Tone("D64136");
                var a=Ring(89,86,52,24,-8,12,-7);
                var b=Ring(101,108,49,24,-8,12,-7);
                var c=Ring(102,110,56,24,-8,13,-7);
                var d=Ring(96,107,105,24,-8,19,-9);
                var e=Ring(93,106,109,24,-8,19,-9);
                var f=Ring(79,98,106,24,-8,19,-9);
                var g=Ring(57,92,139,24,-8,8,2);
                var ridge=Ring(8,81,151,24,-8,2,2);
                Band(a,b,dark);Band(b,c,hem);Band(c,d,main);
                Band(d,e,hem);Band(e,f,dark);Band(f,g,main);Band(g,ridge,dark);
                Band(ridge,Ring(.1f,.1f,147),main);
                Cord(V(-5,150,20),V(-13,160,63),V(-21,151,99),V(-24,111,105),braid,3.8f);
                Bead(V(-24,111,105),10,13,9,ruby);
                Bead(V(-24,97,105),8,4,8,braid);
                for(int i=-3;i<=3;i++)
                    Cord(V(-24+i*1.6f,99,104),V(-24+i*2,88,107),V(-21+i*3.2f,71,107),
                        V(-18+i*3.8f,58+J(-5,5),104),i%2==0?ruby:braid,2.4f,4);
            }
            void Winter()
            {
                int navy=Tone("192338"), knit=Tone("293753"), red=Tone("AA293B"), scarlet=Tone("CD354A");
                int white=Tone("E1DEC8");
                var rim=Ring(91,93,26,32,-7,31);
                var lower=Ring(111,118,22,32,-7,33);
                var fold=Ring(110,116,54,32,-7,27);
                var waist=Ring(105,112,59,32,-7,27);
                Band(rim,lower,navy);Band(lower,fold,navy);Band(fold,waist,knit);
                for(int i=0;i<32;i++)
                    Cord(lower[i],Vector3.Lerp(lower[i],fold[i],.28f),Vector3.Lerp(lower[i],fold[i],.65f),
                        fold[i],knit,1.67f,2);
                var p0=Ring(104,111,65,32,-7,27);
                var p1=Ring(102,109,80,32,-7,25);
                var p2=Ring(100,107,85,32,-7,25);
                var p3=Ring(96,100,98,32,-7,22);
                var p4=Ring(85,89,116,32,-9,16);
                var p5=Ring(60,64,143,32,-13,9);
                var p6=Ring(26,30,162,32,-21);
                Band(waist,p0,red);Band(p0,p1,scarlet);Band(p1,p2,white);
                Band(p2,p3,red);Band(p3,p4,navy);Band(p4,p5,knit);Band(p5,p6,navy);
                for(int j=-1;j<=1;j+=2){
                    for(int i=0;i<2;i++){
                        float x=j*(i==0?4:19);
                        var a=V(x,94,105); var b=V(j*24,117,91);
                        var c=V(j*39,130,69);var d=V(j*49,131,54);
                        Cord(a,b,c,d,white,4.2f);
                        Cord(a+V(0,0,3),b+V(0,0,3),c+V(0,0,3),d,scarlet,2.2f);
                    }
                }
                Cord(V(0,83,106),V(0,116,109),V(0,141,74),V(0,164,1),white,13);
                Cord(V(0,82,111),V(0,118,115),V(0,144,76),V(0,166,1),red,10);
                var centre=V(2,179,-26);
                Bead(centre,36,32,36,navy,10,6);
                for(int i=0;i<17;i++){
                    float a=2.4f*i,h=1-2*(i+.5f)/17;
                    Vector3 p=centre+V(Sin(a)*Sqrt(1-h*h),h,Cos(a)*Sqrt(1-h*h))*28;
                    Bead(p,J(10,14),J(10,14),J(10,14),i%4==0?red:i%7==0?white:knit,5,3);
                }
            }
            void BallCap()
            {
                Scalp(70,0);
                int main=Tone("EAE4D9"), trim=Tone("BDB8B2"), seam=Tone("FFF8E9"), under=Tone("858A8A");
                var low=Ring(96,106,46,24,-9,17);
                var waist=Ring(101,112,56,24,-9,17);
                var brow=Ring(99,111,81,24,-9,12);
                var top=Ring(87,92,108,24,-9,7);
                var peak=Ring(58,62,132,24,-9,2);
                var button=Ring(7,7,143,24,-9);
                Band(low,waist,trim);Band(waist,brow,main);Band(brow,top,main);
                Band(top,peak,main);Band(peak,button,main);
                for(int i=0;i<24;i+=4)
                    Strand(new[]{waist[i],brow[i],top[i],peak[i],button[i]},
                        new[]{1.1f,1.1f,1.5f,1.6f,1.4f},seam,4,1);
                Bead(V(0,144,-9),8,5,8,trim,8,4);
                // Arched bill, an inset second row follows the curved front edge.
                int prev=-1;
                for(int i=0;i<=16;i++){
                    float a=(i/16f-.5f)*PI;
                    float x=Sin(a), front=Cos(a);
                    var root=V(x*89,69-14*x*x,73-36*x*x);
                    var end=V(x*94,73-23*x*x,72+93*front);
                    var ridge=Vector3.Lerp(root,end,.79f)+Vector3.up*3;
                    int first=pos.Count;
                    Vertex(root,main);Vertex(ridge,main);Vertex(end,seam);
                    Vertex(end-Vector3.up*5,trim);Vertex(root-Vector3.up*5,trim);
                    // X then Z is -Y, so reverse the top row for an upward normal.
                    if(prev>=0){
                        Q(prev,prev+1,first+1,first);Q(prev+1,prev+2,first+2,first+1);
                        Q(prev+2,prev+3,first+3,first+2);
                        Q(prev+3,prev+4,first+4,first+3);
                    }
                    prev=first;
                }
                for(int i=-3;i<=3;i++){
                    float x=i*15, h=J(64,68);
                    Bead(V(x,h,75-Abs(x)*.32f),12,8,11,Ink(i+6),6,4);
                }
                Cord(V(-51,50,-101),V(-23,48,-118),V(24,49,-119),V(51,50,-101),under,4.2f);
            }

            void SunHat()
            {
                Scalp(85,0);
                int shadow=Tone("344344"), blue=Tone("5A6966"), twill=Tone("707F77");
                int trim=Tone("B2AC91"),band=Tone("414F4F");
                var a=Ring(96,112,57,32,-9,9);
                var b=Ring(103,115,74,32,-9,7);
                var c=Ring(97,108,86,32,-10,5);
                var d=Ring(94,103,112,32,-11,2);
                var e=Ring(79,86,129,32,-11,2);
                var top=Ring(37,43,141,32,-11);
                Band(a,b,band);Band(b,c,shadow);Band(c,d,blue);Band(d,e,twill);
                Band(e,top,blue);Band(top,Ring(.01f,.01f,140,32,-9),twill);
                for(int i=0;i<32;i+=8)
                    Strand(new[]{b[i],c[i],d[i],e[i],top[i]},new[]{1.5f,2f,2f,1.5f,1.25f},twill,4);
                var middle=Ring(123,143,51,32,-1,12);
                var edge=Ring(151,168,41,32,2,17);
                var hem=new Vector3[32];
                var under=new Vector3[32];
                for(int i=0;i<32;i++){
                    float wobble=8*Sin(i*Circle/32*3)+5*Cos(i*Circle/32*5);
                    middle[i].y+=wobble*.29f; edge[i].y+=wobble;
                    hem[i]=edge[i]-Vector3.up*4;
                    under[i]=a[i]-Vector3.up*3;
                }
                Band(middle,a,blue);Band(edge,middle,twill);Band(hem,edge,trim);Band(under,hem,shadow);
                for(int i=0;i<32;i+=2){
                    var u=Vector3.Lerp(edge[i],middle[i],.26f);
                    var v=Vector3.Lerp(edge[(i+1)%32],middle[(i+1)%32],.26f);
                    Cord(u,u,v,v,trim,.91f,2);
                }
            }
            void Jester()
            {
                int coal=Tone("151522"), ivory=Tone("F2EBD8"), piping=Tone("D9AE5C");
                int red=Tone("D83146"), bell=Tone("167EAC"),emerald=Tone("119267");
                var rim=Ring(94,105,48,24,-9,25);
                var headband=Ring(102,110,64,24,-9,24);
                var top=Ring(88,96,109,24,-9,7);
                Band(rim,headband,coal);
                Band(headband,top,coal);Band(top,Ring(.01f,.01f,133),coal);
                // Twin curved fabric horns. A staggered grid on one horn forms
                // two-colour harlequin diamonds in properly wrapped geometry.
                foreach(int s in new[]{-1,1}){
                    var a=V(44*s,84,-10);var b=V(63*s,232,4);
                    var c=V(102*s,s<0?248:278,6);var d=V(163*s,s<0?146:174,15);
                    const int n=12, bands=10;
                    var rings=new Vector3[bands+1,n];
                    for(int i=0;i<=bands;i++){
                        float t=(float)i/bands;
                        var p=Curve(a,b,c,d,t);
                        var state=Curve(a,b,c,d,Min(1,t+.002f))-Curve(a,b,c,d,Max(0,t-.002f));
                        var right=Vector3.Cross(state,Vector3.forward).normalized;
                        float rx=60*Pow(1-t,.80f)+1.4f;
                        float rz=93*Pow(1-t,.83f)+1.8f;
                        for(int k=0;k<n;k++){
                            float angle=k*Circle/n;
                            rings[i,k]=p+right*(rx*Sin(angle))+Vector3.forward*(rz*Cos(angle));
                        }
                    }
                    for(int i=0;i<bands;i++)
                    for(int k=0;k<n;k++){
                        int j=(k+1)%n;
                        var aa=rings[i,k];var bb=rings[i,j];var cc=rings[i+1,j];var dd=rings[i+1,k];
                        if(s<0) Q(Vertex(aa,coal),Vertex(bb,coal),Vertex(cc,coal),Vertex(dd,coal));
                        else{
                            int u=(k+i)%2==0?ivory:coal,v=u==ivory?coal:ivory;
                            var middle=(aa+bb+cc+dd)*.25f;
                            Q(Vertex(aa,u),Vertex(bb,u),Vertex(middle,u),Vertex(middle,u));
                            Q(Vertex(bb,v),Vertex(cc,v),Vertex(middle,v),Vertex(middle,v));
                            Q(Vertex(cc,u),Vertex(dd,u),Vertex(middle,u),Vertex(middle,u));
                            Q(Vertex(dd,v),Vertex(aa,v),Vertex(middle,v),Vertex(middle,v));
                        }
                    }
                    var line=new Vector3[bands+1];var gauge=new float[bands+1];
                    for(int i=0;i<=bands;i++){line[i]=rings[i,s==1?9:3];gauge[i]=2.2f;}
                    Strand(line,gauge,s==1?piping:Tone("444355"),5);
                    Bead(d,17,18,17,red,9,6);
                    Cord(d,d-Vector3.up*11,d-Vector3.up*27,d-Vector3.up*33,piping,1.7f,3);
                    Bead(d-Vector3.up*35,9,11,9,s==1?bell:emerald,8,5);
                    Bead(d+V(-2,-30,8),2.1f,2.1f,2.1f,ivory,5,3);
                }
            }
            // One shell per ear with a curved helix and forked antihelix.
            void Ear(float side)
            {
                Color skin=Visage.Complexion(who);
                int flesh=Tone(ColorUtility.ToHtmlStringRGB(skin));
                int fold=Tone(ColorUtility.ToHtmlStringRGB(skin*new Color(.83f,.73f,.75f)));
                int recess=Tone(ColorUtility.ToHtmlStringRGB(skin*new Color(.63f,.44f,.42f)));
                float reach=who==2 || who==5 ? 2:0;
                Vector3 At(float x,float y,float z)=>V((x+reach)*side,y,z);
                Bead(At(83,-5,9),9.2f,26.8f,14.4f,fold,13,9);
                Bead(At(84,-24,11),7.4f,10.4f,8.7f,flesh,13,9);
                Bead(At(90,-7,15),3.7f,12.4f,7.8f,recess,12,8);
                var edge=new[]{At(85,5,21),At(88,16,19),At(91,21,11),
                    At(94,20,1),At(96,14,-4),At(97,4,-6),At(96,-8,-4),
                    At(94,-18,0),At(90,-26,6),At(85,-30,13)};
                Strand(edge,new[]{1.9f,3.2f,3.6f,3.6f,3.5f,3.2f,3.2f,3.4f,3.8f,2.4f},flesh,8,1);
                Cord(At(91,-19,10),At(95,-8,2),At(94,8,3),At(90,14,9),flesh,2.4f);
                Cord(At(93,1,7),At(94,7,10),At(94,8,14),At(91,8,17),flesh,1.8f);
                Bead(At(87,-9,20),3.7f,5.6f,3.8f,flesh,10,7);
            }

            // Curved fronts and actual temples follow the photographed frames.
            // Keep the lens colour and the eyes in the reference texture.
            void Frames()
            {
                bool wire=who==8 || who==17;
                int black=Tone(wire?(who==8?"8C6652":"413442"):who==14?"302432":"1F1A20");
                int edge=Tone(wire?"DAB88F":"61514B"), pin=Tone("CDAD81");
                float x0=who==14?39:who==2?35.6f:38;
                float rx=who==2?26.5f:who==14?32:who==0?30:29;
                float ry=who==14?23.5f:who==2?19:who==0?22.5f:21;
                float y0=who==14?12.5f:who==4?10.6f:who==0?12.5f:14.6f;
                float radius=wire?1.06f:who==14?2.45f:1.93f;
                float Front(float x)=>112.5f-.00645f*x*x;
                foreach(float d in new[]{-1f,1f}){
                    const int steps=36;
                    var pts=new Vector3[steps+1];var gauge=new float[steps+1];
                    float Shape(float a)=>Sign(a)*Pow(Abs(a),wire?.84f:.68f);
                    for(int i=0;i<=steps;i++){
                        float f=i*Circle/steps, h=Shape(Sin(f)), w=Shape(Cos(f));
                        float x=x0+w*rx*(1+.081f*h);
                        float y=y0+ry*h+1.6f*w-(who==0 && d<0?1.9f:0);
                        pts[i]=V(d*x,y,Front(x)+.082f*(y-y0));
                        gauge[i]=radius*(1+.28f*h);
                    }
                    if(who==0||who==4||who==17){
                        // Sunglasses have a bowed surface inside the frame.
                        // Leave the clear spectacles open above the real UV.
                        glassTone=Tone(who==17?"201A48":who==4?"15171B":"302125");
                        float cy=y0-(who==0&&d<0?1.9f:0);
                        int center=Vertex(V(d*x0,cy,Front(x0)+1.83f),glassTone);
                        int prev=0;
                        for(int ring=1;ring<=4;ring++){
                            float scale=ring*.25f;
                            int start=pos.Count;
                            for(int p=0;p<steps;p++){
                                var a=Vector3.Lerp(V(d*x0,cy,0),pts[p],scale);
                                a.z=Front(a.x)+.082f*(a.y-y0)+1.83f-2.44f*scale*scale;
                                Vertex(a,glassTone,.5f+.43f*(a.x-d*x0)/rx,.5f+.43f*(a.y-cy)/ry);
                            }
                            for(int p=0;p<steps;p++){
                                int left=d>0?p:(p+1)%steps,right=d>0?(p+1)%steps:p;
                                if(ring>1)Q(prev+left,start+left,start+right,prev+right);
                                else{tri.Add(center);tri.Add(start+left);tri.Add(start+right);}
                            }
                            prev=start;
                        }
                    }
                    Strand(pts,gauge,black,8,1);
                    var outer=pts[3];
                    var hinge=V(d*(x0+rx+3),outer.y-1,outer.z-6);
                    Bead(outer,3.6f,3.2f,2,black);
                    Bead(outer+V(d*.86f,.21f,2.5f),1.08f,.95f,.61f,pin);
                    Cord(outer,hinge,V(d*86,19,57),V(d*91,17,14),black,radius*1.15f,9);
                    Cord(V(d*91,17,14),V(d*93,15,2),V(d*91,0,-13),V(d*85,-12,-15),black,radius*1.16f);
                    var offset=V(0,0,radius*.98f);
                    Cord(pts[8]+offset,pts[9]+offset,pts[10]+offset,pts[11]+offset,edge,wire?.35f:.47f,5);
                }
                float link=x0-rx;
                float hBridge=who==0?13:18;
                Cord(V(-link,hBridge,Front(link)),V(-7,hBridge+6,115),V(7,hBridge+6,115),V(link,hBridge,Front(link)),black,radius,9);
                if(wire)Cord(V(-22,34,109),V(-8,37,110),V(8,37,110),V(22,34,109),edge,1);
            }

            void Respirator()
            {
                int cloth=Tone("E1DFD6"), thread=Tone("C5C6C4");
                foreach(float s in new[]{-1f,1f}){
                    Cord(V(s*70,-8,60),V(s*89,12,41),V(s*94,18,24),V(s*89,12,-2),cloth,1.3f);
                    Cord(V(s*69,-53,59),V(s*87,-37,33),V(s*86,-32,7),V(s*88,-5,2),cloth,1.36f);
                    Cord(V(0,-6,116),V(s*21,-7,114),V(s*56,-9,85),V(s*73,-11,61),cloth,1.25f,12);
                    Cord(V(0,-9,121),V(s*21,-10,116),V(s*56,-12,94),V(s*73,-14,65),thread,.55f,12);
                }
            }

            void Cigar()
            {
                int leaf=Tone("6A3F25"), vein=Tone("482818"), dry=Tone("814925");
                int foil=Tone("D1A04E"), label=Tone("8C411D");
                int ash=Tone("60544C"), ember=Tone("A55632"), top=Tone("292226");
                var start=Puro.StartMM;
                var axis=Puro.Axis;
                var a=Vector3.Cross(axis,Vector3.up).normalized;
                var b=Vector3.Cross(a,axis);
                Vector3 At(float d,float theta,float r)=>start+axis*d+r*(a*Sin(theta)+b*Cos(theta));
                const int N=22;
                int prev=-1;
                for(int row=0;row<25;row++){
                    float d=row<21?5*row:row==21?104:row==22?111:row==23?113:114;
                    int first=pos.Count;
                    for(int i=0;i<N;i++){
                        float r=(row==24?.01f:row==23?8:row==0?8:11)+J(-.32f,.32f);
                        int ink=row>=23?top:row>=21?ash:row==20?ember:
                            row==4||row==7?foil:row==5||row==6?label:i%4==0?dry:leaf;
                        Vertex(At(d,Circle*i/N,r),ink);
                    }
                    if(prev>=0)Connect(prev,first,N);
                    prev=first;
                }
                for(int i=0;i<4;i++){
                    var path=new Vector3[27];var widths=new float[27];
                    for(int j=0;j<path.Length;j++){
                        path[j]=At(38+2.34f*j,j*.31f+i*PI*.5f,11);
                        widths[j]=.36f;
                    }
                    Strand(path,widths,i%2==0?vein:dry,3,1);
                }
                for(int i=0;i<39;i++)Bead(At(J(107,114),J(0,Circle),J(1,9)),1.9f,1.6f,1.7f,i%5==1?ember:i%3==0?top:ash,5,3);
            }

            void Beard()
            {
                if(who!=0 && who!=9 && who!=15 && who!=17 && who!=4 && who!=10)return;
                float volume=who==0?7:who==9?6:who==15?7:who==17?4:2.5f;
                int dark=Tone(who==0?"462D24":who==4?"332721":"241E20");
                int mid=Tone(who==0?"694735":who==4?"463833":"372C29");
                int lit=Tone(who==0?"855945":"574538");
                // Trace the jaw instead of covering the photographed moustache.
                var jaw=new[]{V(76,-19,23),V(75,-39,26),V(70,-57,32),V(63,-73,42),
                    V(55,-84,54),V(45,-93,66),V(35,-99,74),V(26,-104,82),V(15,-107,87),V(0,-109,89)};
                foreach(float side in new[]{-1f,1f}){
                    for(int i=0;i<170;i++){
                        float u=J(0,8.999f);int a=FloorToInt(u);
                        var p=Vector3.Lerp(jaw[a],jaw[a+1],u-a);
                        float h=J(-1,15);
                        p+=V(J(-2,2),h,J(-4,1)+.26f*h);
                        p.x*=side;
                        float length=volume*(.41f+.68f*u/9)*J(.58f,1.08f);
                        var d=V(-side*J(-.7f,3.3f),-length,1.3f+J(-1,1));
                        var q=p+d+V(0,-h*.39f,.35f);
                        var midp=Vector3.Lerp(p,q,.52f)+V(J(-1,1),0,J(.15f,1.6f));
                        float w=volume>6?.67f:.45f;
                        Strand(new[]{p,midp,q},new[]{w,w*.72f,.06f},i%9==0?lit:i%3==0?mid:dark,3,1);
                    }
                }
            }

            public Sculpt(int index)
            {
                who=index;dice=new System.Random(5201+index*239);
                Colours("201B20","302526","453433","60463B");
                switch(who){
                    case 0: // Eduardo · corte muy corto y entradas
                        Colours("322525","44302B","5B4437","715448");
                        Buzz(81,true);break;
                    case 1: Garrison();break;                             // Roberto
                    case 2: Winter();break;                               // Ramón
                    case 3:                                                // Pepe
                        Colours("74462F","AD7650","C89563","E2B678");Curls();break;
                    case 4:                                                // Carlos R.
                        Colours("17151B","211E23","3C3332","473D38");
                        Quiff(-8,-11,68,-7,.89f);break;
                    case 5:                                                // Jose Alberto
                        Colours("38251D","573829","704934","87593C");
                        Quiff(5,14,79,0);break;
                    case 6:                                                // Rubén
                        Colours("312124","473133","654A43","7A594C");
                        Quiff(6,-15,68,17,1,true);break;
                    case 7: BallCap();break;                               // Manuel
                    case 8:                                                // Martin
                        Colours("17191C","252729","384141","53534A");
                        Quiff(39,-34,73,26,1.04f);break;
                    case 9: Quiff(9,8,74,4);break;                          // Stivo
                    case 10:                                               // Carlos M.
                        Colours("2C2021","452D25","684331","7E5340");
                        Quiff(24,39,73,13,1.04f);break;
                    case 11:                                               // Alex
                        Colours("42261C","5E3325","7A4730","975F43");
                        LongHair(true);break;
                    case 12: Jester();break;                               // Alejandro
                    case 13:                                               // María
                        Colours("18161D","282329","373036","46373C");
                        LongHair(false);break;
                    case 14: SunHat();break;                               // Juan
                    case 15:                                               // Iván
                        Colours("17151C","211C21","302629","403334");
                        Quiff(32,38,77,9);break;
                    case 16:                                               // David
                        Colours("271B19","412B22","593D2C","7D563C");
                        Quiff(36,-12,78,26);break;
                    default:                                               // Ezequiel
                        Colours("211D21","33272A","453336","644540");
                        Quiff(8,33,86,2);break;
                }
            }
            public Style Bake(bool phantom)
            {
                hairEnd=pos.Count;
                Ear(-1);Ear(1);int earEnd=pos.Count;
                if(who==0||who==2||who==4||who==8||who==14||who==17)Frames();
                if(who==5)Respirator();
                Beard();
                if(who==0&&!phantom)Cigar();
                var m=new Mesh{name="Cabello "+who};
                m.SetVertices(pos);m.SetUVs(0,uv);m.SetTriangles(tri,0);
                var tags=new Color32[pos.Count];
                for(int i=0;i<pos.Count;i++){
                    int tone=FloorToInt(uv[i].x*32);
                    int tag=i>=hairEnd&&i<earEnd?3:tone==glassTone?2:tone<=sheen?1:0;
                    tags[i]=new Color32(255,255,255,(byte)tag);
                }
                m.SetColors(tags);
                if(who==11||who==13){
                    var weights=new BoneWeight[pos.Count];
                    for(int i=0;i<pos.Count;i++){
                        float w=i<hairEnd?SmoothStep(0,1,InverseLerp(-.021f,-.23f,pos[i].y)):0;
                        weights[i]=w>.5f?new BoneWeight{boneIndex0=1,boneIndex1=0,weight0=w,weight1=1-w}:
                            new BoneWeight{boneIndex0=0,boneIndex1=1,weight0=1-w,weight1=w};
                    }
                    m.bindposes=new[]{Matrix4x4.identity,Matrix4x4.identity};
                    m.boneWeights=weights;
                }
                m.RecalculateNormals();
                var normals=m.normals;
                for(int i=0;i<hairEnd;i++)if(tags[i].a==1){
                    var p=pos[i];
                    float w=SmoothStep(0,1,InverseLerp(-.051f,.071f,p.y));
                    var shell=new Vector3(p.x*1.24f,p.y-.004f,p.z+.011f).normalized;
                    normals[i]=Vector3.Lerp(normals[i],shell,.15f+.55f*w).normalized;
                }
                m.normals=normals;
                m.RecalculateBounds();m.UploadMeshData(true);
                const int W=64,H=64;
                var t=new Texture2D(32*W,H,TextureFormat.RGBA32,true);
                t.name="Tonos "+who;t.filterMode=FilterMode.Bilinear;t.wrapMode=TextureWrapMode.Clamp;
                var pixels=new Color32[t.width*H];
                for(int i=0;i<palette.Count;i++){
                    Color c=Studio.Hex(palette[i]);
                    if(phantom)c=Color.Lerp(Studio.Hex("10111E"),Studio.Hex("515972"),c.grayscale);
                    for(int y=0;y<H;y++)for(int x=0;x<W;x++){
                        float f=(float)y/H;
                        float phase=x+.96f*Sin(y*.083f+x*.044f)+.23f*Sin(.16f*y-x*.076f);
                        float value=i<=sheen?
                            (.82f+.23f*Sin(PI*f))*(.933f+.148f*Sin(phase*1.12f)+.101f*Cos(phase*2.52f)+.09f*Sin(phase*.48f)+.162f*Scatter()):
                            .99f+.02f*Scatter();
                        var color=c*value;color.a=1;
                        pixels[y*t.width+i*W+x]=color;
                    }
                }
                t.SetPixels32(pixels);t.Apply(true,true);
                var mat=new Material(Studio.Paint("FFFFFF")){name="Peinado "+who};
                var shader=Resources.Load<Shader>("Retrato");
                if(!phantom&&shader&&shader.isSupported){
                    mat.shader=shader;
                    mat.SetColor("_BaseColor",new Color(1,1,1,.2f));
                }
                mat.SetTexture("_BaseMap",t);
                mat.SetFloat("_Smoothness",.265f);
                return new Style{mesh=m,material=mat,tones=t};
            }
        }
    }
}
