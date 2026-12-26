using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object=UnityEngine.Object;

namespace TT
{
    public sealed partial class Friday
    {
        // The small map and the phone follow the same pedestrian route.
        internal List<Vector3> RadarTrack=>path;
        internal float RadarMetres=>range;
        internal string RadarStreet=>Compact(currentStreet);
    }

    /// <summary>
    /// A small relief map, independent of the lighting and visibility of the
    /// main camera. Capture source filters before IbiFacades installs its LODs.
    /// </summary>
    public sealed class RadarIbi
    {
        const int Layer=29;
        const float Origin=-4500f,Vertical=.54f,Pitch=67f;
        const float Width=220,Height=190,MapW=216,MapH=162;
        const float HalfView=39,Scale=MapH/(2*HalfView);
        const float Bank=11;
        const float Local=106f;
        const int Weapon=0,Ammo=1,Rival=2,Goal=3,Ally=4,Kit=5,Down=6;
        const int Types=Down+1,Arrow=Types,Compass=Arrow+1,LegendMax=5;
#if UNITY_WEBGL && !UNITY_EDITOR
        const int Sampling=2;
        const float Interval=.106f;
#else
        const int Sampling=3;
        const float Interval=.077f;
#endif
        readonly Friday game;
        readonly List<Source> sources=new List<Source>();
        readonly List<Vector3> positions=new List<Vector3>(45000);
        readonly List<Color32> colors=new List<Color32>(45000);
        readonly List<int> indices=new List<int>(56000);
        readonly List<Vector3> verts=new List<Vector3>();
        readonly List<Vector2> texcoords=new List<Vector2>();
        readonly List<Marker> markers=new List<Marker>(64);
        readonly List<Vector2> occupied=new List<Vector2>(36);
        readonly Vector3[] closest=new Vector3[Types];
        readonly float[] ranges=new float[Types];
        readonly Texture2D[] icons=new Texture2D[Compass+1];
        readonly string[] labels=new string[Types];
        readonly int[] lastMetres=new int[Types];
        static readonly int[] Priority={Goal,Down,Kit,Weapon,Ammo,Rival,Ally};
        static readonly Color Ink=Colour(0x0C1726),Slate=Colour(0x213448),Accent=Colour(0x61EADB),
            Sand=Colour(0xFFE9C7),Ivory=Colour(0xFAF8EE),Gold=Colour(0xFFC154);
        static readonly Color[] Hues={Colour(0xFFE7AB),Colour(0xB4EA76),Colour(0xFF5869),
                                     Gold,Colour(0x6CB8FF),Colour(0x3BE1CE),Colour(0xFF933C),Accent,Ivory};
        static readonly Color32[] Land=Palette();
        readonly GameObject stage;
        readonly Camera survey;
        readonly Material paint;
        readonly Mesh map;
        readonly RenderTexture buffer;
        readonly GUIContent content=new GUIContent();
        GUIStyle caption;
        Vector3 anchor,origin,bearing,right,up;
        Vector2 centre,offset;
        bool built,drawn,disposed;
        float clock,rememberedYaw=1000;
        int goalIndex=-1,heading=-1;
        string headingText="",street="";
        float labelTime;
        sealed class Source
        {
            public Mesh mesh;
            public Bounds limits;
            public int layer;
            public List<Piece> parsed;
        }
        struct Marker { public Vector3 point; public int kind; }
        struct Piece
        {
            public Vector3 a,b,c,d,lo,hi;
            public int kind;
        }
        static Color32 Colour(int rgb,byte kind=255)=>new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,kind);
        static Color32[] Palette()
        {
            var p=new Color32[64];
            for(int i=0;i<p.Length;i++)p[i]=Colour(0x455462);
            p[16]=Colour(0x172D42,1);p[17]=Colour(0x7C9695,1);
            p[19]=Colour(0x8B8176,2);p[20]=Colour(0x526372,1);
            p[21]=Colour(0x908679,2);p[22]=Colour(0x38485A,1);
            p[23]=Colour(0xB2B4A3,1);p[32]=Colour(0x296659,3);
            p[33]=Colour(0x2F6959,3);p[34]=Colour(0x367E67,3);
            p[35]=Colour(0x397769,3);p[38]=Colour(0x286458,3);
            p[48]=Colour(0x278CA3,4);p[54]=Colour(0x374957,1);
            p[59]=Colour(0x9E8762,2);
            return p;
        }

        public RadarIbi(Friday game)
        {
            this.game=game;
            ClearMarkers();
            var shader=Resources.Load<Shader>("RadarIbi");
            if(!game || !game.city || !shader || !shader.isSupported)return;
            // Do not sample the main camera or draw any city renderers again.
            // Source geometry is decoded on approach, never per HUD repaint.
            foreach(var filter in game.city.GetComponentsInChildren<MeshFilter>(true))
            {
                Mesh mesh=filter.sharedMesh;
                if(!mesh || !mesh.isReadable)continue;
                int id=-1;
                string name=mesh.name;
                if(filter.gameObject.layer==8)
                {
                    int open=name.LastIndexOf('['),end=name.LastIndexOf(']');
                    if(open<0 || end<=open+1 || !int.TryParse(name.Substring(open+1,end-open-1),out int tag))continue;
                    id=tag-10;
                    if(id<0 || id>=Land.Length)continue;
                }
                else if(!name.EndsWith("[0]",System.StringComparison.Ordinal))continue;
                sources.Add(new Source{mesh=mesh,layer=id,limits=mesh.bounds});
            }
            paint=new Material(shader){name="Ibi · Relieve cartográfico",hideFlags=HideFlags.DontSave};
            paint.SetTexture("_Stone",Resources.Load<Texture2D>("concrete_floor_worn_001"));
            paint.SetTexture("_Clay",Resources.Load<Texture2D>("clay_roof_tiles_02"));
            map=new Mesh{name="Ibi · Radio de calle",indexFormat=IndexFormat.UInt32,hideFlags=HideFlags.DontSave};
            map.MarkDynamic();
            stage=new GameObject("Ibi · Miniatura de navegación"){layer=Layer,hideFlags=HideFlags.DontSave};
            stage.transform.position=new Vector3(0,Origin,0);
            stage.transform.localScale=new Vector3(1,Vertical,1);
            stage.AddComponent<MeshFilter>().sharedMesh=map;
            var draw=stage.AddComponent<MeshRenderer>();
            draw.sharedMaterial=paint;
            draw.receiveShadows=false;draw.shadowCastingMode=ShadowCastingMode.Off;
            draw.lightProbeUsage=LightProbeUsage.Off;
            draw.reflectionProbeUsage=ReflectionProbeUsage.Off;
            draw.motionVectorGenerationMode=MotionVectorGenerationMode.ForceNoMotion;
            buffer=new RenderTexture((int)MapW*Sampling,(int)MapH*Sampling,24,RenderTextureFormat.ARGB32)
            {
                name="Ibi · Plano local",hideFlags=HideFlags.DontSave,filterMode=FilterMode.Bilinear,
                wrapMode=TextureWrapMode.Clamp,useMipMap=false,antiAliasing=1
            };
            buffer.Create();
            var rig=new GameObject("Ibi · Cámara del plano"){hideFlags=HideFlags.DontSave};
            survey=rig.AddComponent<Camera>();survey.enabled=false;
            survey.cullingMask=1<<Layer;
            survey.allowHDR=false;survey.allowMSAA=false;
            survey.backgroundColor=Colour(0x172C41);survey.clearFlags=CameraClearFlags.SolidColor;
            survey.depth=-79;survey.orthographic=true;survey.orthographicSize=HalfView;
            survey.nearClipPlane=.1f;survey.farClipPlane=350;
            survey.targetTexture=buffer;survey.aspect=MapW/MapH;
            var pipeline=survey.GetUniversalAdditionalCameraData();
            pipeline.renderPostProcessing=false;
            pipeline.renderShadows=false;pipeline.requiresDepthTexture=false;pipeline.requiresColorTexture=false;
            pipeline.antialiasing=AntialiasingMode.None;
            pipeline.volumeLayerMask=0;
            RenderPipelineManager.endCameraRendering+=AfterRender;
            for(int i=0;i<icons.Length;i++)icons[i]=Icon(i);
        }
        void AfterRender(ScriptableRenderContext context,Camera rendered)
        {
            if(rendered!=survey || disposed)return;
            survey.enabled=false;
            drawn=true;
        }
        public void Dispose()
        {
            if(disposed)return;
            disposed=true;
            RenderPipelineManager.endCameraRendering-=AfterRender;
            if(survey)
            {
                survey.enabled=false;survey.targetTexture=null;
                Object.Destroy(survey.gameObject);
            }
            if(buffer){buffer.Release();Object.Destroy(buffer);}
            if(stage)Object.Destroy(stage);
            if(map)Object.Destroy(map);
            if(paint)Object.Destroy(paint);
            foreach(var icon in icons)if(icon)Object.Destroy(icon);
            sources.Clear();markers.Clear();
        }
        public void ClearMarkers()
        {
            markers.Clear();goalIndex=-1;
            for(int i=0;i<ranges.Length;i++)ranges[i]=float.MaxValue;
        }
        /// <summary>0 weapon, 1 ammunition, 2 opponent, 3 waypoint, 4 ally, 5 revive kit, 6 downed ally.</summary>
        public void Mark(Vector3 pos,int type)
        {
            if(type<0 || type>=Types || disposed)return;
            markers.Add(new Marker{point=pos,kind=type});
        }
        static float Planar(Vector3 d)=>d.x*d.x+d.z*d.z;
        public void Tick(float dt)
        {
            if(disposed || !survey || !game.player)return;
            Vector3 p=game.player.position;
            for(int type=0;type<ranges.Length;type++)ranges[type]=float.MaxValue;
            goalIndex=-1;
            for(int i=0;i<markers.Count;i++)
            {
                Marker m=markers[i];float sq=Planar(m.point-p);
                if(sq>=ranges[m.kind])continue;
                ranges[m.kind]=sq;closest[m.kind]=m.point;
                if(m.kind==Goal)goalIndex=i;
            }
            clock+=dt;
            float yaw=game.player.eulerAngles.y;
            float turn=Mathf.Abs(Mathf.DeltaAngle(yaw,rememberedYaw));
            bool warp=!drawn || Planar(p-origin)>625;
            if(!warp && (clock<Interval || turn<.45f && Planar(p-origin)<.033f && Mathf.Abs(p.y-origin.y)<.8f))
                return;
            clock=0;
            if(!built || Planar(p-anchor)>24*24)
            {
                anchor=p;
                Rebuild();built=true;
            }
            rememberedYaw=yaw;
            origin=p;
            Quaternion angle=Quaternion.Euler(Pitch,yaw,0);
            right=angle*Vector3.left;up=angle*Vector3.up;
            bearing=Quaternion.Euler(0,yaw,0)*Vector3.forward;
            var focus=new Vector3(p.x,Origin+p.y*Vertical,p.z)+bearing*Bank;
            survey.transform.SetPositionAndRotation(focus-angle*Vector3.forward*168,angle);
            if(!buffer.IsCreated())buffer.Create();
            survey.enabled=true;
        }
        static int Tag(Vector2 p)=>(int)(p.x*8)+(int)(p.y*16)*8;
        void Decode(Source source)
        {
            var mesh=source.mesh;
            source.parsed=new List<Piece>(64);
            mesh.GetVertices(verts);
            if(source.layer>=0)
            {
                for(int i=0;i+2<verts.Count;i+=3)
                    AddPiece(source,verts[i],verts[i+1],verts[i+2],default,source.layer);
                return;
            }
            mesh.GetUVs(0,texcoords);
            if(texcoords.Count!=verts.Count)return;
            bool residential=false;
            for(int i=0;i<texcoords.Count;i++)
            {
                int k=Tag(texcoords[i]);
                if(k>=64 && k<=119){residential=true;break;}
            }
            if(!residential)return;
            // Surface uses three vertices per roof triangle. Quad uses four
            // vertices per wall, with a vertical first edge. Skip all glazing,
            // doors, railings and utility fittings at this scale.
            for(int i=0;i+2<verts.Count;)
            {
                int k=Tag(texcoords[i]);
                if(texcoords[i].x!=texcoords[i+1].x)
                {
                    if(k==11 || k==12 || k==18)
                        AddPiece(source,verts[i],verts[i+1],verts[i+2],default,64+k);
                    i+=3;continue;
                }
                if(i+3<verts.Count && (k>=64 && k<72 || k==18 || k==27) &&
                   verts[i+1].y-verts[i].y>1.5f && Planar(verts[i+3]-verts[i])>.005f &&
                   !(k==18 && Mathf.Abs(verts[i+1].y-verts[i].y-3)<.001f))
                    AddPiece(source,verts[i],verts[i+1],verts[i+2],verts[i+3],128+k);
                i+=4;
            }
        }
        static void AddPiece(Source s,Vector3 a,Vector3 b,Vector3 c,Vector3 d,int kind)
        {
            Vector3 lo=Vector3.Min(a,Vector3.Min(b,c));
            Vector3 hi=Vector3.Max(a,Vector3.Max(b,c));
            if(kind>=128){lo=Vector3.Min(lo,d);hi=Vector3.Max(hi,d);}
            s.parsed.Add(new Piece{a=a,b=b,c=c,d=d,kind=kind,lo=lo,hi=hi});
        }
        void Vertex(Vector3 p,Color32 c)
        {
            positions.Add(p);colors.Add(c);
        }
        void Triangle(Vector3 a,Vector3 b,Vector3 c,Color32 ink)
        {
            int k=positions.Count;
            Vertex(a,ink);Vertex(b,ink);Vertex(c,ink);
            indices.Add(k);indices.Add(k+1);indices.Add(k+2);
        }
        void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color32 ink)
        {
            int k=positions.Count;
            Vertex(a,ink);Vertex(b,ink);Vertex(c,ink);Vertex(d,ink);
            indices.Add(k);indices.Add(k+1);indices.Add(k+2);
            indices.Add(k);indices.Add(k+2);indices.Add(k+3);
        }
        void Wall(Vector3 a,Vector3 b,Vector3 c,Vector3 d)
        {
            Vector3 n=Vector3.Cross(Vector3.up,c-b).normalized;
            float light=.48f+.51f*(n.x*.68f-n.z*.72f);
            int k=positions.Count;
            var basePaint=(Color32)Color.Lerp(Colour(0x2A3040),Colour(0x565863),light);
            var highPaint=(Color32)Color.Lerp(Colour(0x644E45),Colour(0xAA8A71),light);
            basePaint.a=7;highPaint.a=7;
            Vertex(a,basePaint);Vertex(b,highPaint);Vertex(c,highPaint);Vertex(d,basePaint);
            indices.Add(k);indices.Add(k+1);indices.Add(k+2);
            indices.Add(k);indices.Add(k+2);indices.Add(k+3);
            // A fine ridge around the perimeter separates adjoining roofs.
            Vector3 u=Vector3.up*.067f;
            Quad(b+u,c+u,c+u-n*.30f,b+u-n*.30f,Colour(0xF5D6A9,8));
        }
        void Rebuild()
        {
            positions.Clear();colors.Clear();indices.Clear();
            foreach(var source in sources)
            {
                float d=source.limits.SqrDistance(new Vector3(anchor.x,source.limits.center.y,anchor.z));
                if(d>Local*Local*2)
                {
                    if(d>340*340)source.parsed=null;
                    continue;
                }
                if(!source.mesh)continue;
                if(source.parsed==null)Decode(source);
                foreach(var piece in source.parsed)
                {
                    if(piece.hi.x<anchor.x-Local || piece.lo.x>anchor.x+Local ||
                       piece.hi.z<anchor.z-Local || piece.lo.z>anchor.z+Local)continue;
                    if(piece.kind<64)Triangle(piece.a,piece.b,piece.c,Land[piece.kind]);
                    else if(piece.kind<128)
                    {
                        Color32 pigment=piece.kind==75?Colour(0xC28768,5):
                            piece.kind==76?Colour(0xD4A67C,5):Colour(0x8EA0A8,6);
                        Triangle(piece.a,piece.b,piece.c,pigment);
                    }
                    else Wall(piece.a,piece.b,piece.c,piece.d);
                }
            }
            Landmarks();
            map.Clear();
            map.SetVertices(positions);map.SetColors(colors);map.SetTriangles(indices,0);
        }
        void Pavilion(Vector3 p,Vector3 r,Vector3 d,float height)
        {
            Vector3 a=p-r-d,b=p+r-d,c=p+r+d,e=p-r+d,u=Vector3.up*height;
            Wall(a,a+u,b+u,b);Wall(b,b+u,c+u,c);
            Wall(c,c+u,e+u,e);Wall(e,e+u,a+u,a);
            Quad(a+u,b+u,c+u,e+u,Colour(0xE2B477,5));
        }
        void Cap(Vector3 p,float radius,float height,Color32 paint,int count=8)
        {
            Vector3 a=p+Vector3.right*radius,peak=p+Vector3.up*height;
            for(int i=1;i<=count;i++)
            {
                float t=2*Mathf.PI*i/count;
                Vector3 b=p+new Vector3(Mathf.Cos(t),0,Mathf.Sin(t))*radius;
                float gain=.86f+.14f*Mathf.Cos(t+1.147f);
                Triangle(a,b,peak,new Color32((byte)(paint.r*gain),(byte)(paint.g*gain),(byte)(paint.b*gain),paint.a));
                a=b;
            }
        }
        void Landmarks()
        {
            if(game.city.trees!=null)foreach(var p in game.city.trees)
            {
                if(Planar(p-anchor)>Local*Local)continue;
                float size=1.279f+.43f*Mathf.Sin(p.z*.64f+p.x*.39f);
                Cap(p+Vector3.up*.29f,size*1.17f,.07f,Colour(0x1C403C,3),7);
                Cap(p+Vector3.up*3.1f,size,2.4f,Colour(0x488A6D,3),7);
            }
            if(game.city.decorative!=null)foreach(var p in game.city.decorative)
            {
                if(Planar(p-anchor)>Local*Local)continue;
                Cap(p+Vector3.up*.65f,1.96f,.03f,Colour(0xE7CEA0,8),12);
                Cap(p+Vector3.up*.723f,1.52f,.03f,Colour(0x4ABED3,4),12);
                Cap(p+Vector3.up*.83f,.64f,2.52f,Colour(0xECBA81,8),8);
            }
            // These landmarks are modelled separately in Town and therefore
            // have no roof triangles among the cadastral lots.
            Vector3 church=new Vector3(93.76f,Friday.Points[4].y,-202.94f);
            if(Planar(church-anchor)<147*147)
            {
                Vector3 axis=new Vector3(.972f,0,.235f).normalized;
                Vector3 dir=Vector3.Cross(Vector3.up,axis);
                Pavilion(church+axis*10,dir*8,axis*10,13);
                Pavilion(church+axis*33,dir*12,axis*14.5f,12.7f);
                Cap(church+axis*9+Vector3.up*14.5f,5.48f,7.44f,Colour(0x519ABA,6),12);
                Cap(church+axis*27+Vector3.up*14.2f,8.48f,8.66f,Colour(0x337FAD,6),12);
                for(int s=-1;s<=1;s+=2)
                {
                    Vector3 tower=church+axis*4+dir*(s<0?-8.56f:9.9f);
                    Pavilion(tower,dir*2.7f,axis*3.07f,21.25f);
                    Cap(tower+Vector3.up*21.29f,4.14f,5.6f,Colour(0xCF7C59,5),4);
                }
            }
            Vector3 pond=Friday.Points[3]+new Vector3(14,.25f,10);
            if(Planar(pond-anchor)<Local*Local)
            {
                Cap(pond,6.56f,.03f,Colour(0xB9AA87,2),18);
                Cap(pond+Vector3.up*.11f,6.07f,.04f,Colour(0x4FABC0,4),18);
            }
        }

        static bool Within(float x,float y,float a,float b,float w,float h)
            =>Mathf.Abs(x-a)<=w && Mathf.Abs(y-b)<=h;
        static bool Circle(float x,float y,float cx,float cy,float radius)
            =>(x-cx)*(x-cx)+(y-cy)*(y-cy)<radius*radius;
        static readonly Color32 Clear=new Color32(0,0,0,0);
        static Color32 Symbol(int kind,float x,float y)
        {
            float ax=Mathf.Abs(x),ay=Mathf.Abs(y),r=x*x+y*y;
            Color32 black=Colour(0x0B1927),light=Colour(0xFFFFEF),accent=Hues[kind];
            if(kind==Arrow)
            {
                float h=y+.39f+.49f*ax,w=(.778f-y)*.467f-ax;
                if(h<-.125f || w<-.161f || y<-.887f)return Clear;
                if(h<0 || w<0)return black;
                if(h<.13f || w<.157f)return light;
                return accent;
            }
            if(kind==Compass)
            {
                if(r>.99f)return Clear;
                if(r>.862f)return Colour(0xC6DCD6);
                if(ax<(.85f-ay)*.354f)return y>0?Colour(0xFF7050):light;
                if((ax<.024f || ay<.024f) && r>.51f)return Colour(0xABC3C9);
                return black;
            }
            if(kind==Goal)
            {
                float dia=ax+ay;
                if(dia>1)return Clear;
                if(dia>.836f)return black;
                if(dia>.465f)return accent;
                return dia>.213f?black:light;
            }
            if(kind==Rival)
            {
                float edge=.63f-1.42f*ax+y;
                if(edge<-.233f || y>.56f)return Clear;
                if(edge<.013f || y>.421f)return black;
                return accent;
            }
            if(kind==Down)
            {
                // A warning diamond remains distinct from the friendly circle at 13 px.
                float edge=ax+ay;
                if(edge>1.09f)return Clear;
                if(edge>.91f)return black;
                if((ax<.118f && y>-.078f && y<.55f) || Circle(x,y,0,-.344f,.137f))return black;
                return accent;
            }
            if(r>.978f)return Clear;
            if(r>.73f)return black;
            if(kind==Kit)
            {
                if(ax<.18f && ay<.55f || ax<.55f && ay<.18f)return Colour(0xFFFFFF);
                return r>.54f?accent:Colour(0x008577);
            }
            if(kind==Weapon)
            {
                // Compact handgun silhouette, muzzle to the right.
                float u=x*.961f+y*.279f,v=-x*.279f+y*.961f;
                if(Within(u,v,.01f,.189f,.56f,.153f) ||
                   Within(u-.29f*v,v,-.288f,-.187f,.139f,.27f) ||
                   Within(u,v,.02f,-.027f,.052f,.141f) ||
                   Within(u,v,-.073f,-.15f,.127f,.049f)) return black;
            }
            else if(kind==Ammo)
            {
                for(int i=-1;i<=1;i++)
                {
                    float d=Mathf.Abs(x-i*.323f);
                    if(d<.119f && y>-.315f && y<.566f-d*2.17f ||
                       d<.128f && y>-.484f && y<-.374f)return black;
                }
            }
            else if(kind==Ally)
            {
                if(Circle(x,y,0,.223f,.243f) ||
                   y>-.442f && y<-.113f && ax<.384f-.363f*y)return black;
            }
            return accent;
        }
        static Texture2D Icon(int kind)
        {
            const int size=80;
            var image=new Texture2D(size,size,TextureFormat.RGBA32,true,false)
            {
                name="Ibi · Pictograma "+kind,hideFlags=HideFlags.DontSave,
                wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear
            };
            var pixels=new Color32[size*size];
            for(int y=0;y<size;y++)for(int x=0;x<size;x++)
                pixels[y*size+x]=Symbol(kind,(x+.5f)*2/size-1,(y+.5f)*2/size-1);
            image.SetPixels32(pixels);image.Apply(true,true);return image;
        }
        static void RectInk(float x,float y,float w,float h,Color ink)
        {
            GUI.color=ink.linear;
            GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
            GUI.color=Color.white;
        }
        void Stamp(int symbol,Vector2 p,float size,float degrees=0)
        {
            if(Mathf.Abs(degrees)<.06f)
            {
                GUI.DrawTexture(new Rect(p.x-size*.5f,p.y-size*.5f,size,size),icons[symbol]);return;
            }
            var matrix=GUI.matrix;
            GUI.matrix=matrix*Matrix4x4.TRS(p,Quaternion.Euler(0,0,degrees),Vector3.one);
            GUI.DrawTexture(new Rect(-size*.5f,-size*.5f,size,size),icons[symbol]);
            GUI.matrix=matrix;
        }
        void Label(float x,float y,float w,float h,string title,int size,Color color,TextAnchor anchor=TextAnchor.MiddleCenter)
        {
            if(caption==null)
                caption=new GUIStyle(GUI.skin.label)
                {
                    fontStyle=FontStyle.Bold,padding=new RectOffset(0,0,0,0),
                    clipping=TextClipping.Clip,wordWrap=false,richText=false
                };
            caption.fontSize=size;caption.normal.textColor=color;caption.alignment=anchor;
            content.text=title;
            GUI.Label(new Rect(x,y,w,h),content,caption);
        }
        static void Line(Vector2 a,Vector2 b,float width,Color color)
        {
            var v=b-a;
            if(v.sqrMagnitude<.01f)return;
            var m=GUI.matrix;
            GUI.matrix=m*Matrix4x4.TRS(a,Quaternion.Euler(0,0,Mathf.Atan2(v.y,v.x)*Mathf.Rad2Deg),Vector3.one);
            RectInk(0,-width*.5f,v.magnitude,width,color);GUI.matrix=m;
        }
        static bool ClipHalf(float p,float q,ref float a,ref float b)
        {
            if(Mathf.Abs(p)<.00001f)return q>=0;
            float t=q/p;
            if(p<0)a=Mathf.Max(a,t);else b=Mathf.Min(b,t);
            return a<=b;
        }
        bool Inset(ref Vector2 a,ref Vector2 b,float pad)
        {
            Vector2 d=b-a;
            float lo=0,hi=1,rx=MapW*.5f-pad,ry=MapH*.5f-pad;
            if(!ClipHalf(-d.x,rx+a.x-centre.x,ref lo,ref hi) ||
               !ClipHalf( d.x,rx-a.x+centre.x,ref lo,ref hi) ||
               !ClipHalf(-d.y,ry+a.y-centre.y,ref lo,ref hi) ||
               !ClipHalf( d.y,ry-a.y+centre.y,ref lo,ref hi))return false;
            b=a+d*hi;a+=d*lo;
            return true;
        }
        Vector2 Project(Vector3 point)
        {
            Vector3 v=point-origin-bearing*Bank;
            v.y*=Vertical;
            return centre+new Vector2(Vector3.Dot(v,right),-Vector3.Dot(v,up))*Scale;
        }
        bool Following()
        {
            if(goalIndex<0 || game.RadarTrack.Count<2)return false;
            return Planar(game.RadarTrack[game.RadarTrack.Count-1]-closest[Goal])<6.25f;
        }
        void Perimeter()
        {
            var p=game.player.position;
            float metres=Termino.Margin(p);
            if(metres>88)return;
            var ring=Termino.Ring;
            for(int i=0;i<ring.Length;i++){
                var from=ring[i];var to=ring[(i+1)%ring.Length];
                Vector2 a=Project(new Vector3(from.x,p.y,from.y));
                Vector2 b=Project(new Vector3(to.x,p.y,to.y));
                if(!Inset(ref a,ref b,3))continue;
                Line(a,b,5f,Ink);
                Line(a,b,2.4f,Gold);
            }
            if(metres>48)return;
            RectInk(475,133,330,31,Ink);
            RectInk(475,133,3,31,Gold);
            Label(490,134,310,28,metres<=2?"LÍMITE DE IBI    /    Vuelve al pueblo":
                "LÍMITE DE IBI    /    "+Mathf.CeilToInt(metres)+" m",16,Gold);
        }
        void Route()
        {
            if(!Following())return;
            var path=game.RadarTrack;
            int count=Mathf.Min(path.Count,36);
            for(int line=0;line<2;line++)
            {
                for(int i=1;i<count;i++)
                {
                    var a=Project(i==1?game.player.position:path[i-1]);
                    var b=Project(path[i]);
                    if(!Inset(ref a,ref b,3))continue;
                    Line(a,b,line==0?4.6f:2.24f,line==0?Ink:Accent);
                }
            }
        }
        bool Free(Vector2 p,float space)
        {
            foreach(var q in occupied)if((p-q).sqrMagnitude<space*space)return false;
            return true;
        }
        void Pin(Vector3 position,int kind,bool important,Vector2 me)
        {
            var p=Project(position);var q=p-centre;
            bool rescue=kind==Down || kind==Kit;
            bool beyond=Mathf.Abs(q.x)>MapW*.5f-11 || Mathf.Abs(q.y)>MapH*.5f-11;
            if(beyond)
            {
                if(!important || kind!=Goal && kind!=Ally && !rescue)return;
                Vector2 from=me;
                if(!Inset(ref from,ref p,11))return;
            }
            if((rescue || kind==Ally) && important)
            {
                // All teammates and the nearest kit take priority over loot.
                // A short leader points back from the displaced icon to its true position.
                if(beyond||kind==Ally||kind==Down)
                {
                    if(p.y<offset.y+31 && p.x>offset.x+MapW-74)p.y=offset.y+34;
                    if(p.y<offset.y+45 && p.x<offset.x+43)p.y=offset.y+46;
                    if(p.y>offset.y+MapH-28 && p.x<offset.x+67)p.y=offset.y+MapH-31;
                }
                var start=p;
                if(!Free(p,19))
                {
                    Vector2 aim=p-me;
                    aim=aim.sqrMagnitude>.04f?aim.normalized:Vector2.up;
                    for(int i=0;i<24;i++)
                    {
                        float angle=(i%2==0?1:-1)*((i+1)/2)*Mathf.PI*.25f;
                        float c=Mathf.Cos(angle),s=Mathf.Sin(angle);
                        Vector2 next=start+new Vector2(aim.x*c-aim.y*s,aim.x*s+aim.y*c)*(20+20*(i/8));
                        if(next.y<offset.y+31 && next.x>offset.x+MapW-74 ||
                           next.y<offset.y+45 && next.x<offset.x+43 ||
                           next.y>offset.y+MapH-28 && next.x<offset.x+67)continue;
                        if(Mathf.Abs(next.x-centre.x)>MapW*.5f-11 || Mathf.Abs(next.y-centre.y)>MapH*.5f-11 || !Free(next,19))continue;
                        p=next;break;
                    }
                    Line(start,p,3,Ink);Line(start,p,1.4f,Hues[kind]);
                }
                Stamp(kind,p,kind==Down?20+Mathf.Sin(Time.unscaledTime*5):18);
            }
            else if(kind==Goal)
            {
                if((p-me).sqrMagnitude<100)return;
                // Keep a distant waypoint clear of the bearing and scale.
                if(beyond)
                {
                    if(p.y<offset.y+31 && p.x>offset.x+MapW-74)p.y=offset.y+34;
                    if(p.y<offset.y+45 && p.x<offset.x+43)p.y=offset.y+46;
                    if(p.y>offset.y+MapH-28 && p.x<offset.x+67)p.y=offset.y+MapH-31;
                }
                if(beyond)
                {
                    Vector2 aim=(Project(position)-me).normalized;
                    Vector2 flank=new Vector2(-aim.y,aim.x);
                    var tip=p+aim*9;
                    Line(tip,p+aim*5+flank*3.5f,2,Gold);
                    Line(tip,p+aim*5-flank*3.5f,2,Gold);
                }
                Stamp(Goal,p,18.3f+Mathf.Sin(Time.unscaledTime*3)*1.5f);
            }
            else
            {
                float size=kind==Rival?14:important?16:13;
                if(!Free(p,important?9.8f:13.6f) || occupied.Count>36)return;
                Stamp(kind,p,size);
            }
            occupied.Add(p);
        }
        readonly string[] brief=new string[Types];
        string DistanceLabel(int kind,bool shortUnits=false)
        {
            float metres=kind==Goal && Following()?game.RadarMetres:Mathf.Sqrt(ranges[kind]);
            int m=Mathf.Max(0,Mathf.RoundToInt(metres));
            if(labels[kind]==null || m!=lastMetres[kind])
            {
                lastMetres[kind]=m;
                labels[kind]=m>999?(m*.001f).ToString("0.0")+" km":m+" m";
                brief[kind]=m>999?Mathf.RoundToInt(m*.001f)+"km":m+"m";
            }
            return shortUnits?brief[kind]:labels[kind];
        }
        void Legend(float x,float y)
        {
            int entries=0;
            foreach(int kind in Priority)if(ranges[kind]!=float.MaxValue)entries++;
            if(entries<=1)
            {
                float start=x+7;
                if(entries==1)
                {
                    foreach(int kind in Priority)
                    {
                        if(ranges[kind]==float.MaxValue)continue;
                        Stamp(kind,new Vector2(x+13,y+12),16);
                        Label(x+24,y,59,23,DistanceLabel(kind),12,Hues[kind],TextAnchor.MiddleLeft);
                        start=x+82;
                    }
                }
                if(Time.unscaledTime>=labelTime)
                {
                    labelTime=Time.unscaledTime+.31f;
                    string road=game.RadarStreet;
                    int max=entries==0?27:18;
                    if(string.IsNullOrEmpty(road))road="Ibi";
                    street=road.Length>max?road.Substring(0,max-1)+"…":road;
                }
                Label(start,y,x+Width-start-8,23,street,12,Ivory,TextAnchor.MiddleRight);
                return;
            }
            // A downed teammate takes the team distance slot when all six
            // combat categories are present. Standing allies stay on the map.
            entries=Mathf.Min(entries,LegendMax);
            float slot=(Width-6)/entries;int j=0;
            foreach(int kind in Priority)
            {
                if(ranges[kind]==float.MaxValue)continue;
                float at=x+3+j*slot;
                if(j>0)RectInk(at,y+6,1,11,Slate);
                Stamp(kind,new Vector2(at+8.5f,y+11.5f),entries>4?14:15);
                string distance=DistanceLabel(kind,entries>3);
                int font=entries<4?12:11;
                if(entries==5 || entries==4 && distance.Length>=5)font=10;
                float room=slot-17;
                content.text=distance;
                if(caption!=null)
                {
                    caption.fontSize=font;
                    while(font>8 && caption.CalcSize(content).x>room)caption.fontSize=--font;
                }
                Label(at+16,y,room,23,distance,font,Hues[kind]);
                if(++j==entries)break;
            }
        }
        static readonly string[] Cardinal={"N","NE","E","SE","S","SO","O","NO"};
        void Instruments(float x,float y)
        {
            var n=new Vector2(-right.z,up.z).normalized;
            var hub=new Vector2(x+21,y+21);
            Stamp(Compass,hub,25,Mathf.Atan2(n.x,-n.y)*Mathf.Rad2Deg);
            var pole=hub+n*13.4f;
            RectInk(pole.x-5,pole.y-5,10,11,Ink);
            Label(pole.x-6,pole.y-6,12,12,"N",10,Ivory);
            int degrees=(540-Mathf.RoundToInt(rememberedYaw))%360;
            if(heading!=degrees)
            {
                heading=degrees;
                headingText=Cardinal[((degrees+22)/45)%8]+"  "+degrees.ToString("000")+"°";
            }
            RectInk(x+Width-64,y+7,57,17,Ink);
            Label(x+Width-64,y+7,57,17,headingText,11,Ivory);
            float span=Scale*10;
            float sx=x+8,sy=y+MapH-17;
            RectInk(sx-2,sy-2,span+35,16,Ink);
            RectInk(sx+2,sy+8,span,1.3f,Sand);
            RectInk(sx+2,sy+4,1.3f,5,Sand);
            RectInk(sx+span+1,sy+4,1.3f,5,Sand);
            Label(sx+span+2,sy-1,31,14,"10 m",10,Ivory);
        }
        public void Draw(float x,float y,float scale=1f)
        {
            if(disposed || !drawn || !game.player || !buffer || Event.current.type!=EventType.Repaint)return;
            var oldColor=GUI.color;
            var oldMatrix=GUI.matrix;
            if(scale<.25f)scale=.25f;
            if(Mathf.Abs(scale-1f)>.001f)
            {
                GUI.matrix=oldMatrix*Matrix4x4.TRS(new Vector3(x,y,0),Quaternion.identity,Vector3.one*scale);
                x=0;y=0;
            }
            GUI.color=Color.white;
            offset=new Vector2(x+2,y+2);
            centre=offset+new Vector2(MapW*.5f,MapH*.5f);
            RectInk(x,y,Width,Height,Ink);
            GUI.DrawTextureWithTexCoords(new Rect(offset.x,offset.y,MapW,MapH),buffer,new Rect(1,0,-1,1),false);
            RectInk(x+2,y+MapH+2,MapW,1,Slate);
            RectInk(x+2,y+2,24,1.6f,Accent);
            RectInk(x+2,y+2,1.6f,16,Accent);
            Route();
            Perimeter();
            Instruments(x,y);
            var me=Project(game.player.position);
            occupied.Clear();occupied.Add(me);
            foreach(var m in markers)if(m.kind==Down)Pin(m.point,Down,true,me);
            foreach(var m in markers)if(m.kind==Ally)Pin(m.point,Ally,true,me);
            foreach(int kind in Priority)
                if(kind!=Ally&&kind!=Down&&ranges[kind]!=float.MaxValue)Pin(closest[kind],kind,true,me);
            for(int i=0;i<markers.Count;i++)
            {
                var m=markers[i];
                if(m.kind==Ally||m.kind==Down||m.point==closest[m.kind])continue;
                Pin(m.point,m.kind,false,me);
            }
            if(Mathf.Abs(me.x-centre.x)<MapW*.5f-12 && Mathf.Abs(me.y-centre.y)<MapH*.5f-12)
                Stamp(Arrow,me,24,Mathf.DeltaAngle(rememberedYaw,game.player.eulerAngles.y));
            Legend(x,y+Height-24);
            GUI.matrix=oldMatrix;GUI.color=oldColor;
        }
    }
}
