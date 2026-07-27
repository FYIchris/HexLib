using System;
using System.Collections.Generic;
using System.Text;

namespace HexLib.Core
{
    /// <summary>
    /// A <see cref="HexShape"/> representing a rectangle.
    /// </summary>
    /// <remarks>
    /// Currently only returns an outline of a rectangle. This is expected to change in the future.
    /// </remarks>
    public class HexQuad(HexShapeId id) : HexShape(id)
    {
        private readonly List<HexLine> _lines = [];

        public HexQuad() : this(HexShapeId.NewId) { }

        public override bool Update(HexLayout layout)
        {
            Hexes.Clear();
            Extent.Clear();
            _lines.Clear();

            //Check shape is valid
            if (EndLocation is null) return false;

            var endLoc = (HexPoint)EndLocation;

            //exit early if small (1 hex)
            var startHex = layout.GetActualHex(StartLocation);
            var endHex = layout.GetActualHex(endLoc);
            if (startHex is null) return false;

            if (endHex is not null && startHex == endHex)
            {
                Hexes.Add(startHex);
                return true;
            }

            //Find other two points
            var deltaX = endLoc.X - StartLocation.X;
            var deltaY = endLoc.Y - StartLocation.Y;

            HexPoint point2 = new(StartLocation.X + deltaX, StartLocation.Y);
            HexPoint point4 = new(StartLocation.X, StartLocation.Y + deltaY);
            List<HexPoint> points = [StartLocation, point2, endLoc, point4];

            //Populate lines
            for (int i = 0; i < 4; i++)
            {
                _lines.Add(new(HexShapeId.Empty)
                {
                    StartLocation = points[i],
                    EndLocation = i > 2 ? points[0] : points[i + 1]
                });
            }

            foreach (var line in _lines)
            {
                line.Update(layout);
                Hexes.AddRange(line.GetHexes());
            }
            return true;
        }
    }
}
