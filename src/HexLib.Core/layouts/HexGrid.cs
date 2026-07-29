using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace HexLib.Core
{
    /// <summary>
    /// A concrete implementation of the abstract <see cref="HexLayout"/> type with a rectangular 
    /// shape.
    /// </summary>
    /// <remarks>
    /// A <c>HexGrid</c> has no functional AddHex method; instead, it always fills its entire given
    /// space with hexes.
    /// Large grids with many hexes may be expensive to instantiate.
    /// </remarks>
    public class HexGrid : HexLayout
    {
        public HexGrid(HexLayoutConfig config) : base(config)
        {
            Redraw();
        }

        protected override void RedrawLayout(HexLayoutChangedEventArgs args)
        {
            ClearLayout(false);
            Fill();
            DrawEdges();
            OnHexLayoutChanged(args);
        }

        private void Fill()
        {
            //TODO: add hexes removed & added to eventargs, if passed
            //a = top/bottom for pointy, left/right for flat
            //b = left/right for point, top/bottom for flat
            var a = (HexStyle == Hex.Style.PointyTop ? Size.Y : Size.X) / 2;
            var b = (HexStyle == Hex.Style.PointyTop ? Size.X : Size.Y) / 2;

            //This can currently take a while for very large layouts. A more efficient means is
            //possible by filling the area with vertices and joining them to create edges where
            //a hex is present (no duplicates). [TODO]
            for (int i = 0 - (int)Math.Ceiling(a); i <= a; i++)
            {
                int offset = (int)Math.Floor(i / 2.0);
                for (int j = (0 - (int)Math.Ceiling(b)) - offset; j <= b - offset; j++)
                {
                    switch (HexStyle)
                    {
                        case Hex.Style.FlatTop:
                            AddHexToLayout(new Hex(i, j, -i - j), false); break;
                        case Hex.Style.PointyTop:
                            AddHexToLayout(new Hex(j, i, -j - i), false); break;
                    }
                }
            }
        }
    }
}
