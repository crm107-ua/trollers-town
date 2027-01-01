using UnityEngine;

namespace TT.Map
{
    /// <summary>
    /// Metadata attached to generated map batches. It is intentionally tiny so
    /// the current baked prefab remains a valid desktop fallback.
    /// </summary>
    public sealed class MapSectorTag : MonoBehaviour
    {
        [SerializeField] int q;
        [SerializeField] int r;
        [SerializeField] bool collision = true;

        public HexMapCoordinate Coordinate => new HexMapCoordinate(q, r);
        public bool Collision => collision;

        public void Set(HexMapCoordinate coordinate, bool hasCollision)
        {
            q = coordinate.q;
            r = coordinate.r;
            collision = hasCollision;
        }
    }
}
