using System;
using System.Collections.Generic;
using System.Text;

namespace HexLib.Core
{
    /// <summary>
    /// A <see cref="HexShape"/> representing a straight line between one <see cref="Hex"/> and 
    /// another.
    /// </summary>
    public class HexLine(HexShapeId id, HexLayout layout) : Hex1dShape(id, layout)
    {
        public HexLine(HexLayout layout) : this(HexShapeId.NewId, layout) { }

        protected override HashSet<Hex> _hexes { get; } = [];

        public override bool Update()
        {
            Clear();

            //Check shape is valid
            if (EndLocation is null) return false;

            var startHex = _layout.GetActualHex(StartLocation);
            var endHex = _layout.GetActualHex((PointD)EndLocation);

            //Get co-ordinates if either is null
            startHex ??= new(_layout.GetHexCoordinates(StartLocation));
            endHex ??= new(_layout.GetHexCoordinates((PointD)EndLocation!));

            if (startHex == endHex)
            {
                _hexes.Add(startHex);
                _extent.Add(startHex.Coordinates);
                return true;
            }

            //Update fields
            StartHex = startHex.Coordinates; EndHex = endHex.Coordinates;

            //Add hexes to collection
            AddHexes(startHex.DrawLine(endHex), _layout);

            return true;
        }

        private void AddHexes(IEnumerable<HexCoordinates> coords, HexLayout _layout)
        {
            foreach (var c in coords)
            {
                var hex = _layout.GetActualHex(c);
                if (hex is not null)
                {
                    _hexes.Add(hex);
                }
                _extent.Add(c);
            }
        }
    }
}
