using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace HexLib.Core
{
    /// <summary>A <see cref="HexShape"/> representing a rectangle.</summary>
    public class HexQuad(HexShapeId id, HexLayout layout) : Hex2dShape(id, layout), IHex2dShape
    {
        public HexQuad(HexLayout layout) : this(HexShapeId.NewId, layout) { }

        public override bool Update()
        {
            Clear();

            //Check shape is valid
            if (EndLocation is null) return false;
            var endLoc = (PointD)EndLocation;

            var startHex = _layout.GetActualHex(StartLocation);
            var endHex = _layout.GetHexCoordinates(endLoc);
            if (startHex is null) return false;

            //exit early if small (1 hex)
            if (startHex.Coordinates == endHex)
            {
                _interior.Add(startHex);
                _perimeter.Add(startHex);
                return true;
            }

            var delta = endLoc - StartLocation;
            var hexStyle = _layout.HexStyle;
            var width = delta.X / (hexStyle == Hex.Style.FlatTop 
                                    ? _layout.HexWidth * 0.75 
                                    : _layout.HexWidth);
            var height = delta.Y / (hexStyle == Hex.Style.FlatTop 
                                    ? _layout.HexHeight 
                                    : _layout.HexHeight * 0.75);
            GetQuad(hexStyle, startHex, (PointD)(width, height), AddPerimeter, AddInterior);
            return true;
        }       

        private static void GetQuad(Hex.Style hexStyle,
                                    IHexCoordinates origin,
                                    PointD size,
                                    Action<HexCoordinates> addPerimeter,
                                    Action<HexCoordinates> addInterior)
        {
            //Flat top: A is each column, B is each row
            //Point top: A is each row, B is each column
            var startA = hexStyle == Hex.Style.FlatTop ? origin.Q : origin.R;
            var startB = hexStyle == Hex.Style.FlatTop ? origin.R : origin.Q;

            var maxA = Math.Floor(hexStyle == Hex.Style.FlatTop ? size.X : size.Y) + startA;
            var maxB = Math.Floor(hexStyle == Hex.Style.FlatTop ? size.Y : size.X) + startB;

            double offsetD = 0.0;
            for (int a = startA; a <= maxA; a++)
            {
                int offset = (int)Math.Floor(offsetD);
                for (int b = startB - offset; b <= maxB - offset; b++)
                {
                    HexCoordinates hex = hexStyle switch
                    {
                        Hex.Style.FlatTop => new(a, b, -a - b),
                        Hex.Style.PointyTop => new(b, a, -b - a),
                        _ => throw new NotImplementedException()
                    };

                    if (a == startA || a == maxA 
                     || b == startB - offset || b == maxB - offset) 
                    {
                        addPerimeter(hex);
                    }
                    else addInterior(hex);
                }
                offsetD += 0.5;
            }
        }

        public static IReadOnlyList<HexCoordinates> GetArea(Hex.Style hexStyle,
                                                            IHexCoordinates origin,
                                                            PointD size)
        {
            List<HexCoordinates> area = [];
            GetQuad(hexStyle, origin, size, (h)=> area.Add(h), (h)=> area.Add(h));
            return area;
        }    
    }
}