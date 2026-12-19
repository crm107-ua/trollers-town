using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Object=UnityEngine.Object;

namespace TT
{
    [InitializeOnLoad]
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class PresentationChecks
    {
        static bool deferred;
        static PresentationChecks()
        {
            EditorApplication.playModeStateChanged+=Transition;
            EditorApplication.quitting+=Release;
        }
        // The procedural city, skeletons and audio graph hold non-serializable native data.
        // Reloading the assemblies halfway through Play loses that data without calling Awake.
        static void Transition(PlayModeStateChange next)
        {
            if(next==PlayModeStateChange.EnteredPlayMode && !deferred && Object.FindAnyObjectByType<Friday>()){
                EditorApplication.LockReloadAssemblies();
                deferred=true;
            }
            if(next==PlayModeStateChange.ExitingPlayMode||next==PlayModeStateChange.EnteredEditMode) Release();
        }
        static void Release()
        {
            if(!deferred)return;
            deferred=false;
            EditorApplication.UnlockReloadAssemblies();
        }
        [MenuItem("Trollers/Pruebas/Presentación y anclaje en Play")]
        public static void CheckInEditor()=>Debug.Log(Run());
        public static string Run()
        {
            var game=Object.FindAnyObjectByType<Friday>();
            if(!Application.isPlaying||!game||game.n!=null)throw new InvalidOperationException("Empieza en la portada de Viernes en Play.");
            var city=game.city;
            if(city.transform.position.sqrMagnitude>.0001f||
               Quaternion.Angle(city.transform.rotation,Quaternion.identity)>.01f ||
               Mathf.Abs(Town.Ground(new Vector3(-1,500,-8)))>.18f)
                throw new InvalidOperationException("El suelo de la Palla no coincide con el origen.");
            if(!game.cam.allowHDR||!game.cam.GetUniversalAdditionalCameraData().renderPostProcessing)
                throw new InvalidOperationException("El posprocesado de cámara está desactivado.");
            var shaders=new[]{"Cielo","FachadasIbi","PlacaIbi","Bruma","Patina","Polen","Lluvia","Armas","Arboleda","RadarIbi","Infectado","Retrato","Huellas","Puro","Sierra","Parajes"};
            foreach(string id in shaders){
                var shader=Resources.Load<Shader>(id);
                if(!shader||!shader.isSupported||ShaderUtil.ShaderHasError(shader))
                    throw new InvalidOperationException("Shader ausente o incompatible: "+id);
            }
            foreach(string id in new[]{"asphalt_04","concrete_floor_worn_001","plastered_wall","clay_roof_tiles_02"}){
                var colour=Resources.Load<Texture2D>(id);var normal=Resources.Load<Texture2D>(id+"_n");
                if(!colour||!normal||!colour.isDataSRGB||normal.isDataSRGB)
                    throw new InvalidOperationException("Mapas de color o relieve incorrectos: "+id);
            }
            var batches=city.GetComponentsInChildren<MeshRenderer>().Count(r=>r.name.Contains("Carpintería"));
            if(batches==0||!city.GetComponent<IbiFacades>()||!city.transform.Find("Ibi · Señales de tráfico"))
                throw new InvalidOperationException("Falta detalle urbano en la Palla.");
            return "OK presentación · origen y terreno · "+batches+" sectores · "+shaders.Length+" shaders · 4 pares de mapas · cámara HDR";
        }
    }
}
