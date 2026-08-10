using System;
using System.Collections.Generic;
using System.Text;

namespace HexLib.Core
{
    /// <summary>A static class that abstracts mathmatical/geometric operations involving hexes.</summary>
    /// <remarks>Pixel-to-hex/hex-to-pixel; get hex verts/edges; snap edge; hex lerp; draw line; rotate hex</remarks>
    public static class HexGeometry
    {
        //Hex-to-pixel & pixel-to-hex
        #region hex pixel
        /// <summary>Gets the screen position of the specified <see cref="IHexCoordinates"/>.</summary>
        /// <param name="hc">The hex coordinates whose centre to find.</param>
        /// <param name="hexSize">The base size of the hex (width/height).</param>
        /// <param name="origin">The layout's origin (x/y location).</param>
        /// <param name="vars">A preconfigured HexVariables record.</param>
        /// <returns>
        /// A new instance of <see cref="PointD"/> representing the precise centre (x/y location) of the supplied 
        /// coordinates.
        /// </returns>
        public static PointD HexToPixel(IHexCoordinates hc, PointD hexSize, PointD origin, IHexReadOnlyVariables vars)
        {
            double x = hexSize.X * (vars.F0 * hc.Q + vars.F1 * hc.R);
            double y = hexSize.Y * (vars.F2 * hc.Q + vars.F3 * hc.R);
            return new(x + origin.X, y + origin.Y);
        }
        /// <summary>Gets the screen position of the specified <see cref="IHexCoordinates"/>.</summary>
        /// <param name="hc">The hex coordinates whose centre to find.</param>
        /// <param name="hexTopology">An instance of <see cref="HexTopology"/>.</param>
        /// <returns>
        /// A new instance of <see cref="PointD"/> representing the precise centre (x/y location) of the supplied 
        /// coordinates.
        /// </returns>
        public static PointD HexToPixel(IHexCoordinates hc, IHexReadOnlyTopology hexTopology)
        {
            return HexToPixel(hc, hexTopology.HexSize, hexTopology.Plan.Origin, hexTopology.Variables);
        }

        /// <summary>Get a notional (partial, or "fractional") hex occupying the supplied location in space.</summary>
        /// <param name="location">The coordinates to locate.</param>
        /// <param name="hexSize">The base size of the hex (width/height).</param>
        /// <param name="origin">The layout's origin (x/y location).</param>
        /// <param name="vars">A preconfigured HexVariables record.</param>
        /// <returns>A new instance of <see cref="PartialHex"/> associated with the given location.</returns>
        public static PartialHex PixelToHex(PointD location, PointD hexSize, PointD origin, IHexReadOnlyVariables vars)
        {
            var px = (location.X - origin.X) / hexSize.X;
            var py = (location.Y - origin.Y) / hexSize.Y;
            double q = (vars.B0 * px) + (vars.B1 * py);
            double r = (vars.B2 * px) + (vars.B3 * py);
            return new(q, r, -q - r);
        }
        /// <summary>Get a notional (partial, or "fractional") hex occupying the supplied location in space.</summary>
        /// <param name="location">The coordinates to locate.</param>
        /// <param name="hexTopology">An instance of <see cref="HexTopology"/>.</param>
        /// <returns>A new instance of <see cref="PartialHex"/> associated with the given location.</returns>
        public static PartialHex PixelToHex(PointD location, IHexReadOnlyTopology hexTopology)
        {
            return PixelToHex(location, hexTopology.HexSize, hexTopology.Plan.Origin, hexTopology.Variables);
        }
        #endregion hex pixel

        //Edges & vertices
        #region edges verts
        /// <summary>Returns the x/y positions of a hex's vertices (corners).</summary>
        /// <param name="location">The hex's expected central point.</param>
        /// <param name="hexSize">The base size of the hex (width/height).</param>
        /// <param name="vars">A preconfigured HexVariables record.</param>
        /// <returns>
        /// A collection of each <see cref="PointD"/> that describes the precise screen locations of the six corners of
        /// a hex presumed to exist in the specified spot.        
        /// </returns>
        public static IReadOnlyList<PointD> GetHexVertices(PointD location, PointD hexSize, IHexReadOnlyVariables vars)
        {
            var corners = vars.CornerOffsets;
            List<PointD> result = [];
            foreach (var corner in corners)
            {
                result.Add(new(location.X + (corner.X * hexSize.X),
                              (location.Y + (corner.Y * hexSize.Y))));
            }
            return result;
        }
        /// <summary>Returns the x/y positions of a hex's vertices (corners).</summary>
        /// <param name="location">The hex's expected central point.</param>
        /// <param name="hexTopology">An instance of <see cref="HexTopology"/>.</param>
        /// <returns>
        /// A collection of each <see cref="PointD"/> that describes the precise screen locations of the six corners of
        /// a hex presumed to exist in the specified spot.        
        /// </returns>
        public static IReadOnlyList<PointD> GetHexVertices(PointD location, IHexReadOnlyTopology hexTopology)
        {
            return GetHexVertices(location, hexTopology.HexSize, hexTopology.Variables);
        }

        /// <summary> Get the edges associated with a given hex. </summary>
        /// <param name="location">The hex's expected central point.</param>
        /// <param name="hexSize">The base size of the hex (width/height).</param>
        /// <param name="vars">A preconfigured HexVariables record.</param>
        /// <returns>A collection of each <see cref="HexEdge"/> that describes the </returns>
        public static IReadOnlyList<HexEdge> GetHexEdges(PointD location, PointD hexSize, IHexReadOnlyVariables vars)
        {
            List<HexEdge> edges = [];
            var corners = GetHexVertices(location, hexSize, vars);
            for (int i = 0; i < 6; i++)
            {
                int j = i < 5 ? i + 1 : 0;
                edges.Add(SnapHexEdge(new(corners[i].X, corners[i].Y),
                                      new(corners[j].X, corners[j].Y)));
            }
            return edges;
        }
        /// <summary> Get the edges associated with a given hex. </summary>
        /// <param name="location">The hex's expected central point.</param>
        /// <param name="hexTopology">An instance of <see cref="HexTopology"/>.</param>
        /// <returns>A collection of each <see cref="HexEdge"/> that describes the </returns>
        public static IReadOnlyList<HexEdge> GetHexEdges(PointD location, IHexReadOnlyTopology hexTopology)
        {
            return GetHexEdges(location, hexTopology.HexSize, hexTopology.Variables);
        }
        #endregion edges verts

        //Other methods
        #region misc
        /// <summary>Snaps two points to the layout.</summary>
        /// <param name="a">The first point to snap.</param>
        /// <param name="b">The second point to snap.</param>
        /// <returns>A new instance of <see cref="HexEdge"/> based on the snapped points.</returns>
        public static HexEdge SnapHexEdge(PointD a, PointD b)
        {
            var snapA = new PointD(Snap(a.X), Snap(a.Y));
            var snapB = new PointD(Snap(b.X), Snap(b.Y));
            return new(snapA, snapB);
        }
        private static double Snap(double value) => Math.Round(value / 0.5) * 0.5;

        /// <summary>Linear interpolation between one <see cref="PartialHex"/> and another.</summary>
        /// <param name="a">The first partial hex.</param>
        /// <param name="b">The second partial hex.</param>
        /// <param name="distance">The point between the two to return (0.0 - 1.0).</param>
        /// <returns>
        /// A new instance of <see cref="PartialHex"/>, interpolated between the two supplied at the distance supplied.
        /// </returns>
        public static PartialHex HexLerp(PartialHex a, PartialHex b, double distance)
        {
            return new(Lerp(a.Qp, b.Qp, distance), Lerp(a.Rp, b.Rp, distance), Lerp(a.Sp, b.Sp, distance));
        }
        private static double Lerp(double a, double b, double dist) => a * (1 - dist) + b * dist;

        /// <summary>
        /// Get the nearest <see cref="Hex"/> on the layout in a straight line from one location to another.
        /// </summary>
        /// <param name="target">The 'target' hex (starting point).</param>
        /// <param name="anchor">The 'anchor' hex (ending point).</param>
        /// <param name="layout">An object derived from <see cref="HexLayout"/></param>
        /// <returns>
        /// The first <see cref="Hex"/> found that exists on the layout, starting from the target and ending at the 
        /// anchor, if one such exists. Otherwise, null.
        /// </returns>
        /// <remarks>This method is currently untested</remarks>
        public static Hex? GetNearestHex(IHexCoordinates target, IHexCoordinates anchor, HexLayout layout)
        {//TODO: Test this
         //TODO: Replace layout input if possible (will require changes to shapes)
            if (layout.TryGetHex(target, out var tHex)) return tHex;

            var line = new HexLine(layout)
            {
                StartLocation = layout.GetHexLocation(target),
                EndLocation = layout.GetHexLocation(anchor)
            };

            line.Update();
            foreach (var coords in line.Hexes)
            {
                if (layout.TryGetHex(coords, out var hex)) return hex;
            }
            return null;
        }

        /// <summary>Draws a straight line between one hex and another.</summary>
        /// <param name="a">The first hex.</param>
        /// <param name="b">The last hex.</param>
        /// <param name="includeFirst">Flag to include first hex in the results.</param>
        /// <param name="includeLast">Flag to include the last hex in the results.</param>
        /// <returns>
        /// A collection containing the coordinates of each <see cref="Hex"/> representating a straight, continuous
        /// path from the start to the end point.
        /// </returns>
        public static IReadOnlyList<HexCoordinates> DrawHexLine(IHexCoordinates a, IHexCoordinates b,
                                                                bool includeFirst=true, bool includeLast=true)
        {
            int start = includeFirst ? 0 : 1;
            int end = a.DistanceFrom(b); //In hexes
            var direction = a - b.Coordinates;
            var aNudge = new PartialHex(a.Q + 1e-06 * direction.Q,
                                        a.R + 1e-06 * direction.R,
                                        a.S - 2e-06 * direction.S);
            var bNudge = new PartialHex(b.Q + 1e-06 * direction.Q,
                                        b.R + 1e-06 * direction.R,
                                        b.S - 2e-06 * direction.S);
            double step = 1.0 / Math.Max(end, 1);
            var results = Enumerable.Range(start, end)
                                    .Select(i => aNudge.Lerp(bNudge, step * i).RoundCoordinates())
                                    .ToList();
            if (includeLast) results.Add(b.Coordinates);
            return results;
        }

        /// <summary>Rotates a <see cref="Hex"/> around an axis.</summary>
        /// <param name="target">The hex to rotate.</param>
        /// <param name="rotations">The number of 60° rotation steps.</param>
        /// <param name="centre">The location to rotate around.</param>
        /// <returns>The coordinate result of the rotation.</returns>
        /// <remarks><c>centre</c> defaults to 0,0,0</remarks>
        public static IHexCoordinates RotateHex(IHexCoordinates target, int rotations, IHexCoordinates? centre=null)
        {
            centre ??= HexCoordinates.Default;
            if (target.Coordinates == centre.Coordinates || rotations == 0) return target;
            var vector = target - centre;
            var items = new RotatingList<int>(vector.GetCoordinates());
            items.Rotate(rotations);
            return rotations % 2 == 0
                ? new HexCoordinates(items[0], items[1], items[2])
                : new HexCoordinates(-items[0], -items[1], -items[2]);
        }
        #endregion misc
    }
}