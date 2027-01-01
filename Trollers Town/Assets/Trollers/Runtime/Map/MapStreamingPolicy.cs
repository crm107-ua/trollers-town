using UnityEngine;

namespace TT.Map
{
    public readonly struct MapStreamingDecision
    {
        public readonly bool visible;
        public readonly bool collidable;

        public MapStreamingDecision(bool visible, bool collidable)
        {
            this.visible = visible;
            this.collidable = collidable;
        }
    }

    /// <summary>
    /// Hexagonal domain policy. Unity adapters apply the decision to objects,
    /// AssetBundles or Addressables without changing this core rule.
    /// </summary>
    public sealed class MapStreamingPolicy
    {
        readonly int visibleRadius;
        readonly int collisionRadius;

        public MapStreamingPolicy(int visibleRadius, int collisionRadius)
        {
            this.visibleRadius = Mathf.Max(0, visibleRadius);
            this.collisionRadius = Mathf.Clamp(collisionRadius, 0, this.visibleRadius);
        }

        public MapStreamingDecision Evaluate(HexMapCoordinate origin, HexMapCoordinate sector)
        {
            var distance = origin.DistanceTo(sector);
            return new MapStreamingDecision(distance <= visibleRadius, distance <= collisionRadius);
        }
    }
}
