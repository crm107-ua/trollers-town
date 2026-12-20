using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace TT
{
    // Extra storeys measured per BuildingPart. The original ground level and
    // footprint remain the collision authority. Group upper volumes by block.
    internal sealed partial class FacadeRelief
    {
        static readonly int[] limewash={0xE2C19F,0xF5D6A9,0xC5AC96,0xD4B89C,0xD9AA80,0xE4D9C6};
        internal static void UpperFloors(Transform parent, Material material, List<Mesh> owned)
        {
            var data=Resources.Load<TextAsset>("Alturas");
            if(!data)return;
            using var input=new BinaryReader(new MemoryStream(data.bytes));
            var groups=new Dictionary<Vector2Int,FacadeRelief>();
            int count=input.ReadInt32();
            for(int i=0;i<count;i++){
                int key=input.ReadInt32();float y=input.ReadSingle();
                int floors=input.ReadInt32(),outer=input.ReadInt32(),size=input.ReadInt32(),indices=input.ReadInt32();
                var points=new Vector3[size];
                for(int j=0;j<size;j++)points[j]=new Vector3(input.ReadSingle(),y+floors*3.12f,input.ReadSingle());
                var cell=new Vector2Int(Mathf.FloorToInt(points[0].x/185),Mathf.FloorToInt(points[0].z/185));
                if(!groups.TryGetValue(cell,out var group))groups.Add(cell,group=new FacadeRelief());
                group.Crown(input,points,key,floors,outer,indices);
            }
            foreach(var pair in groups){
                var g=pair.Value;
                var mesh=new Mesh{name="Ibi · Plantas y áticos"};
                if(g.pos.Count>65534)mesh.indexFormat=IndexFormat.UInt32;
                mesh.SetVertices(g.pos);mesh.SetNormals(g.normal);mesh.SetUVs(0,g.uv);
                mesh.SetColors(g.colour);mesh.SetTriangles(g.index,0);mesh.UploadMeshData(true);
                owned.Add(mesh);
                var t=Studio.Group(parent,mesh.name);
                t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
                var mr=t.gameObject.AddComponent<MeshRenderer>();
                mr.sharedMaterial=material;
                mr.lightProbeUsage=LightProbeUsage.Off;
                mr.reflectionProbeUsage=ReflectionProbeUsage.Off;
            }
        }
        void Crown(BinaryReader input,Vector3[] points,int key,int floors,int outer,int indices)
        {
            // La cubierta y la espadaña de Santa Lucía forman un único conjunto.
            if(key==7616 && Mathf.Abs(points[0].x-220.18f)<.1f && Mathf.Abs(points[0].z+431.94f)<.1f){
                input.BaseStream.Seek(indices*2+points.Length,SeekOrigin.Current);
                return;
            }
            int start=pos.Count,rgb=Terracotta[key%Terracotta.Length];
            foreach(var a in points){
                pos.Add(a);normal.Add(U);
                uv.Add(new Vector2(a.x,a.z));
                colour.Add(new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,Tile));
            }
            for(int i=0;i<indices;i+=3){
                int a=input.ReadUInt16(),b=input.ReadUInt16(),c=input.ReadUInt16();
                index.Add(start+a);index.Add(start+c);index.Add(start+b);
            }
            int plaster=limewash[key%limewash.Length];
            var drop=U*(floors*3.12f+.052f);
            for(int j=0;j<points.Length;j++){
                int panes=input.ReadByte();
                int next=j+1==outer?0:(j+1)%points.Length;
                if(j>=outer)next=outer+(j+1-outer)%(points.Length-outer);
                var a=points[j];var b=points[next];
                if((b-a).sqrMagnitude<.003f)continue;
                Quad(plaster,a-drop,a,b,b-drop);
                r=(b-a).normalized;f=Vector3.Cross(U,r);o=(a+b)*.5f;
                float width=(b-a).magnitude;
                if(j<outer)Box(Stone,0,-.17f,.11f,width+.02f,.18f,.12f,Marble);
                for(int level=0;level<floors;level++)
                for(int k=0;k<panes;k++){
                    float x=width*((k+.5f)/panes-.5f),y=-2.36f-level*3.12f;
                    Face(Dark,x,y,.022f,1.18f,1.52f);
                    Face(Glass+(key%101),x,y+.063f,.048f,1.05f,1.39f,Pane);
                    Face(Ivory,x,y+.05f,.06f,.047f,1.41f,Zinc);
                    Box(Stone,x,y-.045f,.144f,1.3f,.095f,.15f,Marble);
                    if(((k+key+level)%4)==0)Face(Timber[key%4],x,y+.75f,.08f,1.11f,.75f,Slat);
                }
            }
        }
    }
}
