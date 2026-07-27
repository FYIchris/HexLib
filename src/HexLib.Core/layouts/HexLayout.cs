using System;
using System.Collections.Generic;
using System.Text;

namespace HexLib.Core
{
    /// <summary>
    /// An abstract type representing an arrangement of hexes. Derived by <see cref="HexGrid"/>.
    /// </summary>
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
                BoundaryOrigin = LayoutOrigin - HexSize;
                BoundarySize = HexSize * LayoutSize + Variables.BXY; //TODO: test all this, may be wrong
                BoundaryEnd = BoundaryOrigin + BoundarySize;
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
                RedrawLayout(args);
            }
        }
        private Hex.Style _hexStyle = config.Style;

        /// <summary>
        /// A set of variables used in calculating the layout, dependent on the hex style
        /// </summary>
        public HexVariables Variables { get; } = config.Variables;

        /// <summary>
        /// Description of HexLayoutChanged event
        /// </summary>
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
        /// <summary>
        /// Base width and height of each hex in points.
        /// </summary>
        /// <remarks>
        /// Actual width/height depends on hex style. For these, call HexWidth and HexHeight.
        /// </remarks>
        public HexPoint HexSize
        {
            get => _hexSize;
            set
            {
                if (value == _hexSize
                 || value.X == 0
                 || value.Y == 0) { return; } //TODO: error handling

                var storeValue = _hexSize;
                _hexSize = value;

                HexWidth = value.X * Variables.HX;
                HexHeight = value.Y * Variables.HY;

                if (_suppressUpdates) return;
                if (SnapBoundarySize)
                {
                    _suppressUpdates = true;
                    BoundarySize = new((LayoutSize.X + Variables.BX) * value.X,
                                       (LayoutSize.Y + Variables.BY) * value.Y);
                    _suppressUpdates = false;
                }

                HexLayoutChangedEventArgs args = new()
                {
                    ChangeType = HexLayout.ChangeType.PropertyUpdated,
                    PropertyType = typeof(HexPoint),
                    PropertyName = nameof(HexSize),
                    OldValue = storeValue,
                    NewValue = value
                };
                RedrawLayout(args);
            }
        }
        private HexPoint _hexSize = config.HexSize;

        public double HexWidth { get; private set; } = config.HexSize.X * config.Variables.HX;
        public double HexHeight { get; private set; } = config.HexSize.Y * config.Variables.HY;

        //TODO: Replace these next two with a bespoke HexRectangle class (or similar).
        /// <summary>
        /// Width and height of the layout, in hexes.
        /// </summary>
        public HexPoint LayoutSize
        {
            get => _layoutSize;
            set
            {
                if (value == _layoutSize
                 || value.X < 1
                 || value.Y < 1) return;

                var storeValue = _layoutSize;
                _layoutSize = value;

                if (_suppressUpdates) return;
                if (SnapBoundarySize)
                {
                    _suppressUpdates = true;
                    BoundarySize = new((value.X + Variables.BX) * HexSize.X,
                                       (value.Y + Variables.BY) * HexSize.Y);
                    _suppressUpdates = false;
                }

                HexLayoutChangedEventArgs args = new()
                {
                    ChangeType = HexLayout.ChangeType.PropertyUpdated,
                    PropertyType = typeof(HexPoint),
                    PropertyName = nameof(LayoutSize),
                    OldValue = storeValue,
                    NewValue = value
                };
                RedrawLayout(args);
            }
        }
        private HexPoint _layoutSize = config.LayoutSize;

        /// <summary>
        /// Anchor point for the entire layout
        /// </summary>
        public HexPoint LayoutOrigin
        {
            get => _layoutOrigin;
            set
            {
                if (value == _layoutOrigin) return;
                var storeValue = _layoutOrigin;
                _layoutOrigin = value;
                HexLayoutChangedEventArgs args = new()
                {
                    ChangeType = HexLayout.ChangeType.PropertyUpdated,
                    PropertyType = typeof(HexPoint),
                    PropertyName = nameof(LayoutOrigin),
                    OldValue = storeValue,
                    NewValue = value
                };
                RedrawLayout(args);
            }
        }
        private HexPoint _layoutOrigin = config.Origin;

        public HexCoordinates HexOrigin
        {
            get => _hexOrigin;
            set
            {

            }
        } //TODO
        private HexCoordinates _hexOrigin;

        //TODO: Replace these next two with a bespoke HexRectangle class (or similar).
        /// <summary>
        /// X/Y start location of layout boundary (screen dimensions)
        /// </summary>
        /// <remarks>Changing this value will translate the entire boundary.</remarks>
        public HexPoint BoundaryOrigin
        {
            get => _boundaryOrigin;
            set
            {
                if (value == _boundaryOrigin) return;
                var storeValue = _boundaryOrigin;
                _boundaryOrigin = value;
                if (_suppressUpdates) return;
                BoundaryEnd = value + BoundarySize;
                HexLayoutChangedEventArgs args = new()
                {
                    ChangeType = HexLayout.ChangeType.PropertyUpdated,
                    PropertyType = typeof(HexPoint),
                    PropertyName = nameof(BoundaryOrigin),
                    OldValue = storeValue,
                    NewValue = value
                };
                RedrawLayout(args);
            }
        }
        private HexPoint _boundaryOrigin = config.BoundaryOrigin;

        /// <summary>
        /// X/Y dimensions of the layout boundary.
        /// </summary>
        /// <remarks>
        /// Changing this value will cause the boundary to grow or shrink, anchored at the origin.
        /// </remarks>
        public HexPoint BoundarySize
        {
            get => _boundarySize;
            set
            {   //Basic validation
                if (value == _boundarySize
                 || value.X < 1
                 || value.Y < 1) return;
                if (value.X < HexSize.X) value = new(HexSize.X, value.Y);
                if (value.Y < HexSize.Y) value = new(value.X, HexSize.Y);
                //Update self
                var storeValue = _boundarySize;
                _boundarySize = value;
                if (_suppressUpdates) return;
                //Update others
                BoundaryEnd = BoundaryOrigin + value;
                if (SnapBoundarySize)
                {
                    _suppressUpdates = true;
                    LayoutSize = value / HexSize;
                    _suppressUpdates = false;
                }
                //Trigger event & finalise changes
                HexLayoutChangedEventArgs args = new()
                {
                    ChangeType = HexLayout.ChangeType.PropertyUpdated,
                    PropertyType = typeof(HexPoint),
                    PropertyName = nameof(BoundarySize),
                    OldValue = storeValue,
                    NewValue = value
                };
                RedrawLayout(args);
            }
        }
        private HexPoint _boundarySize = config.BoundarySize;

        /// <summary>
        /// X/Y end location of layout boundary (screen dimensions).
        /// </summary>
        public HexPoint BoundaryEnd { get; private set; } = config.BoundaryOrigin
                                                          + config.BoundarySize;
        #endregion layout dimensions

        //--------------
        // Collections |
        //--------------
        #region collections
        /// <summary>
        /// All hexes placed on the layout
        /// </summary>
        public IReadOnlyDictionary<HexCoordinates, Hex> Hexes => _hexes;
        private readonly Dictionary<HexCoordinates, Hex> _hexes = [];

        /// <summary>
        /// The edges for each hex in the layout.
        /// </summary>
        public IReadOnlySet<HexEdge> Edges => _edges;
        private readonly HashSet<HexEdge> _edges = [];

        private readonly Dictionary<HexShapeId, IHexShape> _shapes = [];

        /// <summary>
        /// Maps a hex's immediate neighbours to an index.
        /// </summary>
        /// <remarks>
        /// Indices start from the top-right edge and increase clockwise.
        /// </remarks>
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
        protected void ClearLayout(bool triggerUpdate = true)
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
        protected Hex? GetHex(IHexCoordinates c)
        {
            if (_hexes.TryGetValue(c.Coordinates, out var hex))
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
                edges.Add(GetSnappedEdge(corners[i].X, corners[i].Y, corners[j].X, corners[j].Y));
            }
            results = edges;
            return ContainsHex(coordinates);
        }

        /// <summary>
        /// Gets an edge of the specified parameters, snapped to the grid.
        /// </summary>
        /// <param name="xa">Location start (x)</param>
        /// <param name="ya">Location start (y)</param>
        /// <param name="xb">Location end (x)</param>
        /// <param name="yb">Location end (y)</param>
        /// <returns>
        /// A new instance of <see cref="HexEdge"/>.
        /// </returns>
        public static HexEdge GetSnappedEdge(double xa, double ya, double xb, double yb)
        {
            return new(new(Snap(xa), Snap(ya)), new(Snap(xb), Snap(yb)));
        }
        /// <summary>
        /// Gets an edge of the specified parameters, snapped to the grid.
        /// </summary>
        /// <param name="a">Location start</param>
        /// <param name="b">Location end</param>
        /// <returns>
        /// A new instance of <see cref="HexEdge"/>.
        /// </returns>
        public static HexEdge GetSnappedEdge(HexPoint a, HexPoint b)
        {
            var snapA = new HexPoint(Snap(a.X), Snap(a.Y));
            var snapB = new HexPoint(Snap(b.X), Snap(b.Y));
            return new(snapA, snapB);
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
        protected virtual void AddHexToLayout(Hex hex, bool triggerUpdate, bool checkBoundary = false)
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

        //-----------------
        // Update methods |
        //-----------------
        #region update methods
        /// <summary>
        /// Recreates each <see cref="Hex"/> in the layout, and its edges.
        /// </summary>
        public virtual void Redraw()
        {
            RedrawLayout(HexLayoutChangedEventArgs.EmptyArgs);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="rect"></param>
        public virtual void RedrawBoundary(HexPoint origin, HexPoint size)
        {
            //TODO: Eventing system needs overhaul. Currently multiple changes only send 1 event notif.
            //Quick fix: Replace related fields with a single wrapper class.
            _suppressUpdates = true;
            BoundarySize = size;
            _suppressUpdates = false;
            BoundaryOrigin = origin;
            //HexLayoutChangedEventArgs args = new()
            //{
            //    ChangeType = HexLayout.ChangeType.PropertyUpdated,
            //    PropertyType = typeof(HexPoint),
            //    PropertyName = nameof(BoundarySize),
            //};
            //OnHexLayoutChanged();
        }
        #endregion update methods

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
            shape.Update(this);
            _shapes.Add(shape.ShapeId, shape);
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
        public void UpdateShapes()
        {
            foreach (var shape in _shapes.Values)
            {
                shape.Update(this);
            }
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
        /// A <see cref="HexPoint"/> representing the precise centre of the supplied co-ordinates.
        /// </returns>
        public HexPoint GetHexLocation(IHexCoordinates coordinates)
        {
            double x = HexSize.X * (Variables.F0 * coordinates.Q + Variables.F1 * coordinates.R);
            double y = HexSize.Y * (Variables.F2 * coordinates.Q + Variables.F3 * coordinates.R);
            return new(x + LayoutOrigin.X, y + LayoutOrigin.Y);
        }

        /// <summary>
        /// Get a notional (partial, or "fractional") hex occupying the supplied location in 
        /// space (i.e., Pixel-to-hex).
        /// </summary>
        /// <param name="x">The X-coordinate to locate.</param>
        /// <param name="y">The Y-coordinate to locate.</param>
        /// <returns>A <see cref="PartialHex"/> associated with the given location.</returns>        
        public PartialHex GetPartialHex(double x, double y)
        {
            var px = (x - LayoutOrigin.X) / HexSize.X;
            var py = (y - LayoutOrigin.Y) / HexSize.Y;
            double q = (Variables.B0 * px) + (Variables.B1 * py);
            double r = (Variables.B2 * px) + (Variables.B3 * py);
            return new(q, r, -q - r);
        }
        public PartialHex GetPartialHex(HexPoint point)
        {
            return GetPartialHex(point.X, point.Y);
        }
        #endregion pixel hex methods

        //----------------------------
        // Get hex/coordinates/edges |
        //----------------------------
        #region get hex edges etc
        /// <summary>
        /// Get the concrete hex occupying the given location in space.
        /// </summary>
        /// <param name="x">The X-coordinate to locate.</param>
        /// <param name="y">The Y-coordinate to locate.</param>
        /// <returns>
        /// The <see cref="Hex"/> found at the supplied location, if one exists. Otherwise, null.
        /// </returns>
        public Hex? GetActualHex(double x, double y)
        {
            return GetActualHex(new HexPoint(x, y));
        }
        public Hex? GetActualHex((double, double) xy)
        {
            return GetActualHex(xy.Item1, xy.Item2);
        }
        public Hex? GetActualHex(HexPoint location)
        {
            var coords = GetPartialHex(location).RoundCoordinates();
            return GetHex(coords);
        }
        public Hex? GetActualHex(IHexCoordinates coordinates)
        {
            return GetHex(coordinates);
        }

        /// <summary>
        /// Get the coordinates associated with the given point in space ("Pixel to hex", returning
        /// full coordinates).
        /// </summary>
        /// <param name="x">The X-coordinate to locate.</param>
        /// <param name="y">The Y-coordinate to locate.</param>
        /// <returns>The <see cref="HexCoordinates"/> of the given location.</returns>
        public HexCoordinates GetHexCoordinates(double x, double y)
        {
            return GetPartialHex(x, y).RoundCoordinates();
        }
        public HexCoordinates GetHexCoordinates((double, double) xy)
        {
            return GetHexCoordinates(xy.Item1, xy.Item2);
        }
        public HexCoordinates GetHexCoordinates(HexPoint location)
        {
            return GetHexCoordinates(location.X, location.Y);
        }

        /// <summary>
        /// Get the edges at the specified <see cref="HexCoordinates"/>.
        /// </summary>
        /// <param name="coordinates">The coordinates to locate.</param>
        /// <returns>
        /// A collection containing a copy of the <see cref="HexEdge"/>s associated with the given
        /// coordinates, if a hex exists there. Otherwise, returns an empty list.
        /// </returns>
        public IReadOnlyList<HexEdge> GetActualHexEdges(HexCoordinates coordinates)
        {
            if (GetEdges(coordinates, out var results))
            {
                return results;
            }
            return [];
        }
        public IReadOnlyList<HexEdge> GetActualHexEdges(Hex hex)
        {
            return GetActualHexEdges(hex.Coordinates);
        }
        public IReadOnlyList<HexEdge> GetActualHexEdges(PartialHexCoordinates coordinates)
        {
            return GetActualHexEdges(coordinates.Round());
        }
        public IReadOnlyList<HexEdge> GetActualHexEdges(double x, double y)
        {
            return GetActualHexEdges(GetHexCoordinates(x, y));
        }
        public IReadOnlyList<HexEdge> GetActualHexEdges(HexPoint location)
        {
            return GetActualHexEdges(GetHexCoordinates(location.X, location.Y));
        }

        /// <summary>
        /// Get the edges at the specified <see cref="HexCoordinates"/>.
        /// </summary>
        /// <param name="coordinates">The coordinates to locate.</param>
        /// <returns>
        /// A collection containing a copy of each <see cref="HexEdge"/> associated with the given
        /// coordinates, whether a hex exists there or not.
        /// </returns>
        public IReadOnlyList<HexEdge> GetHexEdges(HexCoordinates coordinates)
        {
            GetEdges(coordinates, out var results); return results;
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
        public bool ContainsHex(double x, double y)
        {
            return GetActualHex(x, y) is not null;
        }
        public bool ContainsHex((double, double) xy)
        {
            return ContainsHex(xy.Item1, xy.Item2);
        }
        public bool ContainsHex(HexPoint location)
        {
            return GetActualHex(location) is not null;
        }
        public bool ContainsHex(IHexCoordinates coordinates)
        {
            return GetHex(coordinates) is not null;
        }
        public bool ContainsHex(PartialHexCoordinates coordinates)
        {
            return GetHex(coordinates.Round()) is not null;
        }

        /// <summary>
        /// Check if a hex position is within the bounds of the layout.
        /// </summary>
        /// <param name="x">The X position of the coordinate to locate.</param>
        /// <param name="y">The Y position of the coordinate to locate.</param>
        /// <returns>
        /// True if a hex placed at the location would be entirely inside the layout boundary;
        /// otherwise, false.
        /// </returns>
        public bool WithinBounds(double x, double y)
        {
            var xMin = BoundaryOrigin.X + (HexWidth / 2);
            var yMin = BoundaryOrigin.Y + (HexHeight / 2);
            var xMax = BoundaryEnd.X - (HexWidth / 2);
            var yMax = BoundaryEnd.Y - (HexHeight / 2);
            return x >= xMin && x <= xMax && y >= yMin && y <= yMax;
        }
        public bool WithinBounds((double, double) xy)
        {
            return WithinBounds(xy.Item1, xy.Item2);
        }
        public bool WithinBounds(HexPoint point)
        {
            return WithinBounds(point.X, point.Y);
        }
        public bool WithinBounds(IHexCoordinates coordinates)
        {
            var loc = GetHexLocation(coordinates);
            return WithinBounds(loc.X, loc.Y);
        }
        public bool WithinBounds(PartialHex pHex)
        {
            return WithinBounds(pHex.RoundCoordinates());
        }
        public bool WithinBounds(PartialHexCoordinates pHexCoords)
        {
            return WithinBounds(pHexCoords.Round());
        }
        #endregion bool methods
        #endregion public methods
    }
}
