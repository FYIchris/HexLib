using HexLib.Core;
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
        public HexStorage Storage { get; }
        public HexTopology Topology { get; }
        public HexOperations Operations { get; }
        public HexShapes Shapes { get; }
        public PointD HexSize { get; }
        public RectD Layout { get; }
        public Hex.Style Style { get; }

        /// <summary>
        /// Config data to construct a HexLayout.
        /// </summary>
        /// <param name="hexSize">Base length/width of the layout's hexes.</param>
        /// <param name="layoutSize">Length/width of the total layout.</param>
        /// <param name="origin">Start position for layout dimensions.</param>
        /// <param name="style">Orientation style for the layout's hexes.</param>
        /// <remarks>Layout origin defaults to 0,0.</remarks>
        public HexLayoutConfig(Hex.Style style, PointD hexSize, PointD layoutSize, PointD? origin=null)
        {
            Variables = new(style);
            Style = style;
            HexSize = hexSize;
            var ori = (PointD)(origin ??= PointD.Default);
            Layout = new(ori, layoutSize);
            Storage = new();
            Topology = new(style, hexSize, Layout, Variables);
            Operations = new(Storage);
            Shapes = new();
        }
    }
}
