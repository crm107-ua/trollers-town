using System;
using UnityEngine;

namespace TT
{
    // Geometry follows the supplied perimeter exactly. Street elevation details
    // are stylistic interpretations; no door or shop belongs to a named person.
    public sealed partial class Town
    {
        // The lower half is Town's existing atlas. Each new pattern occupies a
        // padded 60 x 60 area so the original Quad() inset works at every scale.
        static Color32[] FacadeTextures(Color32[] original)
        {
            var result = new Color32[512*1024];
            Array.Copy(original,result,original.Length);
            var col = new Color32[64];
            for(int i=0;i<64;i++)
            {
                ColorUtility.TryParseHtmlString("#" + palette[i],out Color c);
                col[i]=c;
            }
            var tile = new Color32[3600];
            static Color32 Tone(Color32 c,float s) => new Color32(
                (byte)Mathf.Clamp(c.r*s,0,255),(byte)Mathf.Clamp(c.g*s,0,255),(byte)Mathf.Clamp(c.b*s,0,255),255);
            void Rect(int x,int y,int w,int h,int paint,float factor=1)
            {
                var shade=Tone(col[paint],factor);
                for(int v=Math.Max(0,y);v<Math.Min(60,y+h);v++)
                    for(int u=Math.Max(0,x);u<Math.Min(60,x+w);u++) tile[60*v+u]=shade;
            }
            void Circle(int x,int y,int r,int paint)
            {
                for(int j=-r;j<=r;j++)
                {
                    int half=(int)Math.Sqrt(r*r-j*j);
                    Rect(x-half,y+j,2*half+1,1,paint);
                }
            }
            void Relief(int x,int y,int w,int h,int paint)
            {
                Rect(x,y,w,h,paint,.61f);
                Rect(x+1,y+1,w-2,h-2,paint,1.28f);
                Rect(x+2,y+2,w-4,h-4,paint,.86f);
                Rect(x+3,y+3,w-6,h-6,paint);
            }
            void Stripe(int paint,int height,int spacing)
            {
                for(int y=1;y<height;y+=spacing)
                {
                    Rect(0,y,60,1,paint,.73f);
                    Rect(0,y+1,60,1,paint,1.17f);
                }
            }
            uint rng=135661;
            float Noise()
            {
                rng^=rng<<13; rng^=rng>>17; rng^=rng<<5;
                return (rng&65535)/65535f;
            }
            for(int index=64;index<128;index++)
            {
                int v=index%4;
                Rect(0,0,60,60,24);
                if(index<72) // Ochre, lime and shell stuccos with subtle rain staining.
                {
                    int paint=index%8;
                    Rect(0,0,60,60,paint);
                    for(int x=0;x<60;x++)
                    {
                        int streak=(int)(Noise()*9)+2;
                        for(int y=0;y<streak;y++)
                            Rect(x,59-y,1,1,paint,.87f+.13f*y/streak);
                        Rect(x,0,1,(int)(Noise()*3),paint,.91f);
                    }
                    for(int i=0;i<16;i++)
                        Rect((int)(Noise()*60),(int)(Noise()*60),1+(int)(Noise()*6),1+(int)(Noise()*3),paint,.96f+Noise()*.075f);
                }
                else if(index<80) // Joinery, transom grille and twin brass pulls.
                {
                    int paint=v==0?9:v==1?28:v==2?10:25;
                    Rect(0,0,60,60,index<76?19:14);
                    Rect(2,0,56,58,24);
                    Rect(4,1,52,54,paint);
                    for(int side=0;side<2;side++)
                    {
                        int x=5+25*side;
                        Relief(x,3,24,12,paint);
                        Relief(x,16,24,28,paint);
                        if(index>=76)
                        {
                            Rect(x+4,18,16,23,26);
                            Rect(x+5,20,7,21,27);
                            Rect(x+6,21,6,5,30);
                            for(int j=0;j<3;j++) Rect(x+5+j*7,18,1,23,24);
                            Rect(x+4,30,16,1,24);
                        }
                        int knob=side==0?25:34;
                        Rect(knob-1,21,3,5,8);
                        Rect(knob,22,2,3,58);
                        Rect(knob,24,1,1,41);
                    }
                    Rect(29,0,2,45,24);
                    Rect(6,46,48,8,v==0?26:27);
                    for(int x=6;x<54;x+=5) Rect(x,46,1,8,24);
                    Rect(6,49,48,1,24);
                    Rect(0,0,60,2,18);
                }
                else if(index<88) // Panes, curtains, balcony doors and contrasting blinds.
                {
                    bool lit=index>=85;
                    int wood=lit?8:index==82?25:19;
                    Rect(0,0,60,60,lit?9:14);
                    Rect(1,1,58,58,24);
                    Rect(3,3,54,54,wood);
                    for(int i=0;i<2;++i)
                    {
                        int left=5+i*26;
                        Rect(left,5,24,50,lit?(i==0?42:15):26);
                        Rect(left,6,24,21,lit?13:25);
                        for(int j=0;j<24;++j)
                        {
                            int y=19+j/2;
                            Rect(left+j,y,1,17,lit?15:27,.90f);
                            Rect(left+j,y+11,1,1,lit?41:30);
                            if(index!=80 && index!=83 && index!=85)
                            {
                                int tx=i==0?j:23-j;
                                for(int l=5;l<55;l++)
                                    if(tx<5+Mathf.Abs(l-21)*.245f)
                                        Rect(left+j,l,1,1,lit?41:30,.78f+.08f*(tx%4));
                            }
                        }
                        Rect(left,39,24,2,wood);
                        Rect(left,4,24,1,24);
                    }
                    Rect(29,3,2,54,wood,.79f);
                    int blind=index==80 || index==85?0:index==83?38:v*4+4;
                    if(blind>0)
                    {
                        int mat=lit?9:v==2?28:18;
                        Rect(3,56-blind,54,blind,mat);
                        for(int y=56-blind;y<56;y+=3) Rect(3,y,54,1,mat,.68f);
                        Rect(3,54-blind,54,2,24);
                    }
                    Rect(0,0,60,2,lit?8:23);
                }
                else if(index<92)
                {
                    int paint=v==0?28:v==1?9:v==2?26:10;
                    Rect(0,0,60,60,paint);
                    Stripe(paint,58,3);
                    for(int s=0;s<2;s++)
                    {
                        Rect(s*55,0,5,60,paint,.89f);
                        Rect(s*55,1,2,58,paint,1.24f);
                    }
                    Rect(0,27,60,4,paint);
                    Rect(0,0,60,1,24);
                }
                else if(index<96) // Corrugated roll-up garage shutters.
                {
                    int paint=v==0?17:v==1?27:v==2?28:19;
                    Rect(0,0,60,60,paint);
                    Stripe(paint,57,3);
                    Rect(0,0,2,60,25);Rect(58,0,2,60,25);
                    Rect(0,54,60,6,paint,.70f);Rect(0,58,60,2,paint,1.16f);
                    Rect(0,0,60,3,25);Rect(26,3,8,2,25);
                    if(v==2) for(int x=4;x<56;x+=9) Rect(x,42,7,4,26);
                }
                else if(index<100) // Shop displays. Stacked goods stay readable at a distance.
                {
                    int frame=v==0?28:v==1?45:v==2?26:9;
                    Rect(0,0,60,60,frame);
                    Rect(2,4,56,49,25);
                    for(int x=2;x<58;x++)
                    {
                        int y=19+x/3;
                        Rect(x,y,1,52-y,26);
                        Rect(x,y,1,3,27);
                    }
                    for(int y=10;y<36;y+=9)
                    {
                        Rect(4,y-2,52,2,8);
                        for(int x=4;x<54;x+=5)
                            Rect(x,y,3,2+(int)(Noise()*6),v==2?30:40+(int)(Noise()*7),.68f);
                    }
                    for(int x=1;x<59;x+=19) Rect(x,2,2,51,24);
                    Rect(0,43,60,2,24);
                    Rect(0,52,60,1,15); Rect(2,55,56,2,frame,1.3f);
                    Rect(0,0,60,3,20);
                }
                else if(index<104)
                {
                    Rect(0,0,60,60,v==2?14:19);
                    Rect(3,3,54,54,24);
                    Rect(6,6,48,46,26);
                    for(int x=6;x<54;x++)
                    {
                        if(x%6==0) Rect(x,6,2,46,27);
                        Rect(x,34+x%3,1,16,30,.7f);
                    }
                    Rect(6,28,48,3,8);
                    for(int x=5;x<56;x+=6)
                    {
                        Rect(x,3,2,53,24);
                        Rect(x,12,2,4,17);
                        Rect(x,42,2,4,17);
                    }
                    Rect(3,12,54,2,24); Rect(3,42,54,2,24);
                }
                else if(index<108)
                {
                    // Course masonry, alternating sandstone, blue glazed ceramic dado.
                    int stone=v==0?18:v==1?21:v==2?14:30;
                    Rect(0,0,60,60,v==3?23:20);
                    int rows=v==3?3:6;
                    int dy=60/rows;
                    for(int j=0;j<rows;j++)
                    for(int x=(j%2)*-7;x<60;x+=15)
                    {
                        int bottom=j*dy;
                        Rect(x,bottom,14,dy-1,stone,.95f+Noise()*.08f);
                        Rect(x,bottom+dy-2,14,1,stone,1.06f);
                        if(v==3) {
                            Circle(x+6,bottom+9,5,46);
                            Circle(x+6,bottom+9,3,15);
                            Circle(x+6,bottom+9,1,58);
                        }
                    }
                }
                else if(index<112)
                {
                    int sheet=v<2?18:27;
                    Rect(0,0,60,60,sheet);
                    for(int x=0;x<60;x+=4) {
                        Rect(x,0,1,60,sheet,.80f);
                        Rect(x+1,0,1,60,sheet,1.16f);
                    }
                    Rect(0,0,60,4,25);Rect(0,57,60,3,25);
                    if(v%2==1)
                        for(int x=2;x<59;x+=9) {
                            Rect(x,40,9,10,26);
                            Rect(x+1,42,7,7,27);
                            Rect(x+1,47,7,2,30);
                        }
                }
                else if(index<116) // Rows of baked barrel roof tiles.
                {
                    int paint=v==0?11:v==1?10:v==2?12:56;
                    for(int x=0;x<60;x++)
                    {
                        float arc=Mathf.Sin(Mathf.PI*(x%10)/9);
                        Rect(x,0,1,60,paint,.77f+.34f*arc);
                        Rect(x,0,1,12+(int)(arc*7),paint,.61f);
                        Rect(x,14+(int)(arc*6),1,3,paint,1.13f);
                        Rect(x,48,1,3,paint,1.15f);
                    }
                }
                else if(index<120)
                {
                    // Arched portals, leaded lights and carved round window.
                    Rect(0,0,60,60,21);
                    int centre=v==3?30:37;
                    Circle(30,centre,22,19);
                    Circle(30,centre,19,14);
                    Circle(30,centre,16,24);
                    if(v==3)
                    {
                        for(int k=0;k<8;k++)
                        {
                            float ang=k*Mathf.PI/4;
                            Circle(30+Mathf.RoundToInt(Mathf.Sin(ang)*10),30+Mathf.RoundToInt(Mathf.Cos(ang)*10),3,k%2==0?46:58);
                        }
                        Circle(30,30,4,44);
                    }
                    else
                    {
                        Rect(8,0,45,centre,19);
                        Rect(11,0,39,centre,14);
                        Rect(14,0,33,centre,24);
                        if(v==0)
                        {
                            Rect(16,0,29,38,10);
                            for(int j=0;j<2;j++) for(int k=0;k<3;k++) Relief(16+j*15,1+12*k,14,12,9);
                            Rect(29,0,3,39,24);
                        }
                        else for(int x=17;x<45;x+=6)
                            for(int y=4;y<45;y+=7) Rect(x,y,4,5,(x+y)%3==0?46:v==1?58:27);
                    }
                }
                else if(index<124)
                {
                    int paint=v==0?45:v==1?28:v==2?46:58;
                    for(int x=0;x<60;x+=6) Rect(x,0,6,60,x%12==0?paint:15);
                    Rect(0,0,60,4,paint);
                }
                else if(index==124) // Intercom
                {
                    Rect(0,0,60,60,17);
                    for(int i=0;i<4;i++) Rect(8,40+i*4,44,2,24);
                    for(int i=0;i<3;i++) {
                        Rect(6,5+i*11,32,8,23);
                        Circle(46,8+i*11,4,25);
                    }
                }
                else if(index==125)
                {
                    Rect(0,0,60,60,23);
                    Circle(24,30,21,20);Circle(24,30,19,26);
                    for(int i=0;i<11;i++) Rect(4,10+i*4,40,2,18);
                    for(int i=0;i<5;i++) Rect(48,21+i*4,8,2,20);
                }
                else if(index==126)
                {
                    Rect(0,0,60,60,46);
                    for(int i=0;i<60;i+=10)
                    {
                        Rect(i,0,1,60,23);Rect(0,i,60,1,23);
                        Circle(i+5,5,3,15);Circle(i+5,55,3,15);
                    }
                }
                else
                {
                    Rect(0,0,60,60,14);
                    for(int j=0;j<3;j++)
                        for(int i=0;i<5;i++) Rect(i*12,j*20,11,18,11,.83f+.3f*Noise());
                }
                for(int y=0;y<64;y++)
                for(int x=0;x<64;x++)
                {
                    var color = tile[Mathf.Clamp(y-2,0,59)*60 + Mathf.Clamp(x-2,0,59)];
                    int dest = (index/8*64+y)*512 + (index%8)*64 + x;
                    result[dest]=Tone(color,.965f+.07f*Noise());
                }
            }
            return result;
        }

        // The extra geometry is concentrated on street-facing edges. Mid- and
        // far-field details live in the texture rather than in tiny meshes.
        void Building(Vector3[] outline, float height, int type, int[] visibleEdges)
        {
            if(outline==null || outline.Length<3 || height<.15f) return;
            int primary=-1;
            float longest=0;
            if(visibleEdges!=null)
            foreach(int edge in visibleEdges)
            {
                if(edge<0 || edge>=outline.Length) continue;
                float squared=(outline[(edge+1)%outline.Length]-outline[edge]).sqrMagnitude;
                if(squared>longest) { primary=edge; longest=squared; }
            }
            int plaster=64+(Chance(.48f)?(Chance(.5f)?7:4):Roll(8));
            int timber=Roll(4), trim=Chance(.56f)?15:19, baseStone=104+Roll(3);
            int brand=Roll(4), ridge=112+Roll(4);
            bool workshop=type==1, chapel=type==2, civic=type==3, shop=type==4;
            if(civic) { trim=23; plaster=Chance(.5f)?71:65; }
            if(chapel) plaster=69;
            if(workshop) plaster=Chance(.5f)?18:27;
            bool iron=Chance(.74f), ceramic=Chance(.12f);
            int storeys=Mathf.Clamp(Mathf.RoundToInt(height/3.08f),1,10);
            float first=storeys==1?height:Mathf.Min(height/storeys+.22f,3.54f);
            float pitch=(height-first)/Mathf.Max(1,storeys-1);

            // x runs along the footprint, z points into the house. Distances
            // given to these helpers are extrusions toward the street.
            void Face(int id,float x,float y,float width,float h,float depth=0)
            {
                float a=x-width*.5f,b=x+width*.5f;
                Quad(id,At(a,y,-depth),At(a,y+h,-depth),At(b,y+h,-depth),At(b,y,-depth));
            }
            void Shelf(int id,float x,float y,float width,float h,float depth,bool shutEnds)
            {
                float a=x-width*.5f,b=x+width*.5f;
                Face(id,x,y,width,h,depth);
                Quad(20,At(a,y,-depth),At(b,y,-depth),At(b,y,0),At(a,y,0));
                if(!shutEnds) return;
                Quad(id,At(a,y+h,-depth),At(a,y+h,0),At(b,y+h,0),At(b,y+h,-depth));
                Quad(18,At(a,y,0),At(a,y+h,0),At(a,y+h,-depth),At(a,y,-depth));
                Quad(18,At(b,y,-depth),At(b,y+h,-depth),At(b,y+h,0),At(b,y,0));
            }
            void Balustrade(float x,float y,float w,bool ornate)
            {
                const float rail=.51f;
                float end=w*.46f;
                Shelf(trim,x,y-.14f,w,.14f,.585f,true);
                Face(24,x,y+.87f,end*2+.05f,.06f,rail+.01f);
                Face(25,x,y+.115f,end*2,.037f,rail+.01f);
                int divisions=ornate?9:5;
                for(int i=0;i<=divisions;i++)
                    Face(24,x-end+2*end*i/divisions,y,.038f,.89f,rail);
                if(!ornate) return;
                for(int s=-1;s<=1;s+=2)
                {
                    float edge=x+s*end;
                    // The handrail and ends must read from either side on narrow lanes.
                    Box(24,edge,y+.898f,-.292f,.046f,.06f,.46f);
                    Box(25,edge,y+.46f,-.27f,.036f,.88f,.038f);
                    if(Chance(.4f)) Face(58,edge,y+.85f,.076f,.093f,.556f);
                }
                if(Chance(.32f))
                {
                    float at=x+Rand(-.21f,.21f);
                    Box(11,at,y+.82f,-.475f,.72f,.175f,.23f);
                    Box(34,at,y+.955f,-.473f,.75f,.146f,.218f);
                    for(int i=0;i<5;i++)
                        Face(Chance(.75f)?44:15,at-.25f+i*.133f,y+Rand(.97f,1.036f),.078f,.076f,.589f);
                }
            }
            void Canopy(float x,float y,float w)
            {
                float left=x-w/2,right=x+w/2;
                var a=At(left,y-.265f,-.69f);
                var b=At(left,y,-.066f);
                var c=At(right,y,-.066f);
                var d=At(right,y-.265f,-.69f);
                Quad(120+brand,a,b,c,d);
                Quad(120+brand,d,c,b,a);
                Face(120+brand,x,y-.39f,w,.126f,.692f);
            }
            void Window(float x,float bottom,float span,float gap,bool tall,bool fine,bool nearby,bool old)
            {
                bool french=tall && gap>2.65f;
                float rise=french?.11f:gap*.253f;
                float h=gap*.802f-rise;
                float w=Mathf.Min(civic?1.87f:1.41f,span*.67f);
                bool light=Chance(.23f);
                int pane=light?85+Roll(3):80+Roll(5);
                if(nearby)
                    Face(trim,x,bottom+rise-.058f,w+.137f,h+.127f,.028f);
                if(light) Frame(o,zAxis,1);
                Face(pane,x,bottom+rise,w,h,.051f);
                if(light) Frame(o,zAxis);
                if(fine && span>w+.7f && (old || Chance(.28f)))
                {
                    float wing=Mathf.Min(.48f,(span-w)*.36f);
                    for(int s=-1;s<=1;s+=2)
                        Face(88+timber,x+s*(w*.5f+wing*.54f),bottom+rise,wing,h,.068f);
                }
                if(french)
                    Balustrade(x,bottom,Mathf.Min(1.97f,span*.83f),fine);
                else if(nearby)
                    Shelf(trim,x,bottom+rise-.09f,w+.18f,.09f,.151f,fine);
                if(fine && civic)
                    Face(28,x,bottom+gap*.81f,w+.24f,.15f,.083f);
            }

            // Decoration levels use plan coordinates only. Changing the terrain
            // datum must not move any opening horizontally or change its style.
            bool Within(Vector3 p,int i,int j,float reach)
            {
                Vector3 a=Sites[i],b=Sites[j];
                a.y=b.y=p.y;
                Vector3 dir=b-a;
                float t=Vector3.Dot(p-a,dir)/Mathf.Max(.01f,dir.sqrMagnitude);
                return (p-a-dir*Mathf.Clamp01(t)).sqrMagnitude < reach*reach;
            }
            for(int k=0;k<outline.Length;k++)
            {
                var a=outline[k];
                var b=outline[(k+1)%outline.Length];
                var v=b-a; v.y=0;
                float width=v.magnitude;
                if(width<.008f) continue;
                var mid=(a+b)*.5f;
                var inward=new Vector3(-v.z,0,v.x)/width;
                Frame(mid,inward);
                bool street=width>=1.55f && visibleEdges!=null && Array.IndexOf(visibleEdges,k)>=0;
                bool main=primary==k;
                // Unbroken party walls, including the small returns of a cadastral
                // polygon. Their endpoints use the original coordinates exactly.
                Quad(plaster,a,a+U*height,b+U*height,b);
                if(!street || height<1.6f) continue;

                bool old=(mid.x-48)*(mid.x-48)+(mid.z+102)*(mid.z+102)<175*175;
                bool fine=old || chapel || Within(mid,0,1,55) || Within(mid,1,2,53) ||
                    Within(mid,2,3,69) || Within(mid,3,0,57) || Within(mid,2,0,41);
                bool near=fine || civic || shop || Within(mid,0,1,185) || Within(mid,1,2,175) ||
                    Within(mid,2,3,205) || Within(mid,3,0,165);
                float len=width-.048f;
                float baseTop=Mathf.Min(first,height-.12f);
                int foot=ceramic && old?107:baseStone;
                Face(workshop?17:foot,0,0,len,Mathf.Min(.69f,baseTop*.28f),.018f);
                if(near)
                {
                    Face(trim,0,.683f,len,.055f,.029f);
                    if(storeys>1 || workshop) Shelf(trim,0,baseTop-.132f,len,.126f,.136f,fine);
                    if(!workshop && !chapel)
                    {
                        int segments=Mathf.Clamp(Mathf.CeilToInt(width/2.5f),1,10);
                        for(int i=0;i<segments;i++)
                            Face(ridge,(i+.5f)*len/segments-len*.5f,height-.117f,len/segments,.136f,.197f);
                        Quad(10,At(-len/2,height-.117f,-.197f),At(len/2,height-.117f,-.197f),
                             At(len/2,height-.117f,0),At(-len/2,height-.117f,0));
                        Face(14,0,height-.217f,len,.103f,.068f);
                    }
                    else Shelf(chapel?14:25,0,height-.24f,len,.24f,.174f,fine);
                }
                else Face(workshop?25:11,0,height-.168f,len,.168f,.044f);

                if(workshop)
                {
                    int spans=Mathf.Clamp(Mathf.RoundToInt(width/5.1f),1,22);
                    float dx=len/spans;
                    for(int i=0;i<spans;i++)
                    {
                        float x=(i+.5f)*dx-len/2;
                        if(i==spans/2 || i%6==4)
                        {
                            float lift=Mathf.Min(4.5f,height*.785f);
                            Face(24,x,0,dx*.9f,lift+.09f,.053f);
                            Face(92+timber,x,.01f,dx*.86f,lift,.067f);
                            Face(25,x,lift,dx*.91f,.147f,.09f);
                        }
                        else Face(108+2*(timber%2)+(height>=4?1:0),x,.5f,dx-.11f,height-.79f,.042f);
                        if(near) Face(25,x-.46f*dx,0,.096f,height-.18f,.076f);
                    }
                    continue;
                }
                if(chapel)
                {
                    int count=Mathf.Clamp(Mathf.RoundToInt(width/4.15f),1,7);
                    float pitchX=len/count;
                    if(main && count%2==0) { count--; pitchX=len/count; }
                    Face(105,0,.56f,len,height-.812f,.051f);
                    for(int j=0;j<count;j++)
                    {
                        float x=(j+.5f)*pitchX-len/2;
                        float opening=Mathf.Min(pitchX*.75f,3.75f);
                        if(main && j==count/2)
                        {
                            Face(116,x,0,opening,Mathf.Min(height-.4f,5.25f),.135f);
                            if(height>8.5f) Face(119,x,height*.58f,2.77f,2.77f,.129f);
                        }
                        else Face(117+j%2,x,height*.31f,opening*.77f,height*.49f,.11f);
                        Box(14,x-pitchX*.45f,height*.47f,-.119f,.27f,height*.94f,.31f);
                        Box(19,x-pitchX*.45f,height*.94f,-.138f,.36f,.25f,.37f);
                    }
                    continue;
                }

                bool storefront=(shop || (!civic && main && near && Chance(old?.16f:.084f))) && first>2.4f;
                bool garage=!storefront && !civic && width>5.3f && Chance(old?.27f:.52f);
                int bays=Mathf.Clamp(Mathf.FloorToInt(width/(old?2.54f:civic?3.29f:2.96f)),1,fine?14:10);
                float bay=len/bays;
                int door=civic?bays/2:timber%2==0?0:bays-1;
                if(fine && width>4.1f)
                {
                    if(old && Chance(.42f))
                    {
                        // Alternating corner stones and a moulded belt.
                        for(int side=-1;side<=1;side+=2)
                            for(int j=0;j<7;j++)
                            {
                                float w=j%2==0?.21f:.153f;
                                Face(j%2==0?trim:19,side*(len*.5f-w*.5f),j*first/7,w,first/7-.014f,.043f);
                            }
                    }
                    if(Chance(.49f))
                    {
                        float x=len*.5f-.112f;
                        Box(17,x,height*.489f,-.093f,.082f,height*.978f,.077f);
                        for(int j=0;j<storeys;j++)
                            Face(25,x,1.08f+pitch*j,.12f,.081f,.138f);
                    }
                    if(main && Chance(.37f))
                    {
                        // Slender Yagi aerial mounted just inside the front eave.
                        float x=-len*.32f;
                        Box(25,x,height+.74f,.43f,.037f,1.64f,.037f);
                        Box(25,x,height+1.5f,.43f,1.49f,.041f,.039f);
                        for(int i=-2;i<=2;i++)
                            Box(17,x+i*.32f,height+1.5f,.43f,.037f,.041f,.65f-i*.068f);
                    }
                    else if(main && Chance(.3f))
                    {
                        float x=len*.28f;
                        Box(plaster,x,height+.42f,.54f,.46f,.92f,.49f);
                        Box(10,x,height+.92f,.54f,.62f,.112f,.61f);
                        Face(24,x,height+.71f,.34f,.13f,-.29f);
                    }
                }
                if(civic && width>3.5f)
                {
                    Face(28,0,baseTop-.42f,len,.29f,.062f);
                    for(int j=1;j<bays;j++)
                        Box(trim,-len/2+bay*j,height*.48f,-.07f,.188f,height*.96f,.171f);
                }

                for(int i=0;i<bays;i++)
                {
                    float x=(i+.5f)*bay-len*.5f;
                    float gap=Mathf.Min(first*.81f,2.68f);
                    if(storefront)
                    {
                        float w=bay*.919f;
                        Face(i==door?76+timber:96+brand,x,0,w,gap,.058f);
                        Face(brand==0?45:brand==1?28:brand==2?46:10,x,gap,w,.216f,.072f);
                        if(near && gap>=2.44f && i!=door) Canopy(x,gap+.07f,w);
                    }
                    else if(i==door && (main || bays>1))
                    {
                        float w=Mathf.Min(bay*.74f,civic?2.38f:1.65f);
                        Face(72+timber+(civic || !old && brand%2==0?4:0),x,0,w,gap,.061f);
                        if(fine)
                        {
                            Shelf(trim,x,gap,w+.162f,.109f,.131f,true);
                            if(bay>w+.56f) Face(124,x+w/2+.138f,1.23f,.128f,.222f,.05f);
                            if(bay>w+.64f) Face(126,x-w/2-.155f,gap-.39f,.185f,.141f,.062f);
                        }
                    }
                    else if(garage && (i==0 || i==bays-1))
                    {
                        Face(92+brand,x,0,bay*.877f,gap,.062f);
                        if(fine) Shelf(25,x,gap,bay*.89f,.132f,.135f,false);
                    }
                    else
                    {
                        float w=Mathf.Min(1.68f,bay*.667f);
                        Face(100+timber,x,gap*.313f,w,gap*.687f,.06f);
                        if(fine) Shelf(trim,x,gap*.313f-.082f,w+.12f,.082f,.158f,true);
                    }
                    for(int j=1;j<storeys;j++)
                    {
                        float y=first+(j-1)*pitch;
                        bool full=fine && (j<4 || chapel);
                        bool deep=near && (j<5 || civic);
                        bool balcony=deep && !civic && iron && bay>2.21f &&
                            ((j==1 && main && i==door) || (full && Chance(j==1?.25f:.091f)));
                        Window(x,y,bay,pitch,balcony,full,deep,old);
                    }
                }
                if(fine && storeys>1 && bays>=2 && !old && Chance(.19f))
                {
                    float x=-len*.5f+bay;
                    Box(18,x,first+1.69f,-.188f,.675f,.467f,.326f);
                    Face(125,x,first+1.47f,.633f,.437f,.358f);
                }
            }
        }
    }
}
