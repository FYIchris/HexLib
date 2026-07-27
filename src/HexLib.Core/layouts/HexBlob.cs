using System;
using System.Collections.Generic;
using System.Text;

namespace HexLib.Core
{
    /// <summary>
    /// A concrete implementation of <see cref="HexLayout"/> type with an irregular shape and no
    /// enforced boundary.
    /// </summary>
    /// <remarks>
    /// Hexes must be added individually to a <c>HexBlob</c>. Adding a hex to a space outside its 
    /// bounds will cause the boundary to automatically expand to accommodate it.
    /// </remarks>
    public class HexBlob(HexLayoutConfig config) : HexLayout(config)
    {
        public override bool SnapBoundarySize { get => true; }
        public override bool EnforceBoundary { get => false; }

        /// <summary>
        /// Places a <see cref="Hex"/> on the layout and triggers the <c>HexLayoutChanged</c> 
        /// event.
        /// </summary>
        /// <param name="hex">The hex to place.</param>
        public void AddHex(Hex hex)
        {
            CheckAndUpdateBoundary(hex);
            AddHexToLayout(hex, true);
        }

        /// <summary>
        /// Places multiple <see cref="Hex"/>es on the layout and triggers the 
        /// <c>HexLayoutChanged</c> event once.        
        /// </summary>
        /// <param name="hexes">The collection of hexes to place.</param>
        public void AddHexes(List<Hex> hexes)
        {
            foreach (var hex in hexes)
            {
                CheckAndUpdateBoundary(hex);
                AddHexToLayout(hex, false);
            }
            HexLayoutChangedEventArgs args = new()
            {
                ChangeType = HexLayout.ChangeType.HexesAdded,
                HexesAdded = hexes
            };
            OnHexLayoutChanged(args);
        }

        private void CheckAndUpdateBoundary(Hex hex)
        {
            if (!WithinBounds(hex.Coordinates))
            {
                var loc = GetHexLocation(hex);
                HexPoint origin = new(Math.Min(BoundaryOrigin.X, loc.X), Math.Min(BoundaryOrigin.Y, loc.Y));
                HexPoint size = new(Math.Max(LayoutSize.X, loc.X + origin.X),
                                    Math.Max(LayoutSize.Y, loc.Y + origin.Y));
                BoundarySize = size;
                BoundaryOrigin = origin;
            }
        }

        /// <summary>
        /// Remove a hex from the map.
        /// </summary>
        /// <param name="hex">The hex to remove.</param>
        public void RemoveHex(IHexCoordinates coordinates)
        {
            RemoveHexFromLayout(coordinates, true);
        }

        /// <summary>
        /// Remove multiple hexes from the map.
        /// </summary>
        /// <param name="hexes">The hexes to remove.</param>
        public void RemoveHexes(List<IHexCoordinates> hexes)
        {
            List<Hex> removed = [];
            foreach (var hex in hexes)
            {
                var h = RemoveHexFromLayout(hex.Coordinates, false);
                if (h is not null) removed.Add(h);
            }
            HexLayoutChangedEventArgs args = new()
            {
                ChangeType = HexLayout.ChangeType.HexesRemoved,
                HexesRemoved = removed
            };
            OnHexLayoutChanged(args);
        }
    }
}
