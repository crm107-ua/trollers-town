using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    // One world-space 64 KiB mask for nearby moving objects. Stamping
    // animated ankle positions avoids adding transparent meshes, depth
    // buffers or an extra draw per character. No physics queries.
    internal sealed class Grounding : System.IDisposable
    {
        const int Size=256, Scale=10;
        static readonly int Map=Shader.PropertyToID("_FootShade");
        static readonly int Frame=Shader.PropertyToID("_FootFrame");
        readonly Texture2D texture=new Texture2D(Size,Size,TextureFormat.R8,false,true){
            filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp,name="Ibi · Sombra de contacto"};
        readonly byte[] pixels=new byte[Size*Size];
        Vector2 start;
        public void Begin(Transform view)
        {
            var p=view.position+view.forward*4.75f;
            start=new Vector2(Round(p.x*Scale)-Size/2,Round(p.z*Scale)-Size/2);
            System.Array.Clear(pixels,0,pixels.Length);
        }
        void Stamp(Vector3 p,float radius,float density)
        {
            float x=p.x*Scale-start.x-.5f,y=p.z*Scale-start.y-.5f,r=radius*Scale;
            if(density<1||x < -r || y < -r || x>Size+r || y>Size+r)return;
            int x0=Max(CeilToInt(x-r),0),x1=Min(FloorToInt(x+r),Size-1);
            int y0=Max(CeilToInt(y-r),0),y1=Min(FloorToInt(y+r),Size-1);
            float inv=1/(r*r);
            for(int j=y0;j<=y1;j++){
                float h=1-(y-j)*(y-j)*inv;
                for(int i=x0;i<=x1;i++){
                    float a=h-(x-i)*(x-i)*inv;
                    if(a<=0)continue;
                    int k=j*Size+i;
                    pixels[k]=(byte)Min(242,pixels[k]+RoundToInt(a*a*density));
                }
            }
        }
        public void Case(Transform crate)
        {
            if(!crate)return;
            var p=crate.position;
            var d=crate.right*.24f;
            Stamp(p,.66f,117);Stamp(p-d,.42f,117);Stamp(p+d,.42f,117);
        }
        public void Walker(Walker w)
        {
            if(w!=null)Person(w.root,w.Shoe(0),w.Shoe(1));
        }
        public void Player(Figure f)
        {
            if(f!=null)Person(f.root,f.Shoe(0),f.Shoe(1));
        }
        public void Person(Transform root,Transform left,Transform right)
        {
            if(!root || !root.gameObject.activeInHierarchy)return;
            var p=root.position;
            Stamp(p,.87f,89);
            Ankle(left,p.y);Ankle(right,p.y);
        }
        void Ankle(Transform foot,float baseY)
        {
            if(!foot)return;
            Vector3 p=foot.position;
            float density=Clamp01(1-(p.y-baseY-.10f)*5);
            Stamp(p+foot.forward*.073f,.287f,density*148);
            Stamp(p,.17f,density*75);
        }
        public void End()
        {
            texture.SetPixelData(pixels,0);texture.Apply(false,false);
            Shader.SetGlobalTexture(Map,texture);
            Shader.SetGlobalVector(Frame,new Vector4(start.x/Scale,start.y/Scale,Scale/(float)Size,1));
        }
        public void Dispose()
        {
            Shader.SetGlobalVector(Frame,Vector4.zero);
            Shader.SetGlobalTexture(Map,null);
            Object.Destroy(texture);
        }
    }

    public sealed partial class Friday
    {
        Grounding grounding;
        void LateUpdate()
        {
            if(!cam || !SystemInfo.SupportsTextureFormat(TextureFormat.R8))return;
            grounding??=new Grounding();
            grounding.Begin(cam.transform);
            if(cast!=null)foreach(var f in cast)grounding.Player(f);
            grounding.Player(avatar);
            gente?.DrawContacts(grounding);
            if(encounter!=null){
                foreach(var crate in cases.Values)grounding.Case(crate);
                if(!encounter.online){
                    foreach(var rival in encounter.group)grounding.Walker(rival?.model);
                }else{
                    foreach(var other in opponents.Values)grounding.Player(other.figure);
                    foreach(var z in swarm.Values)grounding.Person(z.body.root,z.body.Shoe(0),z.body.Shoe(1));
                }
            }
            grounding.End();
        }
    }
}
