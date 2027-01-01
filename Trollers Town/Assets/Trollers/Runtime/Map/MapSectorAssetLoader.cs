using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace TT.Map
{
    /// <summary>
    /// Loads hex-sector prefabs from external regional AssetBundles. Bundles are deliberately external
    /// to the WebGL player so the browser does not allocate the whole city at
    /// startup. The loader keeps a small visible ring and a prefetch ring, with
    /// at most two downloads in flight and deterministic eviction.
    /// </summary>
    [DefaultExecutionOrder(-120)]
    public sealed class MapSectorAssetLoader : MonoBehaviour
    {
        [Serializable] sealed class CatalogEntry
        {
            public string name;
            public string asset;
            public string hash;
            public int q;
            public int r;
        }
        [Serializable] sealed class Catalog { public CatalogEntry[] bundles; }
        sealed class Loaded
        {
            public HexMapCoordinate coordinate;
            public GameObject instance;
            public bool postProcessed;
            public float lastUse;
        }

        [SerializeField] string bundleRoot = "Map";
        [SerializeField] string catalogName = "catalog.json";
        [SerializeField] float sectorRadius = 192f;
        [SerializeField] int visibleRadius = 1;
        [SerializeField] int prefetchRadius = 2;
        [SerializeField] int maxLoadedMobile = 7;
        [SerializeField] int maxConcurrentDownloads = 2;
        // The title camera and the first player spawn sit just below the
        // geometric origin. Their ground mesh is authored in the neighbouring
        // hex even though the spawn rounds to (0,0). Keep this tiny, explicit
        // bootstrap set loaded together with the origin. It prevents a void at
        // startup without pulling the complete visible ring into Safari.
        [SerializeField] Vector2Int[] initialSectorOffsets = { new Vector2Int(0, -1) };
        [SerializeField] bool forceExternal;
        // Bump with every map/player package so Safari cannot reuse an old
        // AssetBundle that lacks the current floor or terrain materials.
        const string MapCacheRevision = "0115-11-ground-guard";

        readonly Dictionary<HexMapCoordinate, CatalogEntry> catalog = new();
        readonly Dictionary<HexMapCoordinate, Loaded> loaded = new();
        readonly Queue<HexMapCoordinate> pending = new();
        readonly HashSet<HexMapCoordinate> queued = new();
        readonly HashSet<string> loadingBundles = new();
        readonly Dictionary<string, AssetBundle> bundles = new();
        Transform target;
        HexMapCoordinate origin;
        bool hasOrigin;
        bool catalogReady;
        bool titleWarmup;
        bool spawnWarmupActive;
        bool postProcessReady;
        bool loading;
        int inFlight;
        AssetBundle sharedBundle;
        GameObject bootstrapGround;
        Material bootstrapGroundMaterial;
        static readonly RaycastHit[] groundHits = new RaycastHit[24];

        public bool Enabled => forceExternal || Application.platform == RuntimePlatform.WebGLPlayer || Application.isMobilePlatform;
        public bool RequiresExternalBundles => Enabled || forceExternal;
        public bool HasLoadedSectors => loaded.Count > 0;
        public bool HasReadyOrigin => target && HasReadyOriginAt(target.position);
        // The browser wrapper marks responsive Safari surfaces explicitly.
        // Application.isMobilePlatform is false when iOS Safari requests the
        // desktop site, so the URL flag is part of the safety profile.
        bool HasBrowserFlag(string flag) =>
            IsWebRuntime && !string.IsNullOrEmpty(Application.absoluteURL) &&
            Application.absoluteURL.IndexOf(flag, StringComparison.OrdinalIgnoreCase) >= 0;
        bool IsResponsiveMobileBrowser => HasBrowserFlag("tt_mobile=1");
        bool IsSafariConstrainedBrowser => HasBrowserFlag("tt_safari=1");
        // Mobile and Safari use one full-quality sector. Chromium desktop keeps
        // a two-sector ring, enough for continuous roads while retaining heap
        // headroom for terrain, colliders and facade reconstruction.
        bool IsMobileConstrainedRuntime => Application.isMobilePlatform ||
            SystemInfo.deviceType == DeviceType.Handheld || IsResponsiveMobileBrowser;
        bool IsMemoryConstrainedRuntime => IsMobileConstrainedRuntime || IsSafariConstrainedBrowser;
        bool IsWebRuntime => Application.platform == RuntimePlatform.WebGLPlayer;
        // Mobile/Safari receives one region bundle at a time. Each region
        // contains several neighbouring prefabs, so requesting the warmup
        // neighbour as well can retain two large AssetBundles and exhaust the
        // browser heap before the first frame. The bootstrap floor covers the
        // gap while the next sector is fetched after the player crosses it.
        int EffectivePrefetchRadius => IsMemoryConstrainedRuntime ? 0 :
            (IsWebRuntime ? 1 : prefetchRadius);
        int EffectiveMaxConcurrentDownloads => IsWebRuntime ? 1 : maxConcurrentDownloads;
        int EffectiveMaxLoaded => IsMemoryConstrainedRuntime ? 1 :
            (IsWebRuntime ? Mathf.Clamp(maxLoadedMobile, 2, 2) : int.MaxValue);

        // Friday enables this after Town.Attach has prepared the initial
        // sectors. Initial bundles arrive before that callback, so process
        // them here as well as future bundles. This keeps the opening slopes,
        // supports and colliders identical to the authored map.
        public void EnablePostProcessing()
        {
            postProcessReady = true;
            foreach (var item in loaded.Values)
            {
                if (item.postProcessed || !item.instance) continue;
                Town.ApplyExternalSector(item.instance);
                item.postProcessed = true;
                GetComponentInParent<TT.IbiFacades>()?.AddExternalSector(item.instance.GetComponent<BakedTown>());
            }
            Physics.SyncTransforms();
            TryFinalizeFallback();
        }

        public bool IsSectorReady(Vector3 worldPosition)
        {
            if (!RequiresExternalBundles) return true;
            if (HasRealGroundAt(worldPosition)) return true;
            return bootstrapGround && bootstrapGround.activeSelf;
        }

        void Awake()
        {
            // Keep a physical floor for every WebGL profile while the first
            // terrain collider is arriving. The emergency mesh is hidden only
            // after a real layer-8 ground collider is confirmed at the player.
            if (RequiresExternalBundles && IsWebRuntime) EnsureBootstrapGround();
        }

        void EnsureBootstrapGround()
        {
            if (bootstrapGround) return;
            bootstrapGround = GameObject.CreatePrimitive(PrimitiveType.Plane);
            bootstrapGround.name = "Mapa · suelo de arranque móvil";
            bootstrapGround.transform.SetParent(transform, false);
            bootstrapGround.transform.localPosition = new Vector3(0f, -.06f, 0f);
            bootstrapGround.transform.localRotation = Quaternion.identity;
            // A large, light two-triangle plane is cheaper than letting a
            // delayed sector leave the controller outside the loaded ring.
            // Its footprint covers the whole opening area on desktop and
            // mobile while the authored terrain is still streaming.
            bootstrapGround.transform.localScale = new Vector3(256f, 1f, 256f);
            // Keep it outside the generated terrain layer so the facade
            // reconstruction does not index this emergency mesh as city data.
            bootstrapGround.layer = 0;
            var collider = bootstrapGround.GetComponent<Collider>();
            if (!collider) bootstrapGround.AddComponent<MeshCollider>();
            var renderer = bootstrapGround.GetComponent<MeshRenderer>();
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            if (renderer && shader)
            {
                bootstrapGroundMaterial = new Material(shader) { name = "Mapa · suelo de arranque móvil" };
                bootstrapGroundMaterial.color = new Color(.22f, .245f, .24f, 1f);
                bootstrapGroundMaterial.SetFloat("_Smoothness", .12f);
                renderer.sharedMaterial = bootstrapGroundMaterial;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }
        }

        string BaseUrl
        {
            get
            {
                if (Application.absoluteURL.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                {
                    var slash = Application.absoluteURL.LastIndexOf('/');
                    var page = slash >= 0 ? Application.absoluteURL.Substring(0, slash + 1) : Application.absoluteURL + "/";
                    return page + bundleRoot.Trim('/') + "/";
                }
                return Application.streamingAssetsPath.TrimEnd('/') + "/" + bundleRoot.Trim('/') + "/";
            }
        }

        public IEnumerator PrepareInitial()
        {
            if (!RequiresExternalBundles) yield break;
            if (IsWebRuntime) EnsureBootstrapGround();
            titleWarmup = IsMemoryConstrainedRuntime;
            if (!catalogReady) yield return LoadCatalog();
            if (!catalogReady) yield break;
            yield return LoadShared();
            var start = HexMapCoordinate.FromWorld(Vector3.zero, sectorRadius);
            // Constrained browsers start with the origin q0,r0. Desktop
            // WebGL queues the bounded opening set so roads, slopes and
            // structures do not appear as holes while the catalog streams.
            if (IsMemoryConstrainedRuntime)
            {
                // The authored player spawn rounds to q0,r0. Load that one
                // region first. The neighbouring region is intentionally
                // deferred because each regional AssetBundle retains several
                // prefabs in Safari's heap even when only one is instantiated.
                // The bootstrap and baked fallbacks remain physical during
                // the transition, so the player never falls through a gap.
                origin = start;
                hasOrigin = true;
                spawnWarmupActive = false;
                initialSectorOffsets = Array.Empty<Vector2Int>();
            }
            else
            {
                origin = start; hasOrigin = true;
                QueueInitialSectors();
            }
            QueueDesired();
            Pump();
            while (inFlight > 0 || pending.Count > 0)
            {
                Pump();
                yield return null;
                if (InitialSectorsReady()) break;
            }
        }

        public void Configure(Transform followTarget)
        {
            target = followTarget;
            titleWarmup = false;
            if (!target || !RequiresExternalBundles) return;
            if (!catalogReady)
            {
                StartCoroutine(Bootstrap());
                return;
            }
            // The first player position is authoritative only after Friday
            // has added its CharacterController and applied the spawn Warp.
            if (spawnWarmupActive && IsWithinSpawnWarmup(target.position))
            {
                return;
            }
            spawnWarmupActive = false;
            UpdateOrigin(false);
        }

        IEnumerator Bootstrap()
        {
            yield return LoadCatalog();
            if (!catalogReady) yield break;
            yield return LoadShared();
            UpdateOrigin(true);
        }

        void LateUpdate()
        {
            FollowBootstrapGround();
            if (!target || !catalogReady) return;
            if (spawnWarmupActive)
            {
                if (IsWithinSpawnWarmup(target.position)) { Pump(); TryFinalizeFallback(); return; }
                spawnWarmupActive = false;
            }
            var next = HexMapCoordinate.FromWorld(transform.InverseTransformPoint(target.position), sectorRadius);
            if (!hasOrigin || next != origin)
            {
                SetBootstrapGroundVisible(true);
                GetComponent<MapSectorStreamer>()?.ShowBakedMapForExternalBundles();
                origin = next; hasOrigin = true;
                ResetPendingForOrigin();
                QueueDesired();
                if (IsWebRuntime || IsMobileConstrainedRuntime) Evict();
            }
            Pump();
            TryFinalizeFallback();
            foreach (var item in loaded.Values)
                if (origin.DistanceTo(item.coordinate) <= visibleRadius) item.lastUse = Time.unscaledTime;
            if (Time.unscaledTime % 2f < Time.unscaledDeltaTime) Evict();
        }

        void FollowBootstrapGround()
        {
            if (!bootstrapGround || !target) return;
            // The map spans several kilometres. Keep the two-triangle safety
            // floor centred under the local player so a failed bundle cannot
            // leave a hole once the player has walked beyond the opening area.
            var local = transform.InverseTransformPoint(target.position);
            var floor = bootstrapGround.transform.localPosition;
            bootstrapGround.transform.localPosition = new Vector3(local.x, floor.y, local.z);
        }

        static bool HasGroundCollider(GameObject sector)
        {
            if (!sector) return false;
            foreach (var collider in sector.GetComponentsInChildren<MeshCollider>(true))
                if (collider && collider.enabled && collider.sharedMesh && collider.gameObject.layer == 8) return true;
            return false;
        }

        static bool HasGroundColliderAt(GameObject sector, Vector3 worldPosition)
        {
            if (!sector || !HasGroundCollider(sector)) return false;
            int mask = 1 << 8;
            // Terrain can sit considerably above the player's initial y after
            // a sector transition. Start high enough to cover every authored
            // slope while keeping a finite ray for inexpensive checks.
            var rayOrigin = worldPosition + Vector3.up * 256f;
            int hitCount = Physics.RaycastNonAlloc(rayOrigin, Vector3.down, groundHits, 768f, mask,
                QueryTriggerInteraction.Ignore);
            for (int i = 0; i < hitCount; i++)
                if (groundHits[i].collider && (groundHits[i].collider.transform == sector.transform ||
                    groundHits[i].collider.transform.IsChildOf(sector.transform))) return true;
            return false;
        }

        bool HasRealGroundAt(Vector3 worldPosition)
        {
            // Check every loaded, processed sector at the actual player point.
            // Hex rounding can put a spawn on a boundary, so relying only on
            // the coordinate key could reject a valid neighbouring collider.
            foreach (var item in loaded.Values)
                if (item.postProcessed && item.instance && HasGroundColliderAt(item.instance, worldPosition)) return true;
            return false;
        }

        bool HasReadyOriginAt(Vector3 worldPosition)
        {
            return hasOrigin && HasRealGroundAt(worldPosition);
        }

        void TryFinalizeFallback()
        {
            // Configure is called before Friday adds the CharacterController
            // and warps to the authored spawn. Do not decide that the origin
            // is safe from that temporary (0,0,0) transform. The first
            // LateUpdate after Warp is the authoritative position check.
            if (!target || (!target.GetComponent<CharacterController>() && !target.GetComponent<Rigidbody>())) return;
            bool ready = HasRealGroundAt(target.position);
            // A failed/slow sector must never leave the player over an
            // empty scene. Keep both fallbacks active until a real layer-8
            // collider is confirmed under the actual spawn. This also
            // recovers after a warp or an origin transition reuses a hidden
            // state from the previous sector.
            SetBootstrapGroundVisible(!ready);
            var streamer = GetComponent<MapSectorStreamer>();
            if (ready) streamer?.HideBakedMapForExternalBundles();
            else streamer?.ShowBakedMapForExternalBundles();
        }

        bool IsWithinSpawnWarmup(Vector3 worldPosition)
        {
            var local = transform.InverseTransformPoint(worldPosition);
            return local.x * local.x + local.z * local.z <= 128f * 128f;
        }

        void SetBootstrapGroundVisible(bool visible)
        {
            if (!bootstrapGround) return;
            if (visible) FollowBootstrapGround();
            bootstrapGround.SetActive(visible);
        }

        void UpdateOrigin(bool force)
        {
            var next = HexMapCoordinate.FromWorld(target ? transform.InverseTransformPoint(target.position) : Vector3.zero, sectorRadius);
            if (force || !hasOrigin || next != origin)
            {
                origin = next; hasOrigin = true;
                ResetPendingForOrigin();
                QueueDesired();
                if (IsWebRuntime || IsMobileConstrainedRuntime) Evict();
            }
            Pump();
        }

        bool InitialSectorsReady()
        {
            if (!loaded.ContainsKey(origin)) return false;
            if (!IsMemoryConstrainedRuntime && initialSectorOffsets != null)
                foreach (var offset in initialSectorOffsets)
                {
                    var coordinate = new HexMapCoordinate(origin.q + offset.x, origin.r + offset.y);
                    // Catalogues generated before the bootstrap metadata may
                    // legitimately omit an offset at the edge of a map.
                    if (catalog.ContainsKey(coordinate) && !loaded.ContainsKey(coordinate)) return false;
                }
            return loaded.Count >= Mathf.Min(InitialVisibleCount(), EffectiveMaxLoaded);
        }

        int InitialVisibleCount()
        {
            int count = 0;
            foreach (var e in catalog.Values)
                if (origin.DistanceTo(new HexMapCoordinate(e.q, e.r)) <= visibleRadius) count++;
            return Mathf.Max(1, count);
        }

        void SetOrigin(HexMapCoordinate coordinate, bool force)
        {
            if (force || !hasOrigin || coordinate != origin)
            {
                origin = coordinate; hasOrigin = true;
                ResetPendingForOrigin();
                QueueDesired();
            }
            Pump();
        }

        void QueueDesired()
        {
            var list = new List<CatalogEntry>(catalog.Values);
            list.Sort((a, b) => origin.DistanceTo(new HexMapCoordinate(a.q, a.r))
                .CompareTo(origin.DistanceTo(new HexMapCoordinate(b.q, b.r))));
            int budget = IsWebRuntime ? EffectiveMaxLoaded : int.MaxValue;
            int scheduled = loaded.Count + queued.Count;
            foreach (var entry in list)
            {
                var coordinate = new HexMapCoordinate(entry.q, entry.r);
                if (origin.DistanceTo(coordinate) > EffectivePrefetchRadius) continue;
                bool current = coordinate == origin;
                if (loaded.ContainsKey(coordinate) || queued.Contains(coordinate)) continue;
                // Always request the new origin, even while the old sector is
                // retained as a collision-safe transition fallback. Only the
                // replacement may exceed the current budget.
                if (!current && scheduled >= budget) continue;
                Enqueue(coordinate);
                scheduled++;
            }
        }

        void ResetPendingForOrigin()
        {
            // Pending requests for the previous origin waste bandwidth and can
            // briefly exceed the WebAssembly budget after a fast walk.
            pending.Clear();
            queued.Clear();
        }

        void QueueInitialSectors()
        {
            if (initialSectorOffsets == null) return;
            // These are enqueued before the normal desired set so a required
            // ground sector is downloaded before optional desktop sectors.
            foreach (var offset in initialSectorOffsets)
                Enqueue(new HexMapCoordinate(origin.q + offset.x, origin.r + offset.y), true);
        }

        void Enqueue(HexMapCoordinate coordinate, bool required = false)
        {
            if (!catalog.ContainsKey(coordinate) || loaded.ContainsKey(coordinate) || queued.Contains(coordinate)) return;
            if (required) pending.Enqueue(coordinate);
            else pending.Enqueue(coordinate);
            queued.Add(coordinate);
        }

        void Pump()
        {
            if (loading || !catalogReady) return;
            while (inFlight < Mathf.Max(1, EffectiveMaxConcurrentDownloads) && pending.Count > 0)
            {
                var coordinate = pending.Dequeue(); queued.Remove(coordinate);
                if (loaded.ContainsKey(coordinate)) continue;
                if (!catalog.TryGetValue(coordinate, out var entry)) continue;
                if (loadingBundles.Contains(entry.name))
                {
                    pending.Enqueue(coordinate); queued.Add(coordinate); break;
                }
                loadingBundles.Add(entry.name);
                StartCoroutine(LoadSector(coordinate));
                inFlight++;
            }
        }

        IEnumerator LoadCatalog()
        {
            loading = true;
            var request = UnityWebRequest.Get(BaseUrl + catalogName + "?v=" + MapCacheRevision);
            yield return request.SendWebRequest();
            if (request.result == UnityWebRequest.Result.Success)
            {
                try
                {
                    var parsed = JsonUtility.FromJson<Catalog>(request.downloadHandler.text.TrimStart('\uFEFF'));
                    catalog.Clear();
                    if (parsed?.bundles != null)
                        foreach (var entry in parsed.bundles)
                            if (!string.IsNullOrEmpty(entry.name)) catalog[new HexMapCoordinate(entry.q, entry.r)] = entry;
                    catalogReady = catalog.Count > 0;
                }
                catch (Exception error) { Debug.LogError("[TT] Catálogo de mapa inválido · " + error.Message); }
            }
            else Debug.LogError("[TT] No se pudo cargar el catálogo de mapa · " + request.error);
            request.Dispose(); loading = false;
        }

        IEnumerator LoadShared()
        {
            if (sharedBundle) yield break;
            yield return LoadBundle("map_shared", bundle => sharedBundle = bundle);
        }

        IEnumerator LoadSector(HexMapCoordinate coordinate)
        {
            var key = coordinate;
            if (!catalog.TryGetValue(key, out var entry)) { inFlight--; yield break; }
            AssetBundle bundle = bundles.TryGetValue(entry.name, out var cached) ? cached : null;
            if (!bundle)
            {
                yield return LoadBundle(entry.name, value => bundle = value, entry.hash);
                if (bundle) bundles[entry.name] = bundle;
            }
            if (bundle)
            {
                var prefab = bundle.LoadAsset<GameObject>(entry.asset);
                if (!prefab)
                {
                    var prefabs = bundle.LoadAllAssets<GameObject>();
                    foreach (var candidate in prefabs)
                        if (candidate.name == entry.asset) { prefab = candidate; break; }
                }
                if (prefab)
                {
                    var instance = Instantiate(prefab, transform, false);
                    instance.name = entry.name;
                    var item = new Loaded { coordinate = key, instance = instance, lastUse = Time.unscaledTime };
                    loaded[key] = item;
                    if (postProcessReady)
                    {
                        Town.ApplyExternalSector(instance);
                        item.postProcessed = true;
                        GetComponentInParent<TT.IbiFacades>()?.AddExternalSector(instance.GetComponent<BakedTown>());
                        Physics.SyncTransforms();
                    }
                    TryFinalizeFallback();
                }
            }
            loadingBundles.Remove(entry.name);
            inFlight--;
            // Release the previous sector immediately after the new origin
            // has a real floor and collider. Until this point Evict
            // deliberately keeps the old sector as the transition fallback.
            Evict();
        }

        IEnumerator LoadBundle(string name, Action<AssetBundle> result, string hash = null)
        {
            var uri = BaseUrl + name + "?v=" + MapCacheRevision;
            Hash128 parsed = default;
            bool hasHash = !string.IsNullOrEmpty(hash);
            if (hasHash) try { parsed = Hash128.Parse(hash); } catch { hasHash = false; }
            for (int attempt = 0; attempt < 2; attempt++)
            {
                var request = hasHash ? UnityWebRequestAssetBundle.GetAssetBundle(uri, parsed, 0) : UnityWebRequestAssetBundle.GetAssetBundle(uri);
                yield return request.SendWebRequest();
                if (request.result == UnityWebRequest.Result.Success)
                {
                    result(DownloadHandlerAssetBundle.GetContent(request));
                    request.Dispose();
                    yield break;
                }
                Debug.LogWarning("[TT] Sector no disponible " + name + " · intento " + (attempt + 1) + " · " + request.error);
                request.Dispose();
                if (attempt == 0) yield return new WaitForSecondsRealtime(.25f);
            }
        }

        void Evict()
        {
            if (!RequiresExternalBundles) return;
            // Keep the current sector visible until its replacement has
            // instantiated. This avoids a blank mobile transition and keeps
            // the previous floor and collision mesh under the player while a
            // slow bundle request is in flight. The next eviction releases
            // the old sector once the new origin is ready.
            if (!loaded.ContainsKey(origin)) return;
            int limit = EffectiveMaxLoaded;
            var victims = new List<Loaded>();
            foreach (var item in loaded.Values)
            {
                var distance = origin.DistanceTo(item.coordinate);
                // Keep the title warmup only until the player is configured.
                // The previous sector is retained only until the current
                // origin has instantiated its replacement.
                if (titleWarmup && IsInitialSector(item.coordinate)) continue;
                if (distance > EffectivePrefetchRadius || loaded.Count > limit && distance > 0) victims.Add(item);
            }
            victims.Sort((a, b) =>
            {
                var distanceOrder = origin.DistanceTo(b.coordinate).CompareTo(origin.DistanceTo(a.coordinate));
                return distanceOrder != 0 ? distanceOrder : a.lastUse.CompareTo(b.lastUse);
            });
            bool evicted = false;
            while (loaded.Count > limit && victims.Count > 0 || victims.Count > 0 && origin.DistanceTo(victims[0].coordinate) > EffectivePrefetchRadius)
            {
                var victim = victims[0]; victims.RemoveAt(0);
                if (victim.instance)
                {
                    GetComponentInParent<TT.IbiFacades>()?.RemoveExternalSector(victim.instance.transform);
                    Destroy(victim.instance);
                }
                loaded.Remove(victim.coordinate);
                evicted = true;
            }
            var usedBundles = new HashSet<string>();
            foreach (var item in loaded.Values)
                if (catalog.TryGetValue(item.coordinate, out var entry)) usedBundles.Add(entry.name);
            foreach (var pair in new List<KeyValuePair<string, AssetBundle>>(bundles))
                if (!usedBundles.Contains(pair.Key) && !loadingBundles.Contains(pair.Key))
                {
                    pair.Value.Unload(false);
                    bundles.Remove(pair.Key);
                }
            if (evicted) StartCoroutine(ReleaseUnused());
        }

        bool IsInitialSector(HexMapCoordinate coordinate)
        {
            if (initialSectorOffsets == null) return false;
            foreach (var offset in initialSectorOffsets)
                if (coordinate == new HexMapCoordinate(offset.x, offset.y)) return true;
            return false;
        }

        void OnDestroy()
        {
            if (bootstrapGround) Destroy(bootstrapGround);
            if (bootstrapGroundMaterial) Destroy(bootstrapGroundMaterial);
        }

        IEnumerator ReleaseUnused()
        {
            yield return null;
            yield return Resources.UnloadUnusedAssets();
        }
    }
}
