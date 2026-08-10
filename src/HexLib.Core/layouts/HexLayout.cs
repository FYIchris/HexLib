using HexLib.Core;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace HexLib.Core
{
    /// <summary>An abstract type representing an arrangement of hexes.</summary>
    /// <remarks>
    /// Every instance of <see cref="Hex"/> must be placed in a <c>HexLayout</c>.
    /// The layout's collection of <see cref="HexEdge"/>s are a set, so contain no duplicates.
    /// Beware automatically adding <see cref="HexShape"/>s to a layout as these are hashed by
    /// their <see cref="HexShapeId"/>s. This can result in a memory leak.
    /// </remarks>
    public abstract class HexLayout
    {
        // Fields & properties ────────────────────────────────────────────────────────────────────────────────────────
        #region fields properties
        //══════╕
        // Misc │
        //══════╛
        #region misc fields
        /// <summary>
        /// Triggers when any change occurs in the layout, such as the size or style, or the
        /// actual hexes.
        /// </summary>
        public event EventHandler<HexLayoutChangedEventArgs>? HexLayoutChanged;

        /// <summary>
        /// The orientation of the layout (flat/pointy top hexes)
        /// </summary>
        public Hex.Style HexStyle { get => _topology.HexStyle; set => _topology.HexStyle = value; }

        /// <summary>
        /// A set of variables used in calculating the layout, dependent on the hex style
        /// </summary>
        public IHexReadOnlyVariables Variables { get => _topology.Variables; }

        //Abstractions of responsibilities
        private readonly HexShapes _shapes;
        private readonly HexStorage _storage;
        private readonly HexTopology _topology;
        private readonly HexOperations _operations;

        /// <summary>Description of HexLayoutChanged event</summary>
        public enum ChangeType
        {
            None            = 0,
            HexesAdded      = 1,
            HexesRemoved    = 2,
            HexesRemovedAll = 3,
            PropertyUpdated = 4,
            ShapesUpdated   = 5,
        }
        #endregion misc fields

        //═══════════════════╕
        // Layout dimensions │
        //═══════════════════╛
        #region layout dimensions
        /// <summary>Base width and height of each hex in points.</summary>
        /// <remarks>Actual width/height depends on hex style. For these, call HexWidth and HexHeight.</remarks>
        public PointD HexSize { get => _topology.HexSize; set => _topology.HexSize = value; }
        /// <summary>The actual width of the layout's hexes.</summary>
        public double HexWidth { get => _topology.HexWidth; }
        /// <summary>The actual height of the layout's hexes.</summary>
        public double HexHeight { get => _topology.HexHeight; }
        /// <summary>Placement (x/y) and size (in hexes) of the layout.</summary>
        public RectD Plan { get => _topology.Plan; set => _topology.Plan = value; }
        /// <summary>Wrapper for <c>Layout.Size.</c></summary>
        public PointD Size
        {
            get => Plan.Size;
            set
            {
                if (Plan.Size == value) return;
                Plan = new(Origin, value);
            }
        }
        /// <summary>Wrapper for <c>Layout.Origin.</c></summary>
        public PointD Origin
        {
            get => Plan.Origin;
            set
            {
                if (Plan.Origin == value) return;
                Plan = new(value, Size);
            }
        }

        //TODO
        //public HexCoordinates HexOrigin
        //{
        //    get => _hexOrigin;
        //    set
        //    {
        //
        //    }
        //}
        //private HexCoordinates _hexOrigin;
        #endregion layout dimensions

        //═════════════╕
        // Collections │
        //═════════════╛
        #region collections
        /// <summary>All hexes placed on the layout.</summary>
        public IReadOnlyDictionary<HexCoordinates, Hex> Hexes => _storage.GetAllHexes();

        /// <summary>The edges for each hex in the layout.</summary>
        public IReadOnlySet<HexEdge> Edges => _storage.GetAllEdges();

        /// <summary>Maps a hex's immediate neighbours to an index.</summary>
        /// <remarks>Indices start from the top-right edge and increase clockwise.</remarks>
        public IReadOnlyDictionary<HexCoordinates, int> DirectionIndex => Variables.DirectionIndex;

        #endregion collections
        #endregion fields properties

        // Ctor ───────────────────────────────────────────────────────────────────────────────────────────────────────
        public HexLayout(HexLayoutConfig config)
        {
            _shapes     = config.Shapes;
            _storage    = config.Storage;
            _topology   = config.Topology;
            _operations = config.Operations;

            _topology.HexLayoutChanged += OnTopologyChanged;
        }

        // Private & protected methods ────────────────────────────────────────────────────────────────────────────────
        #region private methods

        //════════════════╕
        // Update methods │
        //════════════════╛
        #region update methods
        /// <summary>Clears the current collection of hexes and their associated edges.</summary>
        /// <param name="triggerUpdate">Flag to trigger <c>HexLayoutChanged</c> event.</param>
        protected void ClearLayout(bool triggerUpdate=true)
        {
            _storage.ClearHexes(); _storage.ClearEdges();
            if (!triggerUpdate) return;
            HexLayoutChangedEventArgs args = new()
            {
                ChangeType = HexLayout.ChangeType.HexesRemovedAll
            };
            OnHexLayoutChanged(args);
        }

        /// <summary>Clears the current collection of hexes.</summary>
        /// <remarks>Does not trigger <c>HexLayoutChanged</c> event.</remarks>
        protected void ClearHexes() => _storage.ClearHexes();

        /// <summary>Clears the current collection of hex edges.</summary>
        /// <remarks>Does not trigger <c>HexLayoutChanged</c> event.</remarks>
        protected void ClearEdges() => _storage.ClearEdges();

        /// <summary>Redraws the current collection of hexes & their edges.</summary>
        /// <param name="args">The event argument to pass.</param>
        /// <remarks>Triggers <c>HexLayoutChanged</c> event.</remarks>
        protected virtual void RedrawLayout(HexLayoutChangedEventArgs args)
        {            
            RedrawHexes();
            RedrawEdges();
            UpdateShapes(false);
            OnHexLayoutChanged(args);
        }

        /// <summary>Clears the current hexes and recreates them based on the current style & boundary.</summary>
        /// <remarks>Does not trigger <c>HexLayoutChanged</c> event. Does not alter the current edges.</remarks>
        protected virtual void RedrawHexes()
        {
            List<Hex> storeHexes = [.. Hexes.Values];
            ClearHexes();
            foreach (var hex in storeHexes)
            {
                _storage.AddHex(hex);
            }
        }

        /// <summary>
        /// Clears the current edges and redraws them based on the current <see cref="Hex"/> 
        /// collection.
        /// </summary>
        /// <remarks>Does not trigger <c>HexLayoutChanged</c> event.</remarks>
        protected virtual void RedrawEdges()
        {
            ClearEdges();
            DrawEdges();
        }

        /// <summary>
        /// Adds each <see cref="HexEdge"/> of each <see cref="Hex"/> in the layout to the current
        /// collection.
        /// </summary>
        /// <remarks>
        /// Does not clear current collection. Does not trigger <c>HexLayoutChanged</c> event.
        /// </remarks>
        protected void DrawEdges()
        {
            //TODO: A more efficient algorithm that avoids attempting to add duplicates
            foreach (var kvp in Hexes)
            {
                AddHexEdges(kvp.Value, false);
            }
        }

        private void OnTopologyChanged(object? sender, HexLayoutChangedEventArgs args) => RedrawLayout(args);        

        /// <summary>Triggers <c>HexLayoutChanged</c> event.</summary>
        /// <param name="args">The event's arguments.</param>
        /// <remarks>
        /// Will pass an empty instance of <see cref="HexLayoutChangedEventArgs"/> if none are supplied.
        /// </remarks>
        protected virtual void OnHexLayoutChanged(HexLayoutChangedEventArgs? args=null)
        {
            HexLayoutChanged?.Invoke(this, args ??= HexLayoutChangedEventArgs.EmptyArgs);
        }
        #endregion update methods

        //══════════════════╕
        // Add/remove hexes │
        //══════════════════╛
        #region add remove hexes
        /// <summary>Attempts to place a <see cref="Hex"/> on the layout, and adds its edges.</summary>
        /// <param name="hex">The hex to place.</param>
        /// <param name="triggerUpdate">Flag to trigger <c>HexLayoutChanged</c> event.</param>
        protected virtual void AddHexToLayout(Hex hex, bool triggerUpdate)
        {
            var res = _storage.AddHex(hex);
            if (!res) return;
            AddHexEdges(hex, false);
            if (!triggerUpdate) return;
            HexLayoutChangedEventArgs args = new()
            {
                ChangeType = HexLayout.ChangeType.HexesAdded,
                HexesAdded = [hex]
            };
            OnHexLayoutChanged(args);
        }

        /// <summary>Removes a hex from the layout, including its edges.</summary>
        /// <param name="hc">The coordinates of the hex.</param>
        /// <param name="triggerUpdate">Flag to trigger <c>HexLayoutChanged</c> event./param>
        /// <returns>The hex that was removed, if it existed. Otherwise, null.</returns>
        protected virtual Hex? RemoveHexFromLayout(IHexCoordinates hc, bool triggerUpdate)
        {
            var removedHex = _storage.RemoveHex(hc);
            if (removedHex is null) return null;
            RemoveEdges(removedHex);
            if (!triggerUpdate) return removedHex;
            HexLayoutChangedEventArgs args = new()
            {
                ChangeType = HexLayout.ChangeType.HexesRemoved,
                HexesRemoved = [removedHex]
            };
            OnHexLayoutChanged(args);
            return removedHex;
        }

        private void RemoveEdges(Hex hex) => _storage.RemoveEdges(hex, Variables, GetSharedEdge);

        /// <summary>
        /// Creates and adds the edges of the specified <see cref="Hex"/> to the layout's collection, if it exists.
        /// </summary>
        /// <param name="hex">The hex whose sides to add.</param>
        /// <param name="triggerUpdate">Flag to trigger <c>HexLayoutChanged</c> event.</param>
        /// <returns>True if the target hex exists, and the edges were added; otherwise, false.</returns>
        protected virtual bool AddHexEdges(IHexCoordinates hc, bool triggerUpdate)
        {
            if (!TryGetHex(hc, out var hex)) return false;
            AddEdges(hex);
            if (triggerUpdate) OnHexLayoutChanged();
            return true;
        }

        private void AddEdges(Hex hex) => _storage.AddEdges(GetHexLocation(hex), HexSize, Variables);

        private IReadOnlyList<HexEdge> GetEdges(Hex hex) => HexGeometry.GetHexEdges(GetHexLocation(hex), _topology);
        #endregion add remove hexes

        #endregion private methods

        // Public methods ─────────────────────────────────────────────────────────────────────────────────────────────
        #region public methods

        //════════════╕
        // Operations │
        //════════════╛
        #region operations
        /// <summary>
        /// Recreates each <see cref="Hex"/> in the layout, and its edges.
        /// </summary>
        public virtual void Redraw()
        {
            RedrawLayout(HexLayoutChangedEventArgs.EmptyArgs);
        }

        /// <summary>Rotates the entire layout.</summary>
        /// <param name="rotations"></param>
        /// <param name="centre"></param>
        /// 
        /// <remarks>Re-writes each hex coordinate</remarks>
        public virtual void Rotate(int rotations, IHexCoordinates? centre=null, bool update=true)
        {
            var storeHexes = new List<Hex>(Hexes.Values);
            ClearLayout(false);
            foreach (var hex in storeHexes)
            {
                var rotated = HexGeometry.RotateHex(hex, rotations, centre);
                _storage.AddHex(new(rotated));
            }
            if (update) Redraw();
        }
        #endregion operations

        //═══════════════════════════════════╕
        // Shape methods (add/remove/update) │
        //═══════════════════════════════════╛
        #region shape methods

        /// <summary>Add a <see cref="HexShape"/> to the layout.</summary>
        /// <param name="shape">The shape to add.</param>
        /// <returns>True if a shape of the same id already exists, and was overwritten. Otherwise, false.</returns>
        public bool AddShape(IHexShape shape)
        {
            var result = _shapes.AddShape(shape);
            HexLayoutChangedEventArgs args = new()
            {
                ChangeType = ChangeType.ShapesUpdated,
                ShapesAdded = [shape.ShapeId]
            };
            OnHexLayoutChanged(args);
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="shape"></param>
        /// <returns></returns>
        public bool TryGetShape(HexShapeId id, out IHexShape shape)
        {
            var s = _shapes.GetShape(id);
            var success = s is not null;
            shape = success ? s! : HexShape.Default(this);
            return success;
        }

        /// <summary>
        /// Updates each <see cref="HexShape"/> in the layout according to the <c>HexLayout</c>'s
        /// current properties.
        /// </summary>
        public void UpdateShapes(bool triggerUpdate=true)
        {
            var shapes = _shapes.GetAllShapes();
            foreach (var shape in shapes) shape.Update();
            if (!triggerUpdate) return;
            HexLayoutChangedEventArgs args = new()
            {
                ChangeType = ChangeType.ShapesUpdated,
            };
            OnHexLayoutChanged(args);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool TryUpdateShape(HexShapeId id)
        {
            var result = _shapes.GetShape(id);
            if (result is not null)
            {
                result.Update();
                return true;
            }
            return false;
        }

        /// <summary>
        /// Gets all shapes currently in the layout.
        /// </summary>
        /// <returns>
        /// A collection of each <see cref="HexShape"/> found, if any exist. Otherwise, an empty
        /// collection.
        /// </returns>
        public IReadOnlyList<IHexShape> GetAllShapes()
        {
            return _shapes.GetAllShapes();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool RemoveShape(HexShapeId id, bool triggerUpdate)
        {
            if (!TryGetShape(id, out IHexShape shape)) return false;
            _shapes.RemoveShape(shape.ShapeId);
            if (triggerUpdate)
            {
                HexLayoutChangedEventArgs args = new()
                {
                    ChangeType = ChangeType.ShapesUpdated,
                    ShapesRemoved = [id]
                };
                OnHexLayoutChanged(args);
            }
            return true;
        }
        #endregion shape methods

        //═════════════════╕
        // Get hexes/edges │
        //═════════════════╛
        #region get hex edges etc
        /// <summary>Gets the screen position (x/y) of the specified <see cref="HexCoordinates"/>.</summary>
        /// <param name="coordinates">The coordinates to find.</param>
        /// <returns>A <see cref="PointD"/> representing the precise centre of the supplied co-ordinates.</returns>
        public PointD GetHexLocation(IHexCoordinates hc) => HexGeometry.HexToPixel(hc, _topology);

        /// <summary>Snap x/y screen location to the nearest hex.</summary>
        /// <param name="location"></param>
        /// <returns>The x/y position of the centre point of the nearest hex.</returns>
        public PointD GetHexLocation(PointD location) => GetHexLocation(GetHexCoordinates(location));

        /// <summary>Get the coordinates associated with the given point in space.</summary>
        /// <param name="location">The coordinates to locate.</param>
        /// <returns>The <see cref="HexCoordinates"/> of the given location.</returns>
        public HexCoordinates GetHexCoordinates(PointD location)
        {
            return HexGeometry.PixelToHex(location, _topology).RoundCoordinates();
        }
       
        /// <summary>Get the actual (instantiated) hex occupying the given location in space.</summary>
        /// <param name="location">The coordinates to locate.</param>
        /// <returns>The <see cref="Hex"/> found at the specified location, if it exists. Otherwise, null.</returns>
        public Hex? GetHex(PointD location) => GetHex(GetHexCoordinates(location));

        /// <summary>Get the actual (instantiated) hex occupying the given location in space.</summary>
        /// <param name="hc">The coordinates to locate.</param>
        /// <returns>The <see cref="Hex"/> found at the specified location, if it exists. Otherwise, null.</returns>
        public Hex? GetHex(IHexCoordinates hc) => _storage.GetHex(hc);

        /// <summary>Checks existence of specified hex, returning if it does.</summary>
        /// <param name="hc">Hex to locate.</param>
        /// <param name="hex">(Out): The returned hex.</param>
        /// <returns>True if the specified hex exists in the layout; otherwise, false.</returns>
        /// <remarks>If not found, the returned hex will be of default settings (0/0/0).</remarks>
        public bool TryGetHex(IHexCoordinates hc, out Hex hex)
        {
            var result = GetHex(hc);
            var exists = result is not null;
            hex = exists ? result! : Hex.Default;
            return exists;
        }

        /// <summary>Checks existence of specified hex, returning if it does.</summary>
        /// <param name="location">X/Y position of hex to locate.</param>
        /// <param name="hex">(Out): The returned hex.</param>
        /// <returns>True if the specified hex exists in the layout; otherwise, false.</returns>
        /// <remarks>If not found, the returned hex will be of default settings (0/0/0).</remarks>
        public bool TryGetHex(PointD location, out Hex hex)
        {
            var result = GetHex(location);
            var exists = result is not null;
            hex = exists ? result! : Hex.Default;
            return exists;
        }

        /// <summary>Get the edges at the specified <see cref="HexCoordinates"/>, if a hex exists there.</summary>
        /// <param name="hc"></param>
        /// <param name="edges"></param>
        /// <returns></returns>
        public bool TryGetHexEdges(IHexCoordinates hc, out IReadOnlyList<HexEdge> edges)
        {
            var result = false;
            if (TryGetHex(hc, out var hex))
            {
                edges = GetEdges(hex);
                result = true;
            }
            else edges = [];
            return result;
        }

        /// <summary>Get the edges at the specified location, if a hex exists there.</summary>
        /// <param name="location"></param>
        /// <param name="edges"></param>
        /// <returns></returns>
        public bool TryGetHexEdges(PointD location, out IReadOnlyList<HexEdge> edges)
        {
            var result = false;
            if (TryGetHex(location, out var hex))
            {
                edges = GetEdges(hex);
                result = true;
            }
            else edges = [];
            return result;
        }

        /// <summary>Get the edges at the specified <see cref="HexCoordinates"/>.</summary>
        /// <param name="coordinates">The coordinates to locate.</param>
        /// <returns>
        /// A collection containing a copy of each <see cref="HexEdge"/> associated with the given
        /// coordinates, whether a hex exists there or not.
        /// </returns>
        public IReadOnlyList<HexEdge> GetHexEdges(IHexCoordinates hc) => GetEdges(new(hc));

        /// <summary>
        /// 
        /// </summary>
        /// <param name="point"></param>
        /// <returns></returns>
        public IReadOnlyList<HexEdge> GetHexEdges(PointD point) => GetEdges(new(GetHexCoordinates(point)));

        /// <summary>Gets the edge that is shared with two neighbouring coordinates.</summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns>
        /// The shared edge, if the specified coordinates are an immediate neighbour. Otherwise, 
        /// null.
        /// </returns>
        public HexEdge? GetSharedEdge(IHexCoordinates a, IHexCoordinates b)
        {
            var direction = b - a;
            if (!DirectionIndex.TryGetValue(direction, out var directionIndex)) return null;
            var corners = HexGeometry.GetHexVertices(GetHexLocation(a.Coordinates), HexSize, Variables);
            return HexGeometry.SnapHexEdge(corners[directionIndex], corners[(directionIndex + 1) % 6]);
        }

        /// <summary>Gets the nearest <see cref="Hex"/> or hexes on the layout to the coordinates specified.</summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public IReadOnlyList<Hex> GetNearestHexes(IHexCoordinates target)
        {
            return _operations.GetNearestHexes(target.Coordinates, Variables);
        }

        /// <summary>Gets the nearest <see cref="Hex"/> or hexes on the layout to the coordinates specified.</summary>
        /// <param name="location"></param>
        /// <returns></returns>
        public IReadOnlyList<Hex> GetNearestHexes(PointD location)
        {
            return GetNearestHexes(GetHexCoordinates(location));
        }

        /// <summary>
        /// Gets the nearest <see cref="Hex"/> on the layout in a straight line from the target to the anchor. (??)
        /// </summary>
        /// <param name="hex"></param>
        /// <returns></returns>
        public bool TryGetNearestHex(IHexCoordinates target, IHexCoordinates anchor, out Hex hex)
        {
            var result = false;
            hex = Hex.Default;
            var h = HexGeometry.GetNearestHex(target, anchor, this);
            if (h is not null) 
            {
                result = true;
                hex = h; 
            }
            return result;
        }

        //Prereq's: start and end exist on the grid, and are connected.
        //TODO: Default maxSteps to a sensible value based on the position of start within the layout
        public IReadOnlyList<Hex> GetPath(Hex start, Hex end, int maxSteps=100)
        {
            return _operations.GetPath(start, end, Variables, maxSteps);
        }

        ///// <summary>Get a bounding box that contains a given hex.</summary>
        ///// <param name="hex">The hex</param>
        ///// <returns>A <see cref="RectD"/> that contains the supplied hex.</returns>
        //public RectD GetHexBoundary(IHexCoordinates hex)
        //{
        //    var loc = GetHexLocation(hex);
        //    return new(loc.X - HexWidth / 2, loc.Y - HexHeight / 2, HexWidth, HexHeight);
        //}
        //
        ///// <summary>Get a bounding box that contains a hex at the specified location.</summary>
        ///// <param name="location">The coordinates to locate.</param>
        ///// <returns>A <see cref="RectD"/> that contains the supplied hex.</returns>
        //public RectD GetHexBoundary(PointD location)
        //{
        //    return GetHexBoundary(GetHexCoordinates(location));
        //}
        #endregion get hex edges etc

        //══════════════════════════════════════════╕
        // Bool methods (eg check existance of hex) │
        //══════════════════════════════════════════╛
        #region bool methods
        /// <summary>
        /// Check if a hex exists at the given position in space.
        /// </summary>
        /// <param name="x">The X-coordinate to locate.</param>
        /// <param name="y">The Y-coordinate to locate.</param>
        /// <returns>
        /// True if a concrete instance of <see cref="Hex"/> exists at that location. Otherwise, 
        /// false.
        /// </returns>
        public bool ContainsHex(PointD location)
        {
            return ContainsHex(GetHexCoordinates(location));
        }
        public bool ContainsHex(IHexCoordinates hc)
        {
            return _storage.ContainsHex(hc);
        }
        
        /// <summary>Check if a hex position is within the bounds of the layout.</summary>
        /// <param name="point"></param>
        /// <returns>
        /// True if a hex placed at the location would be entirely inside the layout boundary;
        /// otherwise, false.
        /// </returns>      
        //public bool WithinBounds(PointD point)
        //{
        //    var xMin = Boundary.Origin.X + (HexWidth  / 2);
        //    var yMin = Boundary.Origin.Y + (HexHeight / 2);
        //    var xMax = Boundary.End.X    - (HexWidth  / 2);
        //    var yMax = Boundary.End.Y    - (HexHeight / 2);
        //    return point.X >= xMin && point.X <= xMax && point.Y >= yMin && point.Y <= yMax;
        //}
        //public bool WithinBounds(IHexCoordinates coordinates)
        //{
        //    return WithinBounds(GetHexLocation(coordinates));
        //}

        #endregion bool methods
        #endregion public methods
    }
}
