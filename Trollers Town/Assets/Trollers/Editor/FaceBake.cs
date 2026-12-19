using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;
using static UnityEngine.Mathf;
namespace TT
{
    // Geometry derived from MediaPipe Face Mesh (Apache 2.0) and fitted to the supplied
    // references. Bake just visible facial triangles on a shared UV atlas in the Editor.
    public static class FaceBake
    {
        const string PathAsset="Assets/Trollers/Resources/Rostros.asset";
        const int W=512;
        static Vector2 V(BinaryReader r)=>new Vector2(r.ReadSingle(),r.ReadSingle());
        static float Cross(Vector2 v,Vector2 u)=>v.x*u.y-v.y*u.x;
        [MenuItem("Trollers/Personajes/Preparar rostros")]
        public static void Bake()=>Debug.Log(Make());
        public static string Make(){
            if(Application.isPlaying)throw new System.Exception("Sal del modo Play antes de preparar los modelos.");
            var db=AssetDatabase.LoadAssetAtPath<FaceBank>(PathAsset);
            if(!db){db=ScriptableObject.CreateInstance<FaceBank>();AssetDatabase.CreateAsset(db,PathAsset);}
            var root=Path.GetFullPath(Path.Combine(Application.dataPath,"../../PERSONAJES"));
            if(!Directory.Exists(root))root=EditorUtility.OpenFolderPanel("Selecciona PERSONAJES","","");
            if(string.IsNullOrEmpty(root))return "Importación cancelada";
            using var r=new BinaryReader(File.OpenRead("Assets/Trollers/Editor/Caras.bytes"));
            int nv=r.ReadInt32(),nt=r.ReadInt32();var tri=new int[nt];for(int i=0;i<nt;i++)tri[i]=r.ReadInt32();
            var uv=new Vector2[nv];for(int i=0;i<nv;i++)uv[i]=V(r);
            T Add<T>(T o,string label)where T:UnityEngine.Object{o.name=label;AssetDatabase.AddObjectToAsset(o,db);return o;}
            for(int j=0;j<Cabinet.Count;j++){
                string file=System.Text.Encoding.UTF8.GetString(r.ReadBytes(r.ReadInt32()));
                var src=new Texture2D(2,2,TextureFormat.RGBA32,false);
                if(!src.LoadImage(File.ReadAllBytes(Path.Combine(root,file))))throw new IOException(file);
                src.wrapMode=TextureWrapMode.Clamp;
                var p=new Vector3[nv];var a=new Vector2[nv];var b=new Vector2[nv];var mix=new float[nv];var edge=new float[nv];
                for(int i=0;i<nv;i++){
                    var h=V(r);p[i]=new Vector3(h.x,h.y,r.ReadSingle());a[i]=V(r);b[i]=V(r);
                    mix[i]=r.ReadSingle();edge[i]=r.ReadSingle();
                }
                var name=Cabinet.Names[j];
                Mesh head=db.heads[j]?db.heads[j]:Add(new Mesh(),name);
                BuildHead(head,p,uv,tri);
                var skin=Studio.Hex(Visage.Skin(j));
                var mat=db.faces[j]?db.faces[j]:Add(new Material(Shader.Find("Universal Render Pipeline/Lit")),name+" · piel");
                var tex=mat.GetTexture("_BaseMap") as Texture2D;
                if(!db.faces[j]||!tex)tex=Add(new Texture2D(W,W,TextureFormat.RGBA32,true),name+" · UV");
                var map=new Color32[W*W];for(int i=0;i<map.Length;i++)map[i]=skin;
                Color average=default;int samples=0;var alpha=new float[map.Length];
                for(int i=0;i<nt;i+=3){
                    int f=tri[i],g=tri[i+1],h=tri[i+2];var x=uv[f]*W;var y=uv[g]*W;var z=uv[h]*W;
                    var u=y-x;var v=z-x;float area=Cross(u,v);
                    if(Abs(area)<.00001f)continue;
                    var min=Vector2.Min(x,Vector2.Min(y,z));var max=Vector2.Max(x,Vector2.Max(y,z));
                    for(int t=FloorToInt(min.y);t<=max.y;t++)for(int s=FloorToInt(min.x);s<=max.x;s++){
                        Vector2 d=new Vector2(s+.5f,t+.5f)-x;
                        float k=Cross(d,v)/area,l=Cross(u,d)/area,m=1-k-l;
                        if(k<-.00001f||l<-.00001f||m<-.00001f)continue;
                        var q=m*a[f]+k*a[g]+l*a[h];var q2=m*b[f]+k*b[g]+l*b[h];
                        float blend=m*mix[f]+k*mix[g]+l*mix[h];var c=src.GetPixelBilinear(q.x,q.y);
                        if(blend>0)c=Color.Lerp(c,src.GetPixelBilinear(q2.x,q2.y),blend);
                        c.a=1;int pos=t*W+s;map[pos]=c;alpha[pos]=1-m*edge[f]-k*edge[g]-l*edge[h];
                        if(c.grayscale>.16f&&c.grayscale<.85f){average+=c;samples++;}
                    }
                }
                average/=Max(1,samples);
                float Adjust(float dst,float old)=>Clamp(dst*.95f/Max(old,.08f),.75f,2.38f);
                var gain=new Color(Adjust(skin.r,average.r),Adjust(skin.g,average.g),Adjust(skin.b,average.b),1);
                if(j==12 || j==5)gain=Color.white;
                if(j==2 || j==13 || j==15 || j==10 || j==8 || j==14) gain*=1.17f;
                gain.a=1;
                for(int i=0;i<map.Length;i++)if(alpha[i]>0)map[i]=Color.Lerp(skin,(Color)map[i]*gain,alpha[i]);
                Object.DestroyImmediate(src);
                tex.SetPixels32(map);tex.Apply();tex.wrapMode=TextureWrapMode.Clamp;tex.anisoLevel=4;
                mat.SetTexture("_BaseMap",tex);mat.SetFloat("_Smoothness",.085f);
                mat.SetColor("_BaseColor",Color.white*.78f);mat.EnableKeyword("_EMISSION");
                mat.SetTexture("_EmissionMap",tex);mat.SetColor("_EmissionColor",Color.white*.32f);
                var phantom=db.echoes[j]?db.echoes[j]:Add(new Material(mat),name+" · sombra");
                phantom.CopyPropertiesFromMaterial(mat);phantom.SetColor("_BaseColor",new Color(.14f,.22f,.33f));
                phantom.SetColor("_EmissionColor",new Color(.044f,.054f,.088f));
                EditorUtility.SetDirty(tex);EditorUtility.SetDirty(head);EditorUtility.SetDirty(mat);EditorUtility.SetDirty(phantom);
                db.heads[j]=head;db.faces[j]=mat;db.echoes[j]=phantom;
            }
            EditorUtility.SetDirty(db);AssetDatabase.SaveAssets();AssetDatabase.ImportAsset(PathAsset);
            return "18 mallas de cara y cráneo con atlas propios, "+db.heads[0].vertexCount+" vértices por cabeza.";
        }
        static readonly int[] ring={10,338,297,332,284,251,389,356,454,323,361,288,397,365,379,378,400,377,152,148,176,149,150,136,172,58,132,93,234,127,162,21,54,103,67,109};
        static void BuildHead(Mesh mesh,Vector3[] pts,Vector2[] tex,int[] tris){
            var v=new List<Vector3>(pts);var uv=new List<Vector2>(tex);var t=new List<int>(tris);
            int n=ring.Length;
            for(int j=0;j<=11;j++){
                float angle=j*PI/22;
                int first=v.Count;
                for(int i=0;i<n;i++){
                    int a=ring[i];float rad=i*2*PI/n;
                    var target=new Vector3(-.089f*Sin(rad)*Cos(angle),.014f+(.105f*Cos(rad))*Cos(angle),-.008f-.098f*Sin(angle));
                    float trans=Clamp01(j/3.5f);
                    var p=Vector3.Lerp(pts[a],target,trans);
                    if(j>0 && j<4){float u=Sin(trans*PI);p.x-=.004f*u*Sin(rad);p.y+=.007f*u*Cos(rad);}
                    v.Add(p);uv.Add(new Vector2(.003f,.003f));
                    if(j==0)continue;
                    int x=first+i,y=first+(i+1)%n;
                    t.Add(x-n);t.Add(x);t.Add(y);t.Add(x-n);t.Add(y);t.Add(y-n);
                }
            }
            mesh.Clear();mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(t,0);mesh.RecalculateNormals();
            var normal=mesh.normals;
            for(int k=0;k<n;k++){int i=ring[k];int j=pts.Length+k;normal[i]=normal[j]=(normal[i]+normal[j]).normalized;}
            mesh.normals=normal;mesh.RecalculateBounds();
        }
    }
}
