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
            public float lastUse;
        }

        [SerializeField] string bundleRoot = "Map";
        [SerializeField] string catalogName = "catalog.json";
        [SerializeField] float sectorRadius = 192f;
        [SerializeField] int visibleRadius = 1;
        [SerializeField] int prefetchRadius = 2;
        [SerializeField] int maxLoadedMobile = 7;
        [SerializeField] int maxConcurrentDownloads = 2;
        [SerializeField] bool forceExternal;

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
        bool loading;
        int inFlight;
        AssetBundle sharedBundle;

        public bool Enabled => forceExternal || Application.platform == RuntimePlatform.WebGLPlayer || Application.isMobilePlatform;
        public bool RequiresExternalBundles => Enabled || forceExternal;
        bool IsMemoryConstrainedRuntime => Application.isMobilePlatform || SystemInfo.deviceType == DeviceType.Handheld
            || Application.platform == RuntimePlatform.WebGLPlayer && Mathf.Min(Screen.width, Screen.height) <= 1024;
        int EffectivePrefetchRadius => IsMemoryConstrainedRuntime ? Mathf.Min(1, prefetchRadius) : prefetchRadius;
        int EffectiveMaxConcurrentDownloads => IsMemoryConstrainedRuntime ? 1 : maxConcurrentDownloads;

        public bool IsSectorReady(Vector3 worldPosition)
        {
            if (!RequiresExternalBundles) return true;
            var coordinate = HexMapCoordinate.FromWorld(transform.InverseTransformPoint(worldPosition), sectorRadius);
            return loaded.TryGetValue(coordinate, out var item) && item.instance;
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
            if (!catalogReady) yield return LoadCatalog();
            if (!catalogReady) yield break;
            yield return LoadShared();
            var start = HexMapCoordinate.FromWorld(Vector3.zero, sectorRadius);
            SetOrigin(start, true);
            while (inFlight > 0 || pending.Count > 0)
            {
                Pump();
                yield return null;
                if (loaded.ContainsKey(origin) && loaded.Count >= InitialCount()) break;
            }
        }

        public void Configure(Transform followTarget)
        {
            target = followTarget;
            if (!target || !RequiresExternalBundles) return;
            if (!catalogReady)
            {
                StartCoroutine(Bootstrap());
                return;
            }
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
            var next = HexMapCoordinate.FromWorld(transform.InverseTransformPoint(target.position), sectorRadius);
            if (!hasOrigin || next != origin)
            {
                origin = next; hasOrigin = true; QueueDesired();
            }
            Pump();
            foreach (var item in loaded.Values)
                if (origin.DistanceTo(item.coordinate) <= visibleRadius) item.lastUse = Time.unscaledTime;
            if (Time.unscaledTime % 2f < Time.unscaledDeltaTime) Evict();
        }

        void UpdateOrigin(bool force)
        {
            var next = HexMapCoordinate.FromWorld(target ? transform.InverseTransformPoint(target.position) : Vector3.zero, sectorRadius);
            if (force || !hasOrigin || next != origin)
            {
                origin = next; hasOrigin = true; QueueDesired();
            }
            Pump();
        }

        int InitialCount()
        {
            if (IsMemoryConstrainedRuntime) return 1;
            int count = 0;
            foreach (var e in catalog.Values)
                if (origin.DistanceTo(new HexMapCoordinate(e.q, e.r)) <= visibleRadius) count++;
            return Mathf.Max(1, count);
        }

        void SetOrigin(HexMapCoordinate coordinate, bool force)
        {
            if (force || !hasOrigin || coordinate != origin)
            {
                origin = coordinate; hasOrigin = true; QueueDesired();
            }
            Pump();
        }

        void QueueDesired()
        {
            var list = new List<CatalogEntry>(catalog.Values);
            list.Sort((a, b) => origin.DistanceTo(new HexMapCoordinate(a.q, a.r))
                .CompareTo(origin.DistanceTo(new HexMapCoordinate(b.q, b.r))));
            foreach (var entry in list)
            {
                var coordinate = new HexMapCoordinate(entry.q, entry.r);
                if (origin.DistanceTo(coordinate) > EffectivePrefetchRadius || loaded.ContainsKey(coordinate) || queued.Contains(coordinate)) continue;
                pending.Enqueue(coordinate); queued.Add(coordinate);
            }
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
            var request = UnityWebRequest.Get(BaseUrl + catalogName);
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
                    loaded[key] = new Loaded { coordinate = key, instance = instance, lastUse = Time.unscaledTime };
                }
            }
            loadingBundles.Remove(entry.name);
            inFlight--;
        }

        IEnumerator LoadBundle(string name, Action<AssetBundle> result, string hash = null)
        {
            var uri = BaseUrl + name;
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
            int limit = Application.platform == RuntimePlatform.WebGLPlayer || Application.isMobilePlatform ? Mathf.Max(3, maxLoadedMobile) : int.MaxValue;
            var victims = new List<Loaded>();
            foreach (var item in loaded.Values)
            {
                var distance = origin.DistanceTo(item.coordinate);
                if (distance > EffectivePrefetchRadius || loaded.Count > limit && distance > visibleRadius) victims.Add(item);
            }
            victims.Sort((a, b) => a.lastUse.CompareTo(b.lastUse));
            bool evicted = false;
            while (loaded.Count > limit && victims.Count > 0 || victims.Count > 0 && origin.DistanceTo(victims[0].coordinate) > EffectivePrefetchRadius)
            {
                var victim = victims[0]; victims.RemoveAt(0);
                if (victim.instance) Destroy(victim.instance);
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

        IEnumerator ReleaseUnused()
        {
            yield return null;
            yield return Resources.UnloadUnusedAssets();
        }
    }
}
