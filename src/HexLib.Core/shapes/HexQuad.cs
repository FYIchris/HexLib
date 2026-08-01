using System;
using System.Collections.Generic;
using System.Drawing;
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
        public HexQuad() : this(HexShapeId.NewId) { }

        public override bool Update(HexLayout layout)
        {
            Hexes.Clear();
            Extent.Clear();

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
                return true;
            }

            var delta = endLoc - StartLocation;
            var hexStyle = layout.HexStyle;
            var width = delta.X / (hexStyle == Hex.Style.FlatTop ? layout.HexWidth * 0.75 : layout.HexWidth);
            var height = delta.Y / (hexStyle == Hex.Style.FlatTop ? layout.HexHeight : layout.HexHeight * 0.75);
            var area = GetArea(hexStyle, startHex, (width, height));

            foreach(var hex in area)
            {
                Extent.Add(hex);
                if (layout.ContainsHex(hex))
                {
                    Hexes.Add(layout.GetActualHex(hex));
                }
            }
            return true;
        }

        public static List<HexCoordinates> GetArea(Hex.Style hexStyle,
                                           IHexCoordinates origin,
                                           PointD size)
        {
            //Flat top: A is each column, B is each row
            //Point top: A is each row, B is each column
            var startA = hexStyle == Hex.Style.FlatTop ? origin.Q : origin.R;
            var startB = hexStyle == Hex.Style.FlatTop ? origin.R : origin.Q;

            var maxA = Math.Floor(hexStyle == Hex.Style.FlatTop ? size.X : size.Y) + startA;
            var maxB = Math.Floor(hexStyle == Hex.Style.FlatTop ? size.Y : size.X) + startB;

            List<HexCoordinates> results = [];

            double offsetD = 0.0;
            for (int a = startA; a <= maxA; a++)
            {
                int offset = (int)Math.Floor(offsetD);
                for (int b = startB - offset; b <= maxB - offset; b++)
                {
                    switch (hexStyle)
                    {
                        case Hex.Style.FlatTop: results.Add(new(a, b, -a - b)); break;
                        case Hex.Style.PointyTop: results.Add(new(b, a, -b - a)); break;
                    }
                }
                offsetD += 0.5;
            }
            return results;
        }    
    }
}