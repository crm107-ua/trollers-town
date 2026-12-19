using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    // All coordinates below are centimetres in the rest pose of a joint.
    // The local offsets remain precise even on the outskirts of the town.
    internal sealed partial class InfectadoForma
    {
        readonly int k;
        readonly bool low;
        readonly Vector3[] basePos=new Vector3[16];
        readonly List<Vector3> pos;
        readonly List<Vector2> uv;
        readonly List<Color32> col;
        readonly List<BoneWeight> bind;
        readonly List<int> tri;
        readonly int shirt,trim,pants,flesh,hair,mark;
        const int Cloth=0x2000000,Skin=0x1000000,Wet=0x3000000,Shell=0x8000000;
        const int Blood=Wet+0x611E22,Dark=0x19171C,
            Leather=0x342E2E,Shadow=Skin+0x795E54,Scab=Wet+0x6E3031;
        static readonly int[] tops={0x784239,0x446764,0xA67E45,0x525E71,0x535744,0x9E9685},
            legs={0x273440,0x2F3935,0x403531,0x3D3B4B,0x525342,0x483035},
            trimColor={0x3E2726,0xABC3B8,0xDFD581,0x1D283C,0x252A26,0x705D50},
            skins={0xAE9783,0xB7B6A8,0x8C7662,0xA2A29A,0x878F78,0xBEA18D},
            locks={0x2D2423,0x523B32,0x372F29,0x463631,0x31332B,0x857663};
        int joint,other;
        static Vector3 P(float x,float y,float z)=>new Vector3(x,y,z);

        internal InfectadoForma(int style,bool far,Transform[] bones)
        {
            k=style;low=far;
            int n=low?2400:5700;
            pos=new List<Vector3>(n);col=new List<Color32>(n);uv=new List<Vector2>(n);
            bind=new List<BoneWeight>(n);tri=new List<int>(n*5);
            shirt=Cloth+tops[k];pants=Cloth+legs[k];trim=Cloth+trimColor[k];
            flesh=Skin+skins[k];hair=locks[k];
            mark=k%2==0?1:-1;
            basePos[0]=Vector3.up*.914f;
            for(int i=1;i<16;i++){
                int parent=i<4?i-1:(i-4)%6==0?1:(i-4)%6==3?0:i-1;
                basePos[i]=basePos[parent]+bones[i].localPosition;
            }
        }
        void Bone(int a,int b=-1){joint=a;other=b<0?a:b;}
        void Add(Vector3 p,int ink,float mix=0)
        {
            Vector3 v=basePos[joint]+p*.01f;
            pos.Add(v);
            int surface=ink>>24;
            if(surface==16)
                // Unroll the rear panel outside the range of the front lapels.
                uv.Add(new Vector2(p.x,p.y-2.8f*Max(-p.z,0)));
            else if(surface==7 || surface==9 || surface==10)
                uv.Add(new Vector2(p.x,p.y));
            else uv.Add(new Vector2(v.x+v.z*.53f,v.y-.21f*v.z)*2.31f);
            col.Add(new Color32((byte)(ink>>16),(byte)(ink>>8),(byte)ink,(byte)(ink>>24)));
            if(mix>.5f)bind.Add(new BoneWeight{boneIndex0=other,boneIndex1=joint,weight0=mix,weight1=1-mix});
            else bind.Add(new BoneWeight{boneIndex0=joint,boneIndex1=other,weight0=1-mix,weight1=mix});
        }
        void Tri(int a,int b,int c){tri.Add(a);tri.Add(b);tri.Add(c);}
        void Join(int start,int n,int rows)
        {
            for(int r=1;r<rows;r++){
                int p=start+(r-1)*n;
                for(int i=0;i<n;i++){
                    int a=p+i,b=p+(i+1)%n;
                    Tri(a,b,a+n);Tri(b,b+n,a+n);
                }
            }
            int top=start+(rows-1)*n;
            for(int j=1;j<n-1;j++){
                Tri(start,start+j+1,start+j);
                Tri(top,top+j,top+j+1);
            }
        }
        readonly struct Ring
        {
            public readonly float y,w,d,z,x,mix,rip;
            public Ring(float y,float w,float d,float z,float x,float mix,float rip)
            {this.y=y;this.w=w;this.d=d;this.z=z;this.x=x;this.mix=mix;this.rip=rip;}
        }
        static Ring R(float y,float w,float d,float z=0,float x=0,float mix=0,float rip=0)
            =>new Ring(y,w,d,z,x,mix,rip);
        void Form(int ink,int sides,params Ring[] rings)
        {
            int n=low?Max(5,sides/2):sides;
            int start=pos.Count;
            foreach(var r in rings){
                for(int i=0;i<n;i++){
                    float a=2*PI*i/n;
                    float rag=r.rip*(.32f*Sin(3*a+k)-.72f*Pow(Abs(Cos(5.3f*a+joint)),6));
                    float ease=1;
                    int tone=ink;
                    if(((ink>>24)==2 || (ink>>24)==7 || (ink>>24)>=9) && sides>=10){
                        float crease=Sin(5*a+.12f*r.y+joint)+.54f*Cos(8*a-.084f*r.y);
                        ease+=crease*.021f;
                        tone=Tone(ink,0x241F21,Max(0,-crease)*.12f)|(ink&0x10000000);
                    }
                    if((ink>>24)==2 && (joint==4||joint==10) && r.y<-12)
                        tone=Tone(tone,0x231F20,.19f*Clamp01((-r.y-12)/9));
                    Add(P(r.x+Sin(a)*r.w*ease,r.y+rag,r.z+Cos(a)*r.d*ease),tone,r.mix);
                }
            }
            Join(start,n,rings.Length);
        }
        void Oval(int ink,float x,float y,float z,float w,float h,float d,int n=8)
        {
            Form(ink,n,R(y-h,w*.26f,d*.26f,z,x),R(y-h*.38f,w*.96f,d*.96f,z,x),
                R(y+h*.31f,w,d,z,x),R(y+h,w*.31f,d*.31f,z,x));
        }
        void Strand(int ink,Vector3 a,Vector3 b,float w,float tip=-1)
        {
            int start=pos.Count, n=low?3:5;
            if(tip<0)tip=w;
            var axis=(b-a).normalized;
            var q=Vector3.Cross(axis,Abs(axis.y)<.9f?Vector3.up:Vector3.forward).normalized;
            var v=Vector3.Cross(axis,q);
            for(int j=0;j<2;j++)for(int i=0;i<n;i++){
                float angle=2*PI*i/n;
                Add((j==0?a:b)+(q*Cos(angle)+v*Sin(angle))*(j==0?w:tip),ink);
            }
            Join(start,n,2);
        }
        void Body()
        {
            Bone(0);
            Form(pants,12,R(-9,12,8),R(-4,17.1f,11.8f,-.5f),R(8,15.2f,10.3f));
            Bone(1,0);
            float w=k==2||k==4?20.4f:k==1?16.8f:18.3f;
            float hem=k==5?-21:k==1?-14:-9;
            int coat=((k==2?7:k==4?9:k==1||k==5?16:10)<<24)+tops[k];
            Form(coat,low?20:28,R(hem,w,13.3f,-.6f,0,.68f,4.2f),R(-5,w*.94f,12.85f,0,0,.44f),
                R(-1,w*.98f,13.2f,0,0,.29f),R(4,w*.91f,12.1f,0,0,.12f),
                R(7,w*.925f,12.8f,.3f),R(9,w*.902f,11.67f,.32f),R(13,w*.908f,11.65f,.4f),
                R(18,w*.93f,12.12f,.72f),R(22,w*.98f,12.7f,.7f),R(29,w,13.4f,.3f),
                R(36,w*1.07f,11.4f,-.4f),R(39.2f,19.7f,10.36f),R(41.36f,16.9f,9.3f),
                R(43.6f,11.2f,8.31f,.62f),R(45.31f,8.6f,7.48f,1.52f));
            Bone(1,2);
            Form(Tone(flesh,0x675C51,.19f),20,R(40.9f,8.9f,6.63f),R(44.3f,7.36f,6.85f,1.57f),
                R(47.3f,6.29f,6.34f,2.1f,0,.12f),R(52,5.96f,6.17f,3.98f,0,.44f),R(57,5.92f,6.74f,4.24f,0,.79f));
            Bone(1);
            Form(Tone(shirt,Dark,.28f),20,R(43.4f,10.37f,8.26f,1.12f),R(44.72f,9.57f,8.11f,1.33f),
                R(45.86f,8.54f,7.79f,1.59f),R(46.43f,8.16f,7.37f,1.83f));
            Form(Tone(shirt,Dark,.51f),20,R(46.41f,8.19f,7.39f,1.83f),R(46.67f,7.81f,7.11f,1.83f));
            if(k==0||k==3){
                Form(trim,12,R(31,11,5,-11),R(39,16,10,-8),R(45,13,9,-7),R(49,10,7,-6));
                if(k==3)Form(trim,14,R(39,13,9,-5),R(51,13.4f,11,-4),R(63,12.6f,11,-2),R(70,9,7,-1));
            }
            if(k==4)for(int s=-1;s<2;s+=2){
                Oval(Leather,s*11,21,11.8f,5.5f,7,2.4f);
                Strand(trim,P(s*13,40,8.9f),P(s*11,21,13),2.1f);
            }
            if(low)return;
            if(k==0||k==3)for(int s=-1;s<2;s+=2){
                Strand(trim,P(s*4,45,9.2f),P(s*3.1f,36,11.77f),.29f,.22f);
                Strand(trim,P(s*3.1f,36,11.77f),P(s*3.48f,28+s,14.04f),.22f,.19f);
            }
        }
        void Skull()
        {
            int faceStart=col.Count;
            Visage();
            // The six face variants occupy material slots 6, 11..15 in
            // vertex alpha. All still share the same shader, atlas and draw.
            if(k!=0)for(int j=faceStart;j<col.Count;j++){
                Color32 shade=col[j];
                if(shade.a==6){shade.a=(byte)(10+k);col[j]=shade;}
            }
            Bone(2);
            if(k==2){
                // Moulded work helmet. The curved peak extends only over
                // the brow. The shell narrows into a reinforced crown.
                int gold=Shell+0xBE832D, shade=Shell+0x855624;
                Form(Leather,22,R(4.41f,9.14f,10.34f,-.38f),R(5.37f,9.76f,11.11f,-.29f));
                Form(gold,28,R(4.73f,9.98f,11.51f,-.41f),R(5.38f,10.02f,11.63f,-.44f),
                    R(8.43f,9.88f,11.29f,-.58f),R(10.9f,9.08f,10.56f,-.76f),
                    R(12.88f,7.58f,8.72f,-.93f),R(14.1f,5.67f,6.46f,-1.16f),
                    R(14.72f,3.86f,4.11f,-1.17f),R(14.96f,1.69f,2.19f,-1.16f));
                Form(shade,28,R(4.51f,10.37f,11.98f,-.32f),R(4.78f,10.58f,12.22f,-.32f));
                Form(gold,28,R(4.77f,10.59f,12.24f,-.32f),R(5.25f,10.39f,12.04f,-.32f),R(5.36f,9.99f,11.6f,-.4f));
                Form(gold,24,R(4.33f,8.51f,5.62f,9.7f),R(4.66f,8.91f,5.83f,9.52f),R(4.86f,8.66f,5.25f,9.46f));
                if(!low){
                    for(int s=-1;s<2;s+=2){
                        var prev=P(s*2.15f,6.14f,10.52f);
                        for(int j=1;j<=16;j++){
                            float a=PI*j/16;
                            var q=P(s*2.15f,6.11f+8.94f*Sin(a),11.04f*Cos(a)-.62f);
                            Strand(Shell+0xC68A30,prev,q,.54f,.56f);prev=q;
                        }
                        for(int j=0;j<4;j++){
                            float z=.84f-j*1.33f;
                            float x=s*(9.94f-z*z*.038f);
                            Strand(Leather,P(x,7.09f,z),P(x-s*.22f,8.79f,z-.46f),.21f,.17f);
                        }
                    }
                }
            }else if(k==4){
                Form(Leather,14,R(5,9.8f,11.3f),R(11,10.4f,12),R(13.9f,8.8f,9.5f),R(15,4,5));
                Oval(trim,0,5.2f,10.2f,9.2f,1.1f,6.2f);
            }else if(k!=0){
                // Hairline follows the temples and dips behind the ears.
                int count=low?12:26,start=pos.Count;
                for(int r=0;r<5;r++)for(int j=0;j<count;j++){
                    float a=2*PI*j/count;
                    float line=Clamp01(.5f+.5f*Cos(a));
                    float y= -4.28f+11.17f*line+.37f*Sin(7*a+k)+.47f*Sin(2*a+k);
                    float t=r*.25f;
                    float w=8.68f*(1-.76f*t*t*t);
                    float depth=11.15f*(1-.74f*t*t*t);
                    Add(P(Sin(a)*w,Lerp(y,12.81f,t),Cos(a)*depth-1.22f),hair+0x11000000);
                }
                // Omit the bottom cap on the scalp so it cannot cut the face.
                for(int row=0;row<4;row++)for(int i=0;i<count;i++){
                    int a=start+row*count+i,b=start+row*count+(i+1)%count;
                    Tri(a,b,a+count);Tri(b,b+count,a+count);
                }
                int top=start+count*4;
                for(int i=1;i<count-1;i++)Tri(top,top+i,top+i+1);
                if(!low)for(int i=0;i<23;i++){
                    float a=i*2.39996f,x=Sin(a),z=Cos(a);
                    float y=z*5.71f+1.38f;
                    if(z>.48f)continue;
                    float end=k==1?-11.91f+Sin(i)*2.38f:y-1.44f;
                    int strand=Tone(hair,0xA58F76,.16f*(.5f+.5f*Sin(7*i)));
                    Strand(strand+0x11000000,P(x*8.34f,y+2.01f,z*10.91f-1.1f),P(x*8.84f+.52f*Sin(i),end,z*11.05f-1.42f),.62f,.35f);
                }
            }
        }
        void Arm(int i)
        {
            int s=i*2-1;
            int a=4+i*6;
            bool torn=s==mark;
            Bone(a,1);
            float hem=torn?-17:-24.4f;
            float cuff=torn?5.84f:5.38f;
            Form(shirt,16,R(hem,cuff,cuff+.31f,0,0,0,.94f),
                R(hem+1.6f,cuff+.32f,cuff+.77f),R(hem+2.42f,cuff+.17f,cuff+.51f),
                R(-12,6.28f,6.43f),R(-7,6.74f,7.09f),R(-3.1f,6.99f,7.31f,0,-s*.31f,.09f),
                R(.39f,6.32f,7.1f,0,-s*1.11f,.27f),R(2.42f,5.13f,6.32f,0,-s*2.42f,.47f),
                R(3.82f,3.21f,4.58f,0,-s*4.27f,.67f));
            Form(Tone(shirt,Dark,.33f),16,R(hem-.23f,cuff+.02f,cuff+.4f,0,0,0,.94f),
                R(hem+.42f,cuff+.13f,cuff+.53f,0,0,0,.59f));
            Bone(a,a+1);
            Form(flesh,10,R(-33.8f,3.68f,3.84f,-.41f,0,.64f),R(-30,4.25f,4.51f,-.63f,0,.43f),
                R(-23,4.36f,5.1f,-.82f),R(-17,5.4f,5.73f),R(-11,5.9f,5.93f));
            Bone(a+1,a);
            Form(flesh,11,R(-27.9f,2.78f,2.89f),R(-23,3.07f,3.19f),R(-14,3.52f,3.88f),
                R(-7,4.69f,4.91f),R(-2,4.57f,4.82f,-.37f,0,.22f),R(2.17f,3.63f,3.7f,-.7f,0,.57f));
            if(!torn)Form(Cloth+0x8B7963,14,R(-17.7f,3.57f,3.93f),R(-16.75f,3.99f,4.25f),R(-12.2f,4.16f,4.58f),
                R(-9.85f,4.56f,4.84f),R(-8.14f,4.81f,5.03f));
            Bone(a+2);
            // Metacarpals occupy the broad plane of the hand. Independent
            // phalanges curl towards the palm at different resting angles.
            Form(flesh,12,R(-10.31f,1.18f,3.27f),R(-8.41f,1.53f,4.28f),R(-5.3f,1.98f,4.19f),
                R(-2.31f,2.02f,3.27f),R(.81f,2.44f,2.88f));
            var thumb=P(-s*2.05f,-5.7f,4.21f);
            Strand(flesh,P(-s*.34f,-2.14f,1.76f),thumb,1.65f,1.28f);
            Strand(flesh,thumb,P(-s*3.18f,-8.71f,5.37f),1.32f,.92f);
            if(!low)Strand(flesh,P(-s*3.13f,-8.62f,5.32f),P(-s*3.84f,-10.51f,5.19f),.94f,.65f);
            for(int j=0;j<4;j++){
                float z=3.12f-j*2.035f;
                float length=j==3?.74f:j==1?1.06f:.95f;
                float curl=.40f*j+.21f*Sin(k+s+j);
                float radius=j==3?.81f:.986f;
                Vector3 p=P(s*.22f,-8.72f,z),q=p+P(-s*(.47f+curl*.52f),-4.1f*length,z*.13f);
                Vector3 r=q+P(-s*(1.16f+.64f*curl),-(2.39f-.74f*curl)*length,z*.055f);
                Vector3 t=r+P(-s*1.45f,-1.27f+.99f*curl,-.11f);
                Strand(flesh,p,q,radius,radius*.84f);
                if(low){Strand(flesh,q,t,radius*.82f,.55f);continue;}
                Strand(flesh,q,r,radius*.87f,radius*.72f);
                Strand(Tone(flesh,0x6E403F,.42f),r,t,radius*.76f,radius*.61f);
                Oval(Tone(flesh,0x865B50,.32f),q.x,q.y,q.z,radius*.86f,.81f,radius*.83f,6);
                Strand(Tone(flesh,Shadow,.37f),P(s*1.62f,-3.22f,z*.66f),P(s*1.28f,-8.5f,z),.14f,.22f);
            }
        }
        void Leg(int i)
        {
            int s=2*i-1,a=7+i*6;
            bool rip=s==mark && (k==0||k==3||k==5);
            Bone(a,0);
            Form(pants,12,R(rip?-38:-41,6.91f,7.23f,0,0,0,rip?5:1),R(-30,7.28f,7.72f),
                R(-24,7.35f,8.06f),R(-13,8.6f,9.21f),R(-4,9.62f,10.43f,-1,0,.21f),
                R(3.2f,8.73f,9.4f,-.69f,0,.64f));
            Bone(a+1,a);
            float max=rip?-4:1;
            Form(rip?flesh:pants,10,R(-10,5.72f,5.7f),R(-3,6.25f,6.3f,.23f,0,.23f),
                R(1,6.3f,6.32f,.42f,0,.54f),R(8,6.5f,6.51f,0,0,.9f));
            Form(pants,11,R(-38,6.27f,6.62f,0,0,0,4.2f),R(-33.3f,5.9f,6.12f),R(-31,5.51f,5.34f),
                R(-21,6.07f,6.66f,-.61f),R(-13.7f,6.81f,7.43f,-1.16f),R(max,6.91f,7.04f,0,0,.23f,2.35f));
            if(!low){
                if(rip){
                    Oval(Blood,.87f,-.72f,5.62f,3.12f,4,1.03f);
                    Strand(Scab,P(3,-1,6.33f),P(-.41f,-6,5.31f),1.21f,.31f);
                }
                for(int j=0;j<3;j++)
                    Strand(Tone(pants,Dark,.12f),P(-4,-29+j*5,4.3f),P(4,-31+j*5,4.61f),.39f,.61f);
            }
            Bone(a+2);
            Form(Leather,12,R(-6,6.71f,13.43f,5.46f),R(-2,6.62f,13.01f,5.2f),
                R(1.69f,6.26f,10.54f,2.94f),R(5.13f,5.89f,6.29f),R(9,5.54f,6.26f));
            Form(Dark,12,R(-8.57f,6.38f,13.55f,5.41f),R(-6.3f,6.98f,13.79f,5.41f),R(-5.41f,6.79f,13.58f,5.41f));
            if(!low)for(int j=0;j<3;j++)
                Strand(Cloth+0x81786C,P(-3,.74f+j,13-j*2.15f),P(3,1.11f+j,12.74f-j*2.15f),.34f);
        }
        internal Mesh Make()
        {
            Body();Skull();
            for(int i=0;i<2;i++){Leg(i);Arm(i);}
            var m=new Mesh{name="Infectado "+(k+1)+(low?" · lejos":" · detalle")};
            var rest=new Matrix4x4[basePos.Length];
            for(int j=0;j<rest.Length;j++)rest[j]=Matrix4x4.Translate(-basePos[j]);
            m.SetVertices(pos);m.SetUVs(0,uv);m.SetColors(col);m.SetTriangles(tri,0);
            m.bindposes=rest;m.boneWeights=bind.ToArray();
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }
    }
}
