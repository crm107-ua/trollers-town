using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TT
{
    /// <summary>
    /// Builds authored buildings and props one cell at a time on constrained
    /// WebGL. The base Town keeps the continuous terrain collider, so sector
    /// transitions never expose a hole or change the ground datum.
    /// </summary>
    [DefaultExecutionOrder(110)]
    public sealed class MobileMapSectorLoader : MonoBehaviour
    {
        [Min(96)] public float cellSize=192f;
        [Range(0,2)] public int activeRadius=1;
        [Range(1,3)] public int retainRadius=2;
        TextAsset map;
        Transform parent,target;
        Bounds bootstrapArea;
        bool hasBootstrapArea;
        Vector2Int current=new(int.MinValue,int.MinValue);
        bool primed;
        readonly Dictionary<Vector2Int,Sector> active=new();
        readonly Queue<Vector2Int> pending=new();
        readonly HashSet<Vector2Int> queued=new();
        Coroutine worker;

        sealed class Sector { public GameObject root; public Town town; }

        public void Configure(TextAsset source,Transform world,Bounds initialArea)
        {
            map=source;parent=world;bootstrapArea=initialArea;hasBootstrapArea=true;
        }
        public void SetTarget(Transform value)
        {
            target=value;
            primed=target!=null;
        }
        public void Prime(Transform value)
        {
            target=value;
            primed=target!=null;
        }
        void LateUpdate()
        {
            if(!primed||!target||!map||!parent)return;
            var next=Cell(target.position);
            if(current.x==int.MinValue){
                if(IsCovered(next))return;
                Refresh(true);return;
            }
            if(next!=current)Refresh(false);
        }
        void Refresh(bool first)
        {
            current=Cell(target.position);
            var needed=new HashSet<Vector2Int>();
            for(int x=-activeRadius;x<=activeRadius;x++)
            for(int z=-activeRadius;z<=activeRadius;z++)
                needed.Add(new Vector2Int(current.x+x,current.y+z));

            // Build the cell under the player synchronously so the first
            // playable frame always has the authored streetside geometry.
            if(!IsCovered(current) && !active.ContainsKey(current))Load(current);
            foreach(var cell in needed)
                if(!IsCovered(cell) && !active.ContainsKey(cell) && queued.Add(cell))pending.Enqueue(cell);
            var remove=new List<Vector2Int>();
            foreach(var pair in active){
                int dx=Mathf.Abs(pair.Key.x-current.x),dz=Mathf.Abs(pair.Key.y-current.y);
                if(Mathf.Max(dx,dz)>retainRadius)remove.Add(pair.Key);
            }
            foreach(var cell in remove)Unload(cell);
            if(worker==null)worker=StartCoroutine(LoadPending());
        }
        IEnumerator LoadPending()
        {
            while(pending.Count>0){
                var cell=pending.Dequeue();queued.Remove(cell);
                if(!active.ContainsKey(cell))Load(cell);
                yield return null;
            }
            worker=null;
        }
        void Load(Vector2Int cell)
        {
            if(active.ContainsKey(cell))return;
            var root=new GameObject($"Mapa · sector {cell.x},{cell.y}");
            root.transform.SetParent(parent,false);
            var bounds=new Bounds(new Vector3((cell.x+.5f)*cellSize,0,(cell.y+.5f)*cellSize),new Vector3(cellSize,2600,cellSize));
            var town=new Town();
            // Every streamed cell owns its terrain collider. The bootstrap
            // region is excluded above, so this never replaces the safe
            // opening floor and has no duplicate collider at spawn.
            town.Build(root.transform,map,bounds,true,true,true);
            active[cell]=new Sector{root=root,town=town};
        }
        void Unload(Vector2Int cell)
        {
            if(!active.Remove(cell,out var sector))return;
            sector.town.Dispose();
            if(sector.root)Destroy(sector.root);
        }
        Vector2Int Cell(Vector3 p)=>new(Mathf.FloorToInt(p.x/cellSize),Mathf.FloorToInt(p.z/cellSize));
        bool IsCovered(Vector2Int cell)
        {
            if(!hasBootstrapArea)return false;
            var bounds=new Bounds(new Vector3((cell.x+.5f)*cellSize,0,(cell.y+.5f)*cellSize),new Vector3(cellSize,2600,cellSize));
            return bootstrapArea.Intersects(bounds);
        }
        void OnDestroy()
        {
            if(worker!=null)StopCoroutine(worker);
            foreach(var cell in new List<Vector2Int>(active.Keys))Unload(cell);
            active.Clear();pending.Clear();queued.Clear();
        }
    }
}
