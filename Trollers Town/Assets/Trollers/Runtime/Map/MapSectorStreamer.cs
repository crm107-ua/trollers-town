using System.Collections.Generic;
using UnityEngine;

namespace TT.Map
{
    /// <summary>
    /// Unity adapter for the hexagonal map policy. Desktop leaves every baked
    /// sector active. WebGL and mobile keep a visible ring and a smaller
    /// collision ring around the player while retaining a prefetch-friendly
    /// ring in the prefab.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class MapSectorStreamer : MonoBehaviour
    {
        [SerializeField] bool enableOnDesktop;
        [SerializeField] bool forceStreaming;
        [SerializeField] float sectorRadius = 96f;
        [SerializeField] int visibleRadius = 2;
        [SerializeField] int collisionRadius = 1;
        [SerializeField] float updateDistance = 18f;

        readonly Dictionary<HexMapCoordinate, List<MapSectorTag>> sectors = new();
        MapStreamingPolicy policy;
        Transform target;
        Vector3 lastTargetPosition;
        HexMapCoordinate lastOrigin;
        bool initialized;

        public bool IsStreaming => forceStreaming || enableOnDesktop || Application.platform == RuntimePlatform.WebGLPlayer
            || Application.isMobilePlatform;

        void Awake()
        {
            if (!IsStreaming) return;
            enabled = true;
            Initialize();
            Apply(HexMapCoordinate.FromWorld(Vector3.zero, sectorRadius), true);
        }

        public void Configure(Transform followTarget)
        {
            target = followTarget;
            enabled = target != null && IsStreaming;
            if (enabled) Initialize();
        }

        public void Initialize()
        {
            if (initialized) return;
            policy = new MapStreamingPolicy(visibleRadius, collisionRadius);
            sectors.Clear();
            foreach (var tag in GetComponentsInChildren<MapSectorTag>(true))
            {
                if (!sectors.TryGetValue(tag.Coordinate, out var list))
                    sectors.Add(tag.Coordinate, list = new List<MapSectorTag>());
                list.Add(tag);
            }
            initialized = true;
            if (target) Apply(true);
        }

        void LateUpdate()
        {
            if (!initialized || !target) return;
            if ((target.position - lastTargetPosition).sqrMagnitude < updateDistance * updateDistance) return;
            Apply(false);
        }

        void Apply(bool force)
        {
            var origin = HexMapCoordinate.FromWorld(transform.InverseTransformPoint(target.position), sectorRadius);
            Apply(origin, force);
        }

        void Apply(HexMapCoordinate origin, bool force)
        {
            if (!force && origin == lastOrigin) return;
            lastOrigin = origin;
            lastTargetPosition = target.position;
            foreach (var pair in sectors)
            {
                var decision = policy.Evaluate(origin, pair.Key);
                foreach (var tag in pair.Value)
                {
                    var renderer = tag.GetComponent<MeshRenderer>();
                    if (renderer) renderer.enabled = decision.visible;
                    foreach (var collider in tag.GetComponents<Collider>()) collider.enabled = decision.collidable && tag.Collision;
                }
            }
        }
    }
}
