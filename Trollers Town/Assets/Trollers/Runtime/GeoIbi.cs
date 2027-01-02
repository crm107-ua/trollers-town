using UnityEngine;
using System.IO;
using System.Collections.Generic;
namespace TT
{
    public sealed partial class Town
    {
        public readonly List<Vector3> decorative=new List<Vector3>(), trees=new List<Vector3>(), faces=new List<Vector3>();
        public StreetInfo[] roads;
        public static float Ground(Vector3 p)
        {
            var a=new Vector3(p.x,1100,p.z);
            return Physics.Raycast(a,Vector3.down,out var hit,2200,1<<8,QueryTriggerInteraction.Ignore)?hit.point.y:p.y;
        }
        public static bool Away(Vector3 p,float r)
        {
            foreach(var route in streets)for(int j=1;j<route.Length;j++){
                var a=route[j-1];var v=route[j]-a;v.y=0;a.y=p.y;
                float t=Mathf.Clamp01(Vector3.Dot(p-a,v)/Mathf.Max(.005f,v.sqrMagnitude));
                if((p-a-v*t).sqrMagnitude<r*r)return false;
            }
            return true;
        }
        // Triangulated terrain has a single continuous surface. Streets and the
        // park polygons partition it so roads can follow hills without hovering.
        void Surface(int m,Vector3 a,Vector3 b,Vector3 c)
        {
            var n=Vector3.Cross(b-a,c-a);
            if(Mathf.Abs(n.y)<.00001f)return;
            if(n.y<0){var q=b;b=c;c=q;n=-n;}
            n.Normalize();int k=batch.pos.Count;
            batch.pos.Add(a);batch.pos.Add(b);batch.pos.Add(c);
            batch.norm.Add(n);batch.norm.Add(n);batch.norm.Add(n);
            float s=(m%8)*.125f+.004f,t=(m/8)*.125f+.004f;
            batch.uv.Add(new Vector2(s,t));batch.uv.Add(new Vector2(s+.055f,t+.117f));batch.uv.Add(new Vector2(s+.117f,t));
            batch.idx.Add(k);batch.idx.Add(k+1);batch.idx.Add(k+2);
        }
        static Vector3 Point(BinaryReader r)=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
        static Vector3[] PointsFrom(BinaryReader r){
            var v=new Vector3[r.ReadInt32()];for(int i=0;i<v.Length;i++)v[i]=Point(r);return v;
        }
        static string ReadName(BinaryReader r)=>System.Text.Encoding.UTF8.GetString(r.ReadBytes(r.ReadInt32()));
        void ReadMap(TextAsset map)
        {
            using var r=new BinaryReader(new MemoryStream(map.bytes));
            int count=r.ReadInt32();
            for(int i=0;i<count;i++){
                int material=r.ReadByte();var points=PointsFrom(r);
                int indices=r.ReadInt32();
                if(buildTerrain && (!buildArea.HasValue || Touches(buildArea.Value,points))) {
                    Frame(points[0],Vector3.forward,10+material);
                    for(int j=0;j<indices;j+=3)Surface(material,points[r.ReadInt32()],points[r.ReadInt32()],points[r.ReadInt32()]);
                }else r.BaseStream.Seek(indices*4L,SeekOrigin.Current);
            }
            Flush(); Physics.SyncTransforms();
            int houses=r.ReadInt32();
            for(int i=0;i<houses;i++){
                int type=r.ReadInt32();float height=r.ReadSingle();int perimeter=r.ReadInt32();
                var edges=new int[r.ReadInt32()];for(int j=0;j<edges.Length;j++)edges[j]=r.ReadInt32();
                var roof=PointsFrom(r);var outline=new Vector3[perimeter];
                System.Array.Copy(roof,outline,perimeter);
                int[] ids=new int[r.ReadInt32()];for(int j=0;j<ids.Length;j++)ids[j]=r.ReadInt32();
                if(type==5)continue;
                if(!buildBuildings || buildArea.HasValue && !Touches(buildArea.Value,outline))continue;
                Building(outline,height,type==6?1:type,edges);
                Frame(outline[0],Vector3.forward);
                int m=type==1?18:(Roll(3)==0?11:12);
                for(int j=0;j<roof.Length;j++)roof[j].y+=height;
                for(int j=0;j<ids.Length;j+=3)Surface(m,roof[ids[j]],roof[ids[j+1]],roof[ids[j+2]]);
                // Street-side contacts follow the irregular footprint; balconies
                // and window mouldings never obstruct the pedestrian corridor.
                for(int j=0;j<perimeter;j++){
                    var a=outline[j];var b=outline[(j+1)%perimeter];
                    Frame(a,Vector3.forward);Quad(18,a-U*3,a,b,b-U*3);
                    Frame(a,Vector3.forward,4);
                    Quad(0,a-U*3,a+U*height,b+U*height,b-U*3);
                }
                if(type==6)Factory(outline,height);
            }
            Flush();
            roads=new StreetInfo[r.ReadInt32()];
            for(int i=0;i<roads.Length;i++)roads[i]=new StreetInfo{title=ReadName(r),points=PointsFrom(r)};
            int props=r.ReadInt32();
            for(int i=0;i<props;i++){
                int k=r.ReadInt32();var p=Point(r);var f=P(r.ReadSingle(),r.ReadSingle());
                string name=ReadName(r);
                if(buildArea.HasValue && !buildArea.Value.Contains(new Vector3(p.x,buildArea.Value.center.y,p.z)))continue;
                if(!buildBuildings && k!=5)continue;
                if((k==0 || k==1) && Away(p,125) && (p.x>520 || p.x< -1140 || p.z>980 || p.z< -330) && i%4!=0)continue;
                // Leave the church entrance clear and sample the ground at the new tap.
                if(k==3 && Mathf.Abs(p.x-92.6f)<.15f && Mathf.Abs(p.z+203f)<.15f){
                    p.x=83; p.z=-210; f=Vector3.back;
                }
                p.y=Ground(p);
                switch(k){
                    case 0:Tree(p,Chance(.23f),Rand(.85f,1.43f));break;
                    case 1:Lamp(p,f);break;
                    case 2:Bench(p,f);break;
                    case 3:Fountain(p,f);break;
                    case 4:Toilet(p,f);break;
                    case 5:Nameplate(p,f,name);break;
                    case 6:
                        decorative.Add(p);Frame(p,f);
                        if(Away(p,2.7f)) Block(p+U*.42f,f,2.48f,.86f,2.45f);
                        break;
                    case 7:Bin(p,f);break;
                    case 8:Scooter(p,f);break;
                    case 9:PlaneTree(p);break;
                }
            }
            int mountains=r.ReadInt32();
            for(int j=0;j<mountains;j++){
                var a=Point(r);var b=Point(r);var c=Point(r);var d=Point(r);Frame(a,Vector3.forward,5);
                if(buildTerrain && (!buildArea.HasValue || Touches(buildArea.Value,new[]{a,b,c,d})))
                    Quad(a.y>200?55:a.y>80?37:35,a,b,c,d);
            }
            if(r.BaseStream.Position!=r.BaseStream.Length)throw new InvalidDataException("Geometría de Ibi incompleta.");
            bool landmarkHere=buildLandmarks && (!buildBuildings || !buildArea.HasValue || buildArea.Value.Contains(new Vector3(93.76f,buildArea.Value.center.y,-202.94f)));
            if(landmarkHere)
                Church(new Vector3(93.76f,Sites[4].y,-202.94f));
            if(buildLandmarks && (!buildBuildings || !buildArea.HasValue || buildArea.Value.Contains(new Vector3(Sites[3].x,buildArea.Value.center.y,Sites[3].z))))
                Park(Sites[3]);
            // Façade and the two towers occupy the actual church axis.
            if(!buildLandmarks)return;
            if(buildBuildings && buildArea.HasValue && !buildArea.Value.Contains(new Vector3(93.76f,buildArea.Value.center.y,-202.94f)))return;
            Frame(new Vector3(93.76f,Sites[4].y,-202.94f),P(.972f,.235f));
            Box(1,0,5.25f,33,24,14.4f,29,true);
            Box(12,0,12.55f,33,24.5f,.32f,30);
            Disk(13,0,12.6f,27,8.15f,8.15f,3.8f,16);
            Disk(46,0,16.4f,27,8.5f,6.6f,3,16);
            Disk(46,0,19.4f,27,6.6f,4.2f,2.48f,16);
            Disk(46,0,21.88f,27,4.2f,.77f,1.13f,16);
            Disk(15,0,23,27,.73f,.21f,2.53f,8);
            Box(5,-8.56f,10.34f,4,4.86f,21.12f,6.1f,true);
            for(int j=0;j<4;j++)Box(15,-8.56f,1.8f+j*6.37f,4,5.12f,.33f,6.34f);
            Box(9,-8.56f,17.75f,.89f,2.6f,3.92f,.23f);
            Disk(11,-8.56f,21.3f,4,3.79f,.39f,5.23f,4);
            Frame(P(-3.2f,3.1f),Vector3.forward);
            Box(28,0,1.21f,0,.089f,2.42f,.09f);
            Box(25,0,2.42f,0,3.85f,.63f,.12f);
            Write("PLAÇA DE LA PALLA",0,2.42f,-.08f,.30f,41);
        }
        static bool Touches(Bounds area,Vector3[] points)
        {
            if(points==null||points.Length==0)return false;
            var b=new Bounds(points[0],Vector3.zero);for(int i=1;i<points.Length;i++)b.Encapsulate(points[i]);
            return area.Intersects(b);
        }
        void Nameplate(Vector3 p,Vector3 f,string title)
        {
            Frame(p,f);
            float width=Mathf.Clamp(.118f*title.Length+.45f,1.4f,4);
            float glyph=Mathf.Min(.178f,(width-.14f)/(Mathf.Max(1,title.Length)*.7f));
            Box(25,0,1.38f,0,.062f,2.76f,.062f);
            Box(15,0,2.6f,0,width+.046f,.423f,.063f);
            Box(28,0,2.6f,-.036f,width,.39f,.04f);
            Write(title.ToUpperInvariant(),0,2.6f,-.07f,glyph,41);
            Frame(p,-f);
            Box(28,0,2.6f,-.036f,width,.39f,.04f);
            Write(title.ToUpperInvariant(),0,2.6f,-.07f,glyph,41);
        }
        void PlaneTree(Vector3 p)
        {
            Frame(p,Vector3.forward);trees.Add(p);
            Disk(39,0,0,0,1.08f,.77f,4.1f,10);
            Disk(54,0,0,0,1.51f,1.09f,.48f,12);
            Block(p+U*1.72f,zAxis,1.63f,3.44f,1.63f);
            for(int i=0;i<10;i++){
                var d=Quaternion.Euler(0,36*i,0)*Vector3.forward;
                var q=p+d*Rand(2.1f,3.7f)+U*Rand(5,9.3f);
                Line(39,p+U*Rand(2.34f,4.1f),q,.47f);Line(39,q,q+d*.88f+U*1.8f,.243f);
                Disk(32,q.x-p.x,q.y-.48f,q.z-p.z,1.13f,2.4f,1.58f,8);
                Disk(i%2==0?33:34,q.x-p.x,q.y+1.1f,q.z-p.z,2.4f,1.38f,1.81f,8);
            }
            Disk(34,0,9.55f,0,3.4f,1.2f,3.47f);
        }
        void Factory(Vector3[] outline,float h){
            var b=new Bounds(outline[0],Vector3.zero);foreach(var p in outline)b.Encapsulate(p);
            Frame(b.center,Vector3.forward);Disk(6,0,0,0,2.03f,1.21f,26,12);
            Disk(11,0,25.8f,0,1.4f,1.41f,.84f,12);
            Box(25,0,h+1.23f,0,13,2.51f,.33f);
            Write("MUSEU DEL JOGUET",0,h+1.23f,-.18f,.96f,41);
        }
    }
}
