using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace TT
{
    // One vertex-coloured mesh per occupied street cell. All front elevations
    // are measured from the foot of the corresponding existing aperture.
    internal sealed partial class FacadeRelief
    {
        readonly List<Vector3> pos=new List<Vector3>(), normal=new List<Vector3>();
        readonly List<Color32> colour=new List<Color32>();
        readonly List<Vector2> uv=new List<Vector2>();
        readonly List<int> index=new List<int>();
        const int Chalk=0xE2D6BA, Stone=0xC6B799, Shade=0x766650, Dark=0x24242A, Iron=0x33363D,
                  Brass=0xBE9456, Walnut=0x74432B, Glass=0x607A82, Pine=0x25564B, Ivory=0xFFF2D6;
        const byte Wood=1, Zinc=2, Pane=3, Warm=4, Cloth=5, Tile=6, Slat=7, Marble=8, Metal=9, Light=10, Shop=11;
        static readonly int[] Timber={0x57392D,Pine,0x935335,0x30414D};
        static readonly int[] Stripes={0x953D39,0x275E57,0x245171,0x854227};
        static readonly int[] Terracotta={0xAC5A37,0x924930,0xB36343,0xBD7051};
        static readonly int[] Geranium={0xD43643,0xB02351,0xEB654B,Ivory};
        static readonly Vector3 U=Vector3.up;
        Vector3 o,r,f;
        float w,h;
        int id,seed,hingeSide;
        internal Mesh Build(List<IbiFacades.Opening> openings)
        {
            pos.Clear();normal.Clear();colour.Clear();uv.Clear();index.Clear();
            foreach(var element in openings)
            {
                o=element.centre;r=element.axis;f=Vector3.Cross(U,r);
                w=element.width;h=element.height;id=element.id;
                seed=(Mathf.RoundToInt(o.x*29+o.z*47+o.y*113)*7919)&0x7fffffff;
                SetStreet();
                if(id<80 || id>=92 && id<100)Threshold(element);
                if(id>=112) Roof();
                else if(id>=104)Services(element.cornice);
                else if(id>=100 || id>=80 && id<88) Window();
                else if(id>=96) Display(element.adjoining);
                else if(id>=92)
                {
                    // La Palla has three broad bays all facing the square.
                    // Give these artistic shopfronts instead of loading doors.
                    int special=IbiGrade.SquareShop(o);
                    if(special>=0) Display(false,special);
                    else Garage();
                }
                else if(id>=88){hingeSide=element.leftHinge?-1:1;Shutter();}
                else Door();
            }
            var mesh=new Mesh{name="Voladizos y carpintería"};
            if(pos.Count>=65535)mesh.indexFormat=IndexFormat.UInt32;
            mesh.SetVertices(pos);mesh.SetNormals(normal);mesh.SetColors(colour);mesh.SetUVs(0,uv);
            mesh.SetTriangles(index,0);mesh.UploadMeshData(true);
            return mesh;
        }
        Vector3 P(float x,float y,float z)=>o+r*x+U*y+f*z;
        void Quad(int rgb,Vector3 a,Vector3 b,Vector3 c,Vector3 d,byte kind=0)
        {
            int k=pos.Count;
            var n=Vector3.Cross(b-a,c-a).normalized;
            var col=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,kind);
            pos.Add(a);pos.Add(b);pos.Add(c);pos.Add(d);
            for(int i=0;i<4;i++){normal.Add(n);colour.Add(col);}
            uv.Add(Vector2.zero);uv.Add(Vector2.up);uv.Add(Vector2.one);uv.Add(Vector2.right);
            index.Add(k);index.Add(k+1);index.Add(k+2);index.Add(k);index.Add(k+2);index.Add(k+3);
        }
        void Face(int col,float x,float y,float z,float b,float a,byte type=0)
        {
            float l=x-b*.5f,t=x+b*.5f;
            Quad(col,P(l,y,z),P(l,y+a,z),P(t,y+a,z),P(t,y,z),type);
        }
        // Open-backed for all fittings flush against a wall.
        void Box(int col,float x,float y,float z,float b,float a,float depth,byte kind=0)
        {
            float l=x-b*.5f,t=x+b*.5f;
            var A=P(l,y,z);var B=A+U*a;var C=P(t,y+a,z);var D=C-U*a;
            var e=f*depth;
            Quad(col,A,B,C,D,kind);
            Quad(col,D,C,C-e,D-e,kind);Quad(col,A-e,B-e,B,A,kind);
            Quad(col,B,B-e,C-e,C,kind);Quad(col,A-e,A,D,D-e,kind);
        }
        void Stroke(int col,float x1,float y1,float x2,float y2,float z,float thick,byte kind=0)
        {
            Vector3 a=P(x1,y1,z),b=P(x2,y2,z),v=Vector3.Cross(b-a,f).normalized*(thick*.5f);
            Quad(col,a+v,b+v,b-v,a-v,kind);
        }
        void Frame(int col,float width,float height,float t,float z,float back,byte type=0)
        {
            for(int s=-1;s<=1;s+=2)
                Box(col,s*(width-t)*.5f,0,z,t,height-t,z-back,type);
            Box(col,0,height-t,z,width,t,z-back,type);
        }
        // Position has already been solved on the full opening, including
        // the awning. Only the steps project downhill from the level sill.
        void Threshold(IbiFacades.Opening opening)
        {
            float rise=opening.foot;
            if(opening.clearance<h+.23f)
            {
                // Very low workshops set into a hillside: back the raised head
                // with a shallow parapet. The rest of the roof is untouched.
                Box(Stone,0,.03f,-.006f,w+.268f,h+.181f,.784f,Marble);
                Box(Shade,0,h+.179f,.022f,w+.351f,.09f,.824f,Marble);
            }
            if(rise<.032f)return;
            Box(Shade,0,-rise-.08f,.106f,w+.18f,rise+.079f,.169f,Marble);
            int n=Mathf.Clamp(Mathf.CeilToInt(rise/.173f),1,5);
            float step=rise/n;
            for(int i=1;i<=n;i++)
            {
                float d=.18f+i*.119f;
                Box(Stone,0,-step*i,d,w+.135f,step-.005f,d-.094f,Marble);
                Box(Chalk,0,-step*(i-1)-.034f,d+.019f,w+.16f,.031f,.09f,Marble);
            }
        }
        // Six/eight-sided metal pipes using a stable basis across elbows.
        void Pipe(int paint,Vector3 a,Vector3 b,float radius,int steps=8)
        {
            Vector3 axis=(b-a).normalized;
            Vector3 side=Mathf.Abs(Vector3.Dot(axis,r))>.96f?U:r;
            Vector3 front=Vector3.Cross(axis,side).normalized;
            side=Vector3.Cross(front,axis);
            Vector3 prev=side*radius;
            for(int i=1;i<=steps;i++)
            {
                float angle=i*(2*Mathf.PI/steps);
                Vector3 next=radius*(side*Mathf.Cos(angle)+front*Mathf.Sin(angle));
                Quad(paint,a+next,b+next,b+prev,a+prev,Zinc);
                prev=next;
            }
        }
        void Services(float cornice)
        {
            float b=w*.5f;
            float left=Mathf.Clamp(Town.Ground(P(-b+.11f,0,.4f))-o.y,-1.46f,1.46f);
            float right=Mathf.Clamp(Town.Ground(P(b-.11f,0,.4f))-o.y,-1.46f,1.46f);
            // Set the cap on a level course. The bottom course follows the
            // outside pavement, including on the steeper streets in La Vila.
            float y0=Mathf.Min(-.08f,Mathf.Min(left,right)-.33f);
            int stone=id==104?0xB9AA98:id==105?0xA49379:0x9C9390;
            if(id!=107)
            {
                Face(stone,0,y0,.019f,w,h-y0,12);
                Box(Stone,0,h-.065f,.026f,w,.059f,.041f,Marble);
                Face(Shade,0,h-.086f,.022f,w,.022f);
            }
            if(cornice<2.8f || w<2.16f || w>43)return;
            int metal=seed%3==0?0x766456:seed%3==1?0x7E827F:0x656467;
            float eave=cornice-.164f;
            Cornice(eave);
            if(seed%4!=3)
            {
                Pipe(metal,P(-b,eave,.189f),P(b,eave,.189f),.078f);
                Box(0x989893,0,eave+.053f,.265f,w,.021f,.043f,Zinc);
                for(float x=-b+.41f;x<b;x+=1.36f)
                    Box(0x4C4644,x,eave-.074f,.271f,.032f,.133f,.22f,Zinc);
            }
            if(w>3.1f && seed%4!=3)
            {
                float x=b-.122f,low=right-.18f;
                float mid=Mathf.Min(eave-.57f,low+1.23f);
                Pipe(0x48474A,P(x,low,.114f),P(x,mid,.114f),.084f);
                Pipe(metal,P(x,mid-.01f,.114f),P(x,eave-.345f,.114f),.059f);
                Pipe(metal,P(x,eave-.36f,.114f),P(x,eave-.097f,.188f),.059f);
                Pipe(metal,P(x,eave-.13f,.188f),P(x,eave,.188f),.088f);
                Pipe(0x70685E,P(x,mid-.057f,.114f),P(x,mid+.039f,.114f),.098f);
                for(float y=mid+.55f;y<eave-.33f;y+=2.82f)
                {
                    Pipe(0x3F403F,P(x,y,.114f),P(x,y+.037f,.114f),.068f);
                    Box(Dark,x,y,.088f,.155f,.03f,.118f,Zinc);
                }
            }
            if(cornice<3.19f || w<3.45f || seed%5==1)return;
            int floors=Mathf.Clamp(Mathf.RoundToInt(cornice/3.08f),1,10);
            float sill=floors==1?cornice:Mathf.Min(cornice/floors+.22f,3.54f);
            float level=Mathf.Max(2.985f+Mathf.Max(left,right),sill-.153f);
            if(level>eave-.08f)return;
            int spans=Mathf.Clamp(Mathf.RoundToInt(w/5),1,8);
            float x0=-b,span=w/spans;
            for(int j=0;j<spans;j++)
            {
                float drop=.083f+(seed%7)*.019f;
                for(int i=0;i<6;i++)
                {
                    float t=i/6f,t2=(i+1)/6f;
                    float a=x0+span*t-.006f,c=x0+span*t2+.006f;
                    float ya=level-4*drop*t*(1-t),yb=level-4*drop*t2*(1-t2);
                    Stroke(Iron,a,ya,c,yb,.144f,.025f);
                    Stroke(Dark,a,ya*.78f+level*.22f+.042f,c,yb*.78f+level*.22f+.042f,.152f,.016f);
                }
                Box(Iron,x0+.032f,level-.029f,.161f,.063f,.134f,.176f,Zinc);
                x0+=span;
            }
            if(w>4.7f && seed%3!=2)
            {
                float x=-b+.217f;
                Box(0x777066,x,level-.272f,.164f,.284f,.258f,.18f,Zinc);
                Box(0xA19888,x,level-.249f,.181f,.251f,.205f,.04f,Zinc);
                Face(Dark,x,level-.149f,.185f,.052f,.015f);
                for(int i=0;i<3;i++)
                    Face(Iron,x-.055f+i*.055f,level-.37f,.106f,.021f,.107f);
                Stroke(Iron,x-.054f,level-.37f,x+.057f,level-.37f,.108f,.026f);
                Pipe(0x72685F,P(x,level-.27f,.071f),P(x,eave-.11f,.071f),.018f,5);
            }
        }
        void HangingShade(float drop,int hue)
        {
            // Striped fabric sunshade. Triangular metal
            // stays support the projecting bottom rail on both sides.
            float q=w*.5f+.056f;
            Vector3 a=P(-q,h-drop,.439f),b=P(-q,h+.067f,.071f),
                    c=P(q,h+.067f,.071f),d=P(q,h-drop,.439f);
            Quad(hue,a,b,c,d,13);Quad(hue,d,c,b,a,13);
            Box(hue,0,h-drop-.106f,.451f,q*2,.115f,.026f,13);
            Box(Stone,0,h+.04f,.131f,q*2+.082f,.107f,.19f,Marble);
            Pipe(0x675E58,a,d,.016f,6);
            for(int s=-1;s<=1;s+=2)
            {
                Pipe(0x56514F,P(s*q,h-drop-.198f,.045f),P(s*q,h-drop,.439f),.015f,6);
                Box(Iron,s*q,h-drop-.24f,.078f,.044f,.112f,.118f);
            }
        }
        void PortalLamp(float x,float y)
        {
            Box(Iron,x,y,.021f,.112f,.291f,.073f,Zinc);
            Box(Iron,x,y+.194f,.287f,.043f,.044f,.287f,Zinc);
            Box(Iron,x,y+.094f,.256f,.039f,.1f,.041f,Zinc);
            Box(Iron,x,y+.035f,.319f,.195f,.076f,.19f,Zinc);
            Box(0xFFDE9F,x,y-.176f,.29f,.138f,.211f,.131f,14);
            Box(Iron,x,y-.219f,.315f,.166f,.046f,.16f,Zinc);
            for(int s=-1;s<=1;s+=2)
                Box(Iron,x+s*.069f,y-.183f,.302f,.014f,.219f,.021f,Zinc);
        }
        void Window()
        {
            bool ground=id>=100,tall=h>1.91f && !ground,warm=(id>=85 && id<88) || (ground && seed%4==0);
            int casing=ground?Timber[id%4]:Frames[house];
            float b=w*.5f;
            // Keep the frame consistent across a street elevation, but vary
            // the room behind the glass independently for every aperture.
            int paneKey=(seed^(seed>>8))&255;
            Face(0x201E20,0,0,.008f,w,h);
            Face(paneKey,0,.055f,.012f,w-.11f,h-.11f,warm?Warm:Pane);
            Frame(casing,w,h,.067f,.069f,.005f,Wood);
            float divider=house==4 && !ground?w*.14f:0;
            Box(casing,divider,.06f,.053f,.059f,h-.123f,.035f,Wood);
            Face(0x302E2B,divider+.032f,.066f,.041f,.011f,h-.133f);
            if(ground || tall || (house&1)!=0)
            {
                float rail=h*(house==7?.54f:tall?.75f:.69f);
                Face(casing,0,rail,.044f,w-.12f,.044f,Wood);
                if(!ground && (house==7 || tall))
                    Face(casing,0,rail*.49f,.043f,w-.12f,.037f,Wood);
            }
            Box(casing,0,0,.067f,w,.068f,.067f,Wood);
            if(!tall)Box(Stone,0,-.077f,.137f,w+.2f,.077f,.19f,Marble);
            if(!ground)Lintel(b);
            bool reed=!ground && !tall && historic && seed%8==4;
            if(reed)CaneBlind();
            else if(!tall && (ground?id!=100 && seed%4!=0:seed%9<6))
            {
                float amount=seed%9==2?.743f:.061f+.045f*((seed>>3)%10);
                float drop=h*amount;
                Face(Blinds[house],0,h-drop,.079f,w-.08f,drop,Slat);
                Box(Shade,0,h-drop,.093f,w-.06f,.031f,.025f);
            }
            if(ground)
            {
                bool closed=seed%10==0 || id==103 && seed%2==0;
                bool grille=!closed && (id==100 ? seed%3==0 : id!=101 || seed%5==1);
                int paint=id==100?0x476354:id==102?0x845037:0xBAB2A2;
                if(closed)
                {
                    Box(paint,0,.029f,.105f,w-.06f,h-.047f,.052f,Wood);
                    for(int s=-1;s<=1;s+=2)
                    {
                        Face(paint,s*(b*.5f-.008f),.097f,.116f,b-.118f,h-.181f,Slat);
                        Box(paint,s*(b*.5f-.008f),h*.377f,.127f,b-.085f,.072f,.033f,Wood);
                    }
                    Face(Shade,0,.056f,.124f,.016f,h-.089f);
                    Box(Iron,.06f,h*.43f,.154f,.038f,.151f,.041f,Zinc);
                }
                else if(grille)
                {
                    int n=Mathf.Max(4,Mathf.RoundToInt(w/(id==102?.186f:.144f)));
                    for(int i=0;i<=n;i++)
                    {
                        float x=(w-.08f)*(i/(float)n-.5f);
                        Box(Iron,x,.02f,.128f,.021f,h-.04f,.021f,Zinc);
                        Face(Dark,x,h*.43f,.133f,.045f,.059f);
                        if(id==102 && i<n)
                        {
                            float mid=x+(w-.08f)/n*.5f;
                            float cy=h*.46f;
                            for(int s=-1;s<=1;s+=2)
                            {
                                Stroke(Iron,x,cy,mid,cy+s*.171f,.145f,.017f);
                                Stroke(Iron,mid,cy+s*.171f,mid*2-x,cy,.145f,.017f);
                            }
                        }
                    }
                    for(int j=0;j<3;j++)
                        Box(Iron,0,.12f+j*(h-.26f)*.5f,.142f,w,.034f,.046f,Zinc);
                }
                else
                {
                    for(int s=-1;s<=1;s+=2)
                        Face(casing,s*b*.5f,.064f,.043f,.029f,h*.61f,Wood);
                    Face(casing,0,h*.32f,.048f,w-.11f,.03f,Wood);
                    Box(Stone,0,h+.014f,.143f,w+.177f,.112f,.193f,Marble);
                    Box(Chalk,0,h+.123f,.177f,w+.232f,.038f,.228f,Marble);
                    if(seed%3!=0 || id==100)
                    {
                        Box(Shade,0,-.077f,.361f,w-.18f,.085f,.34f,Marble);
                        Planter(.27f,0,.33f);
                        if(seed%5<3) Planter(-.43f,0,.33f);
                    }
                }
                if(!closed && id==100 && seed%3!=0 && h>1.735f)
                    HangingShade(.288f,0x346159);
            }
            else if(tall)Balcony(true);
            else
            {
                bool cage=historic && (house==3 || (seed>>4)%6==2);
                if(!reed && h>1.3f && (seed>>5)%11==3)
                    HangingShade(h*.42f,Stripes[(seed>>9)%4]);
                if(cage)Balcony(false);
                else if(seed%8==0)
                {
                    Box(Stone,0,-.077f,.284f,.84f,.077f,.285f,Marble);
                    Planter(0,0,.29f);
                }
            }
        }
        void Planter(float x,float y,float z)
        {
            // Tapered clay trough, lip and a shadowed layer of potting soil.
            int clay=Terracotta[seed%4];
            var a=P(x-.296f,y,z-.024f);var b=P(x-.334f,y+.137f,z);
            var c=P(x+.334f,y+.137f,z);var d=P(x+.296f,y,z-.024f);
            Quad(clay,a,b,c,d,8);
            Vector3 depth=f*.179f;
            Quad(clay,a-depth,b-depth,b,a,8);
            Quad(clay,d,c,c-depth,d-depth,8);
            Box(0xB9714B,x,y+.132f,z+.014f,.706f,.047f,.218f,8);
            Box(0x392F24,x,y+.168f,z-.008f,.65f,.015f,.165f);
            // Individual folded leaves at varied depth, including trailing
            // stems over the lip. Each flower head is a cluster of petals.
            int hue=Geranium[(seed>>4)%4];
            int petals=hue==Ivory?0xE2CDA2:hue==0xB02351?0xE05C72:0xEF8C78;
#if UNITY_WEBGL && !UNITY_EDITOR
            const int count=14;
#else
            const int count=21;
#endif
            for(int i=0;i<count;i++)
            {
                float t=(i+.5f)/count;
                float angle=i*2.39996f+seed%9,cs=Mathf.Cos(angle),sn=Mathf.Sin(angle);
                float at=x-.312f+t*.624f;
                bool trail=i%5==1;
                float px=at+.096f*cs,py=y+(trail?.05f:.314f)+.071f*sn;
                float pz=z+(trail?.074f:-.035f+.099f*cs);
                int green=i%3==0?0x4C663C:i%3==1?0x687D43:0x354E37;
                var root=P(at,y+.178f,trail?z+.021f:z-.086f);
                var tip=P(px,py,pz);var mid=(root+tip)*.5f+U*.026f;
                var side=r*(.036f+.013f*cs)+f*(.041f*sn)-U*(.036f*cs);
                Quad(green,root,mid-side,tip,mid+side);
                Quad(green,root,mid+side,tip,mid-side);
                if(i%3!=0 || trail)continue;
                float rise=.047f+.023f*cs;
                Stroke(0x485C39,at,y+.181f,px,py+rise,z-.033f,.009f);
                float face=z+.024f+.035f*sn;
                Stroke(hue,px-.036f,py+rise-.013f,px+.022f,py+rise+.017f,face,.048f);
                Stroke(hue,px-.012f,py+rise+.034f,px+.014f,py+rise-.031f,face+.003f,.044f);
                Stroke(petals,px-.017f,py+rise+.024f,px+.022f,py+rise+.01f,face+.007f,.019f);
            }
        }
        void Shutter()
        {
            int paint=id==88?0x315349:id==89?0x67493B:id==90?0x596568:0x80503F;
            // Preserve a shallow backing over the distant atlas quad. Angle
            // the outer edge slightly forwards on its two working hinges.
            Box(0x3D3B35,0,0,.012f,w,h,.037f,Wood);
            Vector3 axis=r,front=f;
            float amount=.074f+.023f*((seed>>9)%6);
            // Stable hinge direction on each side of the sash.
            bool left=hingeSide<0;
            float lift=left?-amount:amount;
            r=(axis+front*lift).normalized;
            f=Vector3.Cross(U,r);
            Vector3 save=o;o+=front*(.03f+.5f*w*amount);
            Box(paint,0,0,.029f,w,h,.054f,Wood);
            Face(paint,0,.052f,.035f,w-.074f,h-.108f,Slat);
            Face(paint,0,h*.48f,.041f,w,.067f,Wood);
            for(int i=0;i<2;i++)
            {
                float y=.137f+i*(h-.303f);
                float edge=(left?1:-1)*w;
                Face(Iron,edge*.236f,y,.047f,w*.51f,.025f,Zinc);
                Face(0x898273,edge*.083f,y+.005f,.05f,.015f,.015f,Metal);
            }
            o=save;r=axis;f=front;
        }
        void Door()
        {
            int col=Timber[id%4];
            if(w<1.88f && seed%4==2)
                PortalLamp(w*.5f+.269f,h-.49f);
            float b=w*.5f;
            bool glass=id>=76;
            Face(Dark,0,0,.007f,w,h);
            int jamb=seed%4==0?0xB49D86:seed%4==1?0xC8BBA1:Chalk;
            Frame(jamb,w+.10f,h+.066f,.108f,.109f,-.062f,Marble);
            if(w<1.92f && seed%3==0)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    Box(Stone,s*b,0,.137f,.179f,.344f,.195f,Marble);
                    Box(Chalk,s*b,.324f,.155f,.209f,.054f,.211f,Marble);
                    Box(Stone,s*b,h-.168f,.138f,.165f,.17f,.182f,Marble);
                    Box(Chalk,s*b,h-.055f,.159f,.196f,.061f,.212f,Marble);
                    for(int i=1;i<=5;i++)
                        Face(Shade,s*b,.37f+i*(h-.55f)/6,.114f,.103f,.008f);
                }
                Box(Stone,0,h+.099f,.174f,w+.306f,.089f,.228f,Marble);
                Box(Chalk,0,h+.165f,.201f,w+.343f,.045f,.253f,Marble);
            }
            Box(Stone,0,h+.062f,.136f,w+.21f,.047f,.195f,Marble);
            Box(Shade,0,h+.008f,.117f,w+.14f,.038f,.04f);
            Box(Stone,0,-.016f,.168f,w+.11f,.058f,.22f,Marble);
            Face((seed>>9)&255,0,h*.79f,.016f,w-.173f,h*.19f,Pane);
            if(historic && w>1.07f && w<2.1f && seed%4!=3)Fanlight(col);
            else for(int i=-4;i<=4;i++)Face(Iron,i*w*.097f,h*.79f,.041f,.017f,h*.189f,Zinc);
            Box(col,0,h*.766f,.078f,w-.114f,.085f,.046f,Wood);
            for(int s=-1;s<=1;s+=2)
            {
                float x=(b-.044f)*.5f*s,leaf=b-.068f;
                Face(col,x,.042f,.021f,leaf,h*.76f,Wood);
                for(int j=0;j<2;j++)
                {
                    float y=j==0?.113f:h*.274f,span=j==0?h*.193f:h*.461f;
                    Box(col,x,y,.048f,leaf-.092f,span,.027f,Wood);
                    Face(Dark,x,y+.025f,.052f,leaf-.143f,span-.05f);
                    bool pane=j==1 && glass;
                    Face(pane?(seed>>13)&255:col,x,y+.044f,.058f,leaf-.164f,span-.088f,pane?Pane:Wood);
                    if(pane)for(int v=-1;v<=1;v++)
                        Face(Iron,x+v*leaf*.205f,y+.028f,.068f,.019f,span-.056f,Zinc);
                }
                if(!glass && w>1.21f && historic)
                {
                    float baseY=h*.274f+.077f, panel=h*.461f-.166f;
                    int field=house==6?0x624137:col;
                    RaisedPanel(x,baseY,leaf-.241f,panel,field);
                    if(s>0 && seed%3!=0)Knocker(x,baseY+panel*.571f);
                }
                float px=s*.092f;
                Box(Dark,px,h*.34f,.074f,.067f,.207f,.025f);
                Box(Brass,px,h*.36f,.125f,.035f,.142f,.048f,Metal);
                Box(Brass,px,h*.411f,.139f,.052f,.039f,.055f,Metal);
                if(leaf>.45f)Face(Brass,x,.073f,.062f,leaf-.095f,.07f,Metal);
                if(leaf>.48f && s<0 && seed%3!=0 && !glass)
                {
                    Box(Brass,x,h*.49f,.077f,.283f,.071f,.031f,Metal);
                    Face(0x48322B,x,h*.497f,.082f,.234f,.021f);
                }
            }
            // Enamelled tile and ceramic rosette above the lock side.
            if(seed%3==1 && w<2)
            {
                float px=-b-.169f,py=h-.328f;
                Box(0x235281,px,py,.043f,.198f,.195f,.087f);
                Face(Ivory,px,py+.012f,.049f,.171f,.171f);
                for(int j=0;j<8;j++)
                    Stroke(j%2==0?0x18466F:0x197F7B,px,py+.097f,
                        px+.073f*Mathf.Cos(j*.7854f),py+.097f+.073f*Mathf.Sin(j*.7854f),.053f,.025f);
                Face(0xE2A43F,px,py+.076f,.058f,.044f,.044f,Metal);
            }
            Box(Iron,b+.149f,h*.493f,.019f,.122f,.193f,.083f,Zinc);
            for(int j=0;j<4;j++)Face(Stone,b+.149f,h*.493f+.026f+j*.036f,.024f,.085f,.011f);
        }
        void Garage()
        {
            Frame(Shade,w,h,.087f,.091f,-.061f,Zinc);
            Face(seed%3==0?0x55676F:0xADA794,0,.02f,.016f,w-.132f,h-.1f,Slat);
            Box(Iron,0,.049f,.063f,w-.155f,.077f,.057f,Zinc);
            Box(Iron,0,h-.196f,.173f,w+.058f,.196f,.225f,Zinc);
            Box(Stone,0,.114f,.052f,.273f,.051f,.042f,Zinc);
            for(int i=-2;i<=2;i++){
                float x=i*w*.16f;
                Face(Iron,x,h*.64f,.026f,w*.136f,.233f);
                Face(Glass,x,h*.64f+.027f,.032f,w*.122f,.173f,Pane);
            }
        }
        void Roof()
        {
            // Profile the exposed ends of the clay rolls. Keep the same pitch
            // across adjacent sections of a given eave, and anchor a short
            // secondary slope to the cadastral flat roof behind the parapet.
            float half=w*.5f,apex=.65f,run=1.79f;
            int terracotta=Terracotta[id-112];
            Vector3 a=P(-half,.111f,.019f),b=P(-half,apex,-run),
                    c=P(half,apex,-run),d=P(half,.111f,.019f);
            Quad(terracotta,a,b,c,d,Tile);
            Vector3 e=P(-half,.105f,-run-.54f),g=P(half,.105f,-run-.54f);
            Quad(terracotta,b,e,g,c,Tile);
            Quad(terracotta,e,b,a,P(-half,.094f,-run));
            Quad(terracotta,d,c,g,P(half,.094f,-run));
            Box(0x9B4A31,0,apex-.068f,-run+.08f,w,.11f,.16f);
            Box(Shade,0,-.045f,.021f,w,.101f,.226f);
            Box(Stone,0,-.114f,-.044f,w,.07f,.174f,Marble);
            int n=Mathf.Clamp(Mathf.RoundToInt(w/.187f),4,25);
            float pitch=w/n;
            for(int i=0;i<n;i++)
            {
                float x=(i+.5f)*pitch-half;
                int tile=Terracotta[(i+seed%4)%4];
                Quad(tile,P(x-pitch*.49f,.096f,.041f),P(x-pitch*.49f,.111f,-.28f),
                    P(x,.258f,-.28f),P(x,.174f,.041f));
                Quad(tile,P(x,.174f,.041f),P(x,.258f,-.28f),P(x+pitch*.49f,.111f,-.28f),P(x+pitch*.49f,.096f,.041f));
                Quad(0x623221,P(x-pitch*.48f,.091f,.039f),P(x,.173f,.039f),
                    P(x+pitch*.48f,.091f,.039f),P(x,.076f,.039f));
            }
        }
        void Display(bool adjoining,int special=-1)
        {
            int brand=(id-96+Mathf.Abs(Mathf.RoundToInt(Vector3.Dot(o,f)*.32f)))%4;
            if(special>=0)brand=special;
            int colour=brand==4?0x236B68:Stripes[brand];
            float b=w*.5f;
            Face(0x323539,0,0,.009f,w,h);
            Face((seed>>8)&255,0,.299f,.015f,w-.16f,h-.371f,Shop);
            Frame(colour,w,h,.084f,.115f,-.053f,Zinc);
            Box(colour,0,.006f,.128f,w,.329f,.172f,Wood);
            Box(Brass,0,.309f,.143f,w,.024f,.063f,Metal);
            Box(colour,0,h*.671f,.086f,w-.164f,.044f,.054f,Zinc);
            int divisions=Mathf.Clamp(Mathf.RoundToInt(w/.27f),4,13);
            for(int j=0;j<2;j++)
            {
                float y=h*(.204f+.185f*j);
                Box(Walnut,0,y,.067f,w-.165f,.049f,.052f,Wood);
                for(int i=1;i<divisions;i++)
                {
                    float x=w*(i/(float)divisions-.5f),q=w/divisions;
                    int variation=(i+j+seed%4)%4;
                    int hue=variation==0?0xC56C38:variation==1?0xE2B479:variation==2?Pine:0x9E3833;
                    if(brand==4)
                    {
                        int flavour=i%3==0?0xE3848F:i%3==1?0xF5D79C:0xA6C67A;
                        float t=y+.133f;
                        Quad(0xD5A469,P(x-.019f,y+.051f,.029f),P(x-.088f,t,.029f),
                            P(x+.088f,t,.029f),P(x+.019f,y+.051f,.029f));
                        Stroke(flavour,x-.043f,t+.018f,x+.042f,t+.065f,.034f,.093f);
                        Stroke(flavour,x-.032f,t+.053f,x+.035f,t+.027f,.035f,.09f);
                    }
                    else if(brand==0) // bakery
                    {
                        Stroke(0xD29C57,x-q*.26f,y+.096f,x+q*.17f,y+.153f,.024f,q*.34f);
                        Stroke(0xFCE2B8,x-q*.06f,y+.11f,x+q*.03f,y+.148f,.027f,.009f);
                    }
                    else if(brand==1) // florist
                    {
                        Face(0xBF7D53,x,y+.047f,.024f,q*.56f,.117f);
                        for(int s=-1;s<=1;s++)
                            Stroke(s==0?hue:0x50684D,x,y+.153f,x+s*.065f,y+.211f+.015f*variation,.026f,.051f);
                    }
                    else if(brand==2) // toy shop
                    {
                        Face(hue,x,y+.079f,.024f,q*.78f,.075f);
                        Face(hue,x+.008f,y+.153f,.024f,q*.39f,.04f);
                        for(int s=-1;s<=1;s+=2)Face(Iron,x+s*q*.23f,y+.05f,.029f,.052f,.052f);
                    }
                    else
                    {
                        Face(hue,x,y+.047f,.024f,q*.597f,.11f+.021f*variation);
                        Face(Stone,x,y+.099f,.028f,q*.43f,.057f);
                    }
                }
            }
            for(int s=-1;s<=1;s+=2)Box(colour,b*.454f*s,.327f,.088f,.042f,h-.343f,.046f,Zinc);
            // Sloped, scalloped fabric valance and tension arms.
            float bottom=h-.18f,depth=.68f;
            Quad(colour,P(-b,bottom,depth),P(-b,h+.095f,-.022f),P(b,h+.095f,-.022f),P(b,bottom,depth),Cloth);
            Quad(colour,P(b,bottom,depth),P(b,h+.095f,-.022f),P(-b,h+.095f,-.022f),P(-b,bottom,depth),Cloth);
            Box(colour,0,bottom-.198f,depth+.005f,w,.201f,.061f);
            for(int j=0;j<10;j++)
            {
                float x=w*(j*.1f-.45f),s=w*.05f;
                Quad(colour,P(x-s,bottom-.19f,depth),P(x+s,bottom-.19f,depth),
                    P(x+s*.612f,h-IbiGrade.ValanceDrop,depth),P(x-s*.612f,h-IbiGrade.ValanceDrop,depth));
            }
            Box(colour,0,h+.053f,.138f,w+.079f,.223f,.158f,Wood);
            Face(Brass,0,h+.244f,.145f,w-.034f,.015f,Metal);
            if(adjoining)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    Face(Ivory,s*w*.264f,bottom-.113f,depth+.012f,w*.37f,.011f,Light);
                    Stroke(Ivory,0,bottom-.165f,s*.067f,bottom-.102f,depth+.012f,.014f,Light);
                    Stroke(Ivory,s*.067f,bottom-.102f,0,bottom-.039f,depth+.012f,.014f,Light);
                }
            }
            else
            {
                string word=brand==0?"FORN":brand==1?"FLORS":brand==2?"JOGUETS":brand==4?"GELATS":"CAFE";
                Lettering(word,bottom-.163f,depth+.014f);
                if(special>=0)
                {
                    Box(colour,0,h+.033f,.153f,w+.089f,.338f,.197f);
                    Box(Brass,0,h+.335f,.161f,w+.112f,.035f,.177f,Metal);
                    Lettering(word,h+.097f,.172f,.03f);
                }
            }
        }

        // Narrow painted capitals, so distant signs need neither a font nor
        // per-label renderers. These are generic shop types, not real brands.
        static string Glyph(char letter)
        {
            switch(letter)
            {
                case 'A':return "002626400242";
                case 'C':return "460606000040";
                case 'E':return "4606060000400333";
                case 'F':return "000606460333";
                case 'G':return "46060600004040434323";
                case 'J':return "1646464040000002";
                case 'L':return "06000040";
                case 'N':return "000606404046";
                case 'O':return "0006064646404000";
                case 'R':return "00060646464343032340";
                case 'S':return "46060603034343404000";
                case 'T':return "06462620";
                case 'U':return "060000404046";
                default:return "";
            }
        }
        void Lettering(string word,float y,float z,float cap=.0215f)
        {
            float scale=Mathf.Min(cap,w*.84f/(8*word.Length));
            for(int i=0;i<word.Length;i++)
            {
                float x=scale*(i*8-word.Length*4+2);
                string paths=Glyph(word[i]);
                for(int j=0;j+3<paths.Length;j+=4)
                    Stroke(Ivory,x+(paths[j]-'0')*scale,y+(paths[j+1]-'0')*scale,
                        x+(paths[j+2]-'0')*scale,y+(paths[j+3]-'0')*scale,z,.86f*scale,Light);
                if(word=="CAFE" && i==3)
                    Stroke(Ivory,x+scale,y+7*scale,x+3*scale,y+8*scale,z,scale,Light);
            }
        }
    }
}
