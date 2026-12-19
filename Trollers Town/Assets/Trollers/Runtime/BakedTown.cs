using UnityEngine;
namespace TT
{
    [System.Serializable] public class StreetInfo
    {
        public string title;
        public Vector3[] points;
    }
    public sealed class BakedTown:MonoBehaviour
    {
        public Vector3[] benches, fountains, toilets, lamps, trees, decorative, faces;
        public StreetInfo[] roads;
        public Light[] pool;
        public TextMesh[] signs;
        public Material windows;
    }
}
