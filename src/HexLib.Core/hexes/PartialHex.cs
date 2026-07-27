using System;
using System.Collections.Generic;
using System.Text;

namespace HexLib.Core
{
    /// <summary>
    /// Represents a fraction of a <see cref="Hex"/>.
    /// </summary>
    /// <remarks>
    /// Used primarily in calculating the location of a <see cref="Hex"/> from screen coordinates.
    /// </remarks>
    public class PartialHex : IEquatable<PartialHex>
    {
        public readonly PartialHexCoordinates Coordinates;
        public double Q { get => Coordinates.Q; }
        public double R { get => Coordinates.R; }
        public double S { get => Coordinates.S; }

        //Constructors ============================================================================
        #region ctors
        public PartialHex(double q, double r, double s)
        {
            Coordinates = new(q, r, s);
        }

        public PartialHex(PartialHexCoordinates coordinates)
        {
            Coordinates = coordinates;
        }

        public PartialHex((double, double, double) qrs) : this(qrs.Item1, qrs.Item2, qrs.Item2) { }
        public PartialHex((double, double) xy) : this(xy.Item1, xy.Item2, -xy.Item1 - xy.Item2) { }
        public PartialHex(double x, double y) : this(x, y, -x - y) { }
        #endregion ctors

        //Instance methods ========================================================================
        #region instance methods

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
        public HexCoordinates RoundCoordinates() => Coordinates.Round();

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
            return new(Lerp(Q, other.Q, distance),
                       Lerp(R, other.R, distance),
                       Lerp(S, other.S, distance));
        }
        protected double Lerp(double a, double b, double dist) => a * (1 - dist) + b * dist;
        #endregion instance methods

        //IEquatable ==============================================================================
        #region iEquatable
        public override bool Equals(object? obj) => obj is PartialHex other && this.Equals(other);

        public bool Equals(PartialHex? other) => other is not null
                                                          && Coordinates.Equals(other.Coordinates);
        public override int GetHashCode() => (Q, R, S).GetHashCode();
        public static bool operator ==(PartialHex lhs, PartialHex rhs) => lhs.Equals(rhs);
        public static bool operator !=(PartialHex lhs, PartialHex rhs) => !(lhs == rhs);
        #endregion iEquatable
    }
}
