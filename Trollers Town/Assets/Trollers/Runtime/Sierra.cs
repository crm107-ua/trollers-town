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
            relief.localScale=Vector3.one*ProxyScale;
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
            if(terrain)Object.Destroy(terrain);
        }
    }
}
