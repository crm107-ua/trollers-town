using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    // Fictional silhouettes built directly into mesh buffers. Local axes are
    // +Z forward and +Y up, the same basis as Friday's item transform.
    internal sealed partial class WeaponSculpt
    {
        const float Tau=2*PI;
        static Vector3 P(float x,float y,float z)=>new Vector3(x,y,z);
        static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
        static Color32 Finish(uint colour,byte kind)
            =>new Color32((byte)(colour>>16),(byte)(colour>>8),(byte)colour,kind);
        static readonly Color32
            Blue=Finish(0x364553,1), Hot=Finish(0x555F67,1), Dark=Finish(0x22292F,1),
            Edge=Finish(0x9BA8A9,2), Tin=Finish(0x78838A,2), Burn=Finish(0x282E33,3),
            Gold=Finish(0xC19753,2), Brass=Finish(0xAB7040,2), Copper=Finish(0xA96946,3),
            Coal=Finish(0x171C21,8), Ink=Finish(0x090D12,8), Rubber=Finish(0x262D33,8),
            Walnut=Finish(0x874325,4), Burl=Finish(0xAF6333,4), Rose=Finish(0x66371D,4),
            Teal=Finish(0x177D7C,1), Cyan=Finish(0x54F8D3,6), Amber=Finish(0xFF9952,6),
            Orange=Finish(0xD85823,0), Red=Finish(0xAC3426,0), Paper=Finish(0xEFDBAA,0),
            Green=Finish(0x4D614C,0), Olive=Finish(0x364035,0), Tan=Finish(0xAE8F67,0),
            Sand=Finish(0xCFB185,0), Grey=Finish(0x606766,0), Steel=Finish(0x929DA2,1),
            Lens=Finish(0x123446,5), Glass=Finish(0x16544F,5), Cloth=Finish(0x34414C,7),
            Leather=Finish(0x4B3A2D,7), Seam=Finish(0x746B58,7), Glove=Finish(0x252A2E,7),
            Fire=Finish(0xFF8323,10), Flame=Finish(0xFFDE82,10), Glow=Finish(0xFF6525,6);
        readonly List<Vector3> pos=new List<Vector3>(6200);
        readonly List<Vector2> uv=new List<Vector2>(6200);
        readonly List<Color32> tint=new List<Color32>(6200);
        readonly List<int> tris=new List<int>(15500);
        readonly List<(int a,int b)> joins=new List<(int,int)>();
        static readonly Color32[] Signal={Teal,Gold,Orange,Green,Sand};

        void V(Vector3 p,Color32 colour,float u,float v)
        {
            pos.Add(p*.001f);uv.Add(new Vector2(u,v));tint.Add(colour);
        }
        void Tri(int i,int j,int k){tris.Add(i);tris.Add(j);tris.Add(k);}
        void Link(int a,int b,int sides)
        {
            for(int j=0;j<sides;j++){
                Tri(a+j,a+j+1,b+j);
                Tri(b+j,a+j+1,b+j+1);
            }
        }
        void Cap(int start,int n,Color32 colour,bool forward)
        {
            int k=pos.Count;
            for(int i=0;i<n;i++){
                float angle=i*Tau/n;
                pos.Add(pos[start+i]);uv.Add(new Vector2(.5f+.5f*Cos(angle),.5f+.5f*Sin(angle)));
                tint.Add(colour);
            }
            for(int i=1;i<n-1;i++){
                if(forward)Tri(k,k+i,k+i+1);else Tri(k,k+i+1,k+i);
            }
        }

        // Axis sweeps with a parallel-transport frame for curved grip straps,
        // glove fingers and piping. End rings have independent shading normals.
        readonly struct Cut
        {
            public readonly Vector3 centre;
            public readonly float w,h;
            public Cut(Vector3 p,float x,float y){centre=p;w=x;h=y;}
        }
        static Cut R(float z,float w,float h,float y=0,float x=0)=>new Cut(P(x,y,z),w,h);
        static Cut Slice(Vector3 p,float r)=>new Cut(p,r,r);

        void Sweep(Color32 colour,int n,Vector3 up,float fillet,params Cut[] stations)
        {
            int start=pos.Count;
            Vector3 vertical=up;
            float travel=0;
            for(int k=0;k<stations.Length;k++){
                var row=stations[k];
                Vector3 forward=(stations[Min(stations.Length-1,k+1)].centre-
                                 stations[Max(0,k-1)].centre).normalized;
                if(Abs(Vector3.Dot(vertical,forward))>.993f)
                    vertical=Abs(forward.z)<.88f?Z:X;
                Vector3 right=Vector3.Cross(vertical,forward).normalized;
                vertical=Vector3.Cross(forward,right).normalized;
                if(k>0)travel+=(row.centre-stations[k-1].centre).magnitude;
                int first=pos.Count;
                joins.Add((first,first+n));
                float radius=Min(fillet,Min(row.w,row.h));
                for(int j=0;j<=n;j++){
                    int i=j%n;
                    float a=Tau*i/n;
                    float dx,dy;
                    if(fillet>0){
                        int q=n/4;
                        int quadrant=i/q;
                        a=(quadrant+(float)(i%q)/(q-1))*(PI*.5f);
                        dx=(quadrant==1||quadrant==2?-1:1)*(row.w-radius)+Cos(a)*radius;
                        dy=(quadrant<2?1:-1)*(row.h-radius)+Sin(a)*radius;
                    }else{
                        dx=Cos(a)*row.w;dy=Sin(a)*row.h;
                    }
                    var point=row.centre+right*dx+vertical*dy;
                    V(point,colour,travel/174f,(float)j/n*(row.w+row.h)*.025f);
                }
                if(k>0)Link(first-n-1,first,n);
            }
            Cap(start,n,colour,false);
            Cap(pos.Count-n-1,n,colour,true);
        }
        void Case(Color32 c,float x,float y,float z,float w,float h,float d,float r=3,float pitch=0,float roll=0,float yaw=0)
        {
            var centre=P(x,y,z);
            var rot=Quaternion.Euler(pitch,yaw,roll);
            float a=w*.5f,b=h*.5f,half=d*.5f;
            float edge=Min(r*.46f,Min(.42f*half,.44f*Min(a,b)));
            Vector3 f=rot*Z;
            if(r<=.85f||Min(w,Min(h,d))<2.8f){
                Solid(c,centre,rot*X*a,rot*Y*b,rot*Z*half);return;
            }
            Sweep(c,12,rot*Y,r,
                new Cut(centre-f*half,a-edge,b-edge),new Cut(centre-f*(half-edge),a,b),
                new Cut(centre+f*(half-edge),a,b),new Cut(centre+f*half,a-edge,b-edge));
        }
        void Quad(Color32 c,Vector3 a,Vector3 b,Vector3 d,Vector3 e)
        {
            int k=pos.Count;
            V(a,c,0,0);V(b,c,.29f,0);V(d,c,.29f,.22f);V(e,c,0,.22f);
            Tri(k,k+1,k+2);Tri(k,k+2,k+3);
        }
        void Solid(Color32 c,Vector3 p,Vector3 a,Vector3 b,Vector3 d)
        {
            for(int i=0;i<3;i++){
                Quad(c,p+d-a-b,p+d+a-b,p+d+a+b,p+d-a+b);
                Quad(c,p-d-a+b,p-d+a+b,p-d+a-b,p-d-a-b);
                Vector3 saved=a;a=b;b=d;d=saved;
            }
        }
        void Wire(Color32 c,Vector3 a,Vector3 b,float r,int n=7)
            =>Sweep(c,n,Y,0,Slice(a,r),Slice(b,r));
        void Path(Color32 c,float r,params Vector3[] path)
        {
            var cuts=new Cut[path.Length];
            for(int i=0;i<cuts.Length;i++)cuts[i]=Slice(path[i],r);
            Sweep(c,6,Y,0,cuts);
        }
        void Tube(Color32 c,float x,float y,float a,float b,float r,int n=16)
            =>Wire(c,P(x,y,a),P(x,y,b),r,n);
        void Ring(Color32 c,float x,float y,float z,float width,float r,int n=16)
            =>Tube(c,x,y,z-width*.5f,z+width*.5f,r,n);
        void Screw(float x,float y,float z,float r=3.4f,Color32 c=default)
        {
            float s=Sign(x);
            Wire(c.a==0?Tin:c,P(x-1*s,y,z),P(x+1.12f*s,y,z),r,8);
            Wire(Ink,P(x+s,y,z),P(x+s*1.27f,y,z),r*.48f,6);
        }
        void Grooves(Color32 c,float x,float y,float z,float spacing,int count,float h,float width=2,float tilt=0)
        {
            for(int i=0;i<count;i++)Case(c,x,y,z+spacing*i,2,h,width,.4f,tilt);
        }
        void Rail(float y,float z,int count,float pitch=11,float w=33)
        {
            float d=count*pitch;
            Case(Burn,0,y,z,w-4,6,d+3,1.8f);
            for(int i=0;i<count;i++){
                float q=z-d*.5f+(i+.5f)*pitch;
                Case(Hot,0,y+4.4f,q,w,4.2f,pitch*.68f,.4f);
                if(i%3==1)Case(Tin,0,y+6.6f,q-.6f,w*.72f,.55f,1.3f,.2f);
            }
        }
        void Bore(float x,float y,float z,float r,Color32 colour)
        {
            Ring(colour,x,y,z-4,9,r,20);
            Ring(Tin,x,y,z+.77f,1.4f,r*.944f,20);
            Ring(Ink,x,y,z+1.53f,1,r*.761f,20);
            Ring(Coal,x,y,z+2,1,r*.63f,15);
            Ring(Ink,x,y,z+2.6f,.63f,r*.554f,14);
        }
        void Mark(float x,float y,float z,Color32 c)
        {
            float s=Sign(x);
            for(int i=-1;i<=1;i++)
                Case(c,x,y+.5f*i,z+5*i,1.1f,10.5f-Abs(i)*2.6f,2.38f,.3f,s*26);
        }
        void TopMark(float y,float z,Color32 c)
        {
            for(int i=-1;i<=1;i++)
                Case(c,i*4.5f,y,z,.95f,.71f,7+2.6f*i,.33f,0,0,-13);
        }
        Mesh FinishMesh(string label)
        {
            if(pos.Count==0)return null;
            var m=new Mesh{name="Arsenal · "+label};
            m.SetVertices(pos);m.SetUVs(0,uv);m.SetColors(tint);m.SetTriangles(tris,0);
            m.RecalculateNormals();
            var normals=m.normals;
            foreach(var pair in joins){
                var n=(normals[pair.a]+normals[pair.b]).normalized;
                normals[pair.a]=normals[pair.b]=n;
            }
            m.normals=normals;m.RecalculateBounds();
            WeaponLease.Record(m,tris.Count);
            m.UploadMeshData(true);
            tint.Clear();uv.Clear();pos.Clear();tris.Clear();joins.Clear();
            return m;
        }
    }
}
