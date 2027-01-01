using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor.Build.Reporting;
using System.IO;
using System;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;
using System.Collections.Generic;
using System.Text;
namespace TT
{
    public static class Workshop
    {
        public const string Game="Assets/Scenes/Viernes.unity", Tour="Assets/Scenes/CascoAntiguo.unity";
        const string Model="Assets/Trollers/IbiUrbano.prefab", Meshes="Assets/Trollers/IbiUrbano.asset";
        const string MapBundleAssets="Assets/Trollers/MapBundles";
        const string MapSharedAssets=MapBundleAssets+"/Shared";
        // Keep one map sector per AssetBundle. A regional bundle with several
        // prefabs retains every region's serialized data in Safari even when
        // only one prefab is instantiated, which caused mobile OOMs.
        const int BundleRegionSize=1;
        const float MapSectorRadius=192f;
        [MenuItem("Trollers/Abrir el viernes")]
        static void Open(){
            if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())EditorSceneManager.OpenScene(Game);
        }
        [MenuItem("Trollers/Abrir paseo por Ibi")]
        static void Walk(){
            if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())EditorSceneManager.OpenScene(Tour);
        }
        public static string Install(){
            if(Application.isPlaying || SceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("La escena debe estar guardada y el editor detenido.");
            if(!File.Exists(Model)){
                var temp=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                var t=new Town();
                var block=new GameObject("Ibi");
                var art=block.AddComponent<BakedTown>();
                art.sectorStreamer=block.AddComponent<TT.Map.MapSectorStreamer>();
                t.Build(block.transform,AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Trollers/Editor/IbiCartografia.bytes"));
                var main=ScriptableObject.CreateInstance<DistrictData>();
                string path=AssetDatabase.GenerateUniqueAssetPath(Meshes);
                AssetDatabase.CreateAsset(main,path);
                t.Export(art,o=>AssetDatabase.AddObjectToAsset(o,main));
                AssetDatabase.SaveAssets();AssetDatabase.ImportAsset(path);
                PrefabUtility.SaveAsPrefabAsset(block,Model,out bool ok);
                if(!ok)throw new Exception("No se pudo guardar el barrio.");
                Object.DestroyImmediate(block);
            }
            Setup(Tour,true);
            Setup(Game,false);
            EditorSceneManager.OpenScene(Game);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Game,true),new EditorBuildSettingsScene(Tour,true)};
            PlayerSettings.companyName="The Trollers";
            PlayerSettings.productName="Trollers Town";
            PlayerSettings.SplashScreen.show=false;
            PlayerSettings.SplashScreen.showUnityLogo=false;
            PlayerSettings.bundleVersion="0.11.5";
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone,"es.trollers.town");
            PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
            PlayerSettings.defaultScreenHeight=720;PlayerSettings.defaultScreenWidth=1280;
            PlayerSettings.resizableWindow=true;
            AssetDatabase.SaveAssets();
            var view=SceneView.lastActiveSceneView;
            if(view!=null)view.LookAt(new Vector3(0,1.4f,1),Quaternion.Euler(12,21,0),12,false,true);
            var obj=Object.FindAnyObjectByType<Friday>();
            if(!obj || !obj.city || obj.city.roads.Length<1000)throw new Exception("Error al enlazar la escena.");
            int missing=0;var filters=obj.city.GetComponentsInChildren<MeshFilter>(true);
            foreach(var m in filters)if(!m.sharedMesh)missing++;
            return "Viernes + CascoAntiguo. Mallas "+filters.Length+" · ausentes "+missing+" · bancos "+obj.city.benches.Length;
        }

        [MenuItem("Trollers/Mapa/Preparar sectores hexagonales")]
        public static void TagMapSectors()
        {
            if(Application.isPlaying)throw new InvalidOperationException("Detén la partida antes de preparar el mapa.");
            EnsureMapSectors();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[TT] Sectores hexagonales preparados en "+Model);
        }

        static void EnsureMapSectors()
        {
            var root=PrefabUtility.LoadPrefabContents(Model);
            try
            {
                var art=root.GetComponentInChildren<BakedTown>(true);
                if(!art)throw new Exception("El prefab geográfico no contiene BakedTown.");
                var streamer=art.GetComponent<Map.MapSectorStreamer>();
                if(!streamer)streamer=art.gameObject.AddComponent<Map.MapSectorStreamer>();
                var loader=art.GetComponent<Map.MapSectorAssetLoader>();
                if(!loader)loader=art.gameObject.AddComponent<Map.MapSectorAssetLoader>();
                art.sectorStreamer=streamer;
                art.sectorLoader=loader;
                int tagged=0;
                foreach(var child in art.GetComponentsInChildren<Transform>(true))
                {
                    if(!child.name.StartsWith("Ibi ",StringComparison.Ordinal))continue;
                    if(!child.GetComponent<MeshRenderer>() && !child.GetComponent<Collider>())continue;
                    var tag=child.GetComponent<Map.MapSectorTag>() ?? child.gameObject.AddComponent<Map.MapSectorTag>();
                    var filter=child.GetComponent<MeshFilter>();
                    var meshCollider=child.GetComponent<MeshCollider>();
                    var mesh=filter?filter.sharedMesh:meshCollider?meshCollider.sharedMesh:null;
                    var center=mesh?mesh.bounds.center:child.localPosition;
                    tag.Set(Map.HexMapCoordinate.FromWorld(center,MapSectorRadius),child.GetComponent<Collider>()!=null);
                    tagged++;
                }
                if(tagged==0 && !File.Exists(Path.Combine(MapBundleAssets,"catalog.json")))
                    throw new Exception("No se encontraron lotes de malla para etiquetar.");
                PrefabUtility.SaveAsPrefabAsset(root,Model);
                Debug.Log("[TT] "+tagged+" lotes de mapa etiquetados");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }
        static void Setup(string path,bool walk)
        {
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var root=new GameObject(walk?"Casco antiguo":"One More Friday");
            var loop=root.AddComponent<Friday>();loop.oldTown=walk;
            var model=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Model),root.transform);
            loop.city=model.GetComponent<BakedTown>();
            loop.shaders=new[]{Shader.Find("Universal Render Pipeline/Lit"),Shader.Find("Universal Render Pipeline/Unlit"),Shader.Find("Universal Render Pipeline/Simple Lit")};
            var camera=new GameObject("Cámara principal");camera.tag="MainCamera";
            camera.transform.SetParent(root.transform);
            var cam=loop.cam=camera.AddComponent<Camera>();
            camera.AddComponent<AudioListener>();
            cam.GetUniversalAdditionalCameraData().renderShadows=true;
            cam.transform.position=walk?new Vector3(77,9.3f,-206):new Vector3(-2,1.8f,-3.3f);
            cam.transform.LookAt(walk?new Vector3(95,13,-202):new Vector3(3,3,-22));
            var sun=new GameObject("Sol de Ibi");
            sun.transform.SetParent(root.transform);sun.transform.rotation=Quaternion.Euler(32,140,0);
            loop.sun=sun.AddComponent<Light>();loop.sun.type=LightType.Directional;
            loop.sun.intensity=1.6f;loop.sun.color=new Color(1,.79f,.65f);loop.sun.shadows=LightShadows.Soft;
            loop.sun.shadowStrength=.78f;
            RenderSettings.ambientMode=AmbientMode.Trilight;
            RenderSettings.ambientSkyColor=new Color(.69f,.72f,.81f);
            RenderSettings.ambientEquatorColor=new Color(.66f,.56f,.6f);
            RenderSettings.ambientGroundColor=new Color(.4f,.35f,.34f);
            RenderSettings.sun=loop.sun;
            if(!EditorSceneManager.SaveScene(scene,path))throw new Exception("No se ha podido guardar "+path);
        }
        // scripts/unity.py web invokes this from the isolated WebEditor copy.
        // Do not change the active build target or packages of the main editor.
        public static void Web()
        {
            if(Application.isPlaying)throw new InvalidOperationException("Detén la partida antes de compilar.");
            if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL,BuildTarget.WebGL))
                throw new Exception("Falta Web Build Support de Unity.");
            if(!File.Exists(Path.Combine(Application.dataPath,"../.tt-web")))
                throw new InvalidOperationException("Usa python3 scripts/unity.py web desde la raíz del repositorio.");
            EnsureMapSectors();
            BuildMapBundles(BuildTarget.WebGL,Path.Combine(Application.dataPath,"../../Web/Map"));
            AssetDatabase.SaveAssets();
            var folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../../Web"));
            Directory.CreateDirectory(folder);
            PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.dataCaching=true;
            // Safari iOS can reject a large contiguous heap before Unity
            // renders its first frame. Keep startup and growth within a
            // mobile-safe budget while map sectors stream externally.
            PlayerSettings.WebGL.initialMemorySize=64;
            PlayerSettings.WebGL.maximumMemorySize=512;
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                scenes=new[]{Game,Tour},locationPathName=folder,target=BuildTarget.WebGL,options=BuildOptions.None});
            Debug.Log("[TT] WebGL / "+report.summary.result+" / "+report.summary.totalErrors+" errores / "+report.summary.totalSize+" bytes");
            if(report.summary.result!=BuildResult.Succeeded)throw new Exception("No se pudo crear el juego web.");
        }

        /// <summary>
        /// Exports every tagged batch as a separate WebGL AssetBundle. Unity's
        /// bundle dependency graph keeps only the mesh sub-assets referenced by
        /// each sector, so the 193 MB source asset is never copied wholesale.
        /// </summary>
        static void BuildMapBundles(BuildTarget target,string output)
        {
            // AssetDatabase paths are project-relative while Directory APIs
            // use the process working directory. The isolated WebEditor is
            // launched from the repository root, so create the generated
            // folders beside Application.dataPath explicitly before creating
            // the first shared material.
            var mapBundlesDisk=Path.Combine(Application.dataPath,"Trollers/MapBundles");
            Directory.CreateDirectory(mapBundlesDisk);
            Directory.CreateDirectory(Path.Combine(mapBundlesDisk,"Shared"));
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            var root=PrefabUtility.LoadPrefabContents(Model);
            var entries=new List<(int q,int r,string bundle,string asset)>();
            try
            {
                var art=root.GetComponentInChildren<BakedTown>(true);
                if(!art)throw new Exception("El prefab geográfico no contiene BakedTown.");
                var tags=art.GetComponentsInChildren<Map.MapSectorTag>(true);
                if(tags.Length==0)
                {
                    Debug.Log("[TT] Los sectores ya están externalizados. Se conserva el catálogo existente.");
                    return;
                }
                var groups=new Dictionary<Map.HexMapCoordinate,List<Map.MapSectorTag>>();
                foreach(var tag in tags)
                {
                    if(!groups.TryGetValue(tag.Coordinate,out var list))groups.Add(tag.Coordinate,list=new List<Map.MapSectorTag>());
                    list.Add(tag);
                }
                var sharedMaterials=new Dictionary<Material,Material>();
                var sharedTextures=new Dictionary<Texture,Texture>();
                var anchorMaterials=new Dictionary<Material,Material>();
                var anchorTextures=new Dictionary<Texture,Texture>();
                if(art.windows)art.windows=CloneMaterial(art.windows,anchorMaterials,anchorTextures,"MapWindows.mat",null);
                foreach(var pair in groups)
                {
                    var c=pair.Key;
                    int regionQ=Mathf.FloorToInt(c.q/(float)BundleRegionSize);
                    int regionR=Mathf.FloorToInt(c.r/(float)BundleRegionSize);
                    var bundle="map_region_"+regionQ+"_"+regionR;
                    var asset="MapSector_"+c.q+"_"+c.r;
                    var sector=new GameObject("MapSector_"+c.q+"_"+c.r);
                    foreach(var tag in pair.Value)
                    {
                        var clone=Object.Instantiate(tag.gameObject,sector.transform,true);
                        RemapMaterials(clone,sharedMaterials,sharedTextures,"map_shared");
                        clone.name=tag.gameObject.name;
                    }
                    var path=MapBundleAssets+"/MapSector_"+c.q+"_"+c.r+".prefab";
                    PrefabUtility.SaveAsPrefabAsset(sector,path);
                    Object.DestroyImmediate(sector);
                    AssetImporter.GetAtPath(path).assetBundleName=bundle;
                    entries.Add((c.q,c.r,bundle,asset));
                }
                foreach(var tag in tags)Object.DestroyImmediate(tag.gameObject);
                var loader=art.GetComponent<Map.MapSectorAssetLoader>();
                if(!loader)loader=art.gameObject.AddComponent<Map.MapSectorAssetLoader>();
                var streamer=art.GetComponent<Map.MapSectorStreamer>();
                if(!streamer)streamer=art.gameObject.AddComponent<Map.MapSectorStreamer>();
                art.sectorLoader=loader;art.sectorStreamer=streamer;
                PrefabUtility.SaveAsPrefabAsset(root,Model);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
            AssetDatabase.SaveAssets();AssetDatabase.Refresh();
            if(entries.Count==0)return;
            if(Directory.Exists(output))Directory.Delete(output,true);
            Directory.CreateDirectory(output);
            var manifest=BuildPipeline.BuildAssetBundles(output,BuildAssetBundleOptions.ChunkBasedCompression,target);
            if(!manifest)throw new Exception("Unity no pudo crear los AssetBundles del mapa.");
            var json=new StringBuilder("{\"bundles\":[");
            bool first=true;
            foreach(var entry in entries)
            {
                var hash=manifest.GetAssetBundleHash(entry.bundle).ToString();
                if(!first)json.Append(',');first=false;
                json.Append("{\"name\":\"").Append(entry.bundle).Append("\",\"asset\":\"").Append(entry.asset)
                    .Append("\",\"hash\":\"").Append(hash)
                    .Append("\",\"q\":").Append(entry.q).Append(",\"r\":").Append(entry.r).Append('}');
            }
            json.Append("]}");
            File.WriteAllText(Path.Combine(output,"catalog.json"),json.ToString(),new UTF8Encoding(false));
            foreach(var file in Directory.GetFiles(output,"*.manifest"))File.Delete(file);
            Debug.Log("[TT] "+entries.Count+" sectores AssetBundle en "+output);
        }

        static string SafeName(string value)
        {
            foreach(var ch in Path.GetInvalidFileNameChars())value=value.Replace(ch,'_');
            return value.Replace('/','_').Replace(' ','_');
        }

        static Material CloneMaterial(Material source,Dictionary<Material,Material> materials,
            Dictionary<Texture,Texture> textures,string fileName,string bundle)
        {
            if(!source)return null;
            if(materials.TryGetValue(source,out var ready))return ready;
            // AssetDatabase.CreateAsset requires a native material extension.
            // Fresh WebEditor copies do not contain generated MapBundles, so
            // this path is exercised on every clean WebGL build. Keep the
            // explicit extension supplied by MapWindows.mat and add it for
            // the generated material names used by sector renderers.
            var materialFile=SafeName(fileName);
            if(!materialFile.EndsWith(".mat",StringComparison.OrdinalIgnoreCase))materialFile += ".mat";
            var path=MapSharedAssets+"/"+materialFile;
            var material=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!material)
            {
                material=Object.Instantiate(source);material.name=Path.GetFileNameWithoutExtension(path);
                AssetDatabase.CreateAsset(material,path);
            }
            materials[source]=material;
            foreach(var property in source.GetTexturePropertyNames())
            {
                var texture=source.GetTexture(property);
                if(!(texture is Texture2D texture2D))continue;
                if(!textures.TryGetValue(texture,out var cloneTexture))
                {
                    var texturePath=MapSharedAssets+"/"+SafeName("Texture_"+texture.name)+".asset";
                    cloneTexture=AssetDatabase.LoadAssetAtPath<Texture>(texturePath);
                    if(!cloneTexture)
                    {
                        cloneTexture=Object.Instantiate(texture2D);cloneTexture.name=Path.GetFileNameWithoutExtension(texturePath);
                        AssetDatabase.CreateAsset(cloneTexture,texturePath);
                    }
                    textures[texture]=cloneTexture;
                    if(bundle!=null)AssetImporter.GetAtPath(texturePath).assetBundleName=bundle;
                }
                material.SetTexture(property,cloneTexture);
            }
            if(bundle!=null)AssetImporter.GetAtPath(path).assetBundleName=bundle;
            EditorUtility.SetDirty(material);return material;
        }

        static void RemapMaterials(GameObject root,Dictionary<Material,Material> materials,
            Dictionary<Texture,Texture> textures,string bundle)
        {
            foreach(var renderer in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                var source=renderer.sharedMaterials;var copy=new Material[source.Length];
                for(int i=0;i<source.Length;i++)copy[i]=CloneMaterial(source[i],materials,textures,
                    "Material_"+(source[i]?source[i].name:"null")+"_"+i,bundle);
                renderer.sharedMaterials=copy;
            }
        }
        [MenuItem("Trollers/Compilar/macOS")]
        public static void Mac()=>Compile(BuildTarget.StandaloneOSX, "x64arm64", "Mac");
        [MenuItem("Trollers/Compilar/Windows x64")]
        public static void Windows()=>Compile(BuildTarget.StandaloneWindows64, "x64", "Windows");
        [MenuItem("Trollers/Compilar/Windows ARM64")]
        public static void WindowsArm64()=>Compile(BuildTarget.StandaloneWindows64, "ARM64", "Windows-ARM64");
        [MenuItem("Trollers/Compilar/Ubuntu x64")]
        public static void Ubuntu()=>Compile(BuildTarget.StandaloneLinux64, "x64", "Ubuntu");
        static void Compile(BuildTarget target,string architecture,string destination)
        {
            bool windows=target==BuildTarget.StandaloneWindows64,linux=target==BuildTarget.StandaloneLinux64;
            if(Application.isPlaying)throw new InvalidOperationException("Detén la partida antes de compilar.");
            if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,target))throw new Exception("Módulo no disponible "+target);
            // The editor can inherit ARM64 from the host even when building for Windows.
            if(!linux)EditorUserBuildSettings.SetPlatformSettings("Standalone",windows?"Win":"OSXUniversal","Architecture",architecture);
            string folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../../Builds",destination));
            Directory.CreateDirectory(folder);
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                scenes=new[]{Game,Tour},locationPathName=Path.Combine(folder,windows?"Trollers Town.exe":linux?"Trollers Town.x86_64":"Trollers Town.app"),
                target=target,options=BuildOptions.None});
            string result=target+" / "+report.summary.result+" / "+report.summary.totalErrors+" errores / "+report.summary.totalSize+" bytes";
            if(report.summary.totalErrors>0)foreach(var step in report.steps)foreach(var entry in step.messages)
                if(entry.type==LogType.Error || entry.type==LogType.Exception) Debug.LogWarning("[TT detalle] "+entry.content);
            if(report.summary.result!=BuildResult.Succeeded)throw new Exception(result);
            Debug.Log("[TT] "+result);
        }
    }
}
