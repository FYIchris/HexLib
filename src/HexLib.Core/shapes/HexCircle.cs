using System;
using System.Collections.Generic;
using System.Text;

namespace HexLib.Core
{
    /// <summary>A circle, which results in a hex shape on a hex layout.</summary>
    /// <param name="id"></param>
    public class HexCircle(HexShapeId id, HexLayout layout) : Hex2dShape(id, layout), IHex2dShape
    {
        public HexCircle(HexLayout layout) : this(HexShapeId.NewId, layout) { }
        
        public override IReadOnlyList<Hex> Hexes { get => [.. _perimeter.Union(_interior)]; }

        public override bool Update()
        {
            Clear();

            //Check shape is valid
            if (EndLocation is null) return false;

            var endLoc = (PointD)EndLocation;

            if (!_layout.TryGetHex(StartLocation, out var startHex))
            {
                return false;
            }

            var endHex = _layout.GetHexCoordinates(endLoc);

            //exit early if small (1 hex)
            if (startHex.Coordinates == endHex)
            {
                _perimeter.Add(startHex);
                _interior.Add(startHex);
                _extent.Add(startHex.Coordinates);
                return true;
            }

            GetCircle(startHex, startHex.DistanceFrom(endHex), AddPerimeter, AddInterior);
            
            return true;
        }

        private static void GetCircle(IHexCoordinates centre,
                                      int radius,
                                      Action<HexCoordinates> addPerimeter,
                                      Action<HexCoordinates> addInterior)
        {
            var qStart = -radius;
            var qMax = radius;

            for (int q = qStart; q <= qMax; q++)
            {
                var rStart = Math.Max(qStart, -q + qStart);
                var rMax = Math.Min(qMax, -q + qMax);
                for (int r = rStart; r <= rMax; r++)
                {
                    var hex = centre + (q, r, -q - r);
                    if (q == qStart || q == qMax || r == rStart || r == rMax)
                    {
                        addPerimeter(hex);
                    }
                    else addInterior(hex);
                }
            }
        }

        public static IReadOnlyList<HexCoordinates> GetArea(Hex.Style hexStyle,
                                                            IHexCoordinates origin,
                                                            PointD size)
        {
            List<HexCoordinates> area = [];
            GetCircle(origin, (int)((size.X + size.Y)/2), (h) => area.Add(h), (h) => area.Add(h));
            return area;
        }
    }
}
