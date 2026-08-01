using System;
using System.Collections.Generic;
using System.Text;

namespace HexLib.Core
{
    /// <summary>A circle, which results in a hex shape on a hex layout.</summary>
    /// <param name="id"></param>
    public class HexCircle(HexShapeId id) : HexShape(id)
    {
        public HexCircle() : this(HexShapeId.NewId) { }

        private readonly HashSet<Hex> _perimeter = [];
        private readonly HashSet<Hex> _interior = [];
        public IReadOnlyList<Hex> Perimeter => [.. _perimeter];
        protected override List<Hex> Hexes { get => [.. _perimeter.Union(_interior)]; }

        public override bool Update(HexLayout layout)
        {
            //Check shape is valid
            if (EndLocation is null) return false;

            var endLoc = (PointD)EndLocation;

            var startHex = layout.GetActualHex(StartLocation);
            var endHex = layout.GetHexCoordinates(endLoc);
            if (startHex is null) return false;

            //exit early if small (1 hex)
            if (startHex.Coordinates == endHex)
            {
                Hexes.Add(startHex);
                Extent.Add(startHex.Coordinates);
                return true;
            }

            var radius = startHex.DistanceFrom(endHex);

            var qStart = -radius;
            var qMax = radius;

            for (int q = qStart; q <= qMax; q++)
            {
                var rStart = Math.Max(qStart, -q + qStart);
                var rMax = Math.Min(qMax, -q + qMax);
                for (int r = rStart; r <= rMax; r++)
                {
                    var result = startHex + new HexCoordinates(q, r, -q - r);
                    Extent.Add(result);
                    var hex = layout.GetActualHex(result);
                    if (hex is null) continue; 
                    Hexes.Add(hex);
                    if (q == qStart || q == qMax
                     || r == rStart || r == rMax)
                    {
                        _perimeter.Add(hex);
                    }
                    else _interior.Add(hex);
                }
            }
            return true;
        }
    }
}
