using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace TT
{
    // Reconstruct the joinery from the baked Quad stream. The source roofs stay
    // level while lower openings follow each street in both levels of detail.
    [DisallowMultipleComponent]
    public sealed class IbiFacades : MonoBehaviour
    {
        const float Cell=18, Reach=48, Retain=68;
        readonly List<MeshRenderer> cercanos=new List<MeshRenderer>();
        readonly List<Mesh> upperFloors=new List<Mesh>();
        readonly List<Sector> sectors=new List<Sector>();
        readonly IbiGrade grade=new IbiGrade();
        internal RegistroIbi Registro=>grade.registro;

        internal sealed class Sector
        {
            internal MeshFilter solid,lit;
            internal Mesh source,windows,shell,panes;
            internal bool scanned;
            internal void Release()
            {
                if(solid)solid.sharedMesh=source;
                if(lit)lit.sharedMesh=windows;
                if(shell)Destroy(shell);
                if(panes)Destroy(panes);
                shell=null;panes=null;
            }
        }
        readonly List<Vector2> uv=new List<Vector2>();

        readonly Dictionary<Vector2Int,Tile> tiles=new Dictionary<Vector2Int,Tile>();
        readonly List<Tile> active=new List<Tile>(), pending=new List<Tile>();
        readonly FacadeRelief builder=new FacadeRelief();
        Material atlas, details, lit, tinta;
        Camera eye;
        Vector2 last;
        sealed class Tile
        {
            public readonly List<Opening> openings=new List<Opening>();
            public readonly HashSet<Sector> owners=new HashSet<Sector>();
            public GameObject instance;
            public Mesh mesh;
            public Vector2 mid;
            public float distance;
        }
        internal struct Opening
        {
            internal Vector3 centre, axis;
            internal float width,height,cornice,foot,clearance;
            internal Sector owner;
            internal int id;
            internal bool adjoining,leftHinge;
        }
        static readonly int Glow=Shader.PropertyToID("_Parallax");
        static readonly int Emission=Shader.PropertyToID("_EmissionColor");
        static int Swatch(Vector2 p) => (int)(p.x*8)+8*(int)(p.y*16);
        public static void Install(BakedTown city,Camera cam)
        {
            if(!city || !cam || city.GetComponent<IbiFacades>()) return;
            var shader=Resources.Load<Shader>("FachadasIbi");
            if(!shader || !shader.isSupported) return;
            city.gameObject.AddComponent<IbiFacades>().Prepare(cam,shader);
        }
        // AssetBundle sectors arrive after the initial Collect call. Register
        // their openings in the same grade so late buildings receive the
        // identical facade alignment and generated carpentry.
        internal void AddExternalSector(BakedTown city)
        {
            if (!city || !details || !atlas) return;
            int first = sectors.Count;
            Collect(city, grade, sectors);
            for (int i = first; i < sectors.Count; i++)
            {
                var sector = sectors[i];
                if (!sector.solid) continue;
                var renderer = sector.solid.GetComponent<MeshRenderer>();
                if (renderer) renderer.sharedMaterial = atlas;
                if (sector.lit && !lit)
                    lit = sector.lit.GetComponent<MeshRenderer>().sharedMaterial;
            }
            if (!eye) return;
            var here = new Vector2(eye.transform.position.x, eye.transform.position.z);
            Refresh(here);
            for (int i = 0; i < 3 && pending.Count > 0; i++) Construct();
        }

        // Release all CPU and generated facade references before a streamed
        // sector is destroyed. Safari keeps the old WebAssembly heap alive
        // until every mesh, tile and source filter is unreachable.
        internal void RemoveExternalSector(Transform root)
        {
            if (!root) return;
            var removed = new HashSet<Sector>();
            for (int i = sectors.Count - 1; i >= 0; i--)
            {
                var sector = sectors[i];
                if (!sector.solid || !sector.solid.transform.IsChildOf(root)) continue;
                sector.Release();
                sector.solid = null;
                sector.lit = null;
                sector.source = null;
                sector.windows = null;
                removed.Add(sector);
                sectors.RemoveAt(i);
            }
            if (removed.Count == 0) return;

            var discard = new List<Vector2Int>();
            foreach (var pair in tiles)
            {
                var tile = pair.Value;
                tile.owners.ExceptWith(removed);
                bool changed = tile.openings.RemoveAll(opening => removed.Contains(opening.owner)) > 0;
                if (changed)
                {
                    // A shared 18 m cell can straddle two sectors. Its old
                    // generated mesh still contains the evicted openings, so
                    // invalidate it even when another owner remains.
                    if (tile.mesh) Destroy(tile.mesh);
                    if (tile.instance) Destroy(tile.instance);
                    active.Remove(tile);
                }
                if (tile.owners.Count == 0 || tile.openings.Count == 0)
                    discard.Add(pair.Key);
            }
            foreach (var key in discard) tiles.Remove(key);
            pending.Clear();

            // Rebuild only the surviving nearby tiles. This also drops stale
            // pending entries after a rapid mobile sector transition.
            if (!eye) return;
            var here = new Vector2(eye.transform.position.x, eye.transform.position.z);
            Refresh(here);
            for (int i = 0; i < 3 && pending.Count > 0; i++) Construct();
        }

        static void LoadFinishes(Material material)
        {
            void Surface(string key,string resource)
            {
                var texture=Resources.Load<Texture2D>(resource);
                var normal=Resources.Load<Texture2D>(resource+"_n");
                if(texture)material.SetTexture(key,texture);
                if(normal)material.SetTexture(key+"N",normal);
            }
            Surface("_Plaster","plastered_wall");
            Surface("_Tiles","clay_roof_tiles_02");
        }
        void Prepare(Camera cam,Shader shader)
        {
            eye=cam;
            details=new Material(shader){name="Ibi · Oficios"};
            details.SetFloat("_DetailNormalMapScale",1);
            Collect(GetComponent<BakedTown>(),grade,sectors);
            foreach(var sector in sectors)
            {
                var mr=sector.solid.GetComponent<MeshRenderer>();
                if(sector.lit && !lit)lit=sector.lit.GetComponent<MeshRenderer>().sharedMaterial;
                if(!atlas)
                {
                    atlas=new Material(shader){name="Ibi · Revocos"};
                    atlas.SetTexture("_BaseMap",mr.sharedMaterial.GetTexture("_BaseMap"));
                    LoadFinishes(atlas);
                    LoadFinishes(details);
                }
                mr.sharedMaterial=atlas;
            }
            grade.registro=FacadeRelief.Centro(transform,details,upperFloors,cercanos,grade,out tinta);
            FacadeRelief.UpperFloors(transform,details,upperFloors);
            Refresh(new Vector2(cam.transform.position.x,cam.transform.position.z));
            for(int i=0;i<3 && pending.Count>0;i++) Construct();
        }
        static void Collect(BakedTown city,IbiGrade grade,List<Sector> all)
        {
            var slots=new Dictionary<string,Sector>();
            foreach(var filter in city.GetComponentsInChildren<MeshFilter>(true))
            {
                var mesh=filter.sharedMesh;
                if(!mesh || !mesh.isReadable)continue;
                if(filter.gameObject.layer==8){
                    grade.AddTerrain(mesh);

                    continue;
                }
                string label=mesh.name;
                bool window=label.EndsWith("[1]",System.StringComparison.Ordinal);
                if(!window && !label.EndsWith("[0]",System.StringComparison.Ordinal))continue;
                mesh.GetUVs(0,grade.uv);
                bool building=false;
                foreach(Vector2 tex in grade.uv)
                {
                    int id=Swatch(tex);
                    if(window?id>=85 && id<88:id>=64 && id<=119){building=true;break;}
                }
                if(!building)continue;
                string key=label.Substring(0,label.Length-3);
                if(!slots.TryGetValue(key,out Sector sector))slots.Add(key,sector=new Sector());
                if(window){sector.lit=filter;sector.windows=mesh;}
                else {sector.solid=filter;sector.source=mesh;all.Add(sector);}
            }
        }
        // Verify the exact same transformation on the unmodified prefab in
        // edit mode. No meshes, materials, scene or physics state are changed.
        public static string Verify(BakedTown city)
        {
            var sampler=new IbiGrade();
            var batches=new List<Sector>();
            var report=new IbiGrade.Review();
            Collect(city,sampler,batches);
            foreach(var sector in batches)
            {
                if(sector.windows)report.expectedLights+=sector.windows.vertexCount/4;
                sampler.Read(sector.source,sector.windows,report);
            }
            return report.ToString();
        }
        static Mesh Copy(Mesh original,List<Vector3> positions,List<Vector2> coordinates=null)
        {
            Mesh result=Instantiate(original);
            result.name=original.name+" · Rasante";
            result.SetVertices(positions);
            if(coordinates!=null)result.SetUVs(0,coordinates);
            result.RecalculateBounds();
            result.UploadMeshData(true);
            return result;
        }
        void Align(Sector sector)
        {
            grade.Read(sector.source,sector.windows);
            sector.shell=Copy(sector.source,grade.day,grade.uv);
            sector.solid.sharedMesh=sector.shell;
            if(sector.windows)
            {
                sector.panes=Copy(sector.windows,grade.night);
                sector.lit.sharedMesh=sector.panes;
            }
            if(sector.scanned)return;
            Index(sector,grade.uv,grade.day);
            if(sector.windows){sector.windows.GetUVs(0,uv);Index(sector,uv,grade.night);}
            sector.scanned=true;
        }
        void Index(Sector owner,List<Vector2> uv,List<Vector3> pos)
        {
            Vector3 shopEdge=Vector3.positiveInfinity;
            int lastBrand=-1;
            bool firstShutter=true;
            for(int i=0;i+3<uv.Count;i++)
            {
                int id=Swatch(uv[i]);
                if(id<72 || id>115 || (id>=108 && id<112)) continue;
                // Quads start with the lower left and two vertical jambs;
                // this also skips the roof triangles, sills and returns.
                if(uv[i].x!=uv[i+1].x || uv[i+1].y<=uv[i].y || uv[i+3].y!=uv[i].y) continue;
                Vector3 p=pos[i],v=pos[i+3]-p;
                float h=pos[i+1].y-p.y,w=v.magnitude;
                if(h<.08f || Mathf.Abs(v.y)>.001f || w<.17f)continue;
                float cornice=0;
                if(id>=104 && id<108)
                {
                    if(h>.77f || i<4 || Swatch(uv[i-4])<64 || Swatch(uv[i-4])>71)continue;
                    cornice=pos[i-3].y-p.y;
                }
                Vector3 c=p+v*.5f;
                var key=new Vector2Int(Mathf.FloorToInt(c.x/Cell),Mathf.FloorToInt(c.z/Cell));
                if(!tiles.TryGetValue(key,out Tile tile))
                    tiles.Add(key,tile=new Tile{mid=new Vector2(key.x+.5f,key.y+.5f)*Cell});
                tile.owners.Add(owner);
                bool adjoining=false,leftHinge=false;
                // The original stream emits external leaves in left/right
                // pairs, also when the pane is in the luminous mesh.
                if(id>=88 && id<=91){leftHinge=firstShutter;firstShutter=!firstShutter;}
                if(id>=96 && id<=99)
                {
                    adjoining=lastBrand==id && (shopEdge-p).sqrMagnitude<.66f;
                    shopEdge=p+v;lastBrand=id;
                }
                float foot=0,clearance=0;
                if(uv==grade.uv && grade.openings.TryGetValue(i,out var ground))
                {
                    foot=p.y-ground.low;
                    clearance=ground.roof-p.y;
                }
                tile.openings.Add(new Opening{centre=c,axis=v/w,width=w,height=h,cornice=cornice,
                    foot=foot,clearance=clearance,owner=owner,id=id,adjoining=adjoining,leftHinge=leftHinge});
                i+=3;
            }
        }
        static int Farthest(Tile a,Tile b)=>b.distance.CompareTo(a.distance);
        void Refresh(Vector2 here)
        {
            last=here;
            for(int i=sectors.Count-1;i>=0;i--)
            {
                Sector sector=sectors[i];
                Bounds bounds=sector.source.bounds;
                float squared=bounds.SqrDistance(new Vector3(here.x,bounds.center.y,here.y));
                // Layer zero culls at 395 m. Activate before crossing the
                // camera boundary, evict with hysteresis and release CPU data.
                if(!sector.shell && squared<415*415)Align(sector);
                else if(sector.shell && squared>485*485)sector.Release();
            }
            for(int i=active.Count-1;i>=0;i--)
            {
                Tile tile=active[i];
                if((tile.mid-here).sqrMagnitude<Retain*Retain)continue;
                Destroy(tile.mesh);Destroy(tile.instance);
                active.RemoveAt(i);
            }
            pending.Clear();
            int x=Mathf.FloorToInt(here.x/Cell),z=Mathf.FloorToInt(here.y/Cell);
            for(int a=x-3;a<=x+3;a++)
            for(int b=z-3;b<=z+3;b++)
            {
                if(!tiles.TryGetValue(new Vector2Int(a,b),out Tile tile) || tile.instance)continue;
                tile.distance=(tile.mid-here).sqrMagnitude;
                if(tile.distance<=Reach*Reach)pending.Add(tile);
            }
            pending.Sort(Farthest);
        }
        void Construct()
        {
            var tile=pending[pending.Count-1];
            pending.RemoveAt(pending.Count-1);
            tile.mesh=builder.Build(tile.openings);
            tile.instance=new GameObject("Ibi · Carpintería");
            tile.instance.transform.SetParent(transform,false);
            tile.instance.AddComponent<MeshFilter>().sharedMesh=tile.mesh;
            var renderer=tile.instance.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=details;
            renderer.lightProbeUsage=LightProbeUsage.Off;
            active.Add(tile);
        }
        void LateUpdate()
        {
            if(!eye || !details)return;
            details.SetFloat(Glow,lit && lit.HasProperty(Emission)?Mathf.Clamp01(lit.GetColor(Emission).r):0);
            var here=new Vector2(eye.transform.position.x,eye.transform.position.z);
            if((last-here).sqrMagnitude>16){
                foreach(var mr in cercanos)mr.enabled=mr.bounds.SqrDistance(eye.transform.position)<320*320;
                Refresh(here);
            }
            if(pending.Count>0)Construct();
        }
        void OnDestroy()
        {
            foreach(var t in active)if(t.mesh)Destroy(t.mesh);
            foreach(var sector in sectors)if(sector.shell)sector.Release();
            foreach(var mesh in upperFloors)if(mesh)Destroy(mesh);
            if(atlas)Destroy(atlas);
            if(details)Destroy(details);
            if(tinta)Destroy(tinta);
        }
    }
}
