using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static TT.Anatomia;

namespace TT
{
    // An original, low-cost crowd rig. One draw per resident. Combatants use
    // independent branches with their own lifetime and a shared local palette.
    public sealed class WalkerSkin:MonoBehaviour
    {
        Mesh owned;
        Material cloth;
        Texture2D atlas;

        void OnDestroy()
        {
            if(owned)Destroy(owned);
            if(atlas)Destroy(atlas);
            if(cloth)Destroy(cloth);
        }

        internal sealed class Pattern
        {
            internal readonly int style;
            internal readonly bool enemy;
            internal readonly float build;
            readonly Color[] colours;
            readonly List<Vector3> pos=new List<Vector3>(1700);
            readonly List<Vector2> uv=new List<Vector2>(1700);
            readonly List<Color32> tint=new List<Color32>(2150);
            readonly List<int> indices=new List<int>(7800);
            readonly List<Transform> bones=new List<Transform>(14);
            readonly List<BoneWeight> bindings=new List<BoneWeight>(1700);
            const int Coat=0, Fold=1, Cuff=2, Trousers=3, Shoe=4, Sole=5, Skin=6, Shade=7,
                Hair=8, Light=9, Iris=10, Mouth=11, Lining=12, Strap=13, Accent=14, Metal=15;
            const float Tau=2*PI;
            Transform origin;
            Matrix4x4 into;
            int current;
            int secondary=-1;
            static Vector3 P(float x,float y,float z)=>new Vector3(x,y,z);

            public Pattern(int id,bool hostile)
            {
                style=(id&0x7fffffff)%(hostile?3:12);
                enemy=hostile;
                build=enemy?1.06f+style*.024f:1+.105f*Sin(4.44f*style+.82f);
                string[] coats={"305664","A95431","7D9F9D","624654","405889","E2D6AF",
                    "516650","96523D","AD8540","524554","296568","7D824C"};
                string[] pants={"2A3442","433B40","42546B","625D53","B49F78","2B413F"};
                string[] complexions={"D8A782","A46749","BB825E","E8B996","854E37","CA905D"};
                string[] cuts={"382B28","242126","815A44","756861","342625","A9825A"};
                Color jacket=Studio.Hex(enemy?new[]{"572737","252C35","3B2E36"}[style]:coats[style]);
                Color trim=Studio.Hex(enemy?"C8423C":new[]{"C6B991","C5D8D6","8D4836","DCA343"}[style%4]);
                Color flesh=Studio.Hex(complexions[(style*5+2)%6]);
                Color hair=Studio.Hex(cuts[(style*7+1)%6]);
                Color jeans=Studio.Hex(enemy?"252530":pants[style%6]);
                colours=new[]{jacket,jacket*.72f,trim,jeans,Studio.Hex("272630"),Studio.Hex("A39C91"),
                   flesh,flesh*new Color(.82f,.72f,.68f),hair,Color.Lerp(hair,Color.white,.132f),
                   Studio.Hex("241D1C"),Color.Lerp(flesh,Studio.Hex("692C2D"),.57f),
                   Studio.Hex("E7DFD0"),Studio.Hex("1D2126"),trim*.8f,Studio.Hex("92765A")};
            }

            // Mesh positions are relative to the branch origin. A detached
            // branch has no external bones and can be reparented at any time.
            internal void Begin(Transform parent)
            {
                origin=parent;
                pos.Clear();uv.Clear();tint.Clear();indices.Clear();bones.Clear();bindings.Clear();
            }
            int Index(Transform bone)
            {
                int i=bones.IndexOf(bone);
                if(i>=0)return i;
                bones.Add(bone);
                return bones.Count-1;
            }
            void Pivot(Transform joint,Transform other=null)
            {
                current=Index(joint);secondary=other?Index(other):-1;
                into=origin.worldToLocalMatrix*joint.localToWorldMatrix;
            }
            void Vertex(Vector3 p,int tile,float u,float v,float blend=0)
            {
                tint.Add(new Color32(255,255,255,255));
                pos.Add(into.MultiplyPoint3x4(p));
                uv.Add(new Vector2((tile%4+.084f+u*.832f)*.25f,(tile/4+.084f+v*.832f)*.25f));
                if(secondary<0)blend=0;
                bindings.Add(new BoneWeight{boneIndex0=current,weight0=1-blend,
                    boneIndex1=secondary<0?current:secondary,weight1=blend});
            }
            void Tri(int a,int b,int c){indices.Add(a);indices.Add(b);indices.Add(c);}
            readonly struct Section
            {
                public readonly float y,x,z,w,d,b;
                public Section(float y,float w,float d,float z,float x,float b)
                {this.y=y;this.x=x;this.z=z;this.w=w;this.d=d;this.b=b;}
            }
            static Section R(float y,float w,float d,float z=0,float x=0,float blend=0)=>new Section(y,w,d,z,x,blend);

            void Loft(int tile,int n,params Section[] slices)
            {
                int start=pos.Count;
                for(int row=0;row<slices.Length;row++){
                    var r=slices[row];
                    for(int i=0;i<=n;i++){
                        float u=(float)i/n, a=Tau*(u-.5f);
                        Vertex(P(r.x+Sin(a)*r.w,r.y,r.z+Cos(a)*r.d),tile,u,(float)row/(slices.Length-1),r.b);
                    }
                    if(row==0)continue;
                    int first=pos.Count-2*(n+1);
                    for(int j=0;j<n;j++){
                        int a=first+j,c=a+n+1;
                        Tri(a,a+1,c);Tri(c,a+1,c+1);
                    }
                }
                int top=pos.Count-n-1;
                for(int j=1;j<n-1;j++){
                    Tri(start,start+j+1,start+j);
                    Tri(top,top+j,top+j+1);
                }
            }

            void Drop(int tile,float x,float y,float z,float w,float h,float d,int n=7)
            {
                Loft(tile,n,R(y-h,w*.22f,d*.26f,z,x),R(y-h*.42f,w*.91f,d*.93f,z,x),
                    R(y+h*.31f,w,d,z,x),R(y+h*.84f,w*.67f,d*.65f,z,x),R(y+h,w*.2f,d*.17f,z,x));
            }

            void Patch(int tile,Vector3 a,Vector3 b,Vector3 c,Vector3 d)
            {
                int k=pos.Count;
                Vertex(a,tile,0,0);Vertex(b,tile,1,0);Vertex(c,tile,1,1);Vertex(d,tile,0,1);
                Tri(k,k+1,k+2);Tri(k,k+2,k+3);
                Vertex(d,tile,0,1);Vertex(c,tile,1,1);Vertex(b,tile,1,0);Vertex(a,tile,0,0);
                Tri(k+4,k+5,k+6);Tri(k+4,k+6,k+7);
            }

            internal void Torso(Transform hips,Transform chest)
            {
                Pivot(hips);
                Loft(Trousers,10,R(-.089f,.131f,.09f,-.009f),R(-.024f,.18f*build,.122f,-.009f),R(.087f,.158f*build,.103f));
                Pivot(chest,hips);
                float w=.186f*build;
                bool coat=!enemy && (style==0||style==3||style==8);
                float edge=coat?-.215f:-.117f;
                Loft(Coat,14,R(edge,w*1.04f,.144f,-.008f,0,.49f),R(edge+.023f,w*1.045f,.143f,-.009f,0,.42f),
                    R(.014f,.172f*build,.129f,.002f,0,.22f),R(.052f,.174f*build,.131f,.008f,0,.06f),
                    R(.135f,w*.929f,.122f,.002f),R(.246f,w,.138f,.003f),R(.308f,w,.132f),
                    R(.372f,w*1.046f,.109f,-.008f),R(.419f,w*.83f,.09f,-.004f),R(.456f,.076f,.069f));
                Loft(Fold,12,R(edge-.006f,w*1.04f,.146f,-.008f,0,.49f),R(edge+.015f,w*1.053f,.148f,-.008f,0,.45f));
                Loft(Skin,10,R(.41f,.08f,.062f),R(.468f,.057f,.056f),R(.542f,.058f,.057f,.013f));
                Loft(style%3==1?Cuff:Fold,12,R(.419f,.123f,.096f),R(.447f,.092f,.085f),R(.471f,.069f,.066f));
                if(enemy||style%4==0){
                    Loft(Fold,10,R(.288f,.108f,.054f,-.117f),R(.396f,.162f,.088f,-.074f),
                        R(.458f,.124f,.11f,-.057f),R(.485f,.105f,.084f,-.054f));
                    Patch(Fold,P(-.126f,-.051f,.115f),P(.126f,-.051f,.115f),
                         P(.079f,.084f,.14f),P(-.079f,.084f,.14f));
                    if(enemy){
                        for(int j=-1;j<2;j+=2){
                            float x=j*.042f;
                            Patch(Cuff,P(x-.018f,.245f,.147f),P(x+.018f,.245f,.147f),
                                P(x+.061f,.317f,.128f),P(x+.024f,.317f,.128f));
                        }
                        Patch(Cuff,P(-.059f,.228f,-.144f),P(.059f,.228f,-.144f),
                            P(.026f,.32f,-.142f),P(-.025f,.32f,-.142f));
                    }
                }
                if(coat||style%4==2){
                    Patch(Lining,P(-.009f,.2f,.148f),P(.009f,.2f,.148f),P(.073f,.435f,.103f),P(-.073f,.435f,.103f));
                    for(int side=-1;side<=1;side+=2){
                        Patch(Fold,P(side*.008f,.189f,.149f),P(side*.113f,.356f,.116f),
                            P(side*.089f,.436f,.088f),P(side*.05f,.422f,.118f));
                    }
                }
                if(!enemy && (style%3==0 || style==7)){
                    Loft(Cuff,12,R(.389f,.109f,.106f,.009f),R(.434f,.116f,.111f,.007f),
                        R(.45f,.104f,.105f),R(.486f,.086f,.091f));
                    Patch(Accent,P(-.094f,.187f,.143f),P(-.022f,.199f,.146f),
                        P(.021f,.43f,.128f),P(-.045f,.442f,.13f));
                }
                if(!enemy && (style%3==2||style==1)){
                    // Sling bag, band across both front and back.
                    Loft(Strap,9,R(-.119f,.059f,.047f,-.033f,-.166f),
                        R(-.083f,.076f,.074f,-.038f,-.173f),R(.061f,.07f,.065f,-.035f,-.176f));
                    for(int j=-1;j<=1;j+=2){
                        float s=j;
                        Patch(Strap,P(-.179f,-.025f,.064f*s),P(-.164f,-.048f,.07f*s),
                            P(-.002f,.191f,.145f*s),P(-.031f,.207f,.145f*s));
                        Patch(Strap,P(-.031f,.207f,.145f*s),P(-.002f,.191f,.145f*s),
                            P(.15f,.427f,.074f*s),P(.115f,.435f,.075f*s));
                    }
                }
            }

            internal void Leg(Transform thigh,Transform calf,Transform shoe)
            {
                Pivot(thigh,calf);
                Loft(Trousers,9,R(-.463f,.05f,.058f,.002f,0,.48f),R(-.421f,.062f,.069f,0,0,.34f),
                    R(-.375f,.065f,.076f,.005f,0,.125f),R(-.21f,.077f,.093f),
                    R(-.067f,.093f,.116f,-.01f),R(.023f,.082f,.107f,-.008f));
                Pivot(calf,thigh);
                Loft(Trousers,9,R(-.401f,.055f,.064f),R(-.336f,.062f,.07f),R(-.29f,.056f,.062f),
                    R(-.165f,.065f,.082f,-.014f),R(-.092f,.058f,.067f,0,0,.089f),
                    R(-.007f,.062f,.07f,.004f,0,.35f),R(.035f,.055f,.07f,0,0,.489f));
                Pivot(shoe);
                Loft(Sole,10,R(-.084f,.059f,.128f,.053f),R(-.066f,.065f,.135f,.054f));
                Loft(Shoe,10,R(-.067f,.064f,.135f,.054f),R(-.039f,.062f,.133f,.052f),
                    R(-.016f,.058f,.113f,.044f),R(.037f,.052f,.065f));
                Patch(enemy?Accent:Lining,P(-.027f,-.011f,.128f),P(.027f,-.011f,.128f),
                    P(.025f,.013f,.094f),P(-.025f,.013f,.094f));
            }

            internal void Arm(Transform upper,Transform elbow,Transform wrist,int side)
            {
                bool shortSleeve=!enemy && (style==4||style==11||style==5);
                Pivot(upper,elbow);
                Loft(Coat,10,R(shortSleeve?-.206f:-.338f,.055f,.066f,0,0,shortSleeve?0:.46f),
                    R(shortSleeve?-.171f:-.292f,.06f,.068f,0,0,shortSleeve?0:.21f),R(-.108f,.065f,.08f,.002f),
                    R(-.03f,.067f,.081f,-.001f),R(.019f,.062f,.066f,-.002f,-side*.009f),
                    R(.049f,.033f,.045f,-.003f,-side*.026f));
                if(shortSleeve)Loft(Skin,9,R(-.342f,.04f,.046f,0,0,.46f),R(-.252f,.052f,.061f,0,0,.12f),R(-.164f,.052f,.064f));
                if(enemy)Loft(Accent,9,R(-.147f,.067f,.082f),R(-.113f,.068f,.083f));
                Pivot(elbow,upper);
                Loft(shortSleeve?Skin:Coat,9,R(-.26f,.032f,.041f),R(-.21f,.037f,.044f),
                    R(-.094f,.049f,.058f,.009f),R(.005f,.053f,.061f,-.004f,0,.38f),R(.036f,.044f,.054f,0,0,.482f));
                if(!shortSleeve)Loft(Fold,9,R(-.275f,.035f,.044f),R(-.232f,.041f,.047f));
                Pivot(wrist);
                int colour=enemy?Strap:Skin;
                Loft(colour,8,R(-.127f,.013f,.026f,.003f,-.022f*side),R(-.102f,.021f,.039f,.001f,-.007f*side),
                    R(-.048f,.028f,.044f,.004f),R(.029f,.024f,.033f));
                Drop(colour,-side*.022f,-.057f,.036f,.014f,.043f,.014f,5);
            }

            internal void Portrait(Transform centre)
            {
                Pivot(centre);
                float w=.08f+.004f*Sin(style*2.7f);
                // Reuse the neutral face without any photographic texture.
                int first=pos.Count;
                float scale=w/.08f;
                Vector3 Point(int index)
                {
                    float x=Neutral[3*index]*.0001f*scale;
                    float h=Neutral[3*index+1]*.0001f;
                    float depth=Neutral[3*index+2]*.0001f;
                    return P(x,h*(1.012f+.048f*Cos(style*3))-.017f,.046f+depth);
                }
                float Ease(float x,float y,float a,float b,float u,float v)
                {
                    x=(x-a)/u; y=(y-b)/v;
                    return Exp(-x*x-y*y);
                }
                for(int j=0;j<Neutral.Length/3;j++){
                    var p=Point(j);
                    float x=Abs(p.x),y=p.y;
                    float socket=Ease(x,y,.032f,.009f,.019f,.011f);
                    float arch=Ease(x,y,.032f,.023f,.024f,.005f);
                    float cheek=Ease(x,y,.044f,-.02f,.017f,.011f);
                    float lips=Ease(x,y,0,-.061f,.024f,.009f);
                    float beard=style%4==2?.4f:style%4==0?.15f:.03f;
                    float shade=1-.53f*socket-.65f*arch-.23f*lips-.13f*cheek-beard*InverseLerp(-.04f,-.093f,y);
                    Vertex(p,Skin,.5f+5.51f*p.x,.5f+4*p.y);
                    tint[tint.Count-1]=new Color(shade,shade*(1-.54f*lips-.11f*cheek),shade*(1-.38f*lips),1);
                }
                for(int j=0;j<SurfaceIndices.Length;j+=3)
                    Tri(first+SurfaceIndices[j],first+SurfaceIndices[j+1],first+SurfaceIndices[j+2]);
                int n=Outline.Length;
                for(int ring=0;ring<4;ring++){
                    int row=pos.Count;
                    for(int j=0;j<n;j++){
                        Vector3 p=Point(Outline[j]);
                        float a=Atan2((p.y+.014f)*.76f,p.x);
                        float b=ring*PI/8;
                        var next=P(w*Cos(a)*Cos(b),.012f+.108f*Sin(a)*Cos(b),
                            -.014f-.097f*Sin(b)+.03f*Max(-Sin(a),0)*Cos(b));
                        Vertex(ring==0?Vector3.Lerp(p,next,.6f):next,Skin,j/(float)n,ring*.25f);
                    }
                    for(int j=0;j<n;j++){
                        int k=(j+1)%n;
                        int lower=ring==0?first+Outline[j]:row-n+j;
                        int upper=ring==0?first+Outline[k]:row-n+k;
                        Tri(lower,row+j,upper);Tri(row+j,row+k,upper);
                    }
                }
                int rear=pos.Count;
                Vertex(P(0,.01f,-.112f),Hair,.5f,.5f);
                for(int j=0;j<n;j++)Tri(rear-n+j,rear,rear-n+(j+1)%n);
                void Bridge(short[] edge,bool eye)
                {
                    int span=edge.Length/2,row=pos.Count;
                    for(int j=0;j<=2;j++)
                    for(int i=0;i<=span;i++){
                        float u=i/(float)span,v=j*.5f;
                        Vector3 p=Vector3.Lerp(Point(edge[i]),Point(edge[(edge.Length-i)%edge.Length]),v);
                        if(j==1)p.z+=Sin(PI*u)*(eye?.002f:-.002f);
                        Vertex(p,eye?Iris:Mouth,u,v);
                    }
                    for(int j=0;j<2;j++)
                    for(int i=0;i<span;i++){
                        int h=row+j*(span+1)+i;
                        if(i>0)Tri(h,h+1,h+span+1);
                        if(i<span-1)Tri(h+1,h+span+2,h+span+1);
                    }
                }
                Bridge(LeftLid,true);Bridge(RightLid,true);Bridge(LipLine,false);
                for(int j=-1;j<2;j+=2)Drop(Skin,j*w,.0f,.01f,.012f,.026f,.016f,8);
                bool longHair=!enemy && (style%3==1||style==5);
                Loft(Hair,15,R(.048f,w,.092f,-.011f),R(.066f,w*1.05f,.098f,-.009f),
                    R(.088f,w*.92f,.091f,-.014f),R(.117f,.057f,.06f,-.012f),R(.131f,.013f,.017f,-.017f));
                Drop(Hair,0,.026f,-.07f,w,.093f,.051f,10);
                for(int j=-1;j<2;j+=2)
                    Drop(Hair,j*w*.935f,.035f,-.016f,.016f,.049f,.072f,7);
                if(longHair){
                    Drop(Hair,0,-.052f,-.081f,.087f,.126f,.059f,10);
                    if(style%2==1)Drop(Hair,.006f,.087f,-.115f,.053f,.057f,.045f);
                    for(int j=-1;j<=1;j+=2)Drop(j==1?Hair:Light,j*.081f,-.041f,.006f,.024f,.121f,.047f);
                }else if(!enemy&&style%4==2){
                    Loft(Hair,12,R(-.114f,.032f,.041f,.046f),R(-.087f,.061f,.068f,.024f),R(-.061f,.069f,.079f,.009f));
                }
                if(enemy || style%4==3){
                    int cloth=enemy?Fold:Accent;
                    Loft(cloth,16,R(.027f,.092f,.109f,-.006f),R(.05f,.093f,.108f,-.006f),
                        R(.089f,.084f,.095f,-.011f),R(.131f,.056f,.069f,-.009f),R(.146f,.023f,.022f,-.012f));
                    Loft(enemy?Accent:Cuff,16,R(.034f,.093f,.111f,-.006f),R(.047f,.094f,.111f,-.007f));
                    if(style!=1)Loft(cloth,12,R(.043f,.086f,.057f,.094f),R(.049f,.088f,.061f,.094f));
                    if(enemy){
                        Loft(Fold,13,R(-.108f,.042f,.047f,.037f),R(-.079f,.073f,.082f,.014f),
                            R(-.018f,.084f,.094f,.009f));
                        Patch(Accent,P(-.021f,-.081f,.099f),P(-.006f,-.085f,.105f),
                            P(.027f,-.036f,.107f),P(.011f,-.032f,.109f));
                    }
                }else{
                    for(int i=-2;i<=2;i++)
                        Drop(i==1?Light:Hair,i*.026f,.085f-.005f*Abs(i),.055f-.006f*i*i,
                            .026f,.035f,.045f,6);
                }
            }

            internal void Finish()
            {
                var store=origin.gameObject.AddComponent<WalkerSkin>();
                var m=store.owned=new Mesh{name="Vecindario · "+style};
                var bind=new Matrix4x4[bones.Count];
                for(int j=0;j<bind.Length;j++)bind[j]=bones[j].worldToLocalMatrix*origin.localToWorldMatrix;
                m.SetVertices(pos);m.SetColors(tint);m.SetUVs(0,uv);m.SetTriangles(indices,0);
                m.bindposes=bind;m.boneWeights=bindings.ToArray();
                m.RecalculateNormals();m.RecalculateBounds();
                var palette=store.atlas=new Texture2D(64,64,TextureFormat.RGBA32,false){name="Confección local"};
                var texels=new Color32[4096];
                for(int y=0;y<64;y++)for(int x=0;x<64;x++){
                    int tile=x/16+(y/16)*4;
                    float weave=tile<4?.019f*Sin(x*2.11f+y*2.89f):0;
                    var tint=colours[tile]*(.91f+.08f*(y%16)/15f+weave);tint.a=1;
                    texels[y*64+x]=tint;
                }
                palette.SetPixels32(texels);palette.Apply(false,true);
                var mat=store.cloth=new Material(Studio.Paint("FFFFFF")){name="Vecino · "+style};
                var shader=Resources.Load<Shader>("Retrato");
                if(shader&&shader.isSupported){
                    mat.shader=shader;
                    mat.SetColor("_BaseColor",new Color(1,1,1,.4f));
                }
                mat.SetTexture("_BaseMap",palette);
                var skin=origin.gameObject.AddComponent<SkinnedMeshRenderer>();
                skin.sharedMesh=m;skin.sharedMaterial=mat;skin.bones=bones.ToArray();
                skin.rootBone=origin;skin.quality=SkinQuality.Bone2;
                skin.lightProbeUsage=LightProbeUsage.Off;
                skin.localBounds=new Bounds(Vector3.zero,new Vector3(3.9f,4.2f,3.9f));
            }
        }
    }
}
