using System;
using UnityEngine;

namespace TT.Map
{
    /// <summary>
    /// Axial coordinates for the flat-top hex grid used to partition Ibi.
    /// The domain has no Unity lifecycle and can be tested independently.
    /// </summary>
    [Serializable]
    public readonly struct HexMapCoordinate : IEquatable<HexMapCoordinate>
    {
        public readonly int q;
        public readonly int r;

        public HexMapCoordinate(int q, int r)
        {
            this.q = q;
            this.r = r;
        }

        public static HexMapCoordinate FromWorld(Vector3 position, float radius)
        {
            if (radius <= 0f) throw new ArgumentOutOfRangeException(nameof(radius));

            var axialQ = (Mathf.Sqrt(3f) / 3f * position.x - 1f / 3f * position.z) / radius;
            var axialR = (2f / 3f * position.z) / radius;
            var cubeX = axialQ;
            var cubeZ = axialR;
            var cubeY = -cubeX - cubeZ;
            var roundedX = Mathf.Round(cubeX);
            var roundedY = Mathf.Round(cubeY);
            var roundedZ = Mathf.Round(cubeZ);
            var xDifference = Mathf.Abs(roundedX - cubeX);
            var yDifference = Mathf.Abs(roundedY - cubeY);
            var zDifference = Mathf.Abs(roundedZ - cubeZ);

            if (xDifference > yDifference && xDifference > zDifference)
                roundedX = -roundedY - roundedZ;
            else if (yDifference > zDifference)
                roundedY = -roundedX - roundedZ;
            else
                roundedZ = -roundedX - roundedY;

            return new HexMapCoordinate((int)roundedX, (int)roundedZ);
        }

        public Vector3 ToWorld(float radius)
        {
            if (radius <= 0f) throw new ArgumentOutOfRangeException(nameof(radius));
            return new Vector3(
                radius * Mathf.Sqrt(3f) * (q + r * .5f),
                0f,
                radius * 1.5f * r);
        }

        public int DistanceTo(HexMapCoordinate other)
        {
            var x = q;
            var z = r;
            var y = -x - z;
            var otherX = other.q;
            var otherZ = other.r;
            var otherY = -otherX - otherZ;
            return Mathf.Max(Mathf.Abs(x - otherX), Mathf.Abs(y - otherY), Mathf.Abs(z - otherZ));
        }

        public bool Equals(HexMapCoordinate other) => q == other.q && r == other.r;
        public override bool Equals(object obj) => obj is HexMapCoordinate other && Equals(other);
        public override int GetHashCode() => (q * 397) ^ r;
        public override string ToString() => $"{q},{r}";
        public static bool operator ==(HexMapCoordinate left, HexMapCoordinate right) => left.Equals(right);
        public static bool operator !=(HexMapCoordinate left, HexMapCoordinate right) => !left.Equals(right);
    }
}
