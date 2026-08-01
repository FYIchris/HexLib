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

            for (int q = -radius; q <= radius; q++)
            {
                for (int r = Math.Max(-radius, -q - radius); r <= Math.Min(radius, -q + radius); r++)
                {
                    var result = startHex + new HexCoordinates(q, r, -q - r);
                    var hex = layout.GetActualHex(result);
                    if (hex is not null) Hexes.Add(hex);
                    Extent.Add(result);
                }
            }

            return true;
        }
    }
}
