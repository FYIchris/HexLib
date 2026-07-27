using System;
using System.Collections.Generic;
using System.Text;

namespace HexLib.Core
{
    /// <summary>
    /// A concrete implementation of the <see cref="HexLayout"/> type with an irregular shape and
    /// strictly enforced boundaries.
    /// </summary>
    /// <remarks>
    /// Hexes must be added individually to a HexMap. Adding a hex to a space outside its boundary
    /// will fail.
    /// </remarks>androi
    public class HexMap(HexLayoutConfig config) : HexLayout(config)
    {
        public override bool SnapBoundarySize { get => false; }
        public override bool EnforceBoundary { get => true; }

        /// <summary>
        /// Places a <see cref="Hex"/> on the layout and triggers the <c>HexLayoutChanged</c> 
        /// event.
        /// </summary>
        /// <param name="hex">The hex to place.</param>
        /// <returns>
        /// True if the hex was within the bounds and added to the map. Otherwise, false.
        /// </returns>
        public bool AddHex(Hex hex)
        {
            return AddHexToMap(hex, true);
        }

        /// <summary>
        /// Toggle presence of hex in selected position.
        /// </summary>
        /// <param name="hex">Coordinates in layout to toggle.</param>
        /// <returns>
        /// True if the coordinates were within bounds and it was toggled. Otherwise, false.
        /// </returns>
        public bool ToggleHex(IHexCoordinates hex)
        {
            if (!WithinBounds(hex)) return false;

            if (ContainsHex(hex))
            {
                RemoveHex(hex);
            }
            else
            {
                AddHexToMap(new(hex.Coordinates), true);
            }
            return true;
        }

        /// <summary>
        /// Places each <see cref="Hex"/> of a collection on the layout and triggers the
        /// <c>HexLayoutChanged</c> event once.        
        /// </summary>
        /// <param name="hexes">The collection of hexes to place.</param>
        /// <returns>
        /// A list of bools mapped to the original hexes, where true if the hex was within bounds
        /// and successfully added to the layout; otherwise, false.
        /// </returns>
        public IReadOnlyList<bool> AddHexes(List<Hex> hexes)
        {
            List<bool> results = [];
            for (int i = 0; i < hexes.Count; i++)
            {
                results[i] = AddHexToMap(hexes[i], false);
            }
            HexLayoutChangedEventArgs args = new()
            {
                ChangeType = HexLayout.ChangeType.HexesAdded,
                HexesAdded = hexes
            };
            OnHexLayoutChanged(args);
            return results;
        }

        private bool AddHexToMap(Hex hex, bool triggerUpdate)
        {
            if (!WithinBounds(hex)) return false;
            AddHexToLayout(hex, triggerUpdate, false);
            return true;
        }

        /// <summary>
        /// Remove a hex from the map, including any exposed edges.
        /// </summary>
        /// <param name="hex">The hex to remove.</param>
        public void RemoveHex(IHexCoordinates coordinates)
        {
            RemoveHexFromLayout(coordinates, true);
        }

        /// <summary>
        /// Remove multiple hexes from the map, including their exposed edges.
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
