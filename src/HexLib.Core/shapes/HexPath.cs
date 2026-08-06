using System;
using System.Collections.Generic;
using System.Text;

namespace HexLib.Core.shapes
{
    /// <summary>
    /// Represents a selection of hexes, each neighbour of the next, with a start and finish
    /// </summary>
    /// <param name="id"></param>
    /// <param name="layout"></param>
    public class HexPath(HexShapeId id, HexLayout layout) : Hex1dShape(id, layout)
    {
        protected override List<Hex> _hexes { get; } = [];

        public override bool Update()
        {
            return true;
        }
    }
}
