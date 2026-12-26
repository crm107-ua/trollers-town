using UnityEngine;

namespace TT
{
    [DisallowMultipleComponent, RequireComponent(typeof(BoxCollider),typeof(MeshRenderer))]
    public sealed class StreetBin : MonoBehaviour
    {
        public enum Kind { Urban, Square, Packaging, Paper, Glass, General }
        [SerializeField] Kind kind;
        public Kind Type=>kind;
        public bool Accepts(Provision item)
        {
            if(item==null || !item.Waste)return false;
            switch(kind)
            {
                case Kind.Glass:return item.Material==TT.Packaging.Glass;
                case Kind.Paper:return item.Material==TT.Packaging.Cardboard;
                case Kind.Packaging:return item.Material is TT.Packaging.Can or TT.Packaging.Cup or TT.Packaging.Bag or TT.Packaging.Paper;
                default:return true;
            }
        }
        public string Hint=>kind switch{
            Kind.Paper=>"Solo cartón y cajas", Kind.Packaging=>"Solo envases ligeros",
            Kind.Glass=>"Solo botellas de cristal", _=>"Solo residuos"
        };
        public Vector3 Target=>transform.TransformPoint(GetComponent<BoxCollider>().center);
        void Awake()=>Show(false);
        internal void Show(bool on)
        {
            GetComponent<MeshRenderer>().enabled=on;
            GetComponent<BoxCollider>().enabled=on;
        }
    }
}
