using System;
using System.Collections.Generic;
using System.Text;

namespace HexLib.Core
{
    //TODO: this has become a god class. Fix by separating responsibilities.
    /// <summary>An abstract type representing an arrangement of hexes.</summary>
    /// <remarks>
    /// Every instance of <see cref="Hex"/> must be placed in a <c>HexLayout</c>.
    /// The layout's collection of <see cref="HexEdge"/>s are a set, so contain no duplicates.
    /// Beware automatically adding <see cref="HexShape"/>s to a layout as these are hashed by
    /// their <see cref="HexShapeId"/>s. This can result in a memory leak.
    /// </remarks>
    public abstract class HexLayout(HexLayoutConfig config)
    {
        // Fields & properties ====================================================================
        #region fields properties
        //-------
        // Misc |
        //-------
        #region misc fields
        /// <summary>
        /// Triggers when any change occurs in the layout, such as the size or style, or the
        /// actual hexes.
        /// </summary>
        public event EventHandler<HexLayoutChangedEventArgs>? HexLayoutChanged;

        /// <summary>
        /// Flag to force the layout boundary to snap to its size (in hexes), and vice-versa.
        /// </summary>
        /// <remarks>
        /// If enabled after instantiation, will snap the boundary to the layout size.
        /// </remarks>
        public virtual bool SnapBoundarySize
        {
            get => _snapBoundarySize;
            set
            {
                if (value == _snapBoundarySize) return;
                _snapBoundarySize = value;
                if (!value) return;
                _suppressUpdates = true;
                Boundary = new(Origin - HexSize, HexSize * Size + Variables.BXY); //TODO: test all this
                _suppressUpdates = false;
            }
        }
        private bool _snapBoundarySize = config.SnapBoundarySize;

        /// <summary>
        /// Flag to force all hexes placed on the layout to be inside its boundaries. Any not
        /// will be silently dropped.
        /// </summary>
        public virtual bool EnforceBoundary
        {
            get => _enforceBoundary;
            set
            {
                if (value == _enforceBoundary) return;
                _enforceBoundary = value;
                Redraw();
            }
        }
        private bool _enforceBoundary = config.EnforceBoundary;

        /// <summary>
        /// The orientation of the layout (flat/pointy top hexes)
        /// </summary>
        public Hex.Style HexStyle
        {
            get => _hexStyle;
            set
            {
                if (_hexStyle == value) return;
                var storeValue = _hexStyle;
                _hexStyle = value;
                Variables.Update(value);
                HexWidth = HexSize.X * Variables.HX;
                HexHeight = HexSize.Y * Variables.HY;
                HexLayoutChangedEventArgs args = new()
                {
                    ChangeType = HexLayout.ChangeType.PropertyUpdated,
                    PropertyType = typeof(Hex.Style),
                    OldValue = storeValue,
                    NewValue = value
                };
                if (value == Hex.Style.FlatTop)
                {
                    Rotate(1, null, false);
                }
                else
                {
                    Rotate(-1, null, false);
                }
                RedrawLayout(args);
            }
        }
        private Hex.Style _hexStyle = config.Style;

        /// <summary>
        /// A set of variables used in calculating the layout, dependent on the hex style
        /// </summary>
        public HexVariables Variables { get; } = config.Variables;

        /// <summary>Description of HexLayoutChanged event</summary>
        public enum ChangeType
        {
            None = 0,
            HexesAdded = 1,
            HexesRemoved = 2,
            HexesRemovedAll = 3,
            PropertyUpdated = 4,
            ShapesUpdated = 5,
        }

        private bool _suppressUpdates;
        #endregion misc fields

        //--------------------
        // Layout dimensions |
        //--------------------
        #region layout dimensions
        /// <summary>Base width and height of each hex in points.</summary>
        /// <remarks>
        /// Actual width/height depends on hex style. For these, call HexWidth and HexHeight.
        /// Altering this will update the boundary if <c>SnapBoundarySize</c> is enabled.
        /// </remarks>
        public PointD HexSize
        {
            get => _hexSize;
            set
            {   //Validation
                if (value == _hexSize
                 || value.X == 0
                 || value.Y == 0) { return; } //TODO: error handling?
                //Update self
                var storeValue = _hexSize;
                _hexSize = value;
                //Update others
                HexWidth = value.X * Variables.HX;
                HexHeight = value.Y * Variables.HY;
                if (SnapBoundarySize)
                {
                    _suppressUpdates = true;
                    Boundary = new(Boundary.Origin,
                               new((Layout.Size.X + Variables.BX) * value.X,
                                   (Layout.Size.Y + Variables.BY) * value.Y));
                    _suppressUpdates = false;
                }
                HexLayoutChangedEventArgs args = new()
                {
                    ChangeType = HexLayout.ChangeType.PropertyUpdated,
                    PropertyType = typeof(PointD),
                    PropertyName = nameof(HexSize),
                    OldValue = storeValue,
                    NewValue = value
                };
                RedrawLayout(args);
            }
        }
        private PointD _hexSize = config.HexSize;

        /// <summary>The actual width of the layout's hexes.</summary>
        public double HexWidth { get; private set; } = config.HexSize.X * config.Variables.HX;
        /// <summary>The actual height of the layout's hexes.</summary>
        public double HexHeight { get; private set; } = config.HexSize.Y * config.Variables.HY;

        /// <summary>Placement (x/y) and size (in hexes) of the layout.</summary>
        /// <remarks>
        /// Altering this will update the boundary if <c>SnapBoundarySize</c> is enabled.
        /// </remarks>
        public RectD Layout
        {
            get => _layout;
            set
            {   //Validation
                if (value == _layout
                 || value.Size.X < 1
                 || value.Size.Y < 1) return;
                //Update self
                var storeValue = _layout;
                _layout = value;
                if (_suppressUpdates) return;
                //Update others
                if (SnapBoundarySize)
                {
                    _suppressUpdates = true;
                    Boundary = new(Boundary.Origin,
                               new((value.Size.X + Variables.BX) * HexSize.X,
                                   (value.Size.Y + Variables.BY) * HexSize.Y));

                    _suppressUpdates = false;
                }
                HexLayoutChangedEventArgs args = new()
                {
                    ChangeType = HexLayout.ChangeType.PropertyUpdated,
                    PropertyType = typeof(PointD),
                    PropertyName = nameof(Layout),
                    OldValue = storeValue,
                    NewValue = value
                };
                RedrawLayout(args);
            }
        }
        private RectD _layout = config.Layout;

        /// <summary>Wrapper for <c>Layout.Size.</c></summary>
        public PointD Size
        {
            get => Layout.Size;
            set
            {
                if (Layout.Size == value) return;
                Layout = new(Origin, value);
            }
        }
        /// <summary>Wrapper for <c>Layout.Origin.</c></summary>
        public PointD Origin
        {
            get => Layout.Origin;
            set
            {
                if (Layout.Origin == value) return;
                Layout = new(value, Size);
            }
        }

        public HexCoordinates HexOrigin
        {
            get => _hexOrigin;
            set
            {

            }
        } //TODO
        private HexCoordinates _hexOrigin;

        /// <summary>Describes ....</summary>
        /// <remarks>
        /// Altering this will update the layout origin & size if <c>SnapBoundarySize</c> is 
        /// enabled.
        /// </remarks>
        public RectD Boundary
        {
            get => _boundary;
            set
            {   //Validation
                if (value == _boundary) return;
                //Update self
                var storeValue = _boundary;
                _boundary = value;
                if (_suppressUpdates) return;
                //Update others
                if (SnapBoundarySize)
                {
                    _suppressUpdates = true;
                    Size = value.Size / HexSize - 1;
                    _suppressUpdates = false;
                }
                HexLayoutChangedEventArgs args = new()
                {
                    ChangeType = HexLayout.ChangeType.PropertyUpdated,
                    PropertyType = typeof(RectD),
                    PropertyName = nameof(Boundary),
                    OldValue = storeValue,
                    NewValue = value
                };
                RedrawLayout(args);
            }
        }
        private RectD _boundary = config.Boundary;

        /// <summary>Wrapper for <c>Boundary.Size.</c></summary>
        public PointD BoundarySize
        {
            get => Boundary.Size;
            set
            {
                if (Boundary.Size == value) return;
                Boundary = new(BoundaryOrigin, value);
            }
        }
        /// <summary>Wrapper for <c>Boundary.Origin.</c></summary>
        public PointD BoundaryOrigin
        {
            get => Boundary.Origin;
            set
            {
                if (Boundary.Origin == value) return;
                Boundary = new(value, BoundarySize);
            }
        }

        #endregion layout dimensions

        //--------------
        // Collections |
        //--------------
        #region collections
        /// <summary>All hexes placed on the layout.</summary>
        public IReadOnlyDictionary<HexCoordinates, Hex> Hexes => _hexes;
        private readonly Dictionary<HexCoordinates, Hex> _hexes = [];

        /// <summary>The edges for each hex in the layout.</summary>
        public IReadOnlySet<HexEdge> Edges => _edges;
        private readonly HashSet<HexEdge> _edges = [];

        private readonly Dictionary<HexShapeId, IHexShape> _shapes = [];

        /// <summary>Maps a hex's immediate neighbours to an index.</summary>
        /// <remarks>Indices start from the top-right edge and increase clockwise.</remarks>
        public IReadOnlyDictionary<HexCoordinates, int> DirectionIndex => Variables.DirectionIndex;

        #endregion collections
        #endregion fields properties

        // Private & protected methods ============================================================
        #region private methods

        //-----------------
        // Update methods |
        //-----------------
        #region update methods
        /// <summary>
        /// Clears the current collection of hexes and their associated edges.
        /// </summary>
        /// <param name="triggerUpdate">Flag to trigger <c>HexLayoutChanged</c> event.</param>
        protected void ClearLayout(bool triggerUpdate=true)
        {
            ClearHexes();
            ClearEdges();
            if (!triggerUpdate) return;
            HexLayoutChangedEventArgs args = new()
            {
                ChangeType = HexLayout.ChangeType.HexesRemovedAll
            };
            OnHexLayoutChanged(args);
        }

        /// <summary>
        /// Clears the current collection of hexes.
        /// </summary>
        /// <remarks>Does not trigger <c>HexLayoutChanged</c> event.</remarks>
        protected void ClearHexes()
        {
            _hexes.Clear();
        }

        /// <summary>
        /// Clears the current collection of hex edges.
        /// </summary>
        /// <remarks>Does not trigger <c>HexLayoutChanged</c> event.</remarks>
        protected void ClearEdges()
        {
            _edges.Clear();
        }

        /// <summary>
        /// Redraws the current collection of hexes & their edges.
        /// </summary>
        /// <param name="args">The event argument to pass.</param>
        /// <remarks>Triggers <c>HexLayoutChanged</c> event.</remarks>
        protected virtual void RedrawLayout(HexLayoutChangedEventArgs args)
        {            
            RedrawHexes();
            RedrawEdges();
            UpdateShapes(false);
            OnHexLayoutChanged(args);
        }

        /// <summary>
        /// Clears the current hexes and recreates them based on the current style & boundary.
        /// </summary>
        /// <remarks>
        /// Does not trigger <c>HexLayoutChanged</c> event. Does not alter the current edges.
        /// </remarks>
        protected virtual void RedrawHexes()
        {
            List<Hex> storeHexes = [.. _hexes.Values];
            ClearHexes();
            foreach (var hex in storeHexes)
            {
                TryAddHex(hex, true);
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
            foreach (var kvp in _hexes)
            {
                AddHexEdge(kvp.Value, false);
            }
        }

        /// <summary>
        /// Triggers <c>HexLayoutChanged</c> event.
        /// </summary>
        /// <param name="args">The event's arguments.</param>
        /// <remarks>
        /// Will pass an empty instance of <see cref="HexLayoutChangedEventArgs"/> if none are
        /// supplied.
        /// </remarks>
        protected virtual void OnHexLayoutChanged(HexLayoutChangedEventArgs? args = null)
        {
            HexLayoutChanged?.Invoke(this, args ??= HexLayoutChangedEventArgs.EmptyArgs);
        }
        #endregion update methods

        //--------------
        // Get methods |
        //--------------
        #region get methods

        /// <summary>
        /// Gets the hex at the specified <see cref="HexCoordinates"/>.
        /// </summary>
        /// <param name="coordinates">The coordinates of the hex to find.</param>
        /// <returns>
        /// A copy of the requested <see cref="Hex"/>, if it exists in the layout. Otherwise, null.
        /// </returns>
        protected Hex? GetHex(IHexCoordinates hc)
        {
            if (_hexes.TryGetValue(hc.Coordinates, out var hex))
            {
                return hex;
            }
            return null;
        }

        /// <summary>
        /// Get the edges at the specified <see cref="IHexCoordinates"/>.
        /// </summary>
        /// <param name="coordinates">The coordinates to locate.</param>
        /// <returns>
        /// True if the hex exists in the layout, otherwise false. Out: A collection containing a 
        /// copy of each <see cref="HexEdge"/> associated with the given coordinates, whether a hex
        /// exists there or not.
        /// </returns>
        protected bool GetEdges(IHexCoordinates coordinates, out List<HexEdge> results)
        {
            List<HexEdge> edges = [];
            var centre = GetHexLocation(coordinates);
            var corners = Hex.GetCorners(centre, HexSize, Variables);
            for (int i = 0; i < 6; i++)
            {//TODO: can this be made more efficient?
                int j = i < 5 ? i + 1 : 0;
                edges.Add(GetSnappedEdge(new(corners[i].X, corners[i].Y), 
                                         new(corners[j].X, corners[j].Y)));
            }
            results = edges;
            return ContainsHex(coordinates);
        }

        protected bool GetEdges(PointD point, out List<HexEdge> results)
        {
            var res = GetEdges(GetHexCoordinates(point), out results);
            return res;
        }
        #endregion get methods

        //-------------------
        // Add/remove hexes |
        //-------------------
        #region add remove hexes
        /// <summary>
        /// Attempts to place a <see cref="Hex"/> on the layout, and adds its edges.
        /// </summary>
        /// <param name="hex">The hex to place.</param>
        /// <param name="triggerUpdate">Flag to trigger <c>HexLayoutChanged</c> event.</param>
        protected virtual void AddHexToLayout(Hex hex, bool triggerUpdate, bool checkBoundary=false)
        {
            TryAddHex(hex, checkBoundary);
            AddHexEdge(hex, false);
            if (!triggerUpdate) return;
            HexLayoutChangedEventArgs args = new()
            {
                ChangeType = HexLayout.ChangeType.HexesAdded,
                HexesAdded = [hex]
            };
            OnHexLayoutChanged(args);
        }

        private void TryAddHex(Hex hex, bool checkBoundary)
        {
            if (EnforceBoundary && checkBoundary && !WithinBounds(hex))
            {
                return;
            }
            _hexes.TryAdd(hex.Coordinates, hex);
        }

        /// <summary>
        /// Removes a hex from the layout, including its edges.
        /// </summary>
        /// <param name="coordinates">The coordinates of the hex.</param>
        /// <param name="triggerUpdate">Flag to trigger <c>HexLayoutChanged</c> event./param>
        /// <returns>The hex that was removed, if it existed. Otherwise, null.</returns>
        protected virtual Hex? RemoveHexFromLayout(IHexCoordinates hex, bool triggerUpdate)
        {
            if (!_hexes.TryGetValue(hex.Coordinates, out var h)) return null;
            RemoveEdges(h);
            _hexes.Remove(h.Coordinates);
            if (!triggerUpdate) return h;
            HexLayoutChangedEventArgs args = new()
            {
                ChangeType = HexLayout.ChangeType.HexesRemoved,
                HexesRemoved = [h]
            };
            OnHexLayoutChanged(args);
            return h;
        }

        /// <summary>
        /// Removes all the edges for the associated hex, except those that are bordering another 
        /// hex.
        /// </summary>
        /// <param name="hex">The hex whose edges to remove.</param>
        protected virtual void RemoveEdges(Hex hex)
        {
            var neighbours = hex.GetNeighbours(this);
            foreach (var neighbour in neighbours)
            {
                if (ContainsHex(neighbour)) continue;
                var edge = hex.GetEdge(neighbour, this);
                if (edge is null) continue;
                _edges.Remove((HexEdge)edge);
            }
        }

        /// <summary>
        /// Adds the edges of the specified <see cref="Hex"/> to the layout's collection, if it
        /// exists.
        /// </summary>
        /// <param name="hex">The hex whose sides to add.</param>
        /// <param name="triggerUpdate">Flag to trigger <c>HexLayoutChanged</c> event.</param>
        /// <returns>
        /// True if the target hex exists, and the edges were added; otherwise, false.
        /// </returns>
        protected virtual bool AddHexEdge(IHexCoordinates hex, bool triggerUpdate)
        {
            var edges = GetActualHexEdges(hex.Coordinates);
            if (edges.Count == 0) return false;
            foreach (var edge in edges)
            {
                _edges.Add(edge);
            }
            if (triggerUpdate) OnHexLayoutChanged();
            return true;
        }
        #endregion add remove hexes

        /// <summary>
        /// Snaps a double value to a uniform location.
        /// </summary>
        /// <param name="value">The value to snap.</param>
        /// <param name="grid">Grid size to snap to.</param>
        /// <returns>The snapped double.</returns>
        protected static double Snap(double value, double grid = 0.5)
        {
            return Math.Round(value / grid) * grid;
        }
        #endregion private methods

        // Public methods =========================================================================
        #region public methods

        //-------------
        // Operations |
        //-------------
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
            var storeHexes = new List<Hex>(_hexes.Values);
            ClearLayout(false);
            foreach (var hex in storeHexes)
            {
                var rotated = hex.Rotate(rotations, centre);
                _hexes.Add(rotated.Coordinates, new(rotated));
            }
            if (update) Redraw();
        }
        #endregion operations

        //------------------------------------
        // Shape methods (add/remove/update) |
        //------------------------------------
        #region shape methods

        /// <summary>
        /// Add a <see cref="HexShape"/> to the layout.
        /// </summary>
        /// <param name="shape">The shape to add.</param>
        /// <returns>
        /// True if a shape of the same id already exists, and was overwritten. Otherwise, false.
        /// </returns>
        public bool AddShape(IHexShape shape)
        {
            bool exists = false;
            if (_shapes.TryGetValue(shape.ShapeId, out var _))
            {
                _shapes.Remove(shape.ShapeId);
                exists = true;
            }
            shape.Update();
            _shapes.Add(shape.ShapeId, shape);
            HexLayoutChangedEventArgs args = new()
            {
                ChangeType = ChangeType.ShapesUpdated,
                ShapesAdded = [shape.ShapeId]
            };
            OnHexLayoutChanged(args);
            return exists;
        }
        /// <summary>
        /// Get the specified <see cref="HexShape"/>.
        /// </summary>
        /// <param name="id">The <see cref="HexShapeId"/> of the shape to find.</param>
        /// <returns>An instance of <see cref="IHexShape"/> if it is found; otherwise, null.</returns>
        public IHexShape? GetShape(HexShapeId id)
        {
            if (_shapes.TryGetValue(id, out var shape))
            {
                return shape;
            }
            return null;
        }
        /// <summary>
        /// Updates each <see cref="HexShape"/> in the layout according to the <c>HexLayout</c>'s
        /// current properties.
        /// </summary>
        public void UpdateShapes(bool update=true)
        {
            foreach (var shape in _shapes.Values)
            {
                shape.Update();
            }
            if (!update) return;
            HexLayoutChangedEventArgs args = new()
            {
                ChangeType = ChangeType.ShapesUpdated,
            };
            OnHexLayoutChanged(args);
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
            return [.. _shapes.Values];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool RemoveShape(HexShapeId id)
        {
            var res = _shapes.Remove(id);
            if (res)
            {
                HexLayoutChangedEventArgs args = new()
                {
                    ChangeType = ChangeType.ShapesUpdated,
                    ShapesRemoved = [id]
                };
                OnHexLayoutChanged(args);
            }
            return res;
        }
        #endregion shape methods

        //----------------------------------------
        // Pixel-to-hex and hex-to-pixel methods |
        //----------------------------------------
        #region pixel hex methods

        /// <summary>
        /// Gets the screen position (x/y) of the specified <see cref="HexCoordinates"/> (i.e., Hex
        /// -to-pixel).
        /// </summary>
        /// <param name="coordinates">The coordinates to find.</param>
        /// <returns>
        /// A <see cref="PointD"/> representing the precise centre of the supplied co-ordinates.
        /// </returns>
        public PointD GetHexLocation(IHexCoordinates coordinates)
        {
            double x = HexSize.X * (Variables.F0 * coordinates.Q + Variables.F1 * coordinates.R);
            double y = HexSize.Y * (Variables.F2 * coordinates.Q + Variables.F3 * coordinates.R);
            return new(x + Layout.Origin.X, y + Layout.Origin.Y);
        }

        /// <summary>
        /// Get the coordinates associated with the given point in space ("Pixel to hex", returning
        /// full coordinates).
        /// </summary>
        /// <param name="location">The coordinates to locate.</param>
        /// <returns>The <see cref="HexCoordinates"/> of the given location.</returns>
        public HexCoordinates GetHexCoordinates(PointD location)
        {
            return GetPartialHex(location).RoundCoordinates();
        }

        /// <summary>Snap x/y screen location to the nearest hex.</summary>
        /// <param name="location"></param>
        /// <returns>The x/y position of the centre point of the nearest hex.</returns>
        public PointD SnapToHex(PointD location)
        {
            return GetHexLocation(GetHexCoordinates(location));
        }

        /// <summary>
        /// Get a notional (partial, or "fractional") hex occupying the supplied location in 
        /// space (i.e., Pixel-to-hex).
        /// </summary>
        /// <param name="point">The coordinates to locate.</param>
        /// <returns>A <see cref="PartialHex"/> associated with the given location.</returns>
        public PartialHex GetPartialHex(PointD point)
        {
            var px = (point.X - Layout.Origin.X) / HexSize.X;
            var py = (point.Y - Layout.Origin.Y) / HexSize.Y;
            double q = (Variables.B0 * px) + (Variables.B1 * py);
            double r = (Variables.B2 * px) + (Variables.B3 * py);
            return new(q, r, -q - r);
        }
        #endregion pixel hex methods

        //------------------
        // Get hexes/edges |
        //------------------
        #region get hex edges etc
        /// <summary>Get the concrete hex occupying the given location in space.</summary>
        /// <param name="location">The coordinates to locate.</param>
        /// <returns>
        /// The <see cref="Hex"/> found at the supplied location, if one exists. Otherwise, null.
        /// </returns>
        public Hex? GetActualHex(PointD location)
        {
            return GetHex(GetPartialHex(location).RoundCoordinates());
        }
        public Hex? GetActualHex(IHexCoordinates hc)
        {
            return GetHex(hc);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="hc"></param>
        /// <param name="hex"></param>
        /// <returns></returns>
        public bool TryGetHex(IHexCoordinates hc, out Hex hex)
        {
            var result = GetActualHex(hc);
            var exists = result is not null;
            hex = exists ? result! : Hex.Default;
            return exists;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="location"></param>
        /// <param name="hex"></param>
        /// <returns></returns>
        public bool TryGetHex(PointD location, out Hex hex)
        {
            var result = GetActualHex(GetPartialHex(location).RoundCoordinates());
            var exists = result is not null;
            hex = exists ? result! : Hex.Default;
            return exists;
        }

        /// <summary>
        /// Get the edges at the specified <see cref="HexCoordinates"/>.
        /// </summary>
        /// <param name="coordinates">The coordinates to locate.</param>
        /// <returns>
        /// A collection containing a copy of the <see cref="HexEdge"/>s associated with the given
        /// coordinates, if a hex exists there. Otherwise, returns an empty list.
        /// </returns>
        public IReadOnlyList<HexEdge> GetActualHexEdges(IHexCoordinates hc)
        {
            if (GetEdges(hc, out var results))
            {
                return results;
            }
            return [];
        }
        public IReadOnlyList<HexEdge> GetActualHexEdges(PointD location)
        {
            return GetActualHexEdges(GetHexCoordinates(location));
        }

        /// <summary>
        /// Get the edges at the specified <see cref="HexCoordinates"/>.
        /// </summary>
        /// <param name="coordinates">The coordinates to locate.</param>
        /// <returns>
        /// A collection containing a copy of each <see cref="HexEdge"/> associated with the given
        /// coordinates, whether a hex exists there or not.
        /// </returns>
        public IReadOnlyList<HexEdge> GetHexEdges(IHexCoordinates coordinates)
        {
            GetEdges(coordinates, out var results); return results;
        }

        public IReadOnlyList<HexEdge> GetHexEdges(PointD point)
        {
            GetEdges(point, out var results); return results;
        }

        /// <summary>Gets an edge of the specified parameters, snapped to the grid.</summary>
        /// <param name="a">Location start</param>
        /// <param name="b">Location end</param>
        /// <returns>A new instance of <see cref="HexEdge"/>.</returns>
        public static HexEdge GetSnappedEdge(PointD a, PointD b)
        {
            var snapA = new PointD(Snap(a.X), Snap(a.Y));
            var snapB = new PointD(Snap(b.X), Snap(b.Y));
            return new(snapA, snapB);
        }

        /// <summary>
        /// Gets the nearest <see cref="Hex"/> or hexes on the layout to the coordinates specified.
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public IReadOnlyList<Hex> GetNearestHexes(IHexCoordinates target)
        {
            if (TryGetHex(target, out var h)) return [h];
            if (Hexes.Count == 0) return [];
            if (Hexes.Count == 1) return [Hexes.First().Value];
            List<List<HexCoordinates>> rings = [[target.Coordinates]];
            HashSet<HexCoordinates> visited = [target.Coordinates];
            int radius = 0;
            List<Hex> results = [];
            while (results.Count <= 0)
            {
                rings.Add([]);
                foreach (var coords in rings[radius])
                {
                    foreach (var direction in DirectionIndex.Keys)
                    {
                        var neighbour = coords + direction;
                        if (visited.Contains(neighbour)) continue;
                        if (TryGetHex(neighbour, out var hex))
                        {
                            results.Add(hex);
                        }
                        rings[radius + 1].Add(neighbour);
                        visited.Add(neighbour);
                    }
                }
                radius++;
            }
            return results;
        }

        //Prereq's: start and end exist on the grid, and are connected.
        //TODO: Default maxSteps to a sensible value based on the position of start within the layout
        public IReadOnlyList<Hex> GetPath(Hex start, Hex end, int maxSteps=100)
        {
            if (start == end) return [end];
            if (start.IsNeighbour(end)) return [start, end];

            //Get a 2d collection of all hexes that can be reached from start in maxSteps
            List<List<Hex>> rings = [[start]];
            HashSet<HexCoordinates> visited = [start.Coordinates];
            for(int i = 0; i < maxSteps; i++)
            {
                rings.Add([]);
                foreach (var coords in rings[i])
                {
                    foreach (var direction in DirectionIndex.Keys)
                    {
                        var neighbour = coords + direction;
                        if (visited.Contains(neighbour)) continue;
                        if (TryGetHex(neighbour, out var hex))
                        {
                            rings[i + 1].Add(hex);
                        }
                        visited.Add(neighbour);
                    }
                }
            }

            //Navigate through the collection to find the shortest path
            int j = 1;
            int storeJ = 0;
            List<Hex> journey = [start];
            visited = [start.Coordinates];
            while (j > 0)
            {
                if (j == storeJ || j > rings.Count) journey.Remove(journey[--j]);
                storeJ = j;
                var ring = rings[j];
                foreach (var hex in ring)
                {
                    if (!journey[j-1].IsNeighbour(hex)
                         || visited.Contains(hex.Coordinates)) continue;

                    journey.Add(hex);

                    if (hex == end) return journey;

                    visited.Add(hex.Coordinates);
                    j++;
                    break;
                }
            }
            return journey;
        }

        /// <summary>
        /// Gets the nearest <see cref="Hex"/> or hexes on the layout to the coordinates specified.
        /// </summary>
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
            if (TryGetHex(target, out var hx1))
            {
                result = true;
                hex = hx1;
            }
            var line = new HexLine(this)
            {
                StartLocation = GetHexLocation(target),
                EndLocation = GetHexLocation(anchor)
            };
            line.Update();
            foreach(var coords in line.Hexes)
            {
                if (TryGetHex(coords, out var hx2))
                {
                    hex = hx2;
                    break;
                }
            }
            return result;
        }

        /// <summary>Get a bounding box that contains a given hex.</summary>
        /// <param name="hex">The hex</param>
        /// <returns>A <see cref="RectD"/> that contains the supplied hex.</returns>
        public RectD GetHexBoundary(IHexCoordinates hex)
        {
            var loc = GetHexLocation(hex);
            return new(loc.X - HexWidth / 2, loc.Y - HexHeight / 2, HexWidth, HexHeight);
        }

        /// <summary>Get a bounding box that contains a hex at the specified location.</summary>
        /// <param name="location">The coordinates to locate.</param>
        /// <returns>A <see cref="RectD"/> that contains the supplied hex.</returns>
        public RectD GetHexBoundary(PointD location)
        {
            return GetHexBoundary(GetHexCoordinates(location));
        }
        #endregion get hex edges etc

        //-------------------------------------------
        // Bool methods (eg check existance of hex) |
        //-------------------------------------------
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
        public bool ContainsHex(IHexCoordinates coordinates)
        {
            return Hexes.ContainsKey(coordinates.Coordinates);
        }
        
        /// <summary>Check if a hex position is within the bounds of the layout.</summary>
        /// <param name="point"></param>
        /// <returns>
        /// True if a hex placed at the location would be entirely inside the layout boundary;
        /// otherwise, false.
        /// </returns>      
        public bool WithinBounds(PointD point)
        {
            var xMin = Boundary.Origin.X + (HexWidth  / 2);
            var yMin = Boundary.Origin.Y + (HexHeight / 2);
            var xMax = Boundary.End.X    - (HexWidth  / 2);
            var yMax = Boundary.End.Y    - (HexHeight / 2);
            return point.X >= xMin && point.X <= xMax && point.Y >= yMin && point.Y <= yMax;
        }
        public bool WithinBounds(IHexCoordinates coordinates)
        {
            return WithinBounds(GetHexLocation(coordinates));
        }

        #endregion bool methods
        #endregion public methods
    }
}
