using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace TT
{
    // One contiguous Copernicus GLO-30 field. Same La Palla metre frame as
    // GeoIbi, with Z increasing south. The innermost 50 m spacing opens up
    // to 100 and 300 m. Adjacent tiles share exact boundary positions and
    // sampled normals. The old 120 m apron had a hole the size of the town.
    internal sealed class Sierra
    {
        const int Side=289, Half=144, Tile=72, Stride=5;
        const float ProxyScale=.08f;
        readonly Mesh[] meshes=new Mesh[16];
        readonly List<Mesh> districts=new List<Mesh>();
        readonly Transform relief;
        readonly Material terrain;
        static readonly int Sun=Shader.PropertyToID("_LightRay");
        static readonly int LightTint=Shader.PropertyToID("_LightTint");
        static readonly int Evening=Shader.PropertyToID("_Evening");

        static float Coordinate(int i)
        {
            int a=Mathf.Abs(i-Half);
            int metres=a<=72?a*50:a<=108?3600+100*(a-72):7200+300*(a-108);
            return i<Half?-metres:metres;
        }
        internal Sierra(BakedTown city,Texture2D detail)
        {
            var shader=Resources.Load<Shader>("Sierra");
            var elevation=Resources.Load<TextAsset>("RelieveIbi");
            if(!shader||!shader.isSupported||!elevation)return;
            var samples=elevation.bytes;
            if(samples.Length!=Side*Side*Stride)return;
            relief=Studio.Group(city.transform,"La Foia · Relieve de Ibi");
            terrain=new Material(shader){name="Sierra · Caliza y pinar"};
            terrain.SetTexture("_Stone",detail);
            // Each tile fits in 16-bit indices. Only sectors facing the camera
            // are drawn. No colliders, shadows, terrain raycasts or per-frame
            // streaming are needed for the background.
            var points=new Vector3[(Tile+1)*(Tile+1)];
            var reliefData=new Color32[points.Length];
            var triangles=new int[Tile*Tile*6];
            for(int j=0,k=0;j<Tile;j++)for(int i=0;i<Tile;i++){
                int a=j*(Tile+1)+i,b=a+Tile+1;
                triangles[k++]=a;triangles[k++]=b;triangles[k++]=a+1;
                triangles[k++]=b;triangles[k++]=b+1;triangles[k++]=a+1;
            }
            for(int row=0;row<4;row++)for(int column=0;column<4;column++){
                for(int j=0,index=0;j<=Tile;j++)for(int i=0;i<=Tile;i++,index++){
                    int x=column*Tile+i,z=row*Tile+j;
                    int at=(z*Side+x)*Stride;
                    int h=unchecked((short)(samples[at]|samples[at+1]<<8));
                    points[index]=new Vector3(Coordinate(x),h*.125f,Coordinate(z));
                    reliefData[index]=new Color32(samples[at+2],samples[at+3],samples[at+4],255);
                }
                var m=meshes[row*4+column]=new Mesh{name="Foia "+column+" · "+row};
                m.vertices=points;m.colors32=reliefData;
                m.triangles=triangles;
                var box=m.bounds;box.Expand(Vector3.up*58);m.bounds=box;
                m.UploadMeshData(true);
                var tile=Studio.Group(relief,m.name).gameObject;
                tile.layer=9;
                tile.AddComponent<MeshFilter>().sharedMesh=m;
                var renderer=tile.AddComponent<MeshRenderer>();
                renderer.shadowCastingMode=ShadowCastingMode.Off;
                renderer.receiveShadows=false;renderer.allowOcclusionWhenDynamic=false;
                renderer.lightProbeUsage=LightProbeUsage.Off;
                renderer.reflectionProbeUsage=ReflectionProbeUsage.Off;
                renderer.sharedMaterial=terrain;
            }
            foreach(var renderer in city.GetComponentsInChildren<MeshRenderer>(true))
                if(renderer.gameObject.layer==9&&renderer.name.EndsWith("[5]",System.StringComparison.Ordinal))
                    renderer.enabled=false;
            Skyline();
            relief.localScale=Vector3.one*ProxyScale;
        }
        // A second, coarse representation of each cadastral block keeps
        // the town visible from high streets after the detailed mesh is culled.
        // Roof vertices are shared. There are no gameplay or physics objects.
        void Skyline()
        {
            var data=Resources.Load<TextAsset>("Silueta");
            if(!data)return;
            using var input=new BinaryReader(new MemoryStream(data.bytes));
            var pos=new List<Vector3>(6400);
            var col=new List<Color32>(6400);
            var tri=new List<int>(12500);
            int count=input.ReadInt32();
            for(int t=0;t<count;t++){
                pos.Clear();col.Clear();tri.Clear();
                int buildings=input.ReadInt32();
                for(int house=0;house<buildings;house++){
                    int points=input.ReadUInt16(),indices=input.ReadUInt16(),edges=input.ReadUInt16();
                    byte seed=input.ReadByte(),kind=input.ReadByte();
                    int start=pos.Count;
                    var roof=new Color32(seed,kind,255,0);
                    for(int i=0;i<points;i++){
                        pos.Add(new Vector3(input.ReadInt32(),input.ReadInt32(),input.ReadInt32())*.1f);
                        col.Add(roof);
                    }
                    for(int i=0;i<indices;i++)tri.Add(start+input.ReadUInt16());
                    for(int i=0;i<edges;i++){
                        var a=pos[start+i];var b=pos[start+(i+1)%edges];
                        int k=pos.Count;
                        var outward=Vector3.Cross(Vector3.up,b-a).normalized;
                        var tint=new Color32(seed,kind,(byte)(92+outward.x*43+outward.z*24),0);
                        pos.Add(a-Vector3.up*57);pos.Add(a);pos.Add(b);pos.Add(b-Vector3.up*57);
                        for(int j=0;j<4;j++)col.Add(tint);
                        tri.Add(k);tri.Add(k+1);tri.Add(k+2);tri.Add(k);tri.Add(k+2);tri.Add(k+3);
                    }
                }
                var mesh=new Mesh{name="Ibi · Silueta "+t};
                if(pos.Count>=65535)mesh.indexFormat=IndexFormat.UInt32;
                mesh.SetVertices(pos);mesh.SetColors(col);mesh.SetTriangles(tri,0);
                mesh.UploadMeshData(true);districts.Add(mesh);
                var tile=Studio.Group(relief,mesh.name).gameObject;
                tile.layer=9;
                tile.AddComponent<MeshFilter>().sharedMesh=mesh;
                var draw=tile.AddComponent<MeshRenderer>();
                draw.shadowCastingMode=ShadowCastingMode.Off;draw.receiveShadows=false;
                draw.lightProbeUsage=LightProbeUsage.Off;draw.reflectionProbeUsage=ReflectionProbeUsage.Off;
                draw.sharedMaterial=terrain;
            }
        }
        internal void Frame(Vector3 eye,Vector3 sun,Color tint,float power,float dusk)
        {
            if(!terrain)return;
            // Relative to the eye, the culling proxy is an exact similarity
            // transform. A 36 km square fits the existing far plane even from
            // the outskirts. The shader projects the original metre coordinates.
            relief.position=eye*(1-ProxyScale);
            terrain.SetVector(Sun,sun);
            terrain.SetVector(LightTint,tint.linear*power);
            terrain.SetFloat(Evening,dusk);
        }
        internal void Release()
        {
            if(relief)Object.Destroy(relief.gameObject);
            foreach(var mesh in meshes)if(mesh)Object.Destroy(mesh);
            foreach(var mesh in districts)if(mesh)Object.Destroy(mesh);
            if(terrain)Object.Destroy(terrain);
        }
    }
}
