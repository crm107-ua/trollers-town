using UnityEngine;
namespace TT
{
    using TT.Map;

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
        public MapSectorStreamer sectorStreamer;
        public MapSectorAssetLoader sectorLoader;
        // Se extrae una vez de los lotes horneados. Inactivo en título,
        // paseo y salas, también durante la exportación de obstáculos.
        public Transform Historia { get; internal set; }
    }
}
