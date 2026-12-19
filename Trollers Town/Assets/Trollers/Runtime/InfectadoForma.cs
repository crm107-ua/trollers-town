using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    // All coordinates below are centimetres in the rest pose of a joint.
    // The local offsets remain precise even on the outskirts of the town.
    internal sealed class InfectadoForma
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
        const int Cloth=0x2000000,Skin=0x1000000,Wet=0x3000000,Lit=0x4000000;
        const int Lip=Wet+0x66323B,Blood=Wet+0x611E22,Dark=0x19171C,
            Ivory=0xE2CA9D,Leather=0x342E2E,Shadow=Skin+0x795E54,
            Cavity=0x291721,Scab=Wet+0x992E29,Glare=Lit+0xC59869;
        static readonly int[] tops={0x8B3D32,0x346568,0xA88740,0x546787,0x4C553E,0xA39A82},
            legs={0x273440,0x2F3935,0x403531,0x3D3B4B,0x525342,0x483035},
            trimColor={0x3E2726,0xABC3B8,0xDFD581,0x1D283C,0x252A26,0x705D50},
            skins={0xA6A083,0xA2A594,0x827561,0x969493,0x778478,0xBCA486},
            locks={0x2D2423,0x523B32,0x372F29,0x463631,0x31332B,0x857663};
        int joint,other;
        static Vector3 P(float x,float y,float z)=>new Vector3(x,y,z);

        internal InfectadoForma(int style,bool far,Transform[] bones)
        {
            k=style;low=far;
            int n=low?1700:5400;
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
            uv.Add(new Vector2(v.x+v.z*.67f,v.y-.53f*v.z)*2.1f);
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
                    Add(P(r.x+Sin(a)*r.w,r.y+rag,r.z+Cos(a)*r.d),ink,r.mix);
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
        void Strip(int ink,Vector3 a,Vector3 b,Vector3 c)
        {
            int i=pos.Count;
            Add(a,ink);Add(b,ink);Add(c,ink);
            Add(c,ink);Add(b,ink);Add(a,ink);
            Tri(i,i+1,i+2);Tri(i+3,i+4,i+5);
        }
        void Body()
        {
            Bone(0);
            Form(pants,12,R(-9,12,8),R(-4,17.1f,11.8f,-.5f),R(8,15.2f,10.3f));
            Bone(1,0);
            float w=k==2||k==4?20.4f:k==1?16.8f:18.3f;
            float hem=k==5?-21:k==1?-14:-9;
            Form(shirt,20,R(hem,w,13.3f,-.6f,0,.68f,8),R(-5,w*.94f,12.85f,0,0,.44f),
                R(-1,w*.98f,13.2f,0,0,.29f),R(4,w*.91f,12.1f,0,0,.12f),
                R(13,w*.87f,11,.4f),R(22,w*.98f,12.7f,.7f),R(29,w,13.4f,.3f),
                R(36,w*1.08f,11.4f,-.4f),R(41.8f,17.8f,8.5f),R(45,8.2f,6.6f,1.3f));
            Bone(1);
            Form(flesh,12,R(41,8.7f,6.7f),R(47.3f,5.7f,5.9f,2),R(55,6.2f,6.6f,4.7f));
            Form(trim,14,R(41.5f,12.3f,9.7f),R(44.5f,9.5f,8.9f,1),R(47,7.8f,7,2));
            if(k==0||k==3){
                Form(trim,12,R(31,11,5,-11),R(39,16,10,-8),R(45,13,9,-7),R(49,10,7,-6));
                if(k==3)Form(trim,14,R(39,13,9,-5),R(51,13.4f,11,-4),R(63,12.6f,11,-2),R(70,9,7,-1));
            }
            if(k==1||k==5){
                for(int s=-1;s<2;s+=2){
                    Strip(trim,P(0,20,14.4f),P(s*6.2f,46,9.2f),P(s*13.4f,39,9.5f));
                    Strip(Cloth+0xD5C9AE,P(0,19,14.9f),P(0,43,11.1f),P(s*6.5f,45,10.1f));
                }
            }
            if(k==2||k==4){
                for(int i=0;i<2;i++){
                    float y=11+14*i;
                    Form(k==2?trim:Leather,14,R(y,w*(.916f+.12f*i),12.2f+1.6f*i,.38f),
                        R(y+3.4f,w*(.94f+.1f*i),12.55f+1.6f*i,.43f));
                }
                if(k==4)for(int s=-1;s<2;s+=2){
                    Oval(Leather,s*11,21,11.8f,5.5f,7,2.4f);
                    Strand(trim,P(s*13,40,8.9f),P(s*11,21,13),2.1f);
                }
            }
            // Torn layers over the ribs. Jagged tips are actual silhouette.
            Oval(Blood,6*mark,28,12.7f,5.5f,7,1.43f);
            if(low)return;
            for(int s=-1;s<2;s+=2){
                Strand(Shadow,P(s*5,52,7.2f),P(s*2,44,8.5f),1.25f,.76f);
                Strand(trim,P(s*16,41,5.4f),P(s*8,44,7.5f),.66f,1.35f);
                for(int j=0;j<3;j++)
                    Strip(trim,P(s*(w-1),7+j*3,3),P(s*(w-3),-3+j*3,8),P(s*(w+1),-13+j*3,6));
            }
            for(int i=0;i<5;i++){
                float y=23+i*2.35f;
                float z=14.32f-Abs(i-2)*.34f;
                Strand(i==1||i==4?Lip:Scab,P(mark*2.3f,y-1,z),P(mark*10,y+1,z-.9f),.68f,.24f);
                Strip(shirt,P(mark*9,y+1,z-.55f),P(mark*11,y+2,z-1.6f),P(mark*13,y-3,z+1.3f));
                Strand(Blood,P(mark*(3+i),y,z-.31f),P(mark*(2+i),15+i,12.36f),.58f,.07f);
            }
        }
        void Skull()
        {
            Bone(2);
            Form(flesh,18,R(-7.3f,4.6f,5.2f,2.7f),R(-5.3f,6.5f,7.8f,1.8f),
                R(-2.2f,7.4f,9.5f,.14f),R(-.38f,8.4f,9.75f,-.47f),
                R(2.5f,8.55f,9.7f,-.89f),R(4.6f,8.84f,10.4f,-.7f),
                R(8.9f,8.3f,9.6f,-.98f),R(11.9f,5.8f,7.1f,-1.3f),R(13,2.3f,3.8f,-1.1f));
            Form(Shadow,8,R(-3.9f,1.25f,1.1f,10.3f),R(-2.7f,1.78f,1.7f,10.46f),R(2.9f,1,1.2f,8.87f));
            Oval(Cavity,0,-6.8f,9.02f,4.94f,2.8f,1.42f,10);
            for(int s=-1;s<2;s+=2){
                float j=s==mark?.46f:0;
                Oval(Shadow,s*8.46f,-1.1f,-.31f,1.39f,2.95f,1.64f);
                Oval(Cavity,s*3.68f,1.07f,8.34f,3.25f,2.67f,1.28f,10);
                Oval(Glare,s*3.51f,.89f+j,9.31f,low?1.44f:1.25f,1.04f-j,.92f);
                Strand(flesh,P(s*.64f,2.44f+j,9.73f),P(s*6.71f,3.97f,6.15f),1.52f,.83f);
                if(low)continue;
                Oval(Dark,s*3.4f,1.02f+j,10.17f,.50f,.53f-j*.52f,.19f,6);
                Oval(Lit+0xD5D5C2,s*3.11f,1.39f+j,10.27f,.23f,.23f,.16f,5);
                Oval(Dark,s*.93f,-3.36f,11.49f,.65f,.43f,.51f,6);
                Strand(Shadow,P(s*1.88f,-.56f,9.18f),P(s*6.92f,-1.33f,6.47f),.62f,1.3f);
                Strand(Lip,P(s*2.5f,-4.58f,10.14f),P(s*6,-5.64f,6.33f),.57f,.95f);
                Strand(Blood,P(s*4,-.17f,9.39f),P(s*5,-3.61f,7.52f),.44f,.13f);
                for(int i=0;i<4;i++){
                    float x=s*(.48f+i*.91f),z=10.63f-.076f*x*x;
                    Strand(Ivory,P(x,-4.87f,z),P(x*.94f,-6.13f-.34f*Sin(i*3+s),z+.11f),.52f,.34f);
                }
            }
            if(!low){
                for(int i=0;i<6;i++){
                    float x=(3.13f+.55f*i)*mark,y=8.5f-i*.93f,z=8.32f-i*.24f;
                    Oval(i%2==0?Blood:Scab,x,y,z,1.62f,.93f,.74f,6);
                }
                for(int j=0;j<3;j++)Strand(Shadow,P(-4,4+j*1.11f,8.83f),P(3,4.8f+j*1.11f,9),.29f,.08f);
            }
            if(k==2){
                Form(Cloth+0xC68A32,16,R(4.9f,9.5f,11.4f),R(6.7f,10.53f,12.2f),R(12.8f,9.6f,11.2f),R(15,5.7f,6.9f));
                Form(trim,18,R(4.9f,11.1f,13.4f,1.37f),R(5.78f,11.3f,13.9f,1.45f));
            }else if(k==4){
                Form(Leather,14,R(5,9.8f,11.3f),R(11,10.4f,12),R(13.9f,8.8f,9.5f),R(15,4,5));
                Oval(trim,0,5.2f,10.2f,9.2f,1.1f,6.2f);
            }else if(k!=0){
                Form(hair,14,R(2.6f,9.34f,9.8f,-2.41f,0,0,4.3f),R(8.6f,9.44f,10.9f,-1),
                    R(12,7.42f,8.73f,-1),R(13.9f,3.15f,4.73f,-1));
                for(int i=0;i<(low?4:11);i++){
                    float a=i*2.4f;
                    float x=Sin(a)*8.71f,z=Cos(a)*9.49f-1.3f;
                    Strand(hair,P(x*.9f,9.45f,z),P(x*1.18f,(k==1?-12:1)+4*Sin(i),z-1.23f),2,.35f);
                }
            }
            Bone(3);
            Form(flesh,12,R(-7,3.7f,3.6f,4.24f),R(-5.9f,5.2f,5.74f,3.1f),
                R(-3.81f,5.78f,5.61f,2.79f),R(-2.9f,5.74f,4.71f,2.65f));
            Oval(Lip,0,-3.1f,5,4.61f,1.2f,3.67f);
            for(int s=-1;s<2;s+=2)
                Strand(Blood,P(s*6.63f,.41f,1.27f),P(s*4,-4.5f,7.41f),1.14f,.72f);
            if(!low)for(int i=-3;i<=3;i++)
                Strand(Ivory,P(i,-3.27f,8-.08f*i*i),P(i,-1.98f+.28f*Cos(i),8.1f-.08f*i*i),.51f,.31f);
        }
        void Arm(int i)
        {
            int s=i*2-1;
            int a=4+i*6;
            bool torn=s==mark;
            Bone(a,1);
            Form(shirt,12,R(torn?-14:-25,6.53f,6.72f,0,0,0,5.1f),R(-11,6.54f,6.67f),
                R(-5,7.36f,7.71f),R(1.7f,7.48f,7.82f,0,0,.05f),R(5.5f,5.7f,6.1f,0,-s*1.35f,.2f),
                R(7.11f,3.8f,4.24f,0,-s*3.71f,.53f));
            Bone(a,a+1);
            Form(flesh,10,R(-33.8f,3.68f,3.84f,-.41f,0,.64f),R(-30,4.25f,4.51f,-.63f,0,.43f),
                R(-23,4.36f,5.1f,-.82f),R(-17,5.4f,5.73f),R(-11,5.9f,5.93f));
            if(!low){
                if(torn){
                    Oval(Blood,s*2.94f,-19,3.56f,2.4f,4,1.26f);
                    for(int j=0;j<4;j++)
                        Strand(Scab,P(s*4.25f,-18-j*1.21f,3.12f),P(s*.57f,-17-j*1.11f,5.66f),.59f,.24f);
                }
                for(int j=0;j<4;j++){
                    float y=(torn?-14:-24)-Sin(j*2.55f);
                    float x=Sin(j*1.08f)*6.31f*s,z=Cos(j*1.08f)*6.47f;
                    Strip(shirt,P(x-1.42f,y+4,z),P(x+1.86f,y+3,z),P(x*1.17f,y-5.3f,z*1.23f));
                }
            }
            Bone(a+1,a);
            Form(flesh,11,R(-27.9f,2.78f,2.89f),R(-23,3.07f,3.19f),R(-14,3.52f,3.88f),
                R(-7,4.69f,4.91f),R(-2,4.57f,4.82f,-.37f,0,.22f),R(2.17f,3.63f,3.7f,-.7f,0,.57f));
            if(!low){
                for(int j=-1;j<=1;j++){
                    Strand(Shadow,P(s*3.69f,-9,j*2.53f),P(s*2.68f,-25,j*1.31f),.44f,.14f);
                    if(!torn)Form(Cloth+0x847361,10,R(-14+j*3,4.42f,4.49f),R(-11+j*3,4.62f,4.82f,0,0,0,1.78f));
                }
                if(torn){
                    Strand(Scab,P(-2,-9,4.31f),P(2,-14,3.24f),1.04f,.61f);
                    Strand(Blood,P(1,-13,3.7f),P(.76f,-21,3.29f),.61f,.07f);
                }
            }
            Bone(a+2);
            Form(flesh,9,R(-9,2.06f,4.19f),R(-5,2.51f,4.23f),R(.86f,2.66f,2.69f));
            Strand(Shadow,P(-s*1.36f,-2.36f,2.06f),P(-s*4.73f,-7.76f,5.38f),1.29f,.81f);
            for(int j=0;j<4;j++){
                float z=2.88f-j*1.91f;
                float y=-14.28f+.47f*Abs(j-1)+Sin(2.5f*j+s);
                var p=P(s*.55f,y,z*1.36f);
                Strand(flesh,P(0,-7.53f,z),p,1.14f,.79f);
                if(!low){
                    var q=p+P(-s*2.32f,-2.83f,Sin(j));
                    Strand(Shadow,p,q,.84f,.68f);
                    Strand(Blood,q,q+P(-s*1.84f,-.84f,.16f),.67f,.18f);
                }
            }
        }
        void Leg(int i)
        {
            int s=2*i-1,a=7+i*6;
            bool rip=s==mark;
            Bone(a,0);
            Form(pants,12,R(rip?-35:-41,6.91f,7.23f,0,0,0,rip?7:2),R(-30,7.28f,7.72f),
                R(-24,7.35f,8.06f),R(-13,8.6f,9.21f),R(-4,9.62f,10.43f,-1,0,.21f),
                R(3.2f,8.73f,9.4f,-.69f,0,.64f));
            Bone(a+1,a);
            float max=rip?-6:1;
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
                    Strand(pants,P(-4,-31+j*6,4.3f),P(4,-33+j*6,4.61f),.87f,1.21f);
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
