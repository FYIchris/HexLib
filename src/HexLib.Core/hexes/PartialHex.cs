using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace HexLib.Core
{
    /// <summary>
    /// Represents a fraction of a <see cref="Hex"/>.
    /// </summary>
    /// <remarks>
    /// Used primarily in calculating the location of a <see cref="Hex"/> from screen coordinates.
    /// </remarks>
    public class PartialHex : IEquatable<PartialHex>, IHexCoordinates
    {
        public readonly PartialHexCoordinates CoordinatesP;
        public double Qp { get => CoordinatesP.Q; }
        public double Rp { get => CoordinatesP.R; }
        public double Sp { get => CoordinatesP.S; }

        public int Q { get => Coordinates.Q; }
        public int R { get => Coordinates.R; }
        public int S { get => Coordinates.S; }

        public HexCoordinates Coordinates { get; }

        //Constructors ============================================================================
        #region ctors

        public PartialHex(PartialHexCoordinates coordinates)
        {
            CoordinatesP = coordinates;
            Coordinates = RoundCoordinates();
        }

        public PartialHex(double q, double r, double s) : this(new PartialHexCoordinates(q, r, s)) { }
        public PartialHex((double, double, double) qrs) : this(qrs.Item1, qrs.Item2, qrs.Item2) { }
        public PartialHex((double, double) xy) : this(xy.Item1, xy.Item2, -xy.Item1 - xy.Item2) { }
        public PartialHex(double x, double y) : this(x, y, -x - y) { }
        #endregion ctors

        //Instance methods ========================================================================
        #region instance methods

        public List<int> GetCoordinates() => [Coordinates.Q, Coordinates.R, Coordinates.S];

        /// <summary>
        /// 'Rounds' the <c>PartialHex</c> to the nearest whole.
        /// </summary>
        /// <returns>
        /// A new instance of <see cref="Hex"/>, centred to the <c>PartialHex</c>'s nearest 
        /// <see cref="HexCoordinates"/>.
        /// </returns>
        public Hex Round() => new(RoundCoordinates());

        /// <summary>
        /// 'Rounds' the <c>PartialHex</c> to the nearest whole coordinate.
        /// </summary>
        /// <returns>
        /// The <see cref="HexCoordinates"/> associated with the <c>PartialHex</c>.
        /// </returns>
        public HexCoordinates RoundCoordinates() => CoordinatesP.Round();

        /// <summary>
        /// Linear interpolation between two partial hexes.
        /// </summary>
        /// <param name="other">The target <c>PartialHex</c>,</param>
        /// <param name="distance">How far to measure between this and the target (0-1).</param>
        /// <returns>
        /// A new instance of <c>PartialHex</c> at the specified ratio of distance apart.
        /// </returns>
        public PartialHex Lerp(PartialHex other, double distance)
        {
            return new(Lerp(Qp, other.Qp, distance),
                       Lerp(Rp, other.Rp, distance),
                       Lerp(Sp, other.Sp, distance));
        }
        protected double Lerp(double a, double b, double dist) => a * (1 - dist) + b * dist;
        #endregion instance methods

        //IEquatable ==============================================================================
        #region iEquatable
        public override bool Equals(object? obj) => obj is PartialHex other && this.Equals(other);

        public bool Equals(PartialHex? other) => other is not null
                                                          && Coordinates.Equals(other.Coordinates);
        public override int GetHashCode() => (Qp, Rp, Sp).GetHashCode();
        public static bool operator ==(PartialHex lhs, PartialHex rhs) => lhs.Equals(rhs);
        public static bool operator !=(PartialHex lhs, PartialHex rhs) => !(lhs == rhs);
        #endregion iEquatable

        public override string ToString() => $"Partial hex q{Qp} r{Rp} s{Sp}";
    }
}
