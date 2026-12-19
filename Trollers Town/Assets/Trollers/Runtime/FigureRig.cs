using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    // One skin, a 512px garment atlas and a common articulated skeleton.
    // The model owns all three transient resources, including in the menu.
    public sealed class FigureRig : MonoBehaviour
    {
        Mesh mesh;
        Texture2D fabric;
        Material material;
        const int Cloth=0, Shade=1, Light=2, Shirt=3, Skin=4, Denim=5, Ink=6,
                  White=7, Brass=8, Accent=9, Shoe=10, Pack=11, Strap=12, Knit=13, Print=14, Plain=15;
        List<Vector3> pos;
        List<Vector2> uv;
        List<int> tri;
        List<BoneWeight> weight;
        int who;
        float shape;
        const float Tau=2*PI;
        static Vector3 P(float x,float y,float z)=>new Vector3(x,y,z);

        public void Release()
        {
            if(mesh) Destroy(mesh);
            if(fabric) Destroy(fabric);
            if(material) Destroy(material);
            mesh=null;
            material=null;
            fabric=null;
        }
        void OnDestroy()=>Release();

        internal void Dress(Transform[] bones,int id,float form,float spread,bool green,bool badge,bool phantom)
        {
            who=id;
            shape=form;
            pos=new List<Vector3>(3100);
            tri=new List<int>(12000);
            uv=new List<Vector2>(3100);
            weight=new List<BoneWeight>(3100);
            Tailor(green,phantom);
            Torso();
            for(int i=0;i<2;++i)
            {
                int side=i==0?-1:1;
                Trousers(side,3+6*i,spread*side);
                Sleeve(side,6+6*i,form*side*.202f);
            }
            Rucksack(badge);
            var bind=new Matrix4x4[bones.Length];
            for(int i=0;i<bones.Length;i++)
                bind[i]=bones[i].worldToLocalMatrix * transform.localToWorldMatrix;
            mesh=new Mesh{name="Gabinete · tejido "+id};
            mesh.SetVertices(pos);
            mesh.SetTriangles(tri,0);
            mesh.SetUVs(0,uv);
            mesh.boneWeights=weight.ToArray();
            mesh.bindposes=bind;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            var skin=gameObject.AddComponent<SkinnedMeshRenderer>();
            skin.sharedMesh=mesh;
            skin.sharedMaterial=material;
            skin.bones=bones;
            skin.rootBone=transform;
            skin.quality=SkinQuality.Bone2;
            skin.localBounds=new Bounds(Vector3.up*.99f,new Vector3(2.45f,2.4f,2.75f));
            pos=null; uv=null; tri=null; weight=null;
        }

        void Tailor(bool green,bool phantom)
        {
            // Clothes hidden by a portrait are original wardrobe choices.
            string[] top={"32496C","708898","35425C","272C46","FFFCF1","EEEDE5",
                          "555C60","252C31","C0383B","83888D","21212B","1E222D",
                          "191C28","EFE7D9","3277A8","295457","EBE5D9","775048"};
            string[] trim={"2C637A","625139","8B2235","EDA4BE","9FC5C1","437566",
                           "CAD4C8","4B9264","E8C882","B93F43","EEE6CC","B28B53",
                           "D42D45","323753","89C8D0","B5BB70","384865","D2B47C"};
            string[] pant={"272F4A","425065","344360","222834","526378","384D66",
                           "343843","404339","3B424B","38516C","3E5366","272A34",
                           "202330","374862","CCB590","363148","353B4C","495971"};
            Color main=Studio.Hex(top[who]), edge=Studio.Hex(trim[who]);
            Color[] colors={
                main,main*.70f,Color.Lerp(main,Color.white,.18f),
                who==3?edge:Studio.Hex("F0E7D7"),Studio.Hex(Visage.Skin(who)),
                Studio.Hex(pant[who]),Studio.Hex("191E2A"),Studio.Hex("ECE7DB"),
                Studio.Hex("D49948"),edge,Studio.Hex(who==0||who==3||who==16?"39292B":"3F4857"),
                Studio.Hex(green?"3F733F":"8C5F3C"),Studio.Hex("33333C"),edge,main,main
            };
            Color navy=Studio.Hex("172747"), spectreA=Studio.Hex("0D1021"), spectreB=Studio.Hex("505565");
            var pixels=new Color32[512*512];
            uint seed=127;
            for(int tile=0;tile<16;tile++)
            for(int y=0;y<128;y++)
            for(int x=0;x<128;x++)
            {
                int dx=x-64;
                Color shade=colors[tile];
                float value=1;
                if(tile==Cloth)
                {
                    if(who==4)
                    {
                        int band=(x+5)%22;
                        if(band<6||band==8) shade=navy;
                        else if(band>=14||band==12) shade=edge;
                    }
                    else if(who==13 && y%9<3) shade=edge;
                    else if(who==12)
                    {
                        if(x<64) shade=colors[White];
                        else if(((x*2+y)/22+(x*2-y+132)/22)%2==0) shade=colors[White];
                    }
                    if(who==2)
                    {
                        int seam=y%17;
                        value*=seam<2?.65f:seam<4?1.13f:1f;
                    }
                    if(who==0 && x%6==0) value*=1.13f;
                    if(y<8 && y%3==0) value*=.8f;
                }
                if(tile==Knit)
                {
                    if(who==2 && (y<25 || y>104 || y%41<5)) shade=colors[Ink];
                    if((x/2+y/5)%2==0) value*=.8f;
                }
                if(tile==Denim && Abs(Abs(dx)-31)<2) value*=.72f;
                if(tile==Pack && (y<9||y>118||Abs(dx)%32==29)) value*=.77f;
                if(tile==Strap && x%8==3) value*=1.12f;
                if(tile==Accent && who==0 && Abs((x+y)%23-11)+Abs((x-y+138)%23-11)<5) shade=colors[White];
                if(tile==Ink || tile==Denim || tile==Plain || tile==Cloth)
                {
                    float crease=Sin((x+.1f*y)*.31f+Sin(y*.057f));
                    value*=.967f+.039f*crease+.028f*Sin(y*.223f+x*.048f);
                }
                seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
                value*=.958f+(seed&255)*.00033f+((x+y)%2==0?.014f:0);
                if(phantom) shade=Color.Lerp(spectreA,spectreB,shade.grayscale);
                shade*=value; shade.a=1;
                pixels[(tile/4*128+y)*512+tile%4*128+x]=shade;
            }
            if(who==10)
            {
                // Compact original block lettering woven into the chest panel.
                string[] rows={"7447117","7444447","7555557","6556655","7557444","7222227","5555557","5775555"};
                for(int l=0;l<rows.Length;l++)
                for(int row=0;row<7;row++)
                for(int col=0;col<3;col++)
                {
                    if(((rows[l][row]-'0') & (4>>col))==0) continue;
                    for(int xx=0;xx<3;xx++) for(int yy=0;yy<10;yy++)
                    {
                        int x=16+l*12+3*col+xx,y=96-10*row+yy;
                        pixels[(384+y)*512+256+x]=phantom?colors[Shade]:colors[White];
                    }
                }
            }
            fabric=new Texture2D(512,512,TextureFormat.RGBA32,true){name="Sastrería "+who,wrapMode=TextureWrapMode.Clamp};
            fabric.SetPixels32(pixels);
            fabric.Apply(true,true);
            material=new Material(Studio.Paint("FFFFFF")){name="Tejido "+who};
            material.SetTexture("_BaseMap",fabric);
            material.SetFloat("_Smoothness",.13f);
        }

        static BoneWeight Pair(int a,int b,float f)
        {
            if(f>.5f) return new BoneWeight{boneIndex0=b,boneIndex1=a,weight0=f,weight1=1-f};
            return new BoneWeight{boneIndex0=a,boneIndex1=b,weight0=1-f,weight1=f};
        }
        static BoneWeight Binding(int bone,float y)
        {
            if(bone==0) return Pair(1,0,InverseLerp(.93f,1.128f,y));
            if(bone==2) return Pair(0,2,InverseLerp(1.43f,1.51f,y));
            if(bone==3||bone==9)
            {
                if(y>.807f) return Pair(bone,1,InverseLerp(.807f,.953f,y));
                return Pair(bone+1,bone,InverseLerp(.431f,.567f,y));
            }
            if(bone==6||bone==12)
            {
                if(y>1.392f) return Pair(bone,0,InverseLerp(1.392f,1.484f,y)*.62f);
                if(y<.897f) return Pair(bone+2,bone+1,InverseLerp(.817f,.894f,y));
                return Pair(bone+1,bone,InverseLerp(1.044f,1.163f,y));
            }
            return Pair(bone,bone,0);
        }
        void Vertex(int bone,int mat,Vector3 p,float u,float v)
        {
            pos.Add(p);
            weight.Add(Binding(bone,p.y));
            uv.Add(new Vector2((mat%4+.035f+u*.93f)*.25f,(mat/4+.035f+v*.93f)*.25f));
        }
        void Tri(int a,int b,int c) {tri.Add(a);tri.Add(b);tri.Add(c);}
        void Link(int k,int sides)
        {
            for(int i=0;i<sides;i++)
            {
                int a=k+i,b=a+sides+1;
                Tri(a,a+1,b);
                Tri(b,a+1,b+1);
            }
        }
        readonly struct Cut
        {
            internal readonly float y,w,d,z,x;
            internal Cut(float y,float width,float depth,float front=0,float offset=0)
            {this.y=y;w=width;d=depth;z=front;x=offset;}
        }
        static Cut R(float y,float w,float d,float z=0,float x=0)=>new Cut(y,w,d,z,x);
        void Form(int bone,int mat,float x,int sides,params Cut[] profile)
        {
            int k=pos.Count;
            float low=profile[0].y,high=profile[profile.Length-1].y;
            for(int row=0;row<profile.Length;row++)
            {
                Cut c=profile[row];
                for(int i=0;i<=sides;i++)
                {
                    float u=(float)i/sides, a=(u-.5f)*Tau;
                    Vertex(bone,mat,P(x+c.x+c.w*Sin(a),c.y,c.z+c.d*Cos(a)),u,InverseLerp(low,high,c.y));
                }
                if(row>0) Link(k+(row-1)*(sides+1),sides);
            }
            int top=k+(profile.Length-1)*(sides+1);
            for(int i=1;i<sides-1;++i) { Tri(k,k+i+1,k+i);Tri(top,top+i,top+i+1); }
        }
        void Band(int bone,int mat,Vector3 a,Vector3 b,Vector3 c,Vector3 d)
        {
            int k=pos.Count;
            Vertex(bone,mat,a,0,0); Vertex(bone,mat,b,1,0);
            Vertex(bone,mat,c,1,1); Vertex(bone,mat,d,0,1);
            Tri(k,k+1,k+2); Tri(k,k+2,k+3);
            // Put a second lining on the reverse side without cancelling normals.
            Vertex(bone,mat,d,0,1); Vertex(bone,mat,c,1,1);
            Vertex(bone,mat,b,1,0); Vertex(bone,mat,a,0,0);
            Tri(k+4,k+5,k+6); Tri(k+4,k+6,k+7);
        }
        void Cord(int bone,int mat,float radius,params Vector3[] path)
        {
            Vector3 axis=Vector3.right;
            int k=pos.Count;
            for(int i=0;i<path.Length;i++)
            {
                var tangent=(path[Min(i+1,path.Length-1)]-path[Max(i-1,0)]).normalized;
                if(Abs(Vector3.Dot(axis,tangent))>.965f) axis=Vector3.up;
                axis=Vector3.ProjectOnPlane(axis,tangent).normalized;
                var front=Vector3.Cross(axis,tangent);
                float r=radius*((i==path.Length-1)?.64f:1);
                for(int j=0;j<=5;j++)
                {
                    float angle=Tau*j/5;
                    Vertex(bone,mat,path[i]+r*(Sin(angle)*axis+Cos(angle)*front),j*.2f,(float)i/(path.Length-1));
                }
                if(i>0) Link(k+6*(i-1),5);
            }
            int end=pos.Count-6;
            for(int i=1;i<4;i++){Tri(k,k+i+1,k+i);Tri(end,end+i,end+i+1);}
        }

        void Torso()
        {
            bool tailored=who==0 || who==3;
            bool shirt=who==1 || who==4 || who==11 || who==16;
            bool sweatshirt=who==6 || who==9 || who==10 || who==15;
            bool coat=who==2;
            float hem=tailored?.852f:coat?.863f:sweatshirt?.926f:.94f;
            float waist=(who==13?.147f:.168f)*shape;
            float chest=.202f*shape;
            // A sequence of cross-sections describes the fitted waist, loose
            // material, belly, upper chest and sloping line of the shoulders.
            Form(0,Cloth,0,20,
                R(hem,.192f*shape,.142f,-.004f),R(hem+.019f,.195f*shape,.147f,-.004f),
                R(.976f,.185f*shape,.131f,.003f),R(.999f,.181f*shape,.129f,.002f),
                R(1.025f,.172f*shape,.118f,.004f),R(1.052f,.178f*shape,.125f,.002f),
                R(1.097f,waist,.119f,.003f),R(1.133f,waist+.008f,.124f,.002f),
                R(1.165f,waist+.005f,.119f,.001f),R(1.235f,chest*.94f,.132f,.003f),
                R(1.311f,chest,.137f,.002f),R(1.349f,chest,.132f,-.003f),
                R(1.414f,chest*1.07f,.106f,-.006f),R(1.452f,chest*.915f,.092f,-.005f),
                R(1.487f,.079f,.071f,-.001f));
            Form(2,Skin,0,14,R(1.424f,.079f,.069f),R(1.48f,.066f,.064f),
                R(1.523f,.059f,.059f,.003f),R(1.576f,.067f,.064f,.012f));
            // Neckbands and collar stand.
            Form(0,who==12?Accent:tailored?Shirt:Shade,0,14,
                R(1.463f,.093f,.092f,.001f),R(1.484f,.085f,.082f,.002f),
                R(tailored || shirt?1.506f:1.494f,.074f,.069f,.003f));
            if(sweatshirt)
                Form(0,Shade,0,14,R(hem-.016f,.169f,.118f),R(hem+.007f,.185f,.133f),R(hem+.027f,.186f,.129f));
            if(tailored || shirt)
            {
                int lining=who==3?Accent:tailored?Shirt:Skin;
                float low=tailored?1.106f:who==11?1.278f:1.361f;
                int collar=who==4?15:tailored?lining:Light;
                Band(0,lining,P(-.005f,low,.146f),P(.005f,low,.146f),
                    P(.053f,1.462f,.091f),P(-.053f,1.462f,.091f));
                if(tailored)
                {
                    Band(0,lining,P(-.017f,low,.14f),P(.017f,low,.14f),
                        P(.068f,1.35f,.141f),P(-.068f,1.35f,.141f));
                    Band(0,lining,P(-.068f,1.35f,.141f),P(.068f,1.35f,.141f),
                        P(.074f,1.464f,.097f),P(-.074f,1.464f,.097f));
                }
                for(int s=-1;s<=1;s+=2)
                {
                    float x=s*.127f;
                    if(tailored)
                    {
                        Band(0,Light,P(s*.008f,1.096f,.151f),P(s*.153f,1.316f,.107f),
                            P(s*.087f,1.376f,.133f),P(s*.053f,1.371f,.15f));
                        Band(0,Light,P(s*.053f,1.371f,.151f),P(s*.133f,1.357f,.113f),
                            P(s*.088f,1.467f,.087f),P(s*.061f,1.461f,.102f));
                        Band(0,Shade,P(x-.047f,.999f,.109f),P(x+.047f,1.013f,.106f),
                            P(x+.047f,1.026f,.107f),P(x-.047f,1.013f,.109f));
                    }
                    Band(0,collar,P(s*.066f,1.383f,.14f),P(s*.099f,1.432f,.119f),
                        P(s*.066f,1.498f,.095f),P(s*.009f,1.452f,.127f));
                }
                if(who==0)
                {
                    Band(0,Accent,P(-.012f,1.117f,.154f),P(.012f,1.117f,.154f),
                        P(.022f,1.368f,.151f),P(-.022f,1.368f,.151f));
                    Band(0,Accent,P(-.022f,1.368f,.152f),P(.022f,1.368f,.152f),
                        P(.014f,1.431f,.129f),P(-.014f,1.431f,.129f));
                    Form(0,Accent,0,6,R(1.412f,.014f,.012f,.137f),R(1.446f,.028f,.018f,.124f));
                    Band(0,Shirt,P(-.139f,1.28f,.105f),P(-.081f,1.289f,.137f),
                        P(-.098f,1.311f,.134f),P(-.121f,1.305f,.116f));
                }
                for(float y=.998f; y < low-.02f; y+=.081f)
                {
                    float z=y>1.187f?.143f:.133f;
                    Form(0,tailored?Ink:Brass,.001f,6,R(y,.006f,.005f,z),R(y+.009f,.006f,.005f,z));
                }
                if(shirt)
                {
                    Cord(0,Shade,.003f,P(.008f,.976f,.127f),P(.008f,1.16f,.127f),P(.008f,low,.143f));
                    Band(0,Plain,P(-.129f,1.229f,.106f),P(-.061f,1.222f,.135f),
                        P(-.058f,1.29f,.139f),P(-.136f,1.295f,.11f));
                }
            }
            if(coat)
            {
                Form(0,Knit,0,16,R(1.382f,.137f,.131f,.005f),R(1.415f,.149f,.144f,.002f),
                     R(1.44f,.13f,.13f),R(1.462f,.141f,.133f),R(1.49f,.12f,.117f),R(1.519f,.099f,.092f));
                Cord(0,Ink,.009f,P(0,.881f,.132f),P(0,1.144f,.137f),P(0,1.306f,.143f),P(0,1.404f,.135f));
                Band(0,Knit,P(-.09f,1.175f,.141f),P(-.01f,1.166f,.156f),P(.046f,1.423f,.158f),P(-.046f,1.421f,.156f));
            }
            if(who==6)
            {
                Form(0,Cloth,0,14,R(1.319f,.089f,.056f,-.135f),R(1.416f,.18f,.128f,-.086f),
                    R(1.487f,.159f,.141f,-.051f),R(1.511f,.121f,.103f,-.045f));
                for(int s=-1;s<=1;s+=2)
                    Cord(0,Light,.0045f,P(s*.044f,1.454f,.118f),P(s*.037f,1.335f,.155f),P(s*.051f,1.253f-.023f*s,.15f));
                Band(0,Plain,P(-.125f,.988f,.108f),P(.125f,.988f,.108f),
                    P(.067f,1.13f,.138f),P(-.067f,1.13f,.138f));
            }
            if(who==10)
                Band(0,Print,P(-.109f,1.242f,.142f),P(.109f,1.242f,.142f),P(.109f,1.302f,.147f),P(-.109f,1.302f,.147f));
            if(who==12)
            {
                for(int i=-1;i<=1;i++)
                {
                    float x=i*.143f;
                    float y=i==0?1.125f:1.23f;
                    Band(0,i==0?Ink:White,P(x-.006f,y,.154f),P(x+.006f,y,.154f),
                        P(x*.74f+.061f,1.456f,.116f),P(x*.74f-.061f,1.456f,.116f));
                    Form(0,Accent,x,8,R(y-.028f,.009f,.009f,.155f),R(y,.031f,.031f,.155f),R(y+.028f,.008f,.008f,.155f));
                }
            }
            if(who==7 || who==8 || who==15 || who==17)
            {
                Band(0,Accent,P(-.097f,1.272f,.132f),P(-.06f,1.275f,.14f),
                     P(-.056f,1.312f,.14f),P(-.098f,1.312f,.134f));
                Band(0,White,P(-.092f,1.299f,.14f),P(-.061f,1.299f,.145f),
                     P(-.061f,1.304f,.145f),P(-.092f,1.304f,.14f));
            }
        }

        void Trousers(int s,int k,float x)
        {
            if(s<0)
            {
                Form(1,Denim,0,16,R(.816f,.125f,.088f,-.016f),R(.846f,.169f,.118f,-.015f),
                    R(.888f,.186f,.132f,-.011f),R(.95f,.179f,.117f),R(.991f,.156f,.112f));
                Form(1,Strap,0,16,R(.923f,.176f,.118f),R(.955f,.174f,.115f));
            }
            int cloth=who==12 && s==1?Cloth:Denim;
            Form(k,cloth,x,12,R(.084f,.059f,.066f),R(.106f,.064f,.07f,.003f),
                R(.139f,.058f,.063f,-.002f),R(.162f,.065f,.069f,-.001f),R(.186f,.059f,.069f,.002f),
                R(.281f,.064f,.079f,-.009f),R(.365f,.068f,.085f,-.013f),
                R(.439f,.059f,.069f),R(.463f,.068f,.075f,.007f),
                R(.477f,.063f,.069f,.006f),R(.511f,.069f,.08f,.009f),
                R(.563f,.07f,.081f,.006f),R(.675f,.079f,.088f,.004f),
                R(.763f,.087f,.105f),R(.844f,.093f,.117f,-.009f),R(.917f,.087f,.105f,-.009f));
            // Sole, toe, instep, tongue and crossed laces share an ankle pivot.
            bool formal=who==0||who==3||who==16;
            Form(k+2,formal?Ink:White,x,12,R(-.009f,.061f,.128f,.059f),
                R(.001f,.068f,.136f,.061f),R(.019f,.068f,.136f,.061f));
            Form(k+2,Shoe,x,12,R(.017f,.068f,.134f,.061f),R(.045f,.067f,.133f,.06f),
                R(.065f,.064f,.118f,.05f),R(.089f,.061f,.088f,.021f),R(.117f,.057f,.066f,-.007f));
            for(int j=0;j<3;j++)
            {
                float y=.068f+j*.012f, z=.137f-.025f*j;
                Band(k+2,formal?Ink:White,P(x-.029f,y,z),P(x+.029f,y,z),P(x+.026f,y+.005f,z-.008f),P(x-.026f,y+.005f,z-.008f));
            }
            if(!formal) Band(k+2,Accent,P(x+s*.067f,.029f,.003f),P(x+s*.068f,.032f,.083f),
                P(x+s*.066f,.049f,.073f),P(x+s*.065f,.076f,-.012f));
        }

        void Sleeve(int s,int k,float x)
        {
            bool tee=who==4||who==5||who==7||who==8||who==12||who==13||who==14||who==17;
            bool rolled=who==1||who==11;
            int color=who==12?Plain:Cloth;
            if(tee||rolled)
            {
                float cuff=tee?1.209f:1.036f;
                Form(k,Skin,x,10,R(.834f,.025f,.034f),R(.883f,.029f,.036f),R(.956f,.036f,.044f,.004f),
                    R(1.028f,.045f,.052f,.008f),R(1.103f,.04f,.05f,-.005f),
                    R(1.17f,.048f,.057f),R(1.257f,.053f,.065f));
                Form(k,color,x,12,R(cuff,.065f,.077f),R(cuff+.027f,.07f,.08f),R(1.303f,.071f,.086f),
                    R(1.392f,.075f,.086f),R(1.429f,.069f,.077f,-.002f,-s*.01f),
                    R(1.454f,.047f,.054f,-.005f,-s*.023f),R(1.461f,.022f,.028f,-.005f,-s*.035f));
                Form(k,who==12?Accent:Shade,x,10,R(cuff-.003f,.066f,.079f),R(cuff+(tee?.01f:.045f),.072f,.083f));
                if(rolled)
                    Form(k,Light,x,10,R(1.074f,.074f,.084f),R(1.104f,.069f,.081f));
            }
            else
            {
                Form(k,color,x,12,R(.873f,.045f,.058f),R(.91f,.053f,.063f),
                    R(.94f,.048f,.058f),R(.97f,.056f,.062f),
                    R(1.019f,.059f,.066f),R(1.069f,.062f,.071f,.005f),
                    R(1.095f,.055f,.066f,-.003f),R(1.123f,.062f,.068f,-.007f),
                    R(1.143f,.058f,.063f,-.007f),R(1.17f,.064f,.073f),
                    R(1.261f,.067f,.082f),R(1.372f,.077f,.094f,-.002f),
                    R(1.427f,.072f,.082f,-.004f,-s*.007f),R(1.453f,.049f,.062f,-.005f,-s*.02f),
                    R(1.461f,.026f,.03f,-.005f,-s*.03f));
                Form(k,who==0||who==3||who==16?Shirt:Shade,x,10,
                    R(.837f,.04f,.049f),R(.864f,.042f,.052f),R(.89f,.045f,.053f));
            }
            if(s<0 && (tee||rolled))
            {
                Form(k,Strap,x,10,R(.867f,.032f,.04f),R(.89f,.034f,.043f));
                Form(k,Brass,x-.031f,8,R(.861f,.005f,.012f),R(.877f,.01f,.019f),R(.895f,.005f,.013f));
            }
            // Palm thickness, four knuckles, individual curled fingers and thumb.
            Form(k+2,Skin,x,10,R(.755f,.018f,.036f),R(.778f,.025f,.043f),R(.802f,.026f,.042f),
                               R(.831f,.023f,.033f),R(.865f,.025f,.034f));
            for(int j=0;j<4;j++)
            {
                float z=-.029f+j*.019f;
                float length=j==0?.052f:j==1?.065f:j==2?.073f:.069f;
                Cord(k+2,Skin,.0102f,P(x,.773f,z),P(x-.003f*s,.744f,z),P(x-.017f*s,.77f-length*.79f,z),
                    P(x-.032f*s,.771f-length,z+.003f));
            }
            Cord(k+2,Skin,.013f,P(x-.009f*s,.816f,.022f),P(x-.023f*s,.789f,.039f),
                P(x-.032f*s,.763f,.049f),P(x-.041f*s,.743f,.042f));
        }

        void Rucksack(bool badge)
        {
            Form(0,Pack,0,14,R(.974f,.109f,.068f,-.194f),R(1.008f,.157f,.094f,-.19f),
                R(1.127f,.164f,.105f,-.198f),R(1.301f,.161f,.092f,-.185f),
                R(1.391f,.146f,.076f,-.166f),R(1.425f,.111f,.059f,-.154f));
            Form(0,Strap,0,12,R(.995f,.109f,.044f,-.263f),R(1.029f,.14f,.061f,-.266f),
                R(1.143f,.143f,.067f,-.265f),R(1.169f,.121f,.065f,-.253f));
            Cord(0,Accent,.006f,P(-.116f,1.131f,-.303f),P(0,1.14f,-.336f),P(.116f,1.131f,-.303f));
            Cord(0,Strap,.013f,P(-.056f,1.411f,-.149f),P(-.039f,1.464f,-.149f),
                 P(.039f,1.464f,-.149f),P(.056f,1.411f,-.149f));
            for(int j=-1;j<=1;j+=2)
            {
                float x=j*.145f*shape;
                var path=new[]{ P(j*.163f,1.02f,-.171f),P(j*.179f,1.092f,.048f),
                    P(x,1.20f,.1f),P(x*.875f,1.343f,.119f),P(x*.929f,1.43f,.092f),
                    P(x,1.465f,.008f),P(x,1.443f,-.086f),P(x*.905f,1.344f,-.176f)};
                var delta=Vector3.right*.022f;
                for(int i=1;i<path.Length;i++)
                {
                    Band(0,Strap,path[i-1]-delta,path[i-1]+delta,path[i]+delta,path[i]-delta);
                }
                Band(0,Ink,P(x-.027f,1.17f,.111f),P(x+.027f,1.17f,.111f),
                    P(x+.027f,1.207f,.115f),P(x-.027f,1.207f,.115f));
                if(j==-1 && badge)
                    Band(0,Brass,P(x,1.266f,.144f),P(x+.041f,1.301f,.144f),
                        P(x+.015f,1.339f,.144f),P(x-.024f,1.306f,.144f));
            }
            Form(0,White,.168f,8,R(1.005f,.035f,.035f,-.185f),R(1.031f,.043f,.043f,-.185f),
                R(1.173f,.043f,.043f,-.185f),R(1.211f,.026f,.026f,-.185f));
            Form(0,Accent,.168f,8,R(1.21f,.028f,.028f,-.185f),R(1.234f,.028f,.028f,-.185f));
            Form(0,Strap,.16f,8,R(1.001f,.046f,.046f,-.188f),R(1.078f,.056f,.056f,-.188f));
        }
    }
}
