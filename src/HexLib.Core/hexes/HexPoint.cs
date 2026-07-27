using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace HexLib.Core
{
    //TODO: Rename PointD?
    /// <summary>
    /// Represents a precise screen location.
    /// </summary>
    /// <remarks>
    /// Can be considered a wrapper for a Point class that internally uses doubles instead of int.
    /// A Point may be implicilty converted to a <c>HexPoint</c>.    
    /// </remarks>
    public readonly record struct HexPoint(double X, double Y) : IEquatable<HexPoint>
    {
        public HexPoint((double, double) xy) : this(xy.Item1, xy.Item2) { }
        public HexPoint(Point xy) : this(xy.X, xy.Y) { }

        /// <summary>
        /// Turns the <c>HexPoint</c> into a Point.
        /// </summary>
        /// <returns>
        /// An instance of <see cref="System.Drawing.Point"/> loaded to this HexPoint's rounded
        /// values.
        /// </returns>
        public Point ToPoint()
        {
            return new((int)Math.Round(X), (int)Math.Round(Y));
        }

        /// <summary>
        /// Get a default (empty) instance of <c>HexPoint</c>.
        /// </summary>
        /// <returns> A HexPoint initialised to zero. </returns>
        public static HexPoint Default() => new(0.0, 0.0);

        //Arithmatic
        #region arithmatic
        public static HexPoint Add(HexPoint left, HexPoint right)
        {
            return new(left.X + right.X, left.Y + right.Y);
        }
        public static HexPoint Subtract(HexPoint left, HexPoint right)
        {
            return new(left.X - right.X, left.Y - right.Y);
        }
        public static HexPoint Multiply(HexPoint left, HexPoint right)
        {
            return new(left.X * right.X, left.Y * right.Y);
        }
        public static HexPoint Divide(HexPoint left, HexPoint right)
        {
            return new(left.X / right.X, left.Y / right.Y);
        }

        public static HexPoint operator +(HexPoint lhs, HexPoint rhs) => Add(lhs, rhs);
        public static HexPoint operator -(HexPoint lhs, HexPoint rhs) => Subtract(lhs, rhs);
        public static HexPoint operator *(HexPoint lhs, HexPoint rhs) => Multiply(lhs, rhs);
        public static HexPoint operator /(HexPoint lhs, HexPoint rhs) => Divide(lhs, rhs);

        public static HexPoint Add(HexPoint left, int right)
        {
            return new(left.X + right, left.Y + right);
        }
        public static HexPoint Subtract(HexPoint left, int right)
        {
            return new(left.X - right, left.Y - right);
        }
        public static HexPoint Multiply(HexPoint left, int right)
        {
            return new(left.X * right, left.Y * right);
        }
        public static HexPoint Divide(HexPoint left, int right)
        {
            return new(left.X / right, left.Y / right);
        }

        public static HexPoint operator +(HexPoint lhs, int rhs) => Add(lhs, rhs);
        public static HexPoint operator -(HexPoint lhs, int rhs) => Subtract(lhs, rhs);
        public static HexPoint operator *(HexPoint lhs, int rhs) => Multiply(lhs, rhs);
        public static HexPoint operator /(HexPoint lhs, int rhs) => Divide(lhs, rhs);
        #endregion arithmatic

        //IEquatable
        public bool Equals(HexPoint other) => Math.Round(X, 6) == Math.Round(other.X, 6)
                                           && Math.Round(Y, 6) == Math.Round(other.Y, 6);
        public override int GetHashCode() => (Math.Round(X, 6), Math.Round(Y, 6)).GetHashCode();

        public static implicit operator HexPoint(Point point)
        {
            return new HexPoint(point.X, point.Y);
        }
    }
}
