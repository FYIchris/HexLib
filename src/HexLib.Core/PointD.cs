using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace HexLib.Core
{
    /// <summary>
    /// Represents a precise screen location.
    /// </summary>
    /// <remarks>
    /// A bespoke Point class that internally uses doubles instead of int.
    /// A Point may be casted as a <c>PointD</c>.    
    /// </remarks>
    public readonly record struct PointD(double X, double Y) : IEquatable<PointD>
    {
        public PointD((double, double) xy) : this(xy.Item1, xy.Item2) { }
        public PointD(Point xy) : this(xy.X, xy.Y) { }

        /// <summary>
        /// Turns the <c>PointD</c> into a Point.
        /// </summary>
        /// <returns>
        /// An instance of <see cref="System.Drawing.Point"/> loaded to this PointD's rounded
        /// values.
        /// </returns>
        public Point ToPoint()
        {
            return new((int)Math.Round(X), (int)Math.Round(Y));
        }

        /// <summary>
        /// Get a default (empty) instance of <c>PointD</c>.
        /// </summary>
        /// <returns> A PointD initialised to zero. </returns>
        public static PointD Default => new(0.0, 0.0);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public double DistanceFrom(PointD other)
        {
            return Math.Sqrt(Math.Pow(other.X - X,2) + Math.Pow(other.Y - Y,2));
        }

        //Arithmatic
        #region arithmatic
        public static PointD Add(PointD left, PointD right)
        {
            return new(left.X + right.X, left.Y + right.Y);
        }
        public static PointD Subtract(PointD left, PointD right)
        {
            return new(left.X - right.X, left.Y - right.Y);
        }
        public static PointD Multiply(PointD left, PointD right)
        {
            return new(left.X * right.X, left.Y * right.Y);
        }
        public static PointD Divide(PointD left, PointD right)
        {
            return new(left.X / right.X, left.Y / right.Y);
        }

        public static PointD operator +(PointD lhs, PointD rhs) => Add(lhs, rhs);
        public static PointD operator -(PointD lhs, PointD rhs) => Subtract(lhs, rhs);
        public static PointD operator *(PointD lhs, PointD rhs) => Multiply(lhs, rhs);
        public static PointD operator /(PointD lhs, PointD rhs) => Divide(lhs, rhs);

        public static PointD Add(PointD left, int right)
        {
            return new(left.X + right, left.Y + right);
        }
        public static PointD Subtract(PointD left, int right)
        {
            return new(left.X - right, left.Y - right);
        }
        public static PointD Multiply(PointD left, int right)
        {
            return new(left.X * right, left.Y * right);
        }
        public static PointD Divide(PointD left, int right)
        {
            return new(left.X / right, left.Y / right);
        }

        public static PointD operator +(PointD lhs, int rhs) => Add(lhs, rhs);
        public static PointD operator -(PointD lhs, int rhs) => Subtract(lhs, rhs);
        public static PointD operator *(PointD lhs, int rhs) => Multiply(lhs, rhs);
        public static PointD operator /(PointD lhs, int rhs) => Divide(lhs, rhs);
        #endregion arithmatic

        //IEquatable
        public bool Equals(PointD other) => Math.Round(X, 6) == Math.Round(other.X, 6)
                                           && Math.Round(Y, 6) == Math.Round(other.Y, 6);
        public override int GetHashCode() => (Math.Round(X, 6), Math.Round(Y, 6)).GetHashCode();

        //Explicit operators
        public static explicit operator PointD(Point point)
        {
            return new PointD(point.X, point.Y);
        }
        public static explicit operator PointD((double, double) xy)
        {
            return new PointD(xy);
        }
    }
}
