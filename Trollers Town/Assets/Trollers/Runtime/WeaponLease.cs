using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace TT
{
    // One bank for all the equipped models and street pickups, reference
    // counted by encounter objects. A change of weapon swaps mesh pointers.
    public sealed class WeaponLease:MonoBehaviour
    {
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
        static class Shared
        {
            internal static readonly Mesh[][] Guns=new Mesh[5][];
            internal static Mesh[] extras;
            internal static Material paint;
            internal static Texture2D grain;
            internal static int users;
            internal static long bytes;
            internal static int triangles;
        }

        bool taken;
        internal static long Bytes=>Shared.bytes;
        internal static int Triangles=>Shared.triangles;
        internal static Material Paint=>Shared.paint;

        internal static void Attach(Transform parent)
        {
            var owner=parent.gameObject.AddComponent<WeaponLease>();
            if(!Shared.paint){
                var shader=Resources.Load<Shader>("Armas");
                if(!shader||!shader.isSupported)shader=Shader.Find("Universal Render Pipeline/Lit");
                Shared.paint=new Material(shader){name="Arsenal · metales y acabados"};
                Shared.grain=Grain();
                if(Shared.paint.HasProperty("_Arsenal"))
                    Shared.paint.SetTexture("_Arsenal",Shared.grain);
                else Shared.paint.color=Studio.Hex("54616B");
                Shared.bytes+=349524; // 256² RGBA8 and the full mip chain.
            }
            Shared.users++;owner.taken=true;
        }

        static Texture2D Grain()
        {
            const int n=256;
            var t=new Texture2D(n,n,TextureFormat.RGBA32,true,true){
                name="Acero, veta, sarga y pátina",wrapMode=TextureWrapMode.Repeat,anisoLevel=4
            };
            var pixels=new Color32[n*n];
            uint salt=908451;
            float Noise(){
                salt^=salt<<13;salt^=salt>>17;salt^=salt<<5;
                return (salt&65535)/65535f;
            }
            for(int y=0;y<n;y++){
                float v=2*PI*y/n;
                float brush=Noise();
                for(int x=0;x<n;x++){
                    float u=2*PI*x/n;
                    float swirl=3.1f*Sin(u+v*2)+1.9f*Sin(3*u-v)+.56f*Sin(7*u+v*5);
                    float grain=v*17+swirl;
                    float fibre=Sin(grain)+.56f*Sin(3*grain)+.27f*Sin(7*grain);
                    float metal=.30f+.36f*brush+.31f*Noise()+.05f*Sin(3*u+v*81);
                    float wood=.388f+.186f*fibre+.17f*Noise()+.075f*Cos(v*5+u);
                    float weave=.41f+.16f*Sin((u+v)*43)+.13f*Cos((u-v)*43)+.17f*Noise();
                    pixels[y*n+x]=new Color(metal,wood,weave,.07f*Noise());
                }
            }
            for(int j=0;j<320;j++){
                int x=(int)(Noise()*n), y=(int)(Noise()*n);
                int run=3+(int)(Noise()*Noise()*32);
                float rise=(Noise()-.5f)*1.5f;
                for(int k=0;k<run;k++){
                    int p=(((y+RoundToInt(rise*k))&255)<<8)+((x+k)&255);
                    pixels[p].a=(byte)(25+175*Sin(PI*k/run)*Noise());
                }
            }
            t.SetPixels32(pixels);t.Apply(true,true);return t;
        }

        internal static void Record(Mesh m,int indices)
        {
            // float3 position, float3 normal, float2 UV and Color32, UInt16 indices.
            Shared.bytes+=(long)m.vertexCount*36+indices*2;
            Shared.triangles+=indices/3;
        }
        internal static Mesh[] Model(int id)
        {
            if(Shared.Guns[id]==null)Shared.Guns[id]=new WeaponSculpt().Build(id);
            return Shared.Guns[id];
        }
        internal static Mesh[] HandsAndLight()
        {
            if(Shared.extras==null)Shared.extras=new WeaponSculpt().Extras();
            return Shared.extras;
        }
        internal static MeshFilter Part(Transform parent,string label,bool cast=true)
        {
            var t=Studio.Group(parent,label);
            t.gameObject.layer=parent.gameObject.layer;
            var filter=t.gameObject.AddComponent<MeshFilter>();
            var r=t.gameObject.AddComponent<MeshRenderer>();
            r.sharedMaterial=Shared.paint;
            r.lightProbeUsage=LightProbeUsage.Off;
            if(!cast)r.shadowCastingMode=ShadowCastingMode.Off;
            return filter;
        }
        void OnDestroy()
        {
            if(!taken||--Shared.users>0)return;
            for(int i=0;i<Shared.Guns.Length;i++){
                var items=Shared.Guns[i];
                if(items!=null)foreach(var m in items)if(m)Destroy(m);
                Shared.Guns[i]=null;
            }
            if(Shared.extras!=null)foreach(var m in Shared.extras)if(m)Destroy(m);
            if(Shared.paint)Destroy(Shared.paint);
            if(Shared.grain)Destroy(Shared.grain);
            Shared.extras=null;Shared.paint=null;Shared.grain=null;
            Shared.bytes=0;Shared.triangles=0;
        }
    }
}
