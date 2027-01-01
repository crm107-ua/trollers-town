using System.Collections.Generic;
using UnityEngine;

namespace TT.Map
{
    /// <summary>
    /// Unity adapter for the hexagonal map policy. A legacy baked prefab still
    /// works as a fallback. The production WebGL path delegates to the bundle
    /// loader so the scene never contains the complete city.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class MapSectorStreamer : MonoBehaviour
    {
        [SerializeField] bool enableOnDesktop;
        [SerializeField] bool forceStreaming;
        [SerializeField] float sectorRadius = 192f;
        [SerializeField] int visibleRadius = 2;
        [SerializeField] int collisionRadius = 1;
        [SerializeField] float updateDistance = 18f;

        readonly Dictionary<HexMapCoordinate, List<MapSectorTag>> sectors = new();
        MapStreamingPolicy policy;
        Transform target;
        Vector3 lastTargetPosition;
        HexMapCoordinate lastOrigin;
        bool initialized;

        [SerializeField] MapSectorAssetLoader externalLoader;

        public bool UsesExternalBundles => externalLoader && externalLoader.Enabled;
        public bool RequiresExternalBundles => externalLoader && externalLoader.RequiresExternalBundles;

        public bool IsReadyAt(Vector3 worldPosition) => !RequiresExternalBundles || externalLoader.IsSectorReady(worldPosition);

        public bool IsStreaming => forceStreaming || enableOnDesktop || Application.platform == RuntimePlatform.WebGLPlayer
            || Application.isMobilePlatform;

        void Awake()
        {
            if (!externalLoader) externalLoader = GetComponent<MapSectorAssetLoader>();
            if (externalLoader && externalLoader.Enabled)
            {
                // The prefab still contains the baked editor map for desktop
                // fallback. WebGL loads the current AssetBundle sector instead.
                // Disable every baked batch before the first bundle arrives so
                // an old scene cannot overlap the current sector visually or
                // through its colliders.
                HideBakedMapForExternalBundles();
                return;
            }
            if (!IsStreaming) return;
            enabled = true;
            Initialize();
            Apply(HexMapCoordinate.FromWorld(Vector3.zero, sectorRadius), true);
        }

        void HideBakedMapForExternalBundles()
        {
            foreach (var tag in GetComponentsInChildren<MapSectorTag>(true))
            {
                if (tag) tag.gameObject.SetActive(false);
            }
        }

        public void Configure(Transform followTarget)
        {
            if (externalLoader && externalLoader.Enabled)
            {
                externalLoader.Configure(followTarget);
                return;
            }
            target = followTarget;
            enabled = target != null && IsStreaming;
            if (enabled) Initialize();
        }

        public void Initialize()
        {
            if (externalLoader && externalLoader.Enabled) return;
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

        public System.Collections.IEnumerator PrepareInitialMap()
        {
            if (externalLoader && externalLoader.Enabled)
                yield return externalLoader.PrepareInitial();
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
