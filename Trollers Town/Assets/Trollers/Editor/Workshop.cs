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
namespace TT
{
    public static class Workshop
    {
        public const string Game="Assets/Scenes/Viernes.unity", Tour="Assets/Scenes/CascoAntiguo.unity";
        const string Model="Assets/Trollers/IbiUrbano.prefab", Meshes="Assets/Trollers/IbiUrbano.asset";
        const float MapSectorRadius=96f;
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
                art.sectorStreamer=streamer;
                int tagged=0;
                foreach(var child in art.GetComponentsInChildren<Transform>(true))
                {
                    if(!child.name.StartsWith("Ibi ",StringComparison.Ordinal))continue;
                    if(!child.GetComponent<MeshRenderer>() && !child.GetComponent<Collider>())continue;
                    var tag=child.GetComponent<Map.MapSectorTag>() ?? child.gameObject.AddComponent<Map.MapSectorTag>();
                    tag.Set(Map.HexMapCoordinate.FromWorld(child.localPosition,MapSectorRadius),child.GetComponent<Collider>()!=null);
                    tagged++;
                }
                if(tagged==0)throw new Exception("No se encontraron lotes de malla para etiquetar.");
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
            AssetDatabase.SaveAssets();
            var folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../../Web"));
            Directory.CreateDirectory(folder);
            PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.dataCaching=true;
            PlayerSettings.WebGL.initialMemorySize=384;
            PlayerSettings.WebGL.maximumMemorySize=2048;
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                scenes=new[]{Game,Tour},locationPathName=folder,target=BuildTarget.WebGL,options=BuildOptions.None});
            Debug.Log("[TT] WebGL / "+report.summary.result+" / "+report.summary.totalErrors+" errores / "+report.summary.totalSize+" bytes");
            if(report.summary.result!=BuildResult.Succeeded)throw new Exception("No se pudo crear el juego web.");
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
