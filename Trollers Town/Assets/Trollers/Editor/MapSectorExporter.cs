#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace TT.Editor
{
    /// <summary>
    /// Splits the baked town prefab into spatial prefabs.  The source prefab is
    /// never modified.  Objects whose bounds cross a cell boundary are copied
    /// to each intersecting cell so terrain and colliders never have a seam at
    /// the streaming edge.
    ///
    /// This exporter intentionally works on the existing baked art. It keeps
    /// all materials, meshes, LODs and MeshColliders referenced by the source,
    /// which preserves the desktop visual result while giving the mobile
    /// runtime a bounded unit that it can load and unload.
    /// </summary>
    public static class MapSectorExporter
    {
        const string Source = "Assets/Trollers/IbiUrbano.prefab";
        const string Output = "Assets/Trollers/Map/Sectors";
        const string CatalogPath = "Assets/Trollers/Map/MapSectorCatalog.asset";
        const float CellSize = 128f;

        [MenuItem("TT/Map/Export sectors from baked town")]
        public static void ExportMenu() => Export(Source, Output, CatalogPath, CellSize);

        /// <summary>Called by CI or a local editor script without opening a menu.</summary>
        public static void Export(string sourcePath, string outputPath, string catalogPath, float cellSize)
        {
            if (cellSize < 16f) throw new ArgumentOutOfRangeException(nameof(cellSize));
            var source = AssetDatabase.LoadAssetAtPath<GameObject>(sourcePath);
            if (!source) throw new FileNotFoundException("No se encontró el prefab del mapa", sourcePath);

            var temp = (GameObject)PrefabUtility.InstantiatePrefab(source);
            try
            {
                var artRoot = temp.transform.Find("Ibi · Viernes") ?? temp.transform;
                var buckets = new Dictionary<(int x, int z), List<Transform>>();
                var bounds = new Dictionary<(int x, int z), Bounds>();

                // The baked prefab has a single art root and thousands of direct
                // geometry children. Cloning one direct child keeps nested mesh
                // filters and colliders together.
                for (int i = 0; i < artRoot.childCount; i++)
                {
                    var child = artRoot.GetChild(i);
                    if (!TryGetBounds(child, out var b)) continue;
                    int minX = Cell(b.min.x, cellSize), maxX = Cell(b.max.x, cellSize);
                    int minZ = Cell(b.min.z, cellSize), maxZ = Cell(b.max.z, cellSize);
                    for (int x = minX; x <= maxX; x++)
                    for (int z = minZ; z <= maxZ; z++)
                    {
                        var key = (x, z);
                        if (!buckets.TryGetValue(key, out var list))
                            buckets[key] = list = new List<Transform>();
                        list.Add(child);
                        if (bounds.TryGetValue(key, out var old)) { old.Encapsulate(b); bounds[key] = old; }
                        else bounds[key] = b;
                    }
                }

                EnsureFolder(outputPath);
                var catalog = AssetDatabase.LoadAssetAtPath<MapSectorCatalog>(catalogPath);
                if (!catalog)
                {
                    EnsureFolder(Path.GetDirectoryName(catalogPath).Replace('\\', '/'));
                    catalog = ScriptableObject.CreateInstance<MapSectorCatalog>();
                    AssetDatabase.CreateAsset(catalog, catalogPath);
                }
                catalog.cellSize = cellSize;

                // Remove stale generated prefabs so an old high-detail sector
                // cannot survive a later export with a different grid.
                foreach (var old in AssetDatabase.FindAssets("t:Prefab", new[] { outputPath }))
                {
                    var oldPath = AssetDatabase.GUIDToAssetPath(old);
                    AssetDatabase.DeleteAsset(oldPath);
                }

                var cells = new List<MapSectorCell>(buckets.Count);
                foreach (var pair in buckets)
                {
                    var x = pair.Key.x; var z = pair.Key.z;
                    string id = $"cell_{x}_{z}";
                    string path = $"{outputPath}/{id}.prefab";
                    var root = new GameObject(id);
                    root.isStatic = true;
                    foreach (var child in pair.Value)
                    {
                        var clone = UnityEngine.Object.Instantiate(child.gameObject, root.transform);
                        clone.name = child.name;
                        SetStaticAndColliders(clone);
                    }
                    var saved = PrefabUtility.SaveAsPrefabAsset(root, path);
                    UnityEngine.Object.DestroyImmediate(root);
                    if (!saved) throw new InvalidOperationException("No se pudo guardar " + path);
                    cells.Add(new MapSectorCell
                    {
                        id = id, x = x, z = z, bounds = bounds[pair.Key],
                        prefab = path, bundle = id
                    });
                }
                catalog.cells = cells.ToArray();
                EditorUtility.SetDirty(catalog);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                Debug.Log($"[TT] Sectores exportados: {cells.Count}. Fuente intacta: {sourcePath}");
            }
            finally { UnityEngine.Object.DestroyImmediate(temp); }
        }

        static int Cell(float value, float size) => Mathf.FloorToInt(value / size);

        static bool TryGetBounds(Transform root, out Bounds bounds)
        {
            var renderers = root.GetComponentsInChildren<Renderer>(true);
            var colliders = root.GetComponentsInChildren<Collider>(true);
            bool found = false; bounds = default;
            foreach (var r in renderers) { if (!found) { bounds = r.bounds; found = true; } else bounds.Encapsulate(r.bounds); }
            foreach (var c in colliders) { if (!found) { bounds = c.bounds; found = true; } else bounds.Encapsulate(c.bounds); }
            return found && bounds.size.sqrMagnitude > .0001f;
        }

        static void SetStaticAndColliders(GameObject root)
        {
            foreach (var t in root.GetComponentsInChildren<Transform>(true)) t.gameObject.isStatic = true;
        }

        static void EnsureFolder(string path)
        {
            path = path.Replace('\\', '/');
            if (string.IsNullOrEmpty(path) || path == "Assets") return;
            var parts = path.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                var next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
    }
}
#endif
