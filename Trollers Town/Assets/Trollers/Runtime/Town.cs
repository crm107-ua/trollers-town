using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace TT
{
    // Local metres from Plaça de la Palla, +X east and +Z south.
    // Ibi.geojson, © OpenStreetMap contributors (ODbL), Catastro and IGN.
    // ReadMap loads triangulated terrain, streets and building footprints.
    public sealed partial class Town
    {
        static readonly Vector3 U = Vector3.up;
        static Vector3 P(float x, float z) => new Vector3(x, 0, z);
        public static readonly Vector3[] Sites = AtlasRoads.Sites;
        static readonly Vector3[][] streets = AtlasRoads.Streets;
        // A shared graph is used by the physical streets and the phone map.
        public static Vector3[] Route(int from, int to)
        {
            var start = Sites[from];
            var end = Sites[to];
            if (start == end) return new[] {start};
            var score = new Dictionary<Vector3,float> {{start,0}};
            var prev = new Dictionary<Vector3,Vector3>();
            var open = new Queue<Vector3>();
            open.Enqueue(start);
            while(open.Count>0)
            {
                var a = open.Dequeue();
                foreach(var way in streets)
                for(int i=0;i<way.Length;i++) if(way[i] == a)
                for(int j=i-1;j<=i+1;j+=2) {
                    if(j<0 || j>=way.Length) continue;
                    var b = way[j];
                    float d = score[a]+Vector3.Distance(a,b);
                    if(score.TryGetValue(b,out var best) && best<=d) continue;
                    prev[b]=a; score[b]=d; open.Enqueue(b);
                }
            }
            var path = new List<Vector3>{ end };
            while(end!=start) { end = prev[end]; path.Add(end); }
            path.Reverse(); return path.ToArray();
        }

        public readonly List<Vector3> benches = new List<Vector3>();
        public readonly List<Vector3> fountains = new List<Vector3>();
        public readonly List<Vector3> toilets = new List<Vector3>();
        readonly List<Vector3> lamps = new List<Vector3>();
        readonly Light[] lightPool = new Light[8];
        readonly List<Mesh> ownedMeshes = new List<Mesh>();
        readonly List<TextMesh> labels = new List<TextMesh>();
        readonly System.Random dice = new System.Random(198706);
        readonly Material[] mats = new Material[3];
        readonly Dictionary<int,Material> paving = new Dictionary<int,Material>();
        Texture2D atlas;
        Transform scene, walls;
        Font font;
        float nextUpdate;
        bool lastState;
        float Rand(float lo,float hi) => lo+(hi-lo)*(float)dice.NextDouble();
        int Roll(int n) => dice.Next(n);
        bool Chance(float p) => dice.NextDouble()<p;
        static readonly string[] palette = {
            "F9DEAA","E2B183","DC8862","CDC5A6","EDD3B3","DBA469","B56151","F9E8C9", // 0..7 plaster 
            "403441","5A413C","875449","AC5643","DA794E","D9A778","B68968","FFEAC7", // timber, clay
            "343547","77726D","ADA699","CCBEA7","807465","C7AB89","9C8C7A","EEE0C0", // pavement
            "212433","2E3344","436071","64838D","2B605F","4C8782","97ABA0","C1D5C9", // metal
            "213E38","305444","557341","829447","516744","314D38","4F6838","4E3D33", // foliage
            "50EBD0","FFF0CE","FFBF62","FB784F","E74859","B32238","28628B","C9E9E0", // signage
            "377980","5AA6A3","94D5BC","5B5360","766378","90737A","624D50","AFB1BE", // water, mountains
            "785D58","946E58","E18C43","EDD166","337971","243C46","CE5D52","C6744B"
        };
        sealed class Batch
        {
            public List<Vector3> pos = new List<Vector3>();
            public List<Vector3> norm = new List<Vector3>();
            public List<Vector2> uv = new List<Vector2>();
            public List<int> idx = new List<int>();
        }
        readonly Dictionary<Vector3Int,Batch> meshes = new Dictionary<Vector3Int,Batch>();
        Batch batch;
        Vector3 o, xAxis, zAxis;
        void Frame(Vector3 origin, Vector3 forward, int material=0)
        {
            o=origin; zAxis=forward.normalized; xAxis=Vector3.Cross(U,zAxis);
            float sector=material>=10?320:material==4?240:material==5?960:134;
            var key = new Vector3Int(Mathf.FloorToInt(origin.x/sector),material,Mathf.FloorToInt(origin.z/sector));
            if(!meshes.TryGetValue(key,out batch)) meshes.Add(key,batch=new Batch());
        }
        Vector3 At(float x,float y,float z) => o+x*xAxis+y*U+z*zAxis;
        void Quad(int swatch, Vector3 a,Vector3 b,Vector3 c,Vector3 d)
        {
            int k=batch.pos.Count;
            var n = Vector3.Cross(b-a,c-a).normalized;
            batch.pos.Add(a); batch.pos.Add(b); batch.pos.Add(c); batch.pos.Add(d);
            for(int i=0; i<4; i++) batch.norm.Add(n);
            float s=(swatch%8)*.125f+.004f,t=(swatch/8)*.125f+.004f;
            batch.uv.Add(new Vector2(s,t)); batch.uv.Add(new Vector2(s,t+.117f));
            batch.uv.Add(new Vector2(s+.117f,t+.117f)); batch.uv.Add(new Vector2(s+.117f,t));
            batch.idx.Add(k); batch.idx.Add(k+1); batch.idx.Add(k+2);
            batch.idx.Add(k); batch.idx.Add(k+2); batch.idx.Add(k+3);
        }
        void Cuboid(int m,Vector3 p,Vector3 a,Vector3 b,Vector3 c)
        {
            var q=p-a-b-c; var r=p+a-b-c; var s=p+a-b+c; var t=p-a-b+c; b*=2;
            Quad(m,q,q+b,r+b,r); Quad(m,r,r+b,s+b,s); Quad(m,s,s+b,t+b,t);
            Quad(m,t,t+b,q+b,q); Quad(m,q+b,t+b,s+b,r+b); Quad(m,t,q,r,s);
        }
        void Box(int m,float x,float y,float z,float w,float h,float d,bool solid=false)
        {
            var p=At(x,y,z);
            Cuboid(m,p,xAxis*(w/2),U*(h/2),zAxis*(d/2));
            if(solid) Block(p,zAxis,w,h,d);
        }
        void Block(Vector3 p,Vector3 face,float w,float h,float d)
        {
            var v = new GameObject("Volumen");
            v.transform.SetParent(walls,false);
            v.transform.SetPositionAndRotation(p, Quaternion.LookRotation(face));
            v.AddComponent<BoxCollider>().size=new Vector3(w,h,d);
        }
        void Line(int m,Vector3 start,Vector3 end,float t)
        {
            var c=(end-start)/2;
            var a=Vector3.Cross(Mathf.Abs(c.normalized.y)>.99f?Vector3.right:U,c).normalized*(t/2);
            Cuboid(m,(start+end)/2,a,Vector3.Cross(c,a).normalized*(t/2),c);
        }
        void Disk(int m,float x,float y,float z,float bottom,float top,float h,int n=8)
        {
            var p=At(x,y,z);
            var u=U*h;
            var a=xAxis;
            for(int i=1;i<=n;i++) {
                float ang=2*Mathf.PI*i/n;
                var b=xAxis*Mathf.Cos(ang)+zAxis*Mathf.Sin(ang);
                Quad(m,p+bottom*a,p+u+top*a,p+u+top*b,p+bottom*b);
                if(top>0) Quad(m,p+u,p+u+b*top,p+u+a*top,p+u);
                a=b;
            }
        }
        void Write(string value,float x,float y,float z,float scale,int color)
        {
            var g=new GameObject(value);
            g.transform.SetParent(scene,false);
            g.transform.SetPositionAndRotation(At(x,y,z),Quaternion.LookRotation(zAxis));
            var text=g.AddComponent<TextMesh>();
            text.font=font; text.fontSize=64; text.characterSize=scale/5;
            text.alignment=TextAlignment.Center; text.anchor=TextAnchor.MiddleCenter;
            text.fontStyle=FontStyle.Bold;
            ColorUtility.TryParseHtmlString("#"+palette[color],out Color ink);
            text.color=ink; text.text=value;
            var renderer=g.GetComponent<MeshRenderer>();
            renderer.sharedMaterial=font.material;
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            labels.Add(text);
        }
        void Materials()
        {
            font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var shader=Shader.Find("Universal Render Pipeline/Lit");
            if(shader==null) shader=Shader.Find("Universal Render Pipeline/Simple Lit");
            atlas=new Texture2D(512,1024,TextureFormat.RGBA32,false);
            atlas.name="Ibi · Pátinas"; atlas.filterMode=FilterMode.Bilinear;
            var texels=new Color32[512*512];
            for(int i=0;i<palette.Length;i++) {
                ColorUtility.TryParseHtmlString("#"+palette[i],out Color baseColor);
                for(int y=0;y<64;y++) for(int x=0;x<64;x++) {
                    float grain=Rand(.974f,1.022f);
                    if(i==16 || i==22 || i==20 || i==17 || i==18) grain=Rand(.947f,1.051f);
                    if(i==11 && (y%8==0 || x%8==0)) grain*=.84f;
                    if(i==19 || i==21) {
                        if(y%8==0 || (x+8*(y/8))%16==0) grain*=.89f;
                    }
                    Color tone=baseColor*grain; tone.a=1;
                    texels[64*(i%8)+x+512*(64*(i/8)+y)]=tone;
                }
            }
            atlas.SetPixels32(FacadeTextures(texels)); atlas.Apply(false,Application.isPlaying);
            for(int i=0;i<3;i++) {
                var mat=mats[i]=new Material(shader);
                mat.name=new[]{"Fachadas","Farolas","Rótulos"}[i];
                mat.SetTexture("_BaseMap",atlas); mat.SetFloat("_Smoothness",.05f);
                if(i==0) continue;
                mat.EnableKeyword("_EMISSION"); mat.SetTexture("_EmissionMap",atlas);
                mat.SetColor("_EmissionColor",i==2 ? Color.white*.9f : Color.black);
            }
        }
        // Every ground swatch repeats over a four-metre square. All noise uses
        // local integer coordinates so terrain never consumes the prop RNG.
        static float StoneHash(int x,int y,int seed)
        {
            unchecked {
                uint n=(uint)x*0x85ebca6bu+(uint)y*0xc2b2ae35u+(uint)seed*0x27d4eb2du;
                n=(n^(n>>15))*0x2c1b3c6du;
                n=(n^(n>>12))*0x297a2d39u;
                return ((n^(n>>15))&65535)/32767.5f-1;
            }
        }
        static float Mineral(int x,int y,int seed,int scale,int size)
        {
            int i=x/scale,j=y/scale,mask=size/scale-1;
            float u=(x%scale)/(float)scale, v=(y%scale)/(float)scale;
            u=u*u*(3-2*u); v=v*v*(3-2*v);
            int right=(i+1)&mask, below=(j+1)&mask;
            float a=StoneHash(i,j,seed), b=StoneHash(right,j,seed);
            float c=StoneHash(i,below,seed), d=StoneHash(right,below,seed);
            return (a+(b-a)*u)*(1-v)+(c+(d-c)*u)*v;
        }
        Material GroundMaterial(int m)
        {
            if(paving.TryGetValue(m,out var cached)) return cached;
            bool plaza=m==19, pavement=m==20, cobbles=m==21;
            bool blocks=plaza||pavement||cobbles;
            int size=blocks || m==16 ? 512 : 256;
            var texture=new Texture2D(size,size,TextureFormat.RGBA32,true){
                name="Ibi · Paviment "+m, wrapMode=TextureWrapMode.Repeat,
                filterMode=FilterMode.Trilinear, anisoLevel=8
            };
            ColorUtility.TryParseHtmlString("#"+palette[m],out Color baseColor);
            var pixels=new Color32[size*size];
            int height=plaza?64:pavement?32:16;
            for(int y=0;y<size;y++) {
                int row=y/height;
                // Offset alternating courses. A four-metre span fits either
                // four metre-long slabs or five 80 cm slabs with no seam.
                int columns=plaza?(row%3==0?4:5):16;
                float width=(float)size/columns;
                float offset=pavement?0:(row%2)*width*.5f;
                for(int x=0;x<size;x++) {
                    float noise=StoneHash(x,y,m);
                    float cloud=Mineral(x,y,m+3,32,size);
                    float grit=Mineral(x,y,m+5,4,size);
                    float tone=1+.082f*noise+.046f*cloud+.038f*grit;
                    float warmth=0;
                    if(blocks){
                        float sx=x+.5f+offset, sy=y%height+.5f;
                        int column=(int)(sx/width);
                        sx-=column*width;
                        float slab=StoneHash(column%columns,row,m);
                        float edge=Mathf.Min(Mathf.Min(sx,width-sx),Mathf.Min(sy,height-sy));
                        if(cobbles){
                            // Rounded corners and irregular chipping of the small setts.
                            float dx=Mathf.Max(0,3-Mathf.Min(sx,width-sx));
                            float dy=Mathf.Max(0,3-Mathf.Min(sy,height-sy));
                            edge=Mathf.Min(edge,3-Mathf.Sqrt(dx*dx+dy*dy))+.45f*grit;
                        }
                        tone=1+slab*(cobbles?.096f:.058f)+.034f*noise+.028f*grit+.035f*cloud;
                        float gap=(cobbles?.97f:.86f)+.22f*noise+.14f*grit;
                        if(edge<gap) tone*=cobbles?.63f:.72f;
                        else if(edge<gap+1.23f)
                            tone*=sx<gap+1.23f || sy<gap+1.23f ? 1.073f : .939f;
                        warmth=.024f*StoneHash(column%columns,row,m+31);
                    }
                    else if(m==16||m==23){
                        // Aggregate, small pale flecks, and worn painted markings.
                        tone=1+.135f*noise+.069f*grit+.047f*cloud;
                        if(noise>.928f) tone+=m==16?.22f:-.38f;
                    }
                    else if(m==48) tone=1+cloud*.036f+noise*.018f;
                    else if(m==34||m==35||m==38)
                        tone+=.085f*cloud+.064f*grit;
                    var c=baseColor*tone;
                    c.r*=1+warmth; c.b*=1-warmth; c.a=1;
                    pixels[y*size+x]=c;
                }
            }
            texture.SetPixels32(pixels);texture.Apply(true,Application.isPlaying);
            var mat=new Material(mats[0].shader){name="Ibi · Terreny "+m};
            mat.SetTexture("_BaseMap",texture);
            mat.SetFloat("_Smoothness",m==48?.56f:plaza?.17f:.061f);
            paving.Add(m,mat);
            return mat;
        }
        void Flush()
        {
            foreach(var pair in meshes) {
                var key=pair.Key; var b=pair.Value;
                if(b.pos.Count==0) continue;
                var mesh=new Mesh{name="Ibi "+key.x+" · "+key.z+" ["+key.y+"]"};
                if(b.pos.Count>65534) mesh.indexFormat=IndexFormat.UInt32;
                mesh.SetVertices(b.pos);
                bool terrain=key.y>=10;
                if(key.y!=4){
                    mesh.SetNormals(b.norm);
                    if(terrain) {
                        for(int i=0;i<b.pos.Count;i++){
                            var p=b.pos[i]; b.uv[i]=new Vector2(p.x*.25f,p.z*.25f);
                        }
                    } else for(int i=0;i<b.uv.Count;i++){var v=b.uv[i];v.y*=.5f;b.uv[i]=v;}
                    mesh.SetUVs(0,b.uv);
                }
                mesh.SetTriangles(b.idx,0);
                if(Application.isPlaying)mesh.UploadMeshData(true);
                ownedMeshes.Add(mesh);
                var g=new GameObject(mesh.name);
                g.transform.SetParent(scene,false);
                var sector = g.AddComponent<TT.Map.MapSectorTag>();
                // Mesh vertices carry the world metre frame while the batch
                // GameObject itself stays at the scene origin. Sector tags use
                // the mesh bounds center so adjacent lots land in their real
                // hex instead of all collapsing into (0,0).
                sector.Set(TT.Map.HexMapCoordinate.FromWorld(mesh.bounds.center, 192f), key.y == 4 || terrain);
                if(key.y==5) g.layer=9;
                if(terrain || key.y==4){
                    if(terrain)g.layer=8;
                    g.AddComponent<MeshCollider>().sharedMesh=mesh;
                    if(key.y==4) continue;
                }
                g.AddComponent<MeshFilter>().sharedMesh=mesh;
                var r=g.AddComponent<MeshRenderer>();
                r.sharedMaterial=terrain?GroundMaterial(key.y-10):mats[key.y>=3?0:key.y];
                r.lightProbeUsage=LightProbeUsage.Off;
                if(key.y!=0) r.shadowCastingMode=ShadowCastingMode.Off;
            }
            meshes.Clear(); batch=null;
        }
        public void Dispose()
        {
            foreach(var m in ownedMeshes) UnityEngine.Object.Destroy(m);
            foreach(var m in mats) if(m) UnityEngine.Object.Destroy(m);
            foreach(var m in paving.Values) if(m){
                UnityEngine.Object.Destroy(m.GetTexture("_BaseMap"));
                UnityEngine.Object.Destroy(m);
            }
            paving.Clear();
            if(atlas) UnityEngine.Object.Destroy(atlas);
            ownedMeshes.Clear();
        }
        public void Export(BakedTown art, System.Action<UnityEngine.Object> save)
        {
            art.roads=roads;art.trees=trees.ToArray();art.decorative=decorative.ToArray();art.faces=faces.ToArray();
            art.benches=benches.ToArray();art.fountains=fountains.ToArray();
            art.toilets=toilets.ToArray();art.lamps=lamps.ToArray();art.pool=lightPool;
            art.signs=labels.ToArray();art.windows=mats[1];
            save(atlas);
            foreach(var m in mats)save(m);
            foreach(var m in paving.Values){save(m.GetTexture("_BaseMap"));save(m);}
            foreach(var m in ownedMeshes)save(m);
        }
        // AssetBundle sectors loaded after Friday.Attach do not pass through
        // the opening Town.Attach call. Apply the deterministic terrain and
        // support projection to those isolated roots as soon as they arrive.
        // Their arrays are intentionally empty because the late sector carries
        // meshes and colliders, while the scene root owns the gameplay lists.
        public static void ApplyExternalSector(GameObject sector)
        {
            if (!sector || !Resources.Load<TextAsset>("CotasIbi")) return;
            var art = sector.GetComponent<BakedTown>() ?? sector.AddComponent<BakedTown>();
            art.benches = System.Array.Empty<Vector3>();
            art.fountains = System.Array.Empty<Vector3>();
            art.toilets = System.Array.Empty<Vector3>();
            art.lamps = System.Array.Empty<Vector3>();
            art.trees = System.Array.Empty<Vector3>();
            art.decorative = System.Array.Empty<Vector3>();
            art.faces = System.Array.Empty<Vector3>();
            art.roads = System.Array.Empty<StreetInfo>();
            art.pool = System.Array.Empty<Light>();
            art.signs = System.Array.Empty<TextMesh>();
            var ownedMeshes = new List<Mesh>();
            var mdt = Resources.Load<TextAsset>("CotasIbi");
            Physics.SyncTransforms();
            var casco = new CotaCasco(mdt, 0);
            casco.Aplicar(art, ownedMeshes);
            for (int monte = 1; monte < 3; monte++)
                new CotaCasco(mdt, monte, casco).Aplicar(art, ownedMeshes);
        }

        public void Attach(BakedTown art)
        {
            AjustarCotas(art);
            LesHortes.Replantear(art,ownedMeshes);
            FacadeRelief.ObstaculosBanus(art,ownedMeshes);
            FacadeRelief.ReplantearRavalet(art,ownedMeshes);
            FacadeRelief.ReplantearEres(art,ownedMeshes);
            PlazaSolids.Replantear(art);
            PlazaSolids.Alumbrado(art,ownedMeshes);
            DespejarCalzadas(art);
            roads=art.roads;
            if(art.trees!=null)trees.AddRange(art.trees);
            if(art.faces!=null)faces.AddRange(art.faces);
            if(art.decorative!=null)decorative.AddRange(art.decorative);
            benches.AddRange(art.benches);fountains.AddRange(art.fountains);toilets.AddRange(art.toilets);
            lamps.AddRange(art.lamps);labels.AddRange(art.signs);art.pool.CopyTo(lightPool,0);
            RestoreChurch(art);
            AlinearAccesoLucia(art);
            mats[1]=new Material(art.windows);
            foreach(var r in art.GetComponentsInChildren<MeshRenderer>(true))
                if(r.sharedMaterial==art.windows)r.sharedMaterial=mats[1];
        }
        public void Build(Transform parent,TextAsset map)
        {
            scene = new GameObject("Ibi · Viernes").transform;
            scene.SetParent(parent,false);
            walls=new GameObject("Colisiones").transform; walls.SetParent(scene,false);
            Materials();
            ReadMap(map);
            Flush();
            for(int i=0;i<lightPool.Length;i++) {
                var g=new GameObject("Farola activa "+i); g.transform.SetParent(scene,false);
                var l=lightPool[i]=g.AddComponent<Light>();
                l.type=LightType.Point; l.range=10; l.intensity=10;
                l.shadows=LightShadows.None; l.color=new Color(1,.58f,.26f);
                l.enabled=false;
            }
            LightUp(false,0,Vector3.zero);
        }
        readonly float[] distances=new float[8];
        readonly Vector3[] locations=new Vector3[8];
        public void LightUp(bool on,float night01,Vector3 viewer)
        {
            if(Time.unscaledTime<nextUpdate && lastState==on) return;
            nextUpdate=Time.unscaledTime+.26f; lastState=on;
            mats[1].SetColor("_EmissionColor",on ? Color.white*(.8f+night01*1.25f) : Color.black);
            // Letters.shader llega a alfa cero a 80 m. No enviar a la GPU
            // centenares de glifos que ya no pueden leerse a pie de calle.
            foreach(var t in labels) if(t) t.gameObject.SetActive((t.transform.position-viewer).sqrMagnitude<68*68);
            for(int i=0;i<8;i++) distances[i]=6400;
            if(on) foreach(var pos in lamps) {
                float d=(pos-viewer).sqrMagnitude;
                if(d>=distances[7]) continue;
                int j=7;
                while(j>0 && d<distances[j-1]) { distances[j]=distances[j-1]; locations[j]=locations[j-1]; j--; }
                distances[j]=d; locations[j]=pos;
            }
            for(int i=0;i<8;i++) {
                var l=lightPool[i];
                l.enabled=on && distances[i]<6400;
                if(l.enabled) l.transform.position=locations[i];
            }
        }
        void Lamp(Vector3 p,Vector3 f)
        {
            Frame(p,f);
            Disk(25,0,.01f,0,.186f,.12f,.64f,6);
            Box(25,0,2.1f,0,.096f,4.2f,.096f);
            Box(58,0,.66f,0,.24f,.08f,.24f);
            Box(25,0,4.21f,-.41f,.12f,.14f,1.02f);
            Line(25,At(0,3.54f,0),At(0,4.16f,-.67f),.055f);
            Box(24,0,4.15f,-.91f,.6f,.15f,.81f);
            Block(p+U*2,f,.2f,4,.2f);
            Frame(p,f,1);
            Box(42,0,4.01f,-.91f,.54f,.15f,.73f);
            lamps.Add(At(0,3.78f,-.91f));
        }

        void Tree(Vector3 p,bool cypress,float size)
        {
            Frame(p,Vector3.forward);
            trees.Add(p);
            Disk(20,0,.006f,0,.74f*size,.7f*size,.054f);
            Disk(39,0,.04f,0,.17f*size,.1f*size,3.6f*size,6);
            Block(p+U*1.52f,zAxis,.3f*size,3.04f,.3f*size);
            if(cypress) {
                Disk(32,0,.86f*size,0,.35f*size,.82f*size,1.28f*size,7);
                Disk(37,0,2.08f*size,0,.89f*size,.6f*size,2.6f*size,7);
                Disk(33,0,4.43f*size,0,.74f*size,.042f,2.72f*size,7);
            } else {
                float crown=Rand(1.33f,2.23f)*size;
                Disk(32,0,2.22f*size,0,.27f*size,crown,.76f*size,7);
                Disk(33,0,2.95f*size,0,crown,crown*.88f,1.1f*size,7);
                Disk(38,0,4*size,0,crown*.96f,crown*.53f,.82f*size,7);
                Disk(34,size*.41f,3.78f*size,.11f*size,crown*.74f,crown*.29f,.95f*size,7);
            }
        }
        void Bin(Vector3 p,Vector3 f)
        {
            Frame(p,f);
            Disk(25,0,.012f,0,.24f,.28f,.61f);
            Disk(29,0,.61f,0,.29f,.31f,.14f);
            Disk(24,0,.748f,0,.23f,.22f,.01f);
            Block(p+U*.37f,f,.46f,.74f,.46f);
        }
        void Scooter(Vector3 p,Vector3 f)
        {
            Frame(p,f);
            for(int i=-1;i<=1;i+=2) {
                Box(24,.61f*i,.235f,0,.45f,.46f,.19f);
                Box(18,.61f*i,.235f,0,.23f,.21f,.22f);
            }
            int m=Chance(.56f)?44:46;
            Box(m,-.37f,.55f,0,.72f,.41f,.4f);
            Box(24,-.31f,.81f,0,.78f,.15f,.36f);
            Box(m,.2f,.38f,0,.49f,.13f,.34f);
            Line(m,At(.42f,.38f,0),At(.53f,.99f,0),.25f);
            Box(24,.49f,1.1f,0,.12f,.088f,.61f);
            Box(23,.64f,1,0,.12f,.145f,.22f);
            Block(p+U*.53f,f,1.62f,1.07f,.38f);
        }
        void Bench(Vector3 p,Vector3 f)
        {
            benches.Add(p);
            Frame(p,f);
            for(int s=-1;s<=1;s+=2) {
                Box(25,.82f*s,.235f,0,.08f,.45f,.54f);
                Box(25,.82f*s,.74f,.235f,.08f,.7f,.08f);
                Box(25,.82f*s,.65f,-.042f,.08f,.07f,.56f);
            }
            for(int i=0;i<4;i++) {
                Box(56+i%2,0,.47f,-.24f+.14f*i,2.1f,.075f,.124f);
                Box(57+i%2,0,.63f+.136f*i,.2f,2.1f,.111f,.066f);
            }
            Block(p+U*.53f,f,2.04f,1.06f,.58f);
        }
        void Fountain(Vector3 p,Vector3 f)
        {
            fountains.Add(p);faces.Add(f);
            Frame(p,f);
            Disk(17,0,.025f,0,.53f,.44f,.14f);
            Disk(28,0,.14f,0,.24f,.17f,1.26f);
            Disk(58,0,1.38f,0,.25f,.09f,.18f);
            Disk(27,0,.57f,-.28f,.21f,.35f,.2f);
            Disk(49,0,.77f,-.28f,.27f,.27f,.01f);
            Box(13,0,1.16f,-.28f,.086f,.11f,.28f);
            Box(13,0,1.10f,-.39f,.102f,.086f,.081f);
            Box(25,0,1.67f,.18f,.051f,2.8f,.056f);
            Box(28,0,2.18f,.11f,1.08f,.4f,.078f);
            Write("AIGUA",0,2.18f,.06f,.236f,41);
            Block(p+U*.79f,f,.63f,1.6f,.61f);
            Frame(p,f,2);
            Box(40,0,1.945f,.11f,1.075f,.041f,.076f);
            Box(50,0,.923f,-.39f,.025f,.29f,.023f);
        }
        void Toilet(Vector3 p,Vector3 f)
        {
            toilets.Add(p);
            Frame(p,f);
            Box(27,0,1.27f,0,1.69f,2.54f,1.64f,true);
            Box(31,0,2.55f,0,1.79f,.18f,1.8f);
            Box(24,0,1.18f,-.84f,1.34f,2.36f,.076f);
            Box(26,0,1.13f,-.89f,1.2f,2.23f,.066f);
            Box(23,.39f,1.12f,-.96f,.18f,.078f,.09f);
            Box(28,0,1.76f,-.93f,.87f,.52f,.054f);
            Write("WC",0,1.76f,-.969f,.334f,41);
            Frame(p,f,2); Box(40,0,2.39f,-.86f,1.41f,.063f,.049f);
        }

        void Church(Vector3 p)
        {
            Frame(p,new Vector3(.972f,0,.235f));
            Box(1,0,6.23f,10,16,12.46f,20,true);
            Box(5,0,12.55f,10,16.5f,.39f,20.44f);
            Box(12,0,12.92f,10,16.86f,.36f,20.8f);
            // Pediment, entrance arch, wrought iron roof cross.
            Quad(0,At(-7.8f,13,-.04f),At(0,17.4f,-.04f),At(7.8f,13,-.04f),At(-7.8f,13,-.04f));
            for(int s=-1;s<=1;s+=2) {
                Line(15,At(s*8.01f,12.95f,-.28f),At(0,17.55f,-.28f),.39f);
                for(int j=0;j<2;j++) {
                    float x=s*(3.46f+j*3.21f);
                    Box(15,x,6.35f,-.27f,.73f,12.71f,.64f);
                    Box(14,x,.82f,-.34f,1.05f,1.64f,.87f);
                    Box(14,x,12.03f,-.36f,1.08f,.52f,.89f);
                }
                Box(9,s*1.1f,2.52f,-.24f,2.1f,5.04f,.42f);
                for(int b=0;b<3;b++)
                    Box(24,s*1.1f,1.13f+1.24f*b,-.51f,1.82f,.16f,.12f);
                Box(15,s*2.52f,2.51f,-.41f,.59f,5.06f,.81f);
            }
            Vector3 prev=At(2.51f,5,-.4f),prev2=At(1.47f,9.95f,-.25f);
            for(int j=1;j<=20;j++) {
                float a=j*Mathf.PI/20;
                var current=At(2.51f*Mathf.Cos(a),5+2.51f*Mathf.Sin(a),-.4f);
                var rose=At(1.47f*Mathf.Cos(a*2),9.95f+1.47f*Mathf.Sin(a*2),-.25f);
                Line(15,prev,current,.64f); Line(15,prev2,rose,.31f);
                var c=At(0,5,-.4f); var d=At(0,9.95f,-.24f);
                Quad(9,c,current,prev,c); Quad(j%2==0?46:28,d,rose,prev2,d);
                if(j%2==1) Line(24,d,rose,.086f);
                prev=current; prev2=rose;
            }
            Box(24,0,18.55f,-.21f,.16f,2.7f,.17f);
            Box(24,0,19,-.21f,1.63f,.17f,.17f);
            // Octagonal dome and side campanile.
            Disk(13,0,13,9,5.38f,5.38f,3.8f,12);
            Disk(46,0,16.8f,9,5.77f,4.52f,2.52f,12);
            Disk(46,0,19.32f,9,4.52f,.99f,1.98f,12);
            Disk(15,0,21.3f,9,.72f,.41f,1.69f,8);
            Box(5,9.9f,10.66f,4,5.7f,21.32f,6.3f,true);
            for(int j=0;j<4;j++) Box(15,9.9f,1.8f+j*6.37f,4,6.08f,.3f,6.68f);
            Box(9,9.9f,17.75f,.783f,2.83f,3.81f,.23f);
            Disk(58,9.9f,16.32f,.21f,1.14f,.45f,1.47f);
            Disk(13,9.9f,17.78f,.21f,.58f,.39f,.48f);
            Disk(11,9.9f,21.3f,4,4.34f,.45f,5.84f,4);
            Box(24,9.9f,28.06f,4,.21f,2.3f,.21f);
            Box(24,9.9f,28.5f,4,1.57f,.21f,.21f);
            // Low steps and a clear level route around the open square.
            for(int i=0;i<5;i++) Box(i%2==0?19:18,0,(i+1)*.067f,-3.3f+i*.54f,6.3f,(i+1)*.134f,.55f,true);
            Box(46,-5.17f,2.72f,-.1f,2.5f,.65f,.26f);
            Write("L'ESGLÉSIA",-5.17f,2.72f,-.25f,.31f,41);
        }

        void Park(Vector3 p)
        {
            Frame(p,Vector3.forward);
            Disk(36,0,-.013f,0,41,41,.013f,36);
            Disk(34,0,0,0,31,31,.004f,36);
            Disk(21,0,.005f,0,10.2f,10.2f,.012f,24);
            Disk(19,0,.017f,0,6.8f,6.8f,.007f,24);
            Box(21,19,.007f,0,21,.012f,5);
            Box(21,0,.007f,-19,5,.012f,21);
            // Pond and layered reflections. Water is shallow for dropped object recovery.
            Disk(20,14,.01f,10,6.56f,6.41f,.12f,28);
            Disk(48,14,.12f,10,6.09f,6.09f,.013f,28);
            Disk(61,14,.13f,10,4.94f,4.94f,.015f,25);
            for(int i=0;i<35;i++) {
                float x=Rand(-4.3f,4.3f), z=Rand(-4.3f,4.3f);
                if(x*x+z*z<25) Box(Chance(.52f)?49:50,14+x,.15f,10+z,Rand(.21f,1.63f),.013f,.064f);
            }
            for(int i=0;i<28;i++) {
                float a=i*Mathf.PI/14;
                var radial=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                var q=p+P(14,10)+radial*6.31f;
                Frame(q,radial);
                Box(Chance(.5f)?18:22,0,.103f,0,1.37f,.205f,.47f);
                if(i<11 && i%4!=3) {
                    for(int j=0;j<6;j++) {
                        float x=Rand(-.54f,.54f),z=Rand(-1.12f,-.67f);
                        Line(35,At(x,.11f,z),At(x+.16f,Rand(.58f,1.14f),z),.056f);
                    }
                }
            }
            Bench(p+P(-7,-4),Vector3.left);
            Bench(p+P(6,5),Vector3.right);
            Bench(p+P(12,-5),Vector3.right);
            Bench(p+P(5,-11),Vector3.back);
            Bench(p+P(-6,13),Vector3.forward);
            Fountain(p+P(7,-4),Vector3.right);
            Toilet(p+P(-7,5),Vector3.forward);
            for(int i=0;i<60;i++) {
                float a=2*Mathf.PI*i/60f;
                var radial=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                var q=p+radial*Rand(22,39);
                if(!Away(q,3.6f)) continue;
                Tree(q,Chance(.35f),Rand(.96f,1.94f));
            }
            foreach(var q in new[]{P(-11,-10),P(-9,9),P(4,17),P(10,-10),P(17,-4),P(7,-17),P(-13,2),P(-5,-16)})
                if(Away(p+q,2))Tree(p+q,Chance(.34f),Rand(1.15f,1.51f));
            for(int i=0;i<8;i++) {
                float a=(i+.5f)*Mathf.PI/4f;
                var radial=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                var q=p+radial*12;
                if(Away(q,1.35f) && (q-p-P(14,10)).magnitude>6.9f) Lamp(q,radial);
            }
            // Waist-high stone planters make cover for the duck chase.
            foreach(var q in new[]{P(-12,5),P(3,10),P(4,-16),P(13,-8),P(-7,-12)}) {
                if(!Away(p+q,3.5f))continue;
                Frame(p+q,q.normalized);
                Box(14,0,.4f,0,4,.8f,.85f);
                Box(13,0,.85f,0,4.17f,.15f,.96f);
                Box(33,0,1.22f,0,4,.62f,.82f);
                Box(38,0,1.54f,0,4.04f,.14f,.85f);
                Block(p+q+U*.81f,q.normalized,4.05f,1.62f,.91f);
            }
            foreach(var f in new[]{new Vector3(.2027f,0,.9792f)}) {
                Frame(p-f*20,f);
                for(int s=-1;s<=1;s+=2) {
                    Box(9,s*3.66f,2,0,.28f,4,.28f,true);
                    Box(14,s*3.66f,.62f,0,.7f,1.24f,.7f);
                }
                Box(28,0,3.51f,0,7.68f,1.21f,.29f);
                Write("PARC DEL DERRAMADOR",0,3.52f,-.18f,.48f,41);
                Box(10,0,4.17f,0,8.04f,.19f,.88f);
            }
        }
    }
}
