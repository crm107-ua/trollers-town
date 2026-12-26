using UnityEngine;

namespace TT
{
    // Punto de venta pasivo. Solo el controlador que tenga el foco solicita la compra.
    [DisallowMultipleComponent, RequireComponent(typeof(BoxCollider))]
    public sealed class VendingMachine : MonoBehaviour
    {
        public enum CabinetType { Mixed, Drinks, Snacks, Water }
        [SerializeField] CabinetType cabinet;
        [SerializeField] Product[] stock;
        public CabinetType Model => cabinet;
        public int Count => stock?.Length ?? 0;
        public Recipe Offer(int slot) => Recipe.All[(int)stock[slot]];
        public Vector3 Front => transform.TransformPoint(0, 1.15f, 0);

        public bool TryBuy(Night night, int slot, out string message)
        {
            if (night == null || !isActiveAndEnabled || slot < 0 || slot >= Count)
            {
                message = "Selección no disponible";
                return false;
            }
            Recipe product = Offer(slot);
            if (!night.BuySupply(product.id))
            {
                message = night.PurchaseBlock(product.id);
                return false;
            }
            message = product.name + " en el bolsillo   ·   -" + product.price + " EUR";
            return true;
        }
    }
}
