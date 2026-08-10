using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace HexLib.Core
{
    /// <summary>
    /// Interface for a class that contains HexCoordinate values (q/r/s).
    /// </summary>
    public interface IHexCoordinates
    {
        int Q { get; }
        int R { get; }
        int S { get; }
        HexCoordinates Coordinates { get; }
        int AbsoluteDistance { get; }
        List<int> GetCoordinates();
        int DistanceFrom(IHexCoordinates other);

        #region arithmatic
        static HexCoordinates Add(IHexCoordinates left, IHexCoordinates right)
        {
            return new(left.Q + right.Q, left.R + right.R, left.S + right.S);
        }
        static HexCoordinates Subtract(IHexCoordinates left, IHexCoordinates right)
        {
            return new(left.Q - right.Q, left.R - right.R, left.S - right.S);
        }
        static HexCoordinates Multiply(IHexCoordinates left, IHexCoordinates right)
        {
            return new(left.Q * right.Q, left.R * right.R, left.S * right.S);
        }
        static HexCoordinates Divide(IHexCoordinates left, IHexCoordinates right)
        {
            return new(left.Q / right.Q, left.R / right.R, left.S / right.S);
        }

        static HexCoordinates Add(IHexCoordinates left, (int, int, int) right)
        {
            return new(left.Q + right.Item1, left.R + right.Item2, left.S + right.Item3);
        }
        static HexCoordinates Subtract(IHexCoordinates left, (int, int, int) right)
        {
            return new(left.Q - right.Item1, left.R - right.Item2, left.S - right.Item3);
        }
        static HexCoordinates Multiply(IHexCoordinates left, (int, int, int) right)
        {
            return new(left.Q * right.Item1, left.R * right.Item2, left.S * right.Item3);
        }
        static HexCoordinates Divide(IHexCoordinates left, (int, int, int) right)
        {
            return new(left.Q / right.Item1, left.R / right.Item2, left.S / right.Item3);
        }

        static HexCoordinates operator +(IHexCoordinates left, IHexCoordinates right)
                                              => Add(left, right);
        static HexCoordinates operator -(IHexCoordinates left, IHexCoordinates right)
                                              => Subtract(left, right);
        static HexCoordinates operator *(IHexCoordinates left, IHexCoordinates right)
                                              => Multiply(left, right);
        static HexCoordinates operator /(IHexCoordinates left, IHexCoordinates right)
                                              => Divide(left, right);

        static HexCoordinates operator +(IHexCoordinates left, (int, int, int) right)
                                              => Add(left, right);
        static HexCoordinates operator -(IHexCoordinates left, (int, int, int) right)
                                              => Subtract(left, right);
        static HexCoordinates operator *(IHexCoordinates left, (int, int, int) right)
                                              => Multiply(left, right);
        static HexCoordinates operator /(IHexCoordinates left, (int, int, int) right)
                                              => Divide(left, right);
        #endregion arithmatic
    }

    /// <summary>
    /// A position in hex space using cube coordinates (Q/R/S).
    /// </summary>
    /// <remarks>
    /// Cube coordinates must satisfy Q + R + S = 0. Invalid values will throw on construction.
    /// May be created with axial notiation (x/y), where the third value is computed as -x-y.
    /// Represents a position in a layout, not necessarily a concrete <see cref="Hex"/>.
    /// </remarks>
    public class HexCoordinates : IHexCoordinates, IEquatable<HexCoordinates>
    {
        //Fields & properties =====================================================================
        #region fields properties
        public int Q { get; }
        public int R { get; }
        public int S { get; }

        public HexCoordinates Coordinates { get => this; }

        /// <summary>
        /// The coordinate's distance from 0/0/0.
        /// </summary>
        /// <returns>The distance in hexes to the layout origin.</returns>
        public int AbsoluteDistance => (int)(Math.Abs(Q) + Math.Abs(R) + Math.Abs(S)) / 2;

        /// <summary>
        /// 
        /// </summary>
        public static HexCoordinates Default => new(0, 0, 0);
        #endregion fields properties

        //Constructors ============================================================================
        #region ctors
        public HexCoordinates(int q, int r, int s)
        {
            if (ValidCoordinates(q, r, s))
            {
                Q = q;
                R = r;
                S = s;
            }
        }

        public HexCoordinates((int, int, int) qrs) : this(qrs.Item1, qrs.Item2, qrs.Item3) { }
        public HexCoordinates(int x, int y) : this(x, y, -x - y) { }
        public HexCoordinates((int, int) xy) : this(xy.Item1, xy.Item2) { }
        public HexCoordinates(Point xy) : this(xy.X, xy.Y) { }

        private bool ValidCoordinates(int q, int r, int s)
        {
            if (q + r + s == 0) return true;

            throw new ArgumentException($"Error referencing hex: q + r + s must == 0. " +
                                        $"Values: q:{q}r:{r} s:{s}, result: {q + r + s}");
        }
        #endregion ctors

        //Public methods ==========================================================================
        #region public methods
        public List<int> GetCoordinates() => [Q, R, S];

        public static explicit operator HexCoordinates(PartialHexCoordinates pHexCoordinates)
        {
            return pHexCoordinates.Round();
        }

        public bool IsNeighbour(IHexCoordinates hc)
        {
            return Hex.Directions.Contains(hc.Coordinates - this);
        }

        public int DistanceFrom(IHexCoordinates other)
        {
            return (this - other.Coordinates).AbsoluteDistance;
        }

        public override string ToString() => $"Hex coordinates q{Q} r{R} s{S}";
        #endregion public methods

        //Arithmatic ==============================================================================
        #region arithmatic
        public static HexCoordinates Add(HexCoordinates left, HexCoordinates right)
        {
            return new(left.Q + right.Q, left.R + right.R, left.S + right.S);
        }
        public static HexCoordinates Subtract(HexCoordinates left, HexCoordinates right)
        {
            return new(left.Q - right.Q, left.R - right.R, left.S - right.S);
        }
        public static HexCoordinates Multiply(HexCoordinates left, HexCoordinates right)
        {
            return new(left.Q * right.Q, left.R * right.R, left.S * right.S);
        }

        public static HexCoordinates operator +(HexCoordinates left, HexCoordinates right)
                                              => Add(left, right);
        public static HexCoordinates operator -(HexCoordinates left, HexCoordinates right)
                                              => Subtract(left, right);
        public static HexCoordinates operator *(HexCoordinates left, HexCoordinates right)
                                              => Multiply(left, right);

        //TODO: Remove new declarations below
        public static HexCoordinates operator +(HexCoordinates left, (int, int, int) right)
                                              => Add(left, new HexCoordinates(right));
        public static HexCoordinates operator -(HexCoordinates left, (int, int, int) right)
                                              => Subtract(left, new HexCoordinates(right));
        public static HexCoordinates operator *(HexCoordinates left, (int, int, int) right)
                                              => Multiply(left, new HexCoordinates(right));

        public static HexCoordinates operator +(HexCoordinates left, (int, int) right)
                                              => Add(left, new HexCoordinates(right));
        public static HexCoordinates operator -(HexCoordinates left, (int, int) right)
                                              => Subtract(left, new HexCoordinates(right));
        public static HexCoordinates operator *(HexCoordinates left, (int, int) right)
                                              => Multiply(left, new HexCoordinates(right));

        public static HexCoordinates operator +(HexCoordinates left, Point right)
                                              => Add(left, new HexCoordinates(right));
        public static HexCoordinates operator -(HexCoordinates left, Point right)
                                              => Subtract(left, new HexCoordinates(right));
        public static HexCoordinates operator *(HexCoordinates left, Point right)
                                              => Multiply(left, new HexCoordinates(right));

        public static HexCoordinates operator +(HexCoordinates left, Hex right)
                                              => Add(left, right.Coordinates);
        public static HexCoordinates operator -(HexCoordinates left, Hex right)
                                              => Subtract(left, right.Coordinates);
        public static HexCoordinates operator *(HexCoordinates left, Hex right)
                                              => Multiply(left, right.Coordinates);
        #endregion arithmatic

        //IEquatable ==============================================================================
        #region iEquatable
        public override bool Equals(object? obj) => obj is HexCoordinates other
                                                    && this.Equals(other);

        public bool Equals(HexCoordinates? other) => other is not null &&
                                                Q == other.Q &&
                                                R == other.R &&
                                                S == other.S;
        public override int GetHashCode() => (Q, R, S).GetHashCode();
        public static bool operator ==(HexCoordinates? lhs, HexCoordinates? rhs)
                              => lhs is null && rhs is null || lhs is not null && lhs.Equals(rhs);
        public static bool operator !=(HexCoordinates? lhs, HexCoordinates? rhs) => !(lhs == rhs);
        #endregion iEquatable
    }
}
