using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace HexLib.Core
{
    /// <summary>
    /// A line joining two corners on a <see cref="Hex"/>. Each hex shares its six edges with its
    /// neighbours.
    /// </summary>
    /// <remarks>
    /// A <c>HexEdge</c> is considered equal to another if it represents the same line; therefore
    /// its Xa/Ya and Xb/Yb values can be reversed and the result is the same edge.
    /// </remarks>
    public struct HexEdge : IEquatable<HexEdge>
    {
        //Fields & properties =====================================================================
        public PointD A;
        public PointD B;

        public readonly double Xa => A.X;
        public readonly double Ya => A.Y;
        public readonly double Xb => B.X;
        public readonly double Yb => B.Y;

        //Constructors ============================================================================
        public HexEdge(PointD a, PointD b)
        {
            //Sort values for consistency
            if (a.X < b.X || (a.X == b.X && a.Y < b.Y))
            {
                A = a;
                B = b;
            }
            else
            {
                A = b;
                B = a;
            }
        }

        public HexEdge(double xa, double ya, double xb, double yb)
            : this(new(xa, ya), new(xb, yb)) { }

        //IEquatable ==============================================================================
        public override readonly bool Equals(object? obj) => obj is HexEdge other && this.Equals(other);

        public readonly bool Equals(HexEdge other) => A == other.A && B == other.B
                                                   || B == other.A && A == other.B;

        public override readonly int GetHashCode() => $"{A}{B}".GetHashCode();
        public static bool operator ==(HexEdge lhs, HexEdge rhs) => lhs.Equals(rhs);
        public static bool operator !=(HexEdge lhs, HexEdge rhs) => !(lhs == rhs);

        public override readonly string ToString() => $"Hex edge Xa{Xa} Ya{Ya} Xb{Xb} Yb{Yb}";
    }
}
