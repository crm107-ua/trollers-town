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
        readonly List<MapSectorTag> bakedTags = new();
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
                // Keep the baked batches visible until the first current
                // AssetBundle has instantiated successfully. This gives a
                // reliable terrain fallback when a mobile connection is slow
                // or a bundle request fails. PrepareInitialMap hides them
                // immediately after the real sector is ready. Capture only
                // the prefab tags now so a later hide cannot disable the
                // freshly instantiated AssetBundle sector, which carries its
                // own metadata components.
                bakedTags.Clear();
                bakedTags.AddRange(GetComponentsInChildren<MapSectorTag>(true));
                return;
            }
            if (!IsStreaming) return;
            enabled = true;
            Initialize();
            Apply(HexMapCoordinate.FromWorld(Vector3.zero, sectorRadius), true);
        }

        bool bakedMapHidden;

        public void HideBakedMapForExternalBundles()
        {
            if (bakedMapHidden) return;
            foreach (var tag in bakedTags)
            {
                if (tag) tag.gameObject.SetActive(false);
            }
            bakedMapHidden = true;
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
            {
                yield return externalLoader.PrepareInitial();
                // The baked prefab remains a visual and collision fallback
                // until a real current sector is present. Never leave the
                // player over an empty scene after a failed mobile download.
                if (externalLoader.HasLoadedSectors) HideBakedMapForExternalBundles();
            }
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
