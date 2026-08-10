using System;
using System.Collections.Generic;
using System.Text;

namespace HexLib.Core
{
    /// <summary>
    /// The corresponding version of <see cref="HexCoordinates"/> for a <see cref="PartialHex"/>.
    /// </summary>
    /// <remarks>
    /// Follows many of the same invariants, arithmatic, and constructor overloading as 
    /// HexCoordinates.
    /// </remarks>
    public class PartialHexCoordinates : IEquatable<PartialHexCoordinates>, IHexCoordinates
    {
        public double Qp { get; }
        public double Rp { get; }
        public double Sp { get; }

        public int Q { get => Coordinates.Q; }
        public int R { get => Coordinates.R; }
        public int S { get => Coordinates.S; }

        public HexCoordinates Coordinates { get; }

        public int AbsoluteDistance => Coordinates.AbsoluteDistance;

        //Constructors ============================================================================
        #region ctors
        public PartialHexCoordinates(double q, double r, double s)
        {
            if (ValidCoordinates(q, r, s))
            {
                Qp = q;
                Rp = r;
                Sp = s;
            }
            Coordinates = Round();
        }

        public int DistanceFrom(IHexCoordinates other)
        {
            return (Coordinates - other.Coordinates).AbsoluteDistance;
        }

        public PartialHexCoordinates((double, double, double) qrs) : this(qrs.Item1, 
                                                                          qrs.Item2, 
                                                                          qrs.Item3) { }
        public PartialHexCoordinates(double x, double y) : this(x, y, -x - y) { }
        public PartialHexCoordinates((double, double) xy) : this(xy.Item1, xy.Item2) { }

        private bool ValidCoordinates(double q, double r, double s)
        {
            var check = Math.Round(q + r + s);

            if (check == 0) return true;

            throw new ArgumentException($"Error referencing hex: q + r + s must == 0. " +
                                        $"Values: q:{q}r:{r} s:{s}, result: {check}");
        }
        #endregion ctors

        //Public methods ==========================================================================
        #region public methods

        /// <summary>
        /// Rounds these <c>PartialHexCoordinates</c> to the nearest whole.
        /// </summary>
        /// <returns>
        /// The full <see cref="HexCoordinates"/> nearest to this partial one.
        /// </returns>
        public HexCoordinates Round()
        {
            (int, int, int) qrs = ((int)(Math.Round(Qp)),
                                   (int)(Math.Round(Rp)),
                                   (int)(Math.Round(Sp)));

            (double, double, double) qrsDiff = (Math.Abs(qrs.Item1 - Qp),
                                                Math.Abs(qrs.Item2 - Rp),
                                                Math.Abs(qrs.Item3 - Sp));

            if (qrsDiff.Item1 > qrsDiff.Item2 && qrsDiff.Item1 > qrsDiff.Item3)
            {
                qrs.Item1 = -qrs.Item2 - qrs.Item3;
            }
            else
            {
                if (qrsDiff.Item2 > qrsDiff.Item3)
                {
                    qrs.Item2 = -qrs.Item1 - qrs.Item3;
                }
                else
                {
                    qrs.Item3 = -qrs.Item1 - qrs.Item2;
                }
            }
            return new(qrs);
        }

        public List<int> GetCoordinates()
        {
            var coords = Coordinates;
            return [coords.Q, coords.R, coords.S];
        }
        #endregion public methods

        //Arithmatic ==============================================================================
        #region arithmatic
        public static PartialHexCoordinates Add(PartialHexCoordinates left,
                                                PartialHexCoordinates right)
        {
            return new(left.Qp + right.Qp, left.Rp + right.Rp, left.Sp + right.Sp);
        }
        public static PartialHexCoordinates Subtract(PartialHexCoordinates left,
                                                     PartialHexCoordinates right)
        {
            return new(left.Qp - right.Qp, left.Rp - right.Rp, left.Sp - right.Sp);
        }
        public static PartialHexCoordinates Multiply(PartialHexCoordinates left,
                                                     PartialHexCoordinates right)
        {
            return new(left.Qp * right.Qp, left.Rp * right.Rp, left.Sp * right.Sp);
        }

        public static PartialHexCoordinates operator +(PartialHexCoordinates left,
                                                       PartialHexCoordinates right)
                                                                               => Add(left, right);
        public static PartialHexCoordinates operator -(PartialHexCoordinates left,
                                                       PartialHexCoordinates right)
                                                                          => Subtract(left, right);
        public static PartialHexCoordinates operator *(PartialHexCoordinates left,
                                                       PartialHexCoordinates right)
                                                                          => Multiply(left, right);

        public static PartialHexCoordinates operator +(PartialHexCoordinates left,
                                                      (double, double, double) right)
                                                    => Add(left, new PartialHexCoordinates(right));
        public static PartialHexCoordinates operator -(PartialHexCoordinates left,
                                                      (double, double, double) right)
                                               => Subtract(left, new PartialHexCoordinates(right));
        public static PartialHexCoordinates operator *(PartialHexCoordinates left,
                                                      (double, double, double) right)
                                               => Multiply(left, new PartialHexCoordinates(right));

        public static PartialHexCoordinates operator +(PartialHexCoordinates left,
                                                      (double, double) right)
                                                    => Add(left, new PartialHexCoordinates(right));
        public static PartialHexCoordinates operator -(PartialHexCoordinates left,
                                                      (double, double) right)
                                               => Subtract(left, new PartialHexCoordinates(right));
        public static PartialHexCoordinates operator *(PartialHexCoordinates left,
                                                      (double, double) right)
                                               => Multiply(left, new PartialHexCoordinates(right));

        public static PartialHexCoordinates operator +(PartialHexCoordinates left,
                                                      HexCoordinates right)
                                                  => Add(left, new PartialHexCoordinates(right.Q,
                                                                                         right.R,
                                                                                         right.S));
        public static PartialHexCoordinates operator -(PartialHexCoordinates left,
                                                       HexCoordinates right)
                                             => Subtract(left, new PartialHexCoordinates(right.Q,
                                                                                         right.R,
                                                                                         right.S));
        public static PartialHexCoordinates operator *(PartialHexCoordinates left,
                                                       HexCoordinates right)
                                             => Multiply(left, new PartialHexCoordinates(right.Q,
                                                                                         right.R,
                                                                                         right.S));
        #endregion arithmatic

        //IEquatable ==============================================================================
        #region iEquatable
        public override bool Equals(object? obj) => obj is PartialHexCoordinates other
                                                    && this.Equals(other);

        public bool Equals(PartialHexCoordinates? other) => other is not null &&
                                   Math.Round(Qp, 8) == Math.Round(other.Qp, 8) &&
                                   Math.Round(Rp, 8) == Math.Round(other.Rp, 8) &&
                                   Math.Round(Sp, 8) == Math.Round(other.Sp, 8);
        public override int GetHashCode() => (Qp, Rp, Sp).GetHashCode();
        public static bool operator ==(PartialHexCoordinates lhs, PartialHexCoordinates rhs)
                                                                                => lhs.Equals(rhs);
        public static bool operator !=(PartialHexCoordinates lhs, PartialHexCoordinates rhs)
                                                                                  => !(lhs == rhs);
        #endregion iEquatable
        public override string ToString() => $"Partial hex coordinates q{Qp} r{Rp} s{Sp}";
    }
}
