using System;
using System.Collections.Generic;
using System.Text;

namespace HexLib.Core
{
    ///// <summary>
    ///// A concrete implementation of <see cref="HexLayout"/> type with an irregular shape and no
    ///// enforced boundary.
    ///// </summary>
    ///// <remarks>
    ///// Hexes must be added individually to a <c>HexBlob</c>. Adding a hex to a space outside its 
    ///// bounds will cause the boundary to automatically expand to accommodate it.
    ///// </remarks>
    //public class HexBlob(HexLayoutConfig config) : HexLayout(config)
    //{
    //    public override bool SnapBoundarySize { get => true; }
    //    public override bool EnforceBoundary { get => false; }
    //
    //    /// <summary>
    //    /// Places a <see cref="Hex"/> on the layout and triggers the <c>HexLayoutChanged</c> 
    //    /// event.
    //    /// </summary>
    //    /// <param name="hex">The hex to place.</param>
    //    public void AddHex(Hex hex)
    //    {
    //        CheckAndUpdateBoundary(hex);
    //        AddHexToLayout(hex, true);
    //    }
    //
    //    /// <summary>
    //    /// Places multiple <see cref="Hex"/>es on the layout and triggers the 
    //    /// <c>HexLayoutChanged</c> event once.        
    //    /// </summary>
    //    /// <param name="hexes">The collection of hexes to place.</param>
    //    public void AddHexes(List<Hex> hexes)
    //    {
    //        foreach (var hex in hexes)
    //        {
    //            CheckAndUpdateBoundary(hex);
    //            AddHexToLayout(hex, false);
    //        }
    //        HexLayoutChangedEventArgs args = new()
    //        {
    //            ChangeType = HexLayout.ChangeType.HexesAdded,
    //            HexesAdded = hexes
    //        };
    //        OnHexLayoutChanged(args);
    //    }
    //
    //    private void CheckAndUpdateBoundary(Hex hex)
    //    {
    //        if (!WithinBounds(hex.Coordinates))
    //        {
    //            if (BoundarySize.X == 0 || BoundarySize.Y == 0)
    //            {
    //                Boundary = GetHexBoundary(hex);
    //                return;
    //            }
    //            var loc = GetHexLocation(hex);
    //            PointD origin = new(Math.Min(Boundary.Origin.X, loc.X - HexWidth / 2), 
    //                                Math.Min(Boundary.Origin.Y, loc.Y - HexHeight / 2));
    //            PointD size = new(Math.Max(Boundary.Size.X, (loc.X + HexWidth / 2) - origin.X),
    //                              Math.Max(Boundary.Size.Y, (loc.Y + HexHeight / 2) - origin.Y));                
    //            Boundary = new(origin, size + (BoundaryOrigin - origin));
    //        }
    //    }
    //
    //    /// <summary>
    //    /// Remove a hex from the map.
    //    /// </summary>
    //    /// <param name="hex">The hex to remove.</param>
    //    public void RemoveHex(IHexCoordinates coordinates)
    //    {
    //        RemoveHexFromLayout(coordinates, true);
    //    }
    //
    //    /// <summary>
    //    /// Remove multiple hexes from the map.
    //    /// </summary>
    //    /// <param name="hexes">The hexes to remove.</param>
    //    public void RemoveHexes(List<IHexCoordinates> hexes)
    //    {
    //        List<Hex> removed = [];
    //        foreach (var hex in hexes)
    //        {
    //            var h = RemoveHexFromLayout(hex.Coordinates, false);
    //            if (h is not null) removed.Add(h);
    //        }
    //        HexLayoutChangedEventArgs args = new()
    //        {
    //            ChangeType = HexLayout.ChangeType.HexesRemoved,
    //            HexesRemoved = removed
    //        };
    //        OnHexLayoutChanged(args);
    //    }
    //}
}
