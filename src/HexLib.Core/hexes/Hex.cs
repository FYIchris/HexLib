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

        //Enums ===================================================================================
        #region enums

        /// <summary>
        /// Orientation style for hex - flat-topped or point-topped
        /// </summary>
        public enum Style
        {
            None = 0,
            FlatTop = 1,
            PointyTop = 2,
        }

        /// <summary>
        /// Describes units of measurements - screen location (x/y) or hexes
        /// </summary>
        public enum Units
        {
            None = 0,
            Points = 1,
            Hexes = 2,
        }
        #endregion enums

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
        /// Draws a straight line between this hex and another.
        /// </summary>
        /// <param name="other">The target hex.</param>
        /// <param name="includeFirst">Flag to include this hex in the results.</param>
        /// <param name="includeLast">Flag to include the target hex in the results.</param>
        /// <returns>
        /// A collection containing the coordinates of each hex in a continuous path.
        /// </returns>
        public IReadOnlyList<HexCoordinates> DrawLine(IHexCoordinates other,
                                                      bool includeFirst = true,
                                                      bool includeLast = true)
        {
            int start = includeFirst ? 0 : 1;
            int end = DistanceFrom(other); //In hexes
            var direction = this - other.Coordinates;
            var aNudge = new PartialHex(Q + 1e-06 * direction.Q,
                                        R + 1e-06 * direction.R,
                                        S - 2e-06 * direction.S);
            var bNudge = new PartialHex(other.Q + 1e-06 * direction.Q,
                                        other.R + 1e-06 * direction.R,
                                        other.S - 2e-06 * direction.S);
            double step = 1.0 / Math.Max(end, 1);
            var results = Enumerable.Range(start, end)
                                    .Select(i => aNudge.Lerp(bNudge, step * i).RoundCoordinates())
                                    .ToList();
            if (includeLast) results.Add(other.Coordinates);
            return results;
        }

        /// <summary>
        /// Gets the edge that is shared with the neighbouring coordinates.
        /// </summary>
        /// <param name="neighbour">The neighbour.</param>
        /// <param name="layout">The layout the hexes live in.</param>
        /// <returns>
        /// The shared edge, if the specified coordinates are an immediate neighbour. Otherwise, 
        /// null.
        /// </returns>
        public HexEdge? GetEdge(IHexCoordinates neighbour, HexLayout layout)
        {
            var direction = neighbour.Coordinates - this;

            if (!layout.DirectionIndex.TryGetValue(direction, out var directionIndex))
            {
                return null;
            }

            var corners = Hex.GetCorners(layout.GetHexLocation(Coordinates),
                                         layout.HexSize,
                                         layout.Variables);

            return HexLayout.GetSnappedEdge(corners[directionIndex],
                                            corners[(directionIndex + 1) % 6]);
        }

        /// <summary>
        /// The hex's immediate neighbours in hex-coordinate space.
        /// </summary>
        /// <returns>
        /// A collection containing the coordinates of each hex immediately adjacent to this one.
        /// </returns>
        public IReadOnlyList<HexCoordinates> GetNeighbours(HexLayout layout)
        {
            return GetHexNeighbours(layout);
        }

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="layout"></param>
        ///// <returns></returns>
        //public IReadOnlyList<Hex> GetActualNeighbours(HexLayout layout)
        //{
        //    List<Hex> results = [];
        //    foreach (var neighbour in GetNeighbours(layout))
        //    {
        //        if (layout.ContainsHex(neighbour))
        //        {
        //            results.Add(layout.GetActualHex(neighbour));
        //        }
        //    }
        //    return results;
        //}

        private List<HexCoordinates> GetHexNeighbours(HexLayout layout)
        {
            return [.. layout.DirectionIndex.Select((k) => k.Key + Coordinates)];
        }

        public List<int> GetCoordinates() => [Q, R, S];

        /// <summary>Rotates the hex around a given axis</summary>
        /// <param name="rotations">The number of 60° rotation steps</param>
        /// <param name="centre">The location to rotate around</param>
        /// <returns>The coordinate result of the rotation</returns>
        /// <remarks><c>centre</c> defaults to 0,0,0</remarks>
        public IHexCoordinates Rotate(int rotations, IHexCoordinates? centre=null)
        {
            centre ??= HexCoordinates.Default;
            if (Coordinates == centre.Coordinates) return this;
            var vector = this - centre;
            var items = new RotatingList<int>(vector.GetCoordinates());
            items.Rotate(rotations);
            return rotations % 2 == 0
                ? new HexCoordinates(items[0], items[1], items[2])
                : new HexCoordinates(-items[0], -items[1], -items[2]);
        }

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
            var vars = new HexVariables(style);
            var corners = GetCorners(c, hexSize, vars);
            List<HexEdge> results = [];
            for (var i = 0; i < corners.Count; i++)
            {
                results.Add(new(corners[i], i < corners.Count - 1
                    ? corners[i + 1]
                    : corners[0]));
            }
            return results;
        }

        /// <summary>
        /// Returns the x/y position of a hex's corners.
        /// </summary>
        /// <param name="centre">The hex's expected central point.</param>
        /// <param name="size">The size of the hex (width/height).</param>
        /// <param name="vars">A preconfigured HexVariables record.</param>
        /// <returns>
        /// A collection of PointDs describing the precise screen locations of the six corners of 
        /// a hex presumed to exist in the specified spot.        
        /// </returns>
        public static IReadOnlyList<PointD> GetCorners(PointD centre,
                                                       PointD hexSize,
                                                       HexVariables vars)
        {
            var corners = vars.CornerOffsets;
            List<PointD> result = [];
            foreach (var corner in corners)
            {
                result.Add(new(centre.X + (corner.X * hexSize.X),
                              (centre.Y + (corner.Y * hexSize.Y))));
            }
            return result;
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
