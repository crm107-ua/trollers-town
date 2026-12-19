using UnityEngine;

namespace TT
{
    // One root rigidbody per portable object. The two sealed cups have individual
    // serials, but share a carrier, a transform and a single ownership transfer.
    public sealed class Parcel : MonoBehaviour
    {
        internal enum Type { Bag, Tray, Drink, Speaker, Chair }
        internal enum State { OnStand, Free, Held, Packed, Missing, Delivered }
        internal Cargo owner;
        internal Type kind;
        internal State state;
        internal int uid, leftCup, rightCup;
        internal string title, mark;
        internal Rigidbody body;
        internal Collider shape;
        internal Vector3 stand, safe;
        internal bool Storable => kind == Type.Bag || kind == Type.Drink;
        internal bool Visible => state == State.Free || state == State.OnStand;
        internal bool Upright => transform.up.y > .76f;

        void OnCollisionEnter(Collision hit)
        {
            if (state != State.Free && state != State.Held) return;
            float speed = hit.relativeVelocity.magnitude;
            if (speed > 2.4f) owner.Impact(this, speed);
        }
    }
}
