using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace HexLib.Core
{
    /// <summary>An Id class for <see cref="HexShape"/>s.</summary>
    /// <remarks>
    /// Effectively a wrapper for <see cref="Guid"/>, providing type safety for the HexShape class.
    /// </remarks>
    public record HexShapeId(Guid Id)
    {
        public readonly Guid Value = Id;
        public HexShapeId() : this(Guid.NewGuid()) { }
        public static HexShapeId NewId { get => new(); }
        public static HexShapeId Empty { get => new(Guid.Empty); }
    }

    /// <summary>Base interface for all HexShapes.</summary>
    public interface IHexShape
    {
        Guid Id { get; }
        HexShapeId ShapeId { get; }
        /// <summary>
        /// Configures the shape according to the <see cref="HexLayout"/>'s parameters.
        /// </summary>
        /// <param name="layout">The current layout.</param>
        /// <returns>
        /// True if the shape is in a valid state and successfully updated. Otherwise, false.
        /// </returns>
        bool Update();
        /// <summary>
        /// Gets the hexes that the shape consists of.
        /// </summary>
        /// <returns>
        /// A collection containing all the actual hexes that compose the shape, if any exist.
        /// Otherwise, an empty collection.
        /// </returns>
        IReadOnlyList<Hex> Hexes { get; }
        /// <summary>Gets the hex coordinates that the shape consists of.</summary>
        /// <returns>
        /// A collection containing all the hex coordinates that compose the shape, whether those
        /// hexes exist on the layout or not.
        /// </returns>
        IReadOnlyList<HexCoordinates> Extent { get; }
        public PointD StartLocation { get; set; }
        public PointD? EndLocation { get; set; }
    }

    public interface IHex2dShape : IHexShape
    {
        /// <summary>The outside width and height of the shape, in points.</summary>
        PointD Boundary { get; }
        /// <summary>The outside width and height of the shape, in hexes.</summary>
        Point Size { get; }
        /// <summary>A collection of hexes describing the outer border of the shape.</summary>
        IReadOnlyList<Hex> Perimeter { get; }

        static abstract IReadOnlyList<HexCoordinates> GetArea(Hex.Style hexStyle,
                                                              IHexCoordinates origin,
                                                              PointD size);
    }

    /// <summary>An abstract class that all hex shapes derive from.</summary>   
    public abstract class HexShape(HexShapeId id, HexLayout layout) : IHexShape
    {
        protected readonly HexLayout _layout = layout;
        public HexCoordinates? StartHex { get; protected set; } //TODO: make this public set
        public HexCoordinates? EndHex { get; protected set; }
        public PointD StartLocation { get; set; } = PointD.Default;
        public PointD? EndLocation { get; set; }

        public HexShapeId ShapeId { get; private set; } = id;
        public Guid Id { get => ShapeId.Value; }

        public abstract IReadOnlyList<Hex> Hexes { get; }   
        
        public virtual IReadOnlyList<HexCoordinates> Extent { get => [.. _extent]; }

        protected HashSet<HexCoordinates> _extent = [];

        protected HexShape(HexLayout layout) : this(HexShapeId.NewId, layout) { }

        public abstract bool Update(); //TODO: subscribe to HexLayoutChanged. Automatic updates.
        protected abstract void Clear();

        public static HexLine Default(HexLayout layout) => new(layout);
    }

    public abstract class Hex1dShape(HexShapeId id, HexLayout layout) : HexShape(id, layout)
    {
        protected abstract ICollection<Hex> _hexes { get; }
        public override IReadOnlyList<Hex> Hexes { get => [.. _hexes]; }
        protected override void Clear()
        {
            _hexes.Clear();
            _extent.Clear();
        }
    }

    public abstract class Hex2dShape(HexShapeId id, HexLayout layout) : HexShape(id, layout)                                                                        
    {
        public PointD Boundary { get; private set; }
        public Point Size { get; private set; }

        protected HashSet<Hex> _interior = [];
        protected HashSet<Hex> _perimeter = [];
        public IReadOnlyList<Hex> Perimeter { get => [.. _perimeter]; }
        public override IReadOnlyList<Hex> Hexes { get => [.. _perimeter.Union(_interior)]; }

        protected override void Clear()
        {
            _interior.Clear();
            _perimeter.Clear();
            _extent.Clear();
        }

        protected virtual void AddPerimeter(HexCoordinates hc)
        {
            _extent.Add(hc);
            if (_layout.TryGetHex(hc, out var hex))
            {
                _perimeter.Add(hex);
            }
        }

        protected virtual void AddInterior(HexCoordinates hc)
        {
            _extent.Add(hc);
            if (_layout.TryGetHex(hc, out var hex))
            {
                _interior.Add(hex);
            }
        }
    }
}
