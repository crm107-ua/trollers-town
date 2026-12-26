using UnityEngine;

namespace TT
{
    public sealed class SupplyImpact : MonoBehaviour
    {
        internal System.Action<Collision> hit;
        void OnCollisionEnter(Collision collision)=>hit?.Invoke(collision);
    }
}
