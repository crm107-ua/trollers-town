using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace TT
{
    // One skin per actor and one material for the entire crowd. Bone order is
    // fixed by Infectado, so every instance of an outfit shares its two meshes.
    public sealed class InfectadoPiel : MonoBehaviour
    {
        static readonly Mesh[,] cache=new Mesh[6,2];
        static Texture2D grain;
        static Material material;
        static int users;
        bool registered;

        static void BuildMaterial()
        {
            var shader=Resources.Load<Shader>("Infectado");
            material=new Material(shader?shader:Studio.Paint("FFFFFF").shader){name="Infección · Textil y piel"};
            const int n=256;
            grain=new Texture2D(n,n,TextureFormat.RGBA32,true,true){name="Moteado · Costra y trama",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear,anisoLevel=2};
            var colors=new Color32[n*n];
            var rng=new System.Random(31314);
            for(int y=0;y<n;y++)for(int x=0;x<n;x++){
                float a=PerlinNoise(x*.027f,y*.027f);
                float b=PerlinNoise(x*.094f+2.6f,y*.094f+5.9f);
                float c=PerlinNoise(x*.213f,y*.213f);
                float d=(float)rng.NextDouble();
                float cloud=.57f*a+.25f*b+.12f*c+.06f*d;
                float vein=Clamp01(1-Abs(b-.49f+.36f*(a-.5f)+.067f*c)*25);
                float pock=InverseLerp(.61f,.755f,cloud+.21f*(d-.45f)+.11f*(c-.6f));
                float thread=Sin(PI*(x-y)*.5f)*.109f+Sin(PI*y*.5f)*.092f;
                float fade=SmoothStep(0,1,Min(Min(x,n-1-x),Min(y,n-1-y))*.097f);
                colors[y*n+x]=new Color(Lerp(.5f,cloud,fade),Clamp01(.34f*vein+pock)*fade,
                    Clamp01(.66f*d+.34f*b+thread),Lerp(.5f,.64f*c+.36f*b,fade));
            }
            grain.SetPixels32(colors);grain.Apply(true,true);
            if(material.HasProperty("_Sores"))material.SetTexture("_Sores",grain);
        }
        internal static Mesh Surface(int kind,bool far,Transform[] bones)
        {
            int k=far?1:0;
            if(!cache[kind,k])cache[kind,k]=new InfectadoForma(kind,far,bones).Make();
            return cache[kind,k];
        }
        internal static SkinnedMeshRenderer Wear(Transform root,Transform[] bones,int kind)
        {
            if(!material)BuildMaterial();
            root.gameObject.AddComponent<InfectadoPiel>().registered=true;
            users++;
            var skin=root.gameObject.AddComponent<SkinnedMeshRenderer>();
            skin.sharedMesh=Surface(kind,false,bones);
            skin.bones=bones;
            skin.rootBone=root;
            skin.sharedMaterial=material;
            skin.quality=SkinQuality.Bone2;
            skin.lightProbeUsage=LightProbeUsage.Off;
            skin.reflectionProbeUsage=ReflectionProbeUsage.Off;
            skin.localBounds=new Bounds(Vector3.up*.92f,new Vector3(2.36f,2.4f,3.54f));
            return skin;
        }
        void OnDestroy()
        {
            if(!registered||--users>0)return;
            for(int i=0;i<6;i++)for(int k=0;k<2;k++){
                if(cache[i,k])Destroy(cache[i,k]);
                cache[i,k]=null;
            }
            if(grain)Destroy(grain);
            if(material)Destroy(material);
            material=null;grain=null;
        }
    }
}
