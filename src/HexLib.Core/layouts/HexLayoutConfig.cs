using System;
using System.Collections.Generic;
using System.Text;

namespace HexLib.Core
{
    /// <summary>
    /// Configuration data for a HexLayout instance.
    /// </summary>
    public record HexLayoutConfig
    {
        public HexVariables Variables { get; }
        public HexPoint HexSize { get; }
        public HexPoint LayoutSize { get; }
        public HexPoint Origin { get; }
        public HexPoint BoundaryOrigin { get; }
        public HexPoint BoundarySize { get; }
        public Hex.Style Style { get; }
        public bool EnforceBoundary { get; set; }
        public bool SnapBoundarySize { get; set; }

        /// <summary>
        /// Config data to construct a HexLayout.
        /// </summary>
        /// <param name="hexSize">Length/width of the layout's hexes (screen points).</param>
        /// <param name="layoutSize">Length/width of the total layout.</param>
        /// <param name="origin">Start position for layout dimensions.</param>
        /// <param name="units">Specifies the layout size and origin dimensions.</param>
        /// <param name="style">Orientation style for the layout's hexes.</param>
        /// <exception cref="NotImplementedException"></exception>
        /// <remarks>
        /// Origin describes placement of hex 0,0,0 when units are hexes, and the boundary start
        /// point when units are points.
        /// Layout origin defaults to 0,0,0 when units are hexes, and 0,0 when units are points.
        /// </remarks>
        public HexLayoutConfig(HexPoint hexSize,
                               HexPoint layoutSize,
                               Hex.Units units,
                               Hex.Style style,
                               HexPoint? origin = null)
        {
            Variables = new(style);
            Style = style;
            HexSize = hexSize;

            switch (units)
            {
                case Hex.Units.Hexes:
                    LayoutSize = layoutSize;
                    Origin = origin ??= HexPoint.Default();
                    BoundaryOrigin = HexPoint.Default();
                    BoundarySize = new((layoutSize.X + Variables.BX) * hexSize.X,
                                       (layoutSize.Y + Variables.BY) * hexSize.Y);
                    break;

                case Hex.Units.Points:
                    BoundaryOrigin = origin ??= HexPoint.Default();
                    BoundarySize = layoutSize;
                    Origin = BoundaryOrigin / 2; //TODO: check this is correct?
                    LayoutSize = layoutSize / hexSize;
                    break;

                default: throw new NotImplementedException();
            }
        }
    }
}
