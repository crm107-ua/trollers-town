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
            go.AddComponent<MeshFilter>().sharedMesh=item.mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial=item.material;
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
            int shade,baseTone,midTone,sheen;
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
            int Vertex(Vector3 p,int ink)
            {
                pos.Add(p*.001f);uv.Add(new Vector2((ink+.5f)/32f,.5f));return pos.Count-1;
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
                for(int k=0;k<path.Length;k++){
                    var t=(path[Min(k+1,path.Length-1)]-path[Max(0,k-1)]).normalized;
                    if(Abs(Vector3.Dot(t,normal))>.985f)
                        normal=Abs(t.z)<.87f?Vector3.forward:Vector3.right;
                    var a=Vector3.Cross(t,normal).normalized;
                    normal=Vector3.Cross(a,t).normalized;
                    int first=pos.Count;
                    for(int i=0;i<sides;i++){
                        float theta=Circle*i/sides;
                        Vertex(path[k]+widths[k]*(Sin(theta)*a+Cos(theta)*normal*flat),ink);
                    }
                    if(prev>=0)Connect(prev,first,sides);
                    prev=first;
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
                const int N=36;
                float[] line={front,front+4,front+1,front-3,front-8,43,20,-7,15,20,10,-16,-35,
                    nape*.73f,nape*.88f,nape*.93f,nape,nape+2,nape};
                int prev=-1;
                for(int row=-1;row<=8;row++){
                    int first=pos.Count;
                    for(int i=0;i<N;i++){
                        float theta=Circle*i/N;
                        int k=Min(i,N-i);
                        float low=Asin(Clamp(line[k]/120f,-.89f,.96f));
                        float a=Lerp(low,PI*.5f,Max(0,row)/8f);
                        float f=row<0?-1.5f:5.2f+volume*Max(0,Sin(a))*Max(0,Sin(a));
                        float weight=Cos(a);
                        int ink=taper && k>4 && row<2?midTone:row<1?shade:baseTone;
                        Vertex(V((90+f)*Sin(theta)*weight,(120+f)*Sin(a),-8+(102+f+Max(0,-Cos(theta))*5)*Cos(theta)*weight),ink);
                    }
                    if(prev>=0)Connect(prev,first,N);
                    prev=first;
                }
            }

            // Layers run from the hairline over the forehead to the crown. Each
            // profile controls the lift, part, length of the fringe and direction.
            void Quiff(float lift,float side,float front,float depth,float width=1,bool fringe=false)
            {
                Scalp(front,Max(1,lift*.2f));
                int sign=side<0?-1:1;
                for(int i=0;i<11;i++){
                    float f=(i-5)/5f,edge=Abs(f);
                    float x=f*62*width;
                    float h=lift*(1-.5f*edge*edge);
                    float y=front+J(-3,4)-edge*edge*18;
                    float z=70-22*edge*edge;
                    float drift=side*(1-.47f*edge);
                    var root=V(x,y+5,z-5);
                    var fore=V(x+drift*.14f,108+h*.71f,95+depth-31*edge*edge);
                    var crown=V(x*.90f+drift,136+h,27-depth*.2f);
                    var end=V(x*.84f+drift*.77f,98-edge*18,-69);
                    if(fringe){
                        root=V(x*.84f,96,-30);
                        fore=V(x+drift*.1f,147+h*.61f,15);
                        crown=V(x+drift*.63f,128+h*.28f,111-edge*23);
                        end=V(x*.91f+drift,Max(65,front+J(-7,9)+7*edge),94-edge*24);
                    }
                    int tone=i%3==0?midTone:baseTone;
                    Lock(root,fore,crown,end,12.4f+J(-1,2),tone,7,.82f);
                    if(i%2==1){
                        Vector3 trace=V(2*sign,10,5);
                        Lock(root+trace*.4f,fore+trace,crown+trace,end,4.7f,i%4==1?sheen:midTone,6,.6f);
                    }
                }
                for(int j=-1;j<=1;j+=2){
                    for(int i=0;i<4;i++){
                        float t=i*10f;
                        Lock(V(j*(76-t*.3f),47+t,32), V(j*(95-t*.56f),72+t,18),
                            V(j*(78-t*.45f),73+t,-65),V(j*(48-t*.3f),15+t,-94),
                            6.7f,i==0?shade:i==2?midTone:baseTone,5);
                    }
                }
            }
            void Buzz(float front,bool swept)
            {
                Scalp(front,1,-57,true);
                for(int i=-5;i<=5;i++){
                    float x=i*9.5f;
                    float f=Abs(x)/52;
                    float y=front-21*f*f;
                    float zz=Sqrt(Max(0,1-Pow(x/94,2)-Pow(y/125,2)))*106-8;
                    Lock(V(x,y,zz),V(x*.98f,135-17*f,zz-8),V(x*.8f,132-13*f,-29),
                        V(x*.72f+(swept?8:0),91,-78),3,i%3==0?midTone:baseTone,5,.64f);
                }
            }
            void Curls()
            {
                Scalp(83,6);
                // Short cut, blond curls concentrated above the temples.
                for(int row=0;row<4;row++){
                    int count=row==3?5:7;
                    for(int i=0;i<count;i++){
                        float x=(i-(count-1)*.5f)*20+J(-4,4);
                        float z=74-35*row+J(-4,4);
                        float top=133-Abs(x)*.27f-(row==0?34:row==1?9:row==2?0:8)+J(-5,5);
                        float r=J(13,18);
                        Vector3 c=V(x,top,z);
                        Bead(c,r*1.08f,r*1.1f,r,Ink(i+row),6,4);
                        var loop=new Vector3[8];var widths=new float[8];
                        for(int k=0;k<8;k++){
                            float ang=k*.88f+x;
                            loop[k]=c+V(r*.83f*Cos(ang),r*.78f*Sin(ang)+k*.86f,r*.54f+3*Cos(ang*.5f));
                            widths[k]=k==7?1.1f:4.7f;
                        }
                        Strand(loop,widths,i%3==1?midTone:sheen,4);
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
                    float seed=J(0,6);int steps=curly?15:10;
                    var path=new Vector3[steps+1];var widths=new float[steps+1];
                    for(int k=0;k<=steps;k++){
                        float t=(float)k/steps;
                        float bend=Min(1,t*3.8f);
                        float ang=t*(curly?24:10)+seed;
                        float wave=(curly?10:5.5f)*(1+t);
                        float wing=curly?35:13;
                        float reach=72+32*bend+wing*t;
                        float towards=Pow(Abs(2*s-1),5)*t*(curly?114:69);
                        float x=side*reach+Cos(ang)*wave;
                        float z=back*(reach+5)-10+Sin(ang)*wave+towards;
                        path[k]=V(x,Lerp(91,-extent,t),z);
                        widths[k]=(curly?21:17)*(k==steps?.06f:1-.26f*t);
                    }
                    Strand(path,widths,Ink(i),5,.92f);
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
            public Sculpt(int index)
            {
                who=index;dice=new System.Random(5201+index*239);
                Colours("201B20","302526","453433","60463B");
                switch(who){
                    case 0: // Eduardo · corte muy corto y entradas
                        Colours("322525","44302B","5B4437","715448");
                        Buzz(104,true);break;
                    case 1: Garrison();break;                             // Roberto
                    case 2: Winter();break;                               // Ramón
                    case 3:                                                // Pepe
                        Colours("74462F","AD7650","C89563","E2B678");Curls();break;
                    case 4:                                                // Carlos R.
                        Colours("17151B","211E23","3C3332","473D38");
                        Quiff(-5,-5,69,-11,.92f);break;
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
                var m=new Mesh{name="Cabello "+who};
                m.SetVertices(pos);m.SetUVs(0,uv);m.SetTriangles(tri,0);
                m.RecalculateNormals();m.RecalculateBounds();m.UploadMeshData(true);
                var t=new Texture2D(32,1,TextureFormat.RGBA32,false);
                t.name="Tonos "+who;t.filterMode=FilterMode.Point;t.wrapMode=TextureWrapMode.Clamp;
                for(int i=0;i<32;i++){
                    Color c=Studio.Hex(palette[Min(i,palette.Count-1)]);
                    if(phantom)c=Color.Lerp(Studio.Hex("10111E"),Studio.Hex("515972"),c.grayscale);
                    t.SetPixel(i,0,c);
                }
                t.Apply(false,true);
                var mat=new Material(Studio.Paint("FFFFFF")){name="Peinado "+who};
                mat.SetTexture("_BaseMap",t);
                mat.SetFloat("_Smoothness",.19f);
                return new Style{mesh=m,material=mat,tones=t};
            }
        }
    }
}
