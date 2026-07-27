using System;
using System.Collections.Generic;
using System.Text;

namespace HexLib.Core
{
    /// <summary>
    /// An Id class for <see cref="HexShape"/>s.
    /// </summary>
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

    /// <summary>
    /// Interface for all HexShapes.
    /// </summary>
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
        bool Update(HexLayout layout);
        /// <summary>
        /// Gets the hexes that the shape consists of.
        /// </summary>
        /// <returns>
        /// A collection containing all the actual hexes that compose the shape, if any exist.
        /// Otherwise, an empty collection.
        /// </returns>
        IReadOnlyCollection<Hex> GetHexes();
        public HexPoint StartLocation { get; set; }
        public HexPoint? EndLocation { get; set; }
    }

    /// <summary>
    /// An abstract class that all shapes derive from.
    /// </summary>   
    public abstract class HexShape(HexShapeId id) : IHexShape
    {
        public HexCoordinates? StartHex { get; protected set; }
        public HexCoordinates? EndHex { get; protected set; }
        public HexPoint StartLocation { get; set; } = HexPoint.Default();
        public HexPoint? EndLocation { get; set; }

        public HexShapeId ShapeId { get; private set; } = id;
        public Guid Id { get => ShapeId.Value; }

        //The actual hexes that constitute the area of the shape
        protected List<Hex> Hexes { get; } = [];

        //The area on the grid covered by the shape ,whether there are hexes there or not
        protected HashSet<HexCoordinates> Extent { get; } = [];

        protected HexShape() : this(HexShapeId.NewId) { }

        public abstract bool Update(HexLayout layout);

        public virtual IReadOnlyCollection<Hex> GetHexes()
        {
            return [.. Hexes];
        }

        public virtual IReadOnlyCollection<HexCoordinates> GetExtent()
        {
            return [.. Extent];
        }
    }
}
