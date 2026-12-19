using UnityEditor;
using UnityEngine;

namespace TT
{
    public static class FacadeChecks
    {
        public static string Run()
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Trollers/IbiUrbano.prefab");
            if(!prefab)throw new System.IO.FileNotFoundException("Falta IbiUrbano.prefab.");
            return IbiFacades.Verify(prefab.GetComponent<BakedTown>());
        }
        [MenuItem("Trollers/Pruebas/Comprobar todas las rasantes de Ibi")]
        static void RunFromMenu()
        {
            string result=Run();
            if(result.EndsWith("APTO",System.StringComparison.Ordinal))Debug.Log(result);
            else Debug.LogError(result);
        }
    }
}
