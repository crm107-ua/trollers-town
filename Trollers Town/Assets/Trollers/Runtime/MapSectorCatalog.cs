using System;
using UnityEngine;

namespace TT
{
    /// <summary>
    /// Editor-generated index for the static world sectors.  The runtime keeps
    /// this metadata small and loads the referenced prefab or AssetBundle only
    /// when the player approaches the cell.
    /// </summary>
    [CreateAssetMenu(menuName = "TT/Map/Sector catalog", fileName = "MapSectorCatalog")]
    public sealed class MapSectorCatalog : ScriptableObject
    {
        [Min(16)] public float cellSize = 128f;
        public MapSectorCell[] cells = Array.Empty<MapSectorCell>();
    }

    [Serializable]
    public sealed class MapSectorCell
    {
        public string id;
        public int x;
        public int z;
        public Bounds bounds;
        public string prefab;
        public string bundle;
    }
}
