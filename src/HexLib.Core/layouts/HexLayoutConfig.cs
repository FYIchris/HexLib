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
        public PointD HexSize { get; }
        public RectD Layout { get; }
        public RectD Boundary { get; }
        public Hex.Style Style { get; }
        public bool EnforceBoundary { get; set; }
        public bool SnapBoundarySize { get; set; }

        /// <summary>
        /// Config data to construct a HexLayout.
        /// </summary>
        /// <param name="hexSize">Base length/width of the layout's hexes.</param>
        /// <param name="layoutSize">Length/width of the total layout.</param>
        /// <param name="origin">Start position for layout dimensions.</param>
        /// <param name="units">Specifies the layout size and origin dimensions.</param>
        /// <param name="style">Orientation style for the layout's hexes.</param>
        /// <exception cref="NotImplementedException"></exception>
        /// <remarks>Layout origin defaults to 0,0.</remarks>
        public HexLayoutConfig(PointD hexSize,
                               PointD layoutSize,
                               Hex.Units units,
                               Hex.Style style,
                               PointD? origin=null)
        {
            Variables = new(style);
            Style = style;
            HexSize = hexSize;
            var ori = (PointD)(origin ??= PointD.Default);

            switch (units)
            {
                case Hex.Units.Hexes:
                     Layout = new(ori, layoutSize);
                     Boundary = new(ori, new((layoutSize.X + Variables.BX) * hexSize.X,
                                             (layoutSize.Y + Variables.BY) * hexSize.Y));
                     break;

                case Hex.Units.Points:
                     Boundary = new(ori, layoutSize);
                     Layout = new(ori, layoutSize / hexSize - 1);
                     break;

                default: throw new NotImplementedException();
            }
        }
    }
}
