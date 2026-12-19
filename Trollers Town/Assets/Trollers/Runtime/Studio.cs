using System.Collections.Generic;
using UnityEngine;
namespace TT
{
    // Proportions in metres. +Z is the direction a character is facing.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class Studio
    {
        static readonly Dictionary<string, Material> palette = new Dictionary<string, Material>();
        public static Color Hex(string hex) => ColorUtility.TryParseHtmlString("#"+hex, out var c) ? c : Color.white;
        public static Transform Group(Transform parent, string name, Vector3 p=default)
        {
            var t=new GameObject(name).transform;
            t.SetParent(parent,false); t.localPosition=p; return t;
        }
        public static Material Paint(string hex,bool bright=false)
        {
            string key=hex+(bright?"!":"");
            if(palette.TryGetValue(key,out var m) && m!=null) return m;
            m=new Material(Shader.Find("Universal Render Pipeline/"+(bright?"Unlit":"Lit"))){name=key};
            m.color=Hex(hex); if(!bright)m.SetFloat("_Smoothness",.13f);
            palette[key]=m; return m;
        }
        public static Transform Shape(Transform t, string hex, float x,float y,float z,float w,float h,float d,
            int kind=0, bool glow=false,bool solid=false,float tilt=0)
        {
            var go=GameObject.CreatePrimitive(kind==0?PrimitiveType.Cube:kind==1?PrimitiveType.Sphere:PrimitiveType.Cylinder);
            var p=go.transform; p.SetParent(t,false); p.localPosition=new Vector3(x,y,z);
            p.localScale=new Vector3(w,kind==2?h*.5f:h,d); p.localRotation=Quaternion.Euler(0,0,tilt);
            go.name=hex; go.GetComponent<Renderer>().sharedMaterial=Paint(hex,glow);
            if(!solid && go.TryGetComponent<Collider>(out var c)){c.enabled=false; Object.Destroy(c);}
            return p;
        }
        public static void Release(){foreach(var m in palette.Values) Object.Destroy(m); palette.Clear();}
    }

}
