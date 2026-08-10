using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace HexLib.Core
{
    /// <summary>
    /// Abstraction of <see cref="Hex"/> and <see cref="HexEdge"/> storage. Clear, Add, Remove, Get, and Contains
    /// methods.
    /// </summary>
    public interface IHexStorage
    {
        int HexCount { get; }
        int EdgeCount { get; }

        /// <summary>Removes each <see cref="Hex"/> from the collection.</summary>
        void ClearHexes();
        /// <summary>Removes each <see cref="HexEdge"/> from the collection.</summary>
        void ClearEdges();

        /// <summary>Add a <see cref="Hex"/> to the collection.</summary>
        /// <param name="hex">The hex to be added.</param>
        /// <returns>
        /// True if the collection does not already contain the supplied hex and it was successfully added; otherwise,
        /// false.
        /// </returns>
        /// <remarks>This method does not add the hex's edges. For that, use <c>AddHexEdges()</c>.</remarks>
        bool AddHex(Hex hex);

        /// <summary>Create and add each surrounding <see cref="HexEdge"/> at a specified location.</summary>
        /// <param name="location">The precise screen location where a hex is presumed to exist.</param>
        /// <param name="hexSize">The base height and width of the hex.</param>
        /// <param name="vars">A preconfigured hex variables record.</param>
        /// <remarks>
        /// This method does not check if a hex exists at the supplied location before creating the edges.
        /// </remarks>
        void AddEdges(PointD location, PointD hexSize, IHexReadOnlyVariables vars);

        /// <summary>Add a <see cref="Hex"/> to the collection, along with its edges.</summary>
        /// <param name="hex">The hex to be added.</param>
        /// <param name="location">The precise screen location where the hex is presumed to exist.</param>
        /// <param name="hexSize">The base height and width of the hex.</param>
        /// <param name="vars">A preconfigured hex variables record.</param>
        /// <returns>
        /// This method does not check if the hex's screen location is correct before creating the edges.
        /// </returns>
        bool AddHexEdges(Hex hex, PointD location, PointD hexSize, IHexReadOnlyVariables vars);

        /// <summary>Removes a <see cref="Hex"/> from the collection.</summary>
        /// <param name="hc">The hex to be removed.</param>
        /// <returns>The removed hex, if it was in the collection & successfully removed; otherwise, null.</returns>
        /// <remarks>This method does not remove the hex's edges. For that, use <c>RemoveHexEdges()</c>.</remarks>
        Hex? RemoveHex(IHexCoordinates hc);

        /// <summary>
        /// Removes each <see cref="HexEdge"/> surrounding a given <see cref="Hex"/>, except those that border another
        /// existing hex.
        /// </summary>
        /// <param name="hex">The hex whose edges are to be removed.</param>
        /// <param name="layout">The layout</param>
        void RemoveEdges(Hex hex, IHexReadOnlyVariables vars, 
                         Func<IHexCoordinates, IHexCoordinates, HexEdge?> getSharedEdge);

        /// <summary>
        /// Removes a <see cref="Hex"/> from the collection, along with each <see cref="HexEdge"/> surrounding it,
        /// except those that border another existing hex.
        /// </summary>
        /// <param name="hc">The hex to be removed.</param>
        /// <returns>The removed hex, if it was in the collection & successfully removed; otherwise, null.</returns>
        Hex? RemoveHexEdges(Hex hex, IHexReadOnlyVariables vars, 
                            Func<IHexCoordinates, IHexCoordinates, HexEdge?> getSharedEdge);

        Hex? GetHex(IHexCoordinates hc);

        /// <summary>Gets the edges associated with the hex at the specified location, if they exist.</summary>
        /// <param name="location"></param>
        /// <param name="hexTopology"></param>
        /// <returns></returns>
        /// <remarks>
        /// To get a location's edges whether they (or the associated hex) currently exist or not, use 
        /// <c>HexGeometry.GetHexEdges()</c>.
        /// </remarks>
        IReadOnlySet<HexEdge> GetEdges(PointD location, IHexReadOnlyTopology hexTopology);
        IReadOnlyDictionary<HexCoordinates, Hex> GetAllHexes();
        IReadOnlySet<HexEdge> GetAllEdges();

        bool ContainsHex(IHexCoordinates hc);
    }

    public interface IHexReadOnlyStorage
    {
        int HexCount { get; }
        int EdgeCount { get; }
        Hex? GetHex(IHexCoordinates hc);
        IReadOnlySet<HexEdge> GetEdges(PointD location, IHexReadOnlyTopology hexTopology);
        IReadOnlyDictionary<HexCoordinates, Hex> GetAllHexes();
        IReadOnlySet<HexEdge> GetAllEdges();
        bool ContainsHex(IHexCoordinates hc);
    }

    public class HexStorage : IHexStorage, IHexReadOnlyStorage
    {
        private readonly Dictionary<HexCoordinates, Hex> _hexes = [];
        private readonly HashSet<HexEdge> _edges = [];

        public int HexCount => _hexes.Count;
        public int EdgeCount => _edges.Count;

        //═══════════════╕
        // Clear methods │
        //═══════════════╛
        #region clear methods
        public void ClearHexes()
        {
            _hexes.Clear();
        }
        public void ClearEdges()
        {
            _edges.Clear();
        }
        #endregion clear methods

        //═════════════╕
        // Add methods │
        //═════════════╛
        #region add methods
        public bool AddHex(Hex hex)
        {
            if (ContainsHex(hex)) return false;
            _hexes.Add(hex.Coordinates, hex);
            return true;
        }
        public void AddEdges(PointD location, PointD hexSize, IHexReadOnlyVariables vars)
        {
            var edges = HexGeometry.GetHexEdges(location, hexSize, vars);
            foreach (var edge in edges)
            {
                _edges.Add(edge);
            }
        }
        public bool AddHexEdges(Hex hex, PointD location, PointD hexSize, IHexReadOnlyVariables vars)
        {
            var result = AddHex(hex);
            if (result) AddEdges(location, hexSize, vars);
            return result;
        }
        #endregion add methods

        //════════════════╕
        // Remove methods │
        //════════════════╛
        #region remove methods
        public Hex? RemoveHex(IHexCoordinates hc)
        {
            if (!ContainsHex(hc)) return null;
            var storeHex = _hexes[hc.Coordinates];
            _hexes.Remove(hc.Coordinates);
            return storeHex;
        }
        public void RemoveEdges(Hex hex, IHexReadOnlyVariables vars, 
                                Func<IHexCoordinates, IHexCoordinates, HexEdge?> getSharedEdge)
        {
            var neighbours = hex.GetNeighbours(vars);
            foreach (var neighbour in neighbours)
            {
                if (ContainsHex(neighbour)) continue;
                var edge = getSharedEdge(hex, neighbour);
                if (edge is null) continue;
                _edges.Remove((HexEdge)edge);
            }
        }
        public Hex? RemoveHexEdges(Hex hex, IHexReadOnlyVariables vars,
                                   Func<IHexCoordinates, IHexCoordinates, HexEdge?> getSharedEdge)
        {
            var h = RemoveHex(hex);
            RemoveEdges(hex, vars, getSharedEdge); 
            return h;
        }
        #endregion remove methods

        //═════════════╕
        // Get methods │
        //═════════════╛
        #region get methods
        public IReadOnlyDictionary<HexCoordinates, Hex> GetAllHexes() => _hexes;
        public IReadOnlySet<HexEdge> GetAllEdges() => _edges;
        public Hex? GetHex(IHexCoordinates hc)
        {
            if (ContainsHex(hc)) return _hexes[hc.Coordinates];
            return null;
        }
        public IReadOnlySet<HexEdge> GetEdges(PointD location, IHexReadOnlyTopology hexTopology)
        {
            var results = new HashSet<HexEdge>();
            var hex = HexGeometry.PixelToHex(location, hexTopology);
            if (!ContainsHex(hex)) return results;
            var edges = HexGeometry.GetHexEdges(location, hexTopology);
            foreach(var edge in edges)
            {
                if (_edges.Contains(edge)) results.Add(edge);
            }
            return results;
        }
        #endregion get methods

        public bool ContainsHex(IHexCoordinates hc)
        {
            return _hexes.ContainsKey(hc.Coordinates);
        }
    }
}
