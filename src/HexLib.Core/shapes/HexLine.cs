using System;
using System.Collections.Generic;
using System.Text;

namespace HexLib.Core
{
    /// <summary>
    /// A <see cref="HexShape"/> representing a straight line between two <see cref="Hex"/>es.
    /// </summary>
    public class HexLine(HexShapeId id) : HexShape(id)
    {
        public HexLine() : this(HexShapeId.NewId) { }

        public override bool Update(HexLayout layout)
        {
            Hexes.Clear();
            Extent.Clear();

            //Check shape is valid
            if (EndLocation is null) return false;

            var startHex = layout.GetActualHex(StartLocation);
            var endHex = layout.GetActualHex((HexPoint)EndLocation);

            //Get co-ordinates if either is null
            startHex ??= new(layout.GetHexCoordinates(StartLocation));
            endHex ??= new(layout.GetHexCoordinates((HexPoint)EndLocation!));

            if (startHex == endHex)
            {
                Hexes.Add(startHex);
                Extent.Add(startHex.Coordinates);
                return true;
            }

            //Update fields
            StartHex = startHex.Coordinates; EndHex = endHex.Coordinates;

            //Add hexes to collection
            AddHexes(startHex.DrawLine(endHex), layout);

            return true;
        }

        private void AddHexes(IEnumerable<HexCoordinates> coords, HexLayout layout)
        {
            foreach (var c in coords)
            {
                var hex = layout.GetActualHex(c);
                if (hex is not null)
                {
                    Hexes.Add(hex);
                }
                Extent.Add(c);
            }
        }
    }
}
