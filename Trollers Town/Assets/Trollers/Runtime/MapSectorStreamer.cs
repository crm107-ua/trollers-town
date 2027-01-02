using System;
using System.Collections.Generic;
using UnityEngine;

namespace TT
{
    /// <summary>
    /// Keeps the authored map in one coordinate system while limiting active
    /// renderers and colliders around the local player on constrained WebGL.
    /// The desktop profile keeps every cell active.  Runtime map generation
    /// remains the source of truth for terrain, roads and slopes, so a cell
    /// transition cannot replace a floor with a placeholder.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public sealed class MapSectorStreamer : MonoBehaviour
    {
        [Min(32)] public float cellSize = 128f;
        [Range(1, 4)] public int activeRadius = 2;
        [Range(2, 6)] public int retainRadius = 3;
        public bool mobileOnly = true;

        readonly Dictionary<GameObject, List<Vector2Int>> owners = new();
        readonly List<GameObject> always = new();
        Transform target;
        Vector2Int current = new(int.MinValue, int.MinValue);
        bool constrained;
        bool initialized;

        public void Initialize(Transform world, Transform player)
        {
            target = player;
            constrained = !mobileOnly || IsConstrainedWebGL();
            BuildIndex(world);
            initialized = true;
            Apply(force:true);
        }

        void Awake()
        {
            if (!initialized && transform.childCount > 0) BuildIndex(transform);
        }

        void LateUpdate()
        {
            if (!initialized || !constrained || !target) return;
            var next = Cell(target.position);
            if (next != current) Apply(false);
        }

        void BuildIndex(Transform world)
        {
            owners.Clear(); always.Clear();
            // Town.Build creates one direct child for each mesh batch. The
            // nested collision container is indexed as one safe group.
            for (int i = 0; i < world.childCount; i++)
            {
                var child = world.GetChild(i).gameObject;
                if (!TryBounds(child, out var bounds)) { always.Add(child); continue; }
                int minX = Cell(bounds.min).x, maxX = Cell(bounds.max).x;
                int minZ = Cell(bounds.min).y, maxZ = Cell(bounds.max).y;
                var cells = new List<Vector2Int>((maxX-minX+1)*(maxZ-minZ+1));
                for (int x=minX; x<=maxX; x++)
                for (int z=minZ; z<=maxZ; z++) cells.Add(new Vector2Int(x,z));
                owners[child] = cells;
            }
        }

        void Apply(bool force)
        {
            if (!constrained) return;
            var next = target ? Cell(target.position) : new Vector2Int(0,0);
            if (!force && next == current) return;
            current = next;
            foreach (var pair in owners)
            {
                bool keep = false;
                foreach (var cell in pair.Value)
                {
                    int dx = Mathf.Abs(cell.x-current.x), dz = Mathf.Abs(cell.y-current.y);
                    int radius=pair.Key.activeSelf?retainRadius:activeRadius;
                    if (Mathf.Max(dx,dz) <= radius) { keep=true; break; }
                }
                if (pair.Key.activeSelf != keep) pair.Key.SetActive(keep);
            }
            foreach (var item in always) if (!item.activeSelf) item.SetActive(true);
        }

        Vector2Int Cell(Vector3 p) => new(Mathf.FloorToInt(p.x/cellSize), Mathf.FloorToInt(p.z/cellSize));
        static bool TryBounds(GameObject root, out Bounds bounds)
        {
            bounds=default; bool found=false;
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                if (!found) { bounds=r.bounds; found=true; } else bounds.Encapsulate(r.bounds);
            }
            foreach (var c in root.GetComponentsInChildren<Collider>(true))
            {
                if (!found) { bounds=c.bounds; found=true; } else bounds.Encapsulate(c.bounds);
            }
            return found && bounds.size.sqrMagnitude>.0001f;
        }

        static bool IsConstrainedWebGL()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (Application.isMobilePlatform) return true;
            var url=Application.absoluteURL??string.Empty;
            return url.IndexOf("tt_mobile=1",StringComparison.OrdinalIgnoreCase)>=0 ||
                   url.IndexOf("tt_safari=1",StringComparison.OrdinalIgnoreCase)>=0;
#else
            return false;
#endif
        }
    }
}
