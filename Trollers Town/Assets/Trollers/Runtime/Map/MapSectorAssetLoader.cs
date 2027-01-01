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
        const string MapCacheRevision = "0115-10-ground-safe";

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

        public bool Enabled => forceExternal || Application.platform == RuntimePlatform.WebGLPlayer || Application.isMobilePlatform;
        public bool RequiresExternalBundles => Enabled || forceExternal;
        public bool HasLoadedSectors => loaded.Count > 0;
        public bool HasReadyOrigin => hasOrigin && loaded.TryGetValue(origin, out var item) &&
            item.instance && HasGroundCollider(item.instance);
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
        int EffectivePrefetchRadius => IsMemoryConstrainedRuntime ? 1 :
            (IsWebRuntime ? 1 : prefetchRadius);
        int EffectiveMaxConcurrentDownloads => IsWebRuntime ? 1 : maxConcurrentDownloads;
        int EffectiveMaxLoaded => IsWebRuntime ? Mathf.Clamp(maxLoadedMobile, 2, 2) : int.MaxValue;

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
        }

        public bool IsSectorReady(Vector3 worldPosition)
        {
            if (!RequiresExternalBundles) return true;
            var coordinate = HexMapCoordinate.FromWorld(transform.InverseTransformPoint(worldPosition), sectorRadius);
            if (loaded.TryGetValue(coordinate, out var item) && item.instance && HasGroundCollider(item.instance)) return true;
            // The authored spawn sits just across the axial rounding boundary.
            // q0,r0 is the current plaza sector while q0,r-1 is its warmup
            // neighbour. Treat the current sector as ready for this small
            // spawn radius so movement is never blocked at startup.
            if (spawnWarmupActive && hasOrigin && loaded.TryGetValue(origin, out var warmup) &&
                warmup.instance && HasGroundCollider(warmup.instance) && IsWithinSpawnWarmup(worldPosition)) return true;
            return bootstrapGround && bootstrapGround.activeSelf;
        }

        void Awake()
        {
            if (RequiresExternalBundles && IsMemoryConstrainedRuntime) EnsureBootstrapGround();
        }

        void EnsureBootstrapGround()
        {
            if (bootstrapGround) return;
            bootstrapGround = GameObject.CreatePrimitive(PrimitiveType.Plane);
            bootstrapGround.name = "Mapa · suelo de arranque móvil";
            bootstrapGround.transform.SetParent(transform, false);
            bootstrapGround.transform.localPosition = new Vector3(0f, -.06f, 0f);
            bootstrapGround.transform.localRotation = Quaternion.identity;
            bootstrapGround.transform.localScale = new Vector3(64f, 1f, 64f);
            // Keep it outside the generated terrain layer so the facade
            // reconstruction does not index this emergency mesh as city data.
            bootstrapGround.layer = 0;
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
            if (IsMemoryConstrainedRuntime) EnsureBootstrapGround();
            titleWarmup = IsMemoryConstrainedRuntime;
            if (!catalogReady) yield return LoadCatalog();
            if (!catalogReady) yield break;
            yield return LoadShared();
            var start = HexMapCoordinate.FromWorld(Vector3.zero, sectorRadius);
            // Constrained browsers start with the origin q0,r0 and its
            // neighbouring q0,r-1 warmup sector. Desktop WebGL queues the
            // same bounded opening set, so roads, slopes and structures do
            // not appear as holes while the remaining catalog is streamed.
            if (IsMemoryConstrainedRuntime && catalog.ContainsKey(new HexMapCoordinate(0, -1)))
            {
                // The title camera starts near the boundary, but the plaza,
                // spawn and its slopes belong to q0,r0. Keep q0,r-1 as the
                // neighbouring warmup sector and request both before hiding
                // the baked fallback. Loading only q0,r-1 made the centre of
                // the map look empty and left the controller without its real
                // ground collider.
                origin = start;
                hasOrigin = true;
                spawnWarmupActive = true;
                QueueInitialSectors();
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
            // The first player position is only a few metres from the title
            // camera, while the hex rounding boundary lies at z=0. The real
            // spawn floor belongs to q0,r-1, so do not replace it with q0,r0
            // merely because the CharacterController starts at the origin.
            if (spawnWarmupActive && IsWithinSpawnWarmup(target.position)) return;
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
            if (!target || !catalogReady) return;
            if (spawnWarmupActive)
            {
                if (IsWithinSpawnWarmup(target.position)) { Pump(); return; }
                spawnWarmupActive = false;
            }
            var next = HexMapCoordinate.FromWorld(transform.InverseTransformPoint(target.position), sectorRadius);
            if (!hasOrigin || next != origin)
            {
                SetBootstrapGroundVisible(true);
                origin = next; hasOrigin = true;
                ResetPendingForOrigin();
                QueueDesired();
                if (IsWebRuntime || IsMobileConstrainedRuntime) Evict();
            }
            Pump();
            foreach (var item in loaded.Values)
                if (origin.DistanceTo(item.coordinate) <= visibleRadius) item.lastUse = Time.unscaledTime;
            if (Time.unscaledTime % 2f < Time.unscaledDeltaTime) Evict();
        }

        static bool HasGroundCollider(GameObject sector)
        {
            if (!sector) return false;
            foreach (var collider in sector.GetComponentsInChildren<MeshCollider>(true))
                if (collider && collider.enabled && collider.sharedMesh && collider.gameObject.layer == 8) return true;
            return false;
        }

        bool IsWithinSpawnWarmup(Vector3 worldPosition)
        {
            var local = transform.InverseTransformPoint(worldPosition);
            return local.x * local.x + local.z * local.z <= 128f * 128f;
        }

        void SetBootstrapGroundVisible(bool visible)
        {
            if (bootstrapGround) bootstrapGround.SetActive(visible);
        }

        void HideBootstrapGroundWhenSectorReady(HexMapCoordinate coordinate)
        {
            if (coordinate == origin && HasReadyOrigin) SetBootstrapGroundVisible(false);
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
            if (initialSectorOffsets != null)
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
                    }
                    HideBootstrapGroundWhenSectorReady(key);
                    if (key == origin && HasReadyOrigin)
                        GetComponent<MapSectorStreamer>()?.HideBakedMapForExternalBundles();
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
