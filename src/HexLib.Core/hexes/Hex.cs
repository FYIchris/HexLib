using HexLib.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;

namespace HexLib.Core
{
    /// <summary>
    /// A concrete hex positioned within a <see cref="HexLayout"/>.
    /// </summary>
    /// <remarks>
    /// A <c>Hex</c> only stores its position. Properties such as size or orientation style are 
    /// defined on the parent <see cref="HexLayout"/>.    
    /// May be constructed with a HexCoordinate, q/r/s ints (cube), x/y ints (axial), or their 
    /// tuple and point representations.
    /// Arithmatic operations return <see cref="HexCoordinates"/> values rather than <c>Hex</c> 
    /// instances.
    /// </remarks>
    public class Hex : IHexCoordinates, IEquatable<Hex>
    {
        //Fields & properties =====================================================================
        #region fields properties
        public HexCoordinates Coordinates { get; }
        public int Q { get => Coordinates.Q; }
        public int R { get => Coordinates.R; }
        public int S { get => Coordinates.S; }

        /// <summary>
        /// The hex's distance from 0/0/0.
        /// </summary>
        /// <returns>The distance in hexes to the layout origin.</returns>
        public int AbsoluteDistance => Coordinates.AbsoluteDistance;

        /// <summary>
        /// 
        /// </summary>
        public static Hex Default => new(HexCoordinates.Default);

        public static readonly IReadOnlySet<HexCoordinates> Directions = 
            new HashSet<HexCoordinates>(){ new(1, -1, 0),
                                           new(1, 0, -1),
                                           new(0, 1, -1),
                                           new(-1, 1, 0),
                                           new(-1, 0, 1),
                                           new(0, -1, 1) };

        /// <summary>
        /// Orientation style for hex - flat-topped or point-topped
        /// </summary>
        public enum Style
        {
            None = 0,
            FlatTop = 1,
            PointyTop = 2,
        }

        #endregion fields properties

        //Constructors ============================================================================
        #region ctors
        public Hex(int q, int r, int s)
        {
            Coordinates = new(q, r, s);
        }

        public Hex(HexCoordinates coordinates)
        {
            Coordinates = coordinates;
        }

        public Hex(IHexCoordinates coordinates) :this(coordinates.Coordinates) { }
        public Hex((int, int, int) qrs) : this(qrs.Item1, qrs.Item2, qrs.Item2) { }
        public Hex((int, int) xy) : this(xy.Item1, xy.Item2, -xy.Item1 - xy.Item2) { }
        public Hex(int x, int y) : this(x, y, -x - y) { }
        public Hex(Point xy) : this(xy.X, xy.Y) { }
        #endregion ctors

        //Instance methods ========================================================================
        #region instance methods

        /// <summary>
        /// The distance between this and another hex.
        /// </summary>
        /// <param name="other">The target hex or coordinate.</param>
        /// <returns>Distance in hexes.</returns>
        public int DistanceFrom(IHexCoordinates other)
        {
            return (this - other.Coordinates).AbsoluteDistance;
        }

        /// <summary>
        /// The hex's immediate neighbours in hex-coordinate space.
        /// </summary>
        /// <returns>
        /// A collection containing the coordinates of each hex immediately adjacent to this one.
        /// </returns>
        public IReadOnlyList<HexCoordinates> GetNeighbours(IHexReadOnlyVariables vars)
        {
            return [.. vars.DirectionIndex.Select((k) => k.Key + Coordinates)];
        }

        public List<int> GetCoordinates() => [Q, R, S];

        public bool IsNeighbour(IHexCoordinates hc) => Coordinates.IsNeighbour(hc);        

        public override string ToString() => $"Hex q{Q} r{R} s{S}";
        #endregion instance methods

        //Static methods ==========================================================================
        #region static methods

        /// <summary>
        /// Gets a hex shape without requiring instantiation.
        /// </summary>
        /// <param name="size">Size of hex (x/y)</param>
        /// <param name="style">Orientation style of hex</param>
        /// <returns>A collection of edges representing the outside of the hex</returns>
        public static IReadOnlyList<HexEdge> GetHex(PointD hexSize,
                                                    Style style,
                                                    PointD? centre = null)
        {
            var c = centre is not null ? (PointD)centre : PointD.Default;
            var vars = (IHexReadOnlyVariables)new HexVariables(style);
            var corners = HexGeometry.GetHexVertices(c, hexSize, vars);
            List<HexEdge> results = [];
            for (var i = 0; i < corners.Count; i++)
            {
                results.Add(new(corners[i], i < corners.Count - 1
                    ? corners[i + 1]
                    : corners[0]));
            }
            return results;
        }

        public static explicit operator Hex(PartialHex pHex)
        {
            return pHex.Round();
        }
        #endregion static methods

        //Arithmatic ==============================================================================
        #region arithmatic
        public static HexCoordinates Add(Hex left, Hex right)
        {
            return (left.Coordinates + right.Coordinates);
        }
        public static HexCoordinates Subtract(Hex left, Hex right)
        {
            return (left.Coordinates - right.Coordinates);
        }
        public static HexCoordinates Multiply(Hex left, Hex right)
        {
            return (left.Coordinates * right.Coordinates);
        }

        public static HexCoordinates Add(Hex left, HexCoordinates right)
        {
            return (left.Coordinates + right);
        }
        public static HexCoordinates Subtract(Hex left, HexCoordinates right)
        {
            return (left.Coordinates - right);
        }
        public static HexCoordinates Multiply(Hex left, HexCoordinates right)
        {
            return (left.Coordinates * right);
        }

        public static HexCoordinates operator +(Hex lhs, Hex rhs) => Add(lhs, rhs);
        public static HexCoordinates operator -(Hex lhs, Hex rhs) => Subtract(lhs, rhs);
        public static HexCoordinates operator *(Hex lhs, Hex rhs) => Multiply(lhs, rhs);

        public static HexCoordinates operator +(Hex lhs, HexCoordinates rhs) => Add(lhs, rhs);
        public static HexCoordinates operator -(Hex lhs, HexCoordinates rhs) => Subtract(lhs, rhs);
        public static HexCoordinates operator *(Hex lhs, HexCoordinates rhs) => Multiply(lhs, rhs);

        public static HexCoordinates operator +(Hex lhs, (int, int, int) rhs)
                                                        => Add(lhs, new HexCoordinates(rhs));
        public static HexCoordinates operator -(Hex lhs, (int, int, int) rhs)
                                                        => Subtract(lhs, new HexCoordinates(rhs));
        public static HexCoordinates operator *(Hex lhs, (int, int, int) rhs)
                                                        => Multiply(lhs, new HexCoordinates(rhs));

        public static HexCoordinates operator +(Hex lhs, (int, int) rhs)
                                                        => Add(lhs, new HexCoordinates(rhs));
        public static HexCoordinates operator -(Hex lhs, (int, int) rhs)
                                                        => Subtract(lhs, new HexCoordinates(rhs));
        public static HexCoordinates operator *(Hex lhs, (int, int) rhs)
                                                        => Multiply(lhs, new HexCoordinates(rhs));

        public static HexCoordinates operator +(Hex lhs, Point rhs)
                                                        => Add(lhs, new HexCoordinates(rhs));
        public static HexCoordinates operator -(Hex lhs, Point rhs)
                                                        => Subtract(lhs, new HexCoordinates(rhs));
        public static HexCoordinates operator *(Hex lhs, Point rhs)
                                                        => Multiply(lhs, new HexCoordinates(rhs));
        #endregion arithmatic

        //IEquatable ==============================================================================
        #region iEquatable
        public override bool Equals(object? obj) => obj is Hex other
                                                          && Coordinates.Equals(other.Coordinates);

        public bool Equals(Hex? other) => other is not null && Coordinates == other.Coordinates;

        public override int GetHashCode() => (Q, R, S).GetHashCode();
        public static bool operator ==(Hex? lhs, Hex? rhs)
        {
            if (ReferenceEquals(lhs, rhs)) return true;
            if (lhs is null || rhs is null) return false;
            return lhs.Equals(rhs); 
        }
        public static bool operator !=(Hex? lhs, Hex? rhs) => !(lhs == rhs);
        #endregion iEquatable
    }

}
