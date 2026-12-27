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
        SkinnedMeshRenderer skin;
        int garmentEnd, luggageStart;
        readonly int[] fingerFrom=new int[2];
        readonly int[] fingerTo=new int[2];
        readonly List<(int left,int right)> seams=new List<(int,int)>();
        internal void Flex(float grip,float sprint,float pace,float vertical,float breath)
        {
            if(!skin||!mesh)return;
            skin.SetBlendShapeWeight(0,100*Max(grip,.82f*sprint));
            skin.SetBlendShapeWeight(1,(43+42*vertical)*pace);
            skin.SetBlendShapeWeight(2,(48+46*breath)*(1-.4f*sprint));
        }

        // Preserve the shared 15-joint rig. Small residual motions of fingers,
        // fabric and pack are applied before bone deformation.
        void AddFlex()
        {
            var delta=new Vector3[pos.Count];
            for(int side=0;side<2;side++){
                int sign=side==0?-1:1;
                float origin=shoulderX*sign;
                for(int j=fingerFrom[side];j<fingerTo[side];j++){
                    var p=pos[j];
                    float bend=SmoothStep(0,1,InverseLerp(.765f,.69f,p.y));
                    float thumb=InverseLerp(.032f,.05f,p.z);
                    float inward=Abs(p.x-origin);
                    delta[j]=P(-sign*(.018f*bend+.003f*thumb),bend*(.019f+.27f*inward),-.012f*thumb*bend);
                }
            }
            mesh.AddBlendShapeFrame("Agarre",100,delta,null,null);
            System.Array.Clear(delta,0,delta.Length);
            for(int j=luggageStart;j<pos.Count;j++){
                var p=pos[j];
                float w=SmoothStep(0,1,InverseLerp(-.04f,-.21f,p.z));
                delta[j]=P(0,.013f*w,-.016f*w*InverseLerp(1.43f,.98f,p.y));
            }
            mesh.AddBlendShapeFrame("Mochila",100,delta,null,null);
            System.Array.Clear(delta,0,delta.Length);
            for(int j=0;j<garmentEnd;j++){
                var p=pos[j];
                float w=Clamp01(1-Abs(p.y-1.305f)/.183f);
                delta[j]=P(.012f*p.x*w,0,w*Max(0,p.z)*.025f);
            }
            mesh.AddBlendShapeFrame("Respiración",100,delta,null,null);
        }

        Texture2D fabric,subsurface;
        Material material;
        const int Cloth=0, Shade=1, Light=2, Shirt=3, Skin=4, Denim=5, Ink=6,
                  White=7, Brass=8, Accent=9, Shoe=10, Pack=11, Strap=12, Knit=13, Print=14, Plain=15;
        List<Vector3> pos;
        List<Vector2> uv;
        List<int> tri;
        List<BoneWeight> weight;
        int who;
        float shape,shoulderX;
        const float Tau=2*PI;
        static Vector3 P(float x,float y,float z)=>new Vector3(x,y,z);

        public void Release()
        {
            if(mesh) Destroy(mesh);
            if(fabric) Destroy(fabric);
            if(subsurface)Destroy(subsurface);
            subsurface=null;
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
            shoulderX=Abs(bones[6].localPosition.x);
            pos=new List<Vector3>(9600);
            tri=new List<int>(45000);
            uv=new List<Vector2>(pos.Capacity);
            weight=new List<BoneWeight>(pos.Capacity);
            Tailor(green,phantom);
            Torso();
            garmentEnd=pos.Count;
            for(int i=0;i<2;++i)
            {
                int side=i==0?-1:1;
                Trousers(side,3+6*i,spread*side);
                Sleeve(side,6+6*i,shoulderX*side);
            }
            luggageStart=pos.Count;
            Rucksack(badge);
            // La mochila cuelga de los hombros. La base no debe retorcerse
            // con la pelvis como el bajo de la camisa.
            for(int j=luggageStart;j<pos.Count;j++)weight[j]=Pair(0,0,0);
            var bind=new Matrix4x4[bones.Length];
            for(int i=0;i<bones.Length;i++)
                bind[i]=bones[i].worldToLocalMatrix * transform.localToWorldMatrix;
            mesh=new Mesh{name="Gabinete · tejido "+id};
            mesh.SetVertices(pos);
            mesh.SetTriangles(tri,0);
            mesh.SetUVs(0,uv);
            if(!phantom)ContactShadows();
            mesh.boneWeights=weight.ToArray();
            mesh.bindposes=bind;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            var normals=mesh.normals;
            foreach(var pair in seams){
                var average=(normals[pair.left]+normals[pair.right]).normalized;
                normals[pair.left]=normals[pair.right]=average;
            }
            mesh.normals=normals;seams.Clear();
            AddFlex();
            skin=gameObject.AddComponent<SkinnedMeshRenderer>();
            skin.sharedMesh=mesh;
            skin.sharedMaterial=material;
            skin.bones=bones;
            skin.rootBone=transform;
            skin.quality=SkinQuality.Bone2;
            skin.localBounds=new Bounds(Vector3.up*.99f,new Vector3(2.45f,2.4f,2.75f));
            pos=null; uv=null; tri=null; weight=null;
        }

        // Small-scale contact is tied to the garment, including when a
        // lowered shadow setting removes shadows under the chin and straps.
        void ContactShadows()
        {
            var c=new Color32[pos.Count];
            for(int i=0;i<pos.Count;i++){
                var p=pos[i];int tile=FloorToInt(uv[i].x*4)+4*FloorToInt(uv[i].y*4);
                float mid=Abs(p.x);
                float occlusion=1;
                if(tile==Skin&&p.y>1.36f){
                    float front=InverseLerp(-.008f,.061f,p.z);
                    float jaw=SmoothStep(0,1,InverseLerp(1.433f,1.525f+mid*.28f,p.y));
                    float side=InverseLerp(.027f,.067f,mid);
                    // The mandible sits just in front of this wedge. Its cast
                    // occlusion is broader at the chin and fades by the ear.
                    occlusion-=jaw*(.51f+.38f*front)-.032f*side;
                    float tendon=.013f+Clamp01((p.y-1.42f)*7)*.043f;
                    float channel=Clamp01(1-Abs(mid-tendon+.009f)/.009f);
                    float ridge=Clamp01(1-Abs(mid-tendon)/.009f);
                    float v=Clamp01(1-Abs(p.y-1.471f)/.071f);
                    occlusion+=front*v*(.1f*ridge-.139f*channel);
                    float hollow=Clamp01(1-Abs(p.y-1.427f)/.024f);
                    occlusion-=hollow*(.11f+.27f*Clamp01(1-mid/.024f));
                    if(p.y<1.486f)occlusion-=.19f*front*InverseLerp(.024f,.041f,mid);
                }
                if(i<garmentEnd&&tile!=Skin){
                    float strap=.138f*shape*(.9f+.072f*Sin((p.y-1.34f)*17));
                    float across=Clamp01(1-Abs(mid-strap)/.049f);
                    float below=InverseLerp(1.08f,1.195f,p.y);
                    occlusion-=across*below*.32f;
                    if(tile==Cloth){
                        float inward=InverseLerp(.148f,.071f,mid);
                        occlusion-=.32f*inward*InverseLerp(1.348f,1.469f,p.y);
                        occlusion-=.29f*InverseLerp(.133f,.193f,mid)*Clamp01(1-Abs(p.y-1.273f)/.116f);
                    }
                }
                if(tile==Denim)occlusion-=.31f*Clamp01(1-mid/.087f)*InverseLerp(.436f,.9f,p.y);
                if(tile==Strap)occlusion-=.16f*InverseLerp(1.24f,.87f,p.y);
                c[i]=new Color(Max(tile==Skin?.128f:.38f,occlusion),1,1,1);
            }
            mesh.SetColors(c);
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
                who==3?edge:Studio.Hex("F0E7D7"),Visage.Complexion(who),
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
                if(tile==Skin){
                    value*=.981f+.033f*Cos((y-45)*.034f);
                    if(y>86)value*=1-.13f*(y-86)/41f;
                }
                if(tile==Shirt && who==3 && x%6<2 && y%9<2)shade=colors[Ink]*.72f;
                if(tile==Strap){
                    if(x%8==3)value*=1.12f;
                    if((x==8||x==119)&&y%6<4)value*=1.33f;
                    if(x<8||x>119)value*=.74f;
                }
                if(tile==Cloth||tile==Denim||tile==Knit||tile==Pack){
                    float twill=Sin(x*2.35f+y*1.63f)*.037f+Cos(y*2.86f-x*.48f)*.026f;
                    value*=1+twill;
                    if(x==7||x==120)value*=.8f;
                }
                if(tile==Accent && who==0){
                    shade=colors[Accent];
                    if((x+y)%30<4)shade=colors[Light];
                    if((x+y)%30==5)shade=colors[White];
                }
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
                        int x=111-l*12-3*col-xx,y=96-10*row+yy;
                        pixels[(384+y)*512+256+x]=phantom?colors[Shade]:colors[White];
                    }
                }
            }
            fabric=new Texture2D(512,512,TextureFormat.RGBA32,true){name="Sastrería "+who,wrapMode=TextureWrapMode.Clamp};
            fabric.SetPixels32(pixels);
            fabric.Apply(true,true);
            material=new Material(Studio.Paint("FFFFFF")){name="Tejido "+who};
            material.SetTexture("_BaseMap",fabric);
            material.SetFloat("_Smoothness",.195f);
            fabric.anisoLevel=4;
            if(!phantom){
                var shader=Resources.Load<Shader>("Retrato");
                if(shader&&shader.isSupported){
                    material.shader=shader;
                    material.SetColor("_BaseColor",new Color(1,1,1,.1f));
                    material.SetTexture("_BaseMap",fabric);
                    return;
                }
                // Match the broad indirect response of the head only in the
                // skin square. All fabrics retain their original lit response.
                subsurface=new Texture2D(64,64,TextureFormat.RGBA32,false){name="Difusión "+who};
                var wrap=new Color32[64*64];
                for(int y=16;y<32;y++)
                for(int x=0;x<16;x++)
                    wrap[y*64+x]=colors[Skin];
                subsurface.SetPixels32(wrap);subsurface.Apply(false,true);
                material.EnableKeyword("_EMISSION");
                material.SetTexture("_EmissionMap",subsurface);
                material.SetColor("_EmissionColor",new Color(.14f,.132f,.13f,1));
            }
        }

        static BoneWeight Pair(int a,int b,float f)
        {
            if(f>.5f) return new BoneWeight{boneIndex0=b,boneIndex1=a,weight0=f,weight1=1-f};
            return new BoneWeight{boneIndex0=a,boneIndex1=b,weight0=1-f,weight1=f};
        }
        // Centrar la mezcla en el pivote de reposo y suavizar los dos
        // extremos para que la flexión no deje un quiebro en la tela.
        static BoneWeight Joint(int upper,float y,float pivot,float radius)
            =>Pair(upper+1,upper,SmoothStep(0,1,InverseLerp(pivot-radius,pivot+radius,y)));

        BoneWeight Binding(int bone,float y)
        {
            // Repartir la torsión desde la cintura hasta las costillas bajas.
            // En el traje, las solapas y la corbata son bandas largas.
            // Su extremo inferior debe seguir el mismo giro que la camisa.
            if(bone==0){
                float ribs=who==0 || who==3 ? 1.116f : 1.255f;
                return Pair(1,0,SmoothStep(0,1,InverseLerp(.935f,ribs,y)));
            }
            if(bone==2) return Pair(0,2,InverseLerp(1.43f,1.51f,y));
            if(bone==3||bone==9)
            {
                if(y>.807f) return Pair(bone,1,InverseLerp(.807f,.953f,y));
                return Joint(bone,y,.495f,.102f);
            }
            if(bone==6||bone==12)
            {
                if(y>1.392f) return Pair(bone,0,InverseLerp(1.392f,1.484f,y)*.62f);
                if(y<.897f) return Joint(bone+1,y,.831f,.045f);
                return Joint(bone,y,1.098f,.089f);
            }
            if(bone==8||bone==14) return Joint(bone-1,y,.831f,.045f);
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
            bool tailoredCloth=mat==Cloth||mat==Denim||mat==Knit;
            bool torso=bone==0 && mat==Cloth && profile.Length>10;
            bool arm=bone==6||bone==12;
            bool sleeve=arm && mat==Cloth;
            int k=pos.Count;
            float low=profile[0].y,high=profile[profile.Length-1].y;
            // Conservar los perfiles de las prendas y los pliegues del torso.
            if(torso)sides=40;
            else if(bone==2 && mat==Skin)sides=32;
            else if((bone==8||bone==14) && mat==Skin)sides=12;
            else if(tailoredCloth||mat==Skin||mat==Pack||mat==Shoe)sides+=8;
            int sub=profile.Length>=5?2:1;
            int last=(profile.Length-1)*sub;
            for(int row=0;row<=last;row++)
            {
                int index=row/sub;
                Cut c=profile[index];
                if(row%sub!=0)
                {
                    // Capped cubic midpoint. The width cannot overshoot either
                    // neighbouring cut, even at a folded cuff or trouser hem.
                    Cut a=profile[Max(0,index-1)],d=profile[Min(profile.Length-1,index+2)];
                    Cut b=profile[index+1];
                    float Mid(float m,float n,float p,float q)=>Clamp((9*(n+p)-m-q)/16,Min(n,p),Max(n,p));
                    c=R((c.y+b.y)*.5f,Mid(a.w,c.w,b.w,d.w),Mid(a.d,c.d,b.d,d.d),
                        Mid(a.z,c.z,b.z,d.z),Mid(a.x,c.x,b.x,d.x));
                }
                seams.Add((pos.Count,pos.Count+sides));
                for(int i=0;i<=sides;i++)
                {
                    float u=(float)i/sides, a=(u-.5f)*Tau, v=InverseLerp(low,high,c.y);
                    float dx=Sin(a),dz=Cos(a);
                    float folds=0,raise=0;
                    if(tailoredCloth)
                    {
                        float angle=a+(x<0?-.3f:.2f);
                        float tension=torso?(.46f+.47f*Abs(dx)):1;
                        float bend=torso?1.128f:sleeve?1.112f:.495f;
                        float ripple=Sin(5*angle+.7f*Sin(c.y*24))+.49f*Sin(9*angle+c.y*13);
                        float line=Sin((c.y-bend)*99+4*dx+2*Sin(3*angle));
                        float compression=Clamp01(1-Abs(c.y-bend)*8);
                        folds=tension*(.0036f*ripple+.0045f*line*compression);
                        if(torso){
                            // Loose fabric pulls towards the side seams. The
                            // chest panel and button line remain nearly flat.
                            float gather=InverseLerp(.16f,.74f,Abs(dx))*Clamp01(1-Abs(c.y-1.232f)/.211f);
                            float diag=Sin(65*c.y-11*Abs(dx)+.7f*Sin(3*a)+.4f*dx);
                            float pull=Sin(6*a+Sin(20*c.y)+.8f*Sin(a*3));
                            folds+=gather*(.0054f*diag+.0031f*pull);
                            folds+=.0032f*Sin(12*a+2.6f*c.y)*InverseLerp(.24f,.73f,Abs(dx));
                            if(who==13)folds*=.53f;
                        }
                        if(sleeve)folds+=.0035f*Sin(73*c.y+3.1f*Cos(a))*Clamp01(1-Abs(c.y-1.26f)/.162f);
                        if(who==2)folds+=.0017f*Sin(v*Tau*7);
                        raise=.0043f*Sin(angle*3+13*c.y)*tension;
                    }
                    if(arm && mat==Skin){
                        folds=.0014f*Sin(4*a+11*c.y)*Sin(v*PI);
                    }
                    if(bone==2&&mat==Skin){
                        float sternum=SmoothStep(0,1,InverseLerp(1.437f,1.548f,c.y));
                        float tendon=Clamp01(1-Abs(Abs(dx)-(.31f+.46f*sternum))/.24f);
                        float throat=Clamp01(1-Abs(c.y-1.496f)/.015f);
                        float throatSide=Clamp01(1-Abs(Abs(dx)-.31f)/.167f);
                        folds+=Max(0,dz)*(.0074f*tendon+.0047f*throat*Pow(Max(0,dz),6)
                            -.0027f*throatSide*Sin(PI*v));
                        raise+=.011f*Abs(dx)*Sin(PI*v);
                    }
                    float width=c.w;
                    if(arm && c.y>1.3f && dx*x<0)width*=1.09f;
                    if(arm && c.y>1.21f){
                        float cap=SmoothStep(0,1,InverseLerp(1.218f,1.45f,c.y));
                        raise-=cap*(.008f+.026f*Max(0,dx*Sign(x)));
                        width*=1-.081f*cap;
                    }
                    var point=P(x+c.x+(width+folds)*dx,c.y+raise,c.z+(c.d+folds)*dz);
                    if(torso){
                        float drop=InverseLerp(1.38f,1.45f,c.y)*InverseLerp(.081f,.192f,Abs(point.x));
                        point.y-=.016f*drop;
                        float pec=Clamp01(1-Abs(c.y-1.329f)/.079f)*Max(0,dz);
                        point.z+=.0038f*pec*Clamp01(1-Abs(Abs(point.x)-.073f)/.063f);
                    }
                    if(torso && who==13)point.z+=Max(0,dz)*.015f*Clamp01(1-Abs(c.y-1.304f)/.09f);
                    Vertex(bone,mat,point,u,v);
                }
                if(row>0) Link(k+(row-1)*(sides+1),sides);
            }
            // Independent caps avoid pulling the rim normals into a fan.
            for(int end=0;end<2;end++)
            {
                int origin=k+end*last*(sides+1),cap=pos.Count;
                for(int i=0;i<sides;i++)
                {
                    int j=origin+i;
                    pos.Add(pos[j]);uv.Add(uv[j]);weight.Add(weight[j]);
                }
                for(int i=1;i<sides-1;i++)
                    if(end==0)Tri(cap,cap+i+1,cap+i);else Tri(cap,cap+i,cap+i+1);
            }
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

        void Collar(bool tailored,bool shirt)
        {
            // The stand and attached leaves curve around the base of the
            // neck. An open front reveals the shirt placket or the clavicle.
            int tint=who==4?Ink:who==12?Accent:tailored?Shirt:shirt?Plain:Shade;
            bool open=shirt||tailored;
            int n=36,k=pos.Count;
            float cut=open?(tailored?.19f:.57f):0;
            for(int row=0;row<5;row++)
            {
                float t=.25f*row;
                for(int i=0;i<=n;i++)
                {
                    float u=(float)i/n, a=Lerp(cut,Tau-cut,u), z=Cos(a);
                    float front=Max(0,z);
                    float rise=open?.035f:.014f;
                    float y=1.471f-(open?.014f:.006f)*front*front+.007f*Max(-z,0)+rise*t;
                    float w=Lerp(.097f,.073f,t)+.003f*Sin(PI*t);
                    float d=Lerp(open?.095f:.088f,.073f,t)+.004f*Sin(PI*t);
                    Vertex(0,tint,P(w*Sin(a),y,d*z+.003f),u,t);
                }
                if(row>0)Link(k+(row-1)*(n+1),n);
            }
            if(!open)return;
            int back=who==4?Ink:tailored?Shirt:Light;
            foreach(float side in new[]{-1f,1f})
            {
                float s=side;
                Vector3 A(float x,float y,float z)=>P(x*s,y,z);
                int start=pos.Count;
                const int width=8;
                var lip=new Vector3[9];
                var edge=new Vector3[9];
                for(int row=0;row<=8;row++){
                    float v=row/8f;
                    var inner=Vector3.Lerp(A(.054f,1.389f,.151f),A(tailored?.011f:.031f,1.492f,.089f),v);
                    var outer=Vector3.Lerp(A(.109f,1.451f,.102f),A(.079f,1.501f,.008f),v);
                    for(int i=0;i<=width;i++){
                        float f=(float)i/width;
                        var point=Vector3.Lerp(inner,outer,f);
                        point.z+=.021f*Sin(f*PI)+.017f*Sin(v*PI);
                        point.x+=side*.009f*Sin(f*PI);
                        if(row==0)lip[i]=point;
                        if(i==0)edge[row]=point;
                        Vertex(0,back,point,s<0?1-f:f,v);
                    }
                    if(row==0)continue;
                    for(int i=0;i<width;i++){
                        int a=start+(row-1)*(width+1)+i,b=a+width+1;
                        if(s>0){Tri(a,a+1,b);Tri(b,a+1,b+1);}
                        else {Tri(a,b,a+1);Tri(b,b+1,a+1);}
                    }
                }
                Cord(0,tint,.00185f,lip);
                Cord(0,tint,.00185f,edge);
                if(who==4)Cord(0,White,.00123f,A(.057f,1.395f,.153f),A(.093f,1.431f,.139f),A(.109f,1.457f,.103f));
            }
        }
        void Torso()
        {
            bool tailored=who==0 || who==3;
            bool shirt=who==1 || who==4 || who==11 || who==16;
            bool sweatshirt=who==6 || who==9 || who==10 || who==15;
            bool coat=who==2;
            float hem=tailored?.852f:coat?.863f:sweatshirt?.926f:.94f;
            float waist=(who==13?.154f:.177f)*shape;
            float chest=.203f*shape;
            // A sequence of cross-sections describes the fitted waist, loose
            // material, belly, upper chest and sloping line of the shoulders.
            Form(0,Cloth,0,20,
                R(hem,.202f*shape,.148f,-.004f),R(hem+.019f,.205f*shape,.151f,-.004f),
                R(.976f,.195f*shape,.137f,.003f),R(.999f,.191f*shape,.135f,.002f),
                R(1.025f,.183f*shape,.127f,.004f),R(1.052f,.189f*shape,.132f,.002f),
                R(1.097f,waist,.126f,.003f),R(1.133f,waist+.008f,.129f,.002f),
                R(1.165f,waist+.005f,.126f,.001f),R(1.235f,chest*.94f,.135f,.003f),
                R(1.311f,chest,.137f,.002f),R(1.349f,chest,.132f,-.003f),
                R(1.406f,chest*1.04f,.114f,-.006f),R(1.439f,chest*.91f,.097f,-.005f),
                R(1.462f,chest*.646f,.082f,-.003f),R(1.477f,.078f,.070f,-.001f));
            // Hide the base of the neck under the cloth even when the head turns.
            // The shirt placket above supplies the visible skin on open collars.
            // The broad root meets the trapezius behind the collar. The
            // silhouette narrows, then curves forward into the underside of
            // the jaw, independently of the shape of the shirt opening.
            float size=who==13||who==11?.912f:who==2||who==15?1.048f:1;
            Form(2,Skin,0,40,R(1.436f,.088f,.061f,-.004f),
                R(1.457f,.082f*size,.064f,-.003f),R(1.469f,.074f*size,.069f,.002f),
                R(1.48f,.065f*size,.068f,.002f),R(1.493f,.057f*size,.065f,.003f),
                R(1.504f,.054f*size,.064f,.004f),R(1.516f,.056f*size,.066f,.007f),
                R(1.531f,.062f*size,.068f,.013f),R(1.546f,.065f*size,.069f,.018f),
                R(1.566f,.063f*size,.063f,.014f),R(1.58f,.064f,.060f,.011f));
            if(tailored||shirt)Collar(tailored,shirt);
            else if(!coat && who!=6)
                Form(0,who==12?Accent:who==13?Plain:Shade,0,24,
                    R(1.461f,chest*.68f,.087f,-.001f),R(1.467f,chest*.613f,.085f),
                    R(1.48f,.083f,.076f),R(1.482f,.075f,.072f));
            if(sweatshirt)
                Form(0,Shade,0,14,R(hem-.016f,.169f,.118f),R(hem+.007f,.185f,.133f),R(hem+.027f,.186f,.129f));
            if(tailored || shirt)
            {
                int lining=who==3?Accent:tailored?Shirt:Skin;
                float low=tailored?1.106f:who==11?1.312f:1.361f;
                // A single curved panel across the sternum. Every vertex
                // follows the same spine weights, including the neck seam.
                int first=pos.Count;
                const int rows=16,cols=12;
                for(int row=0;row<=rows;row++){
                    float t=(float)row/rows;
                    float y=Lerp(low,1.497f,t);
                    float depth=y<1.346f?.144f:
                        y<1.417f?Lerp(.144f,.122f,(y-1.346f)/.071f):
                        y<1.473f?Lerp(.122f,.089f,(y-1.417f)/.056f):
                        Lerp(.089f,.061f,(y-1.473f)/.024f);
                    float width=tailored?Lerp(.013f,.059f,InverseLerp(low,1.35f,y)):
                        Lerp(.004f,.041f,InverseLerp(low,1.42f,y));
                    if(y>1.43f)width=Lerp(width,.035f,(y-1.43f)/.067f);
                    for(int j=0;j<=cols;j++){
                        float f=(float)j/cols,u=2*f-1;
                        float offset=0;
                        if(!tailored){
                            float lift=InverseLerp(1.395f,1.454f,y);
                            float clavicle=Clamp01(1-Abs(y-1.415f-.017f*Abs(u))/.013f);
                            float tendon=Clamp01(1-Abs(Abs(u)-(.21f+.53f*lift))/.26f);
                            offset=lift*(.0054f*tendon-.0031f*(1-u*u))+.0036f*clavicle;
                            offset+=.0012f*Sin(PI*u)*lift;
                            // Round and bury the upper edge into the neck.
                            offset-=.011f*SmoothStep(0,1,InverseLerp(1.474f,1.497f,y));
                        }
                        Vertex(tailored?0:2,lining,P(width*u,y,depth-.006f*u*u+offset),f,t);
                    }
                    if(row>0)Link(first+(row-1)*(cols+1),cols);
                }
                for(int s=-1;s<=1;s+=2)
                {
                    float x=s*.127f;
                    if(tailored)
                    {
                        Band(0,Light,P(s*.008f,1.096f,.151f),P(s*.153f,1.316f,.116f),
                            P(s*.087f,1.376f,.141f),P(s*.053f,1.371f,.15f));
                        Band(0,Light,P(s*.056f,1.371f,.148f),P(s*.139f,1.357f,.122f),
                            P(s*.099f,1.456f,.081f),P(s*.074f,1.451f,.082f));
                        Band(0,Shade,P(x-.047f,.999f,.117f),P(x+.047f,1.013f,.114f),
                            P(x+.047f,1.026f,.115f),P(x-.047f,1.013f,.117f));
                    }
                    if(shirt)Cord(0,who==4?Ink:Shade,.002f,P(s*.004f,low,.147f),
                        P(s*.048f,1.419f,.118f),P(s*.043f,1.47f,.094f));
                    if(tailored)Cord(0,Shade,.0018f,P(s*.008f,1.096f,.152f),
                        P(s*.059f,1.37f,.149f),P(s*.079f,1.448f,.093f));
                }
                if(who==3)
                {
                    Form(0,Ink,0,10,R(1.416f,.01f,.011f,.14f),R(1.445f,.022f,.016f,.123f),R(1.474f,.023f,.015f,.093f));
                    Band(0,Ink,P(-.013f,1.111f,.153f),P(.013f,1.111f,.153f),
                        P(.017f,1.352f,.156f),P(-.017f,1.352f,.156f));
                    Band(0,Ink,P(-.017f,1.352f,.156f),P(.017f,1.352f,.156f),
                        P(.01f,1.416f,.144f),P(-.01f,1.416f,.144f));
                }
                if(who==0)
                {
                    Band(0,Accent,P(-.012f,1.117f,.154f),P(.012f,1.117f,.154f),
                        P(.022f,1.368f,.151f),P(-.022f,1.368f,.151f));
                    Band(0,Accent,P(-.022f,1.368f,.152f),P(.022f,1.368f,.152f),
                        P(.014f,1.431f,.129f),P(-.014f,1.431f,.129f));
                    Form(0,Accent,0,6,R(1.416f,.012f,.01f,.134f),R(1.45f,.024f,.018f,.116f),R(1.474f,.025f,.015f,.094f));
                    Band(0,Shirt,P(-.139f,1.28f,.112f),P(-.081f,1.289f,.144f),
                        P(-.098f,1.311f,.141f),P(-.121f,1.305f,.123f));
                }
                for(float y=.998f; y < low-.02f; y+=.081f)
                {
                    float z=y>1.187f?.147f:y<1.04f?.141f:.136f;
                    Form(0,tailored?Ink:who==4?White:Brass,.001f,8,R(y,.004f,.003f,z),
                        R(y+.005f,.006f,.004f,z),R(y+.01f,.003f,.002f,z));
                }
                if(shirt)
                {
                    Cord(0,who==4?Ink:Shade,.002f,P(.008f,.976f,.142f),P(.008f,1.16f,.135f),P(.008f,low,.144f));
                    if(who==4){
                        Form(0,Ink,-.096f,10,R(1.26f,.006f,.006f,.132f),R(1.288f,.017f,.008f,.132f),
                            R(1.298f,.013f,.007f,.132f));
                        Cord(0,White,.0016f,P(-.106f,1.282f,.141f),P(-.096f,1.291f,.141f),P(-.086f,1.282f,.141f));
                    }else Band(0,Plain,P(-.129f,1.229f,.106f),P(-.061f,1.222f,.135f),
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
                Form(1,Denim,0,16,R(.802f,.103f,.072f,-.019f),R(.845f,.174f,.118f,-.021f),
                    R(.888f,.195f,.135f,-.014f),R(.95f,.184f,.12f),R(.991f,.156f,.112f));
                Form(1,Strap,0,16,R(.923f,.176f,.118f),R(.955f,.174f,.115f));
            }
            int cloth=who==12 && s==1?Cloth:Denim;
            // Gemelo posterior, rótula adelantada y muslo más ancho por
            // fuera. La entrepierna conserva holgura al cruzar el apoyo.
            float thigh=.097f+.045f*(shape-1);
            Form(k,cloth,x,12,R(.084f,.062f,.069f),R(.106f,.068f,.073f,.003f),
                R(.139f,.061f,.067f,-.002f),R(.162f,.068f,.072f,-.001f),R(.186f,.063f,.071f,.002f),
                R(.281f,.073f,.085f,-.012f),R(.354f,.078f,.093f,-.017f,-s*.003f),
                R(.427f,.069f,.078f,-.006f),R(.463f,.074f,.081f,.004f),
                R(.477f,.069f,.075f,.005f),R(.511f,.073f,.084f,.01f),
                R(.563f,.078f,.091f,.008f),R(.675f,thigh-.005f,.105f,.008f,s*.003f),
                R(.763f,thigh,.116f,.001f,s*.005f),R(.844f,thigh+.004f,.126f,-.01f,s*.004f),
                R(.917f,.092f,.111f,-.009f));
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
            if(who==13)
            {
                // Sleeveless jersey. Keep wrist, elbow and deltoid continuous.
                Form(k,Skin,x,14,R(.834f,.027f,.033f),R(.89f,.032f,.037f),
                    R(.963f,.042f,.045f,.004f),R(1.025f,.048f,.053f,.006f),
                    R(1.087f,.042f,.048f,-.006f),R(1.142f,.046f,.054f,-.002f),
                    R(1.207f,.054f,.062f,.001f),R(1.294f,.056f,.066f),
                    R(1.369f,.065f,.073f,-.004f,-s*.005f),R(1.418f,.067f,.068f,-.004f,-s*.011f),
                    R(1.446f,.046f,.05f,-.004f,-s*.018f),R(1.453f,.018f,.025f,-.004f,-s*.025f));
            }
            else if(tee||rolled)
            {
                float cuff=tee?1.209f:1.036f;
                Form(k,Skin,x,10,R(.834f,.029f,.036f),R(.883f,.034f,.039f),R(.956f,.045f,.05f,.004f),
                    R(1.023f,.054f,.06f,.006f,s*.003f),R(1.099f,.047f,.053f,-.006f),
                    R(1.17f,.058f,.067f,.002f),R(1.257f,.062f,.072f));
                Form(k,color,x,12,R(cuff,.069f,.08f),R(cuff+.027f,.075f,.084f),R(1.303f,.076f,.09f),
                    R(1.392f,.082f,.094f),R(1.429f,.075f,.081f,-.002f,-s*.01f),
                    R(1.454f,.047f,.054f,-.005f,-s*.023f),R(1.461f,.022f,.028f,-.005f,-s*.035f));
                Form(k,who==12?Accent:Shade,x,10,R(cuff-.003f,.071f,.082f),R(cuff+(tee?.01f:.045f),.077f,.087f));
                if(rolled)
                    Form(k,Light,x,10,R(1.074f,.081f,.092f),R(1.104f,.081f,.092f));
            }
            else
            {
                Form(k,color,x,12,R(.873f,.045f,.058f),R(.91f,.053f,.063f),
                    R(.94f,.048f,.058f),R(.97f,.056f,.062f),
                    R(1.019f,.064f,.071f),R(1.069f,.066f,.075f,.005f),
                    R(1.095f,.059f,.069f,-.003f),R(1.123f,.066f,.072f,-.007f),
                    R(1.143f,.063f,.068f,-.007f),R(1.17f,.07f,.079f),
                    R(1.261f,.074f,.087f),R(1.372f,.083f,.099f,-.002f),
                    R(1.427f,.079f,.088f,-.004f,-s*.007f),R(1.453f,.055f,.065f,-.005f,-s*.02f),
                    R(1.461f,.026f,.03f,-.005f,-s*.03f));
                Form(k,who==0||who==3||who==16?Shirt:Shade,x,10,
                    R(.837f,.04f,.049f),R(.864f,.042f,.052f),R(.89f,.045f,.053f));
            }
            if(s<0 && (tee||rolled))
            {
                Form(k,Strap,x,10,R(.867f,.036f,.042f),R(.89f,.039f,.046f));
                Form(k,Brass,x-.036f,8,R(.861f,.005f,.012f),R(.877f,.01f,.019f),R(.895f,.005f,.013f));
            }
            // Palm thickness, four knuckles, individual curled fingers and thumb.
            Form(k+2,Skin,x,10,R(.755f,.02f,.037f),R(.778f,.028f,.046f),R(.802f,.029f,.045f),
                               R(.831f,.027f,.036f),R(.865f,.028f,.035f));
            int index=s<0?0:1;
            fingerFrom[index]=pos.Count;
            for(int j=0;j<4;j++)
            {
                float z=-.029f+j*.019f;
                float length=j==0?.052f:j==1?.065f:j==2?.073f:.069f;
                Cord(k+2,Skin,.0102f,P(x,.773f,z),P(x-.003f*s,.744f,z),P(x-.017f*s,.77f-length*.79f,z),
                    P(x-.032f*s,.771f-length,z+.003f));
            }
            Cord(k+2,Skin,.013f,P(x-.009f*s,.816f,.022f),P(x-.023f*s,.789f,.039f),
                P(x-.032f*s,.763f,.049f),P(x-.041f*s,.743f,.042f));
            fingerTo[index]=pos.Count;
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
                float x=j*.138f*shape;
                var path=new[]{ P(j*.163f,1.02f,-.171f),P(j*.179f,1.092f,.048f),
                    P(x,1.20f,.1f),P(x*.875f,1.343f,.119f),P(x*.929f,1.43f,.092f),
                    P(x,1.465f,.008f),P(x,1.443f,-.086f),P(x*.905f,1.344f,-.176f)};
                for(int i=0;i<path.Length;i++){
                    if(i>=2 && i<=4)path[i]+=Vector3.forward*.014f;
                    if(i==5)path[i]+=Vector3.down*.004f;
                }
                var smooth=new Vector3[(path.Length-1)*3+1];
                for(int m=0;m<smooth.Length-1;m++){
                    int i=m/3;
                    float t=(m%3)/3f;
                    var a=path[Max(0,i-1)];var b=path[i];
                    var c=path[i+1];var d=path[Min(path.Length-1,i+2)];
                    smooth[m]=.5f*((2*b)+(c-a)*t+(2*a-5*b+4*c-d)*t*t+(3*b-a-3*c+d)*t*t*t);
                }
                smooth[smooth.Length-1]=path[path.Length-1];
                path=smooth;
                var border=new Vector3[path.Length];
                foreach(float d in new[]{-1f,1f}){
                    for(int i=0;i<path.Length;i++)border[i]=path[i]+Vector3.right*(.02f*d);
                    Cord(0,Strap,.0045f,border);
                }
                for(int i=1;i<path.Length;i++){
                    var delta=Vector3.right*.022f;
                    Band(0,Strap,path[i-1]-delta,path[i-1]+delta,path[i]+delta,path[i]-delta);
                }
                // Una puntada plana sobre el tirante en vez de un tubo cerrado.
                var halfThread=Vector3.right*.00063f;
                for(int b=-1;b<=1;b+=2)for(int i=7;i<=16;i++){
                    var a=path[i-1]+Vector3.right*(.015f*b);
                    var v=path[i]-path[i-1];
                    var outwards=Vector3.Cross(Vector3.right,v).normalized*.00165f;
                    for(int t=0;t<3;t++){
                        var start=a+outwards+v*(t/3f);
                        var end=start+v*.193f;
                        int first=pos.Count;
                        Vertex(0,Pack,start-halfThread,0,0);
                        Vertex(0,Pack,start+halfThread,1,0);
                        Vertex(0,Pack,end-halfThread,0,1);
                        Vertex(0,Pack,end+halfThread,1,1);
                        Link(first,1);
                    }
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
