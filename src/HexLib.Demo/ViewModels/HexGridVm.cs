using HexLib.Core;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Drawing;

namespace HexLib.Demo.ViewModels
{

    public class HexGridVm : HexVm, INotifyPropertyChanged
    {
        protected override HexGrid Layout { get; }

        #region selection bools
        private bool _selectLine;
        public bool SelectLine
        {
            get => _selectLine;
            set
            {
                if (value == _selectLine) return;
                _selectLine = value;
                OnPropertyChanged(nameof(SelectLine));
                if (value)
                {
                    SelectOval = false;
                    SelectQuad = false;
                    SelectMode = Shape.Line;
                    HelpText = "Selecting line. Click & drag to draw.";
                }
                UpdateSelectMode();                
            }
        }

        private bool _selectQuad;
        public bool SelectQuad
        {
            get => _selectQuad;
            set
            {
                if (value == _selectQuad) return;
                _selectQuad = value;
                OnPropertyChanged(nameof(SelectQuad));
                if (value)
                {
                    SelectLine = false;
                    SelectOval = false;
                    SelectMode = Shape.Quad;
                    HelpText = "Selecting rectangle area. Click & drag to draw.";
                }
                UpdateSelectMode();
            }
        }

        private bool _selectOval;
        public bool SelectOval
        {
            get => _selectOval;
            set
            {
                if (value == _selectOval) return;
                _selectOval = value;
                OnPropertyChanged(nameof(SelectOval));
                if (value)
                {
                    SelectLine = false;
                    SelectQuad = false;
                    SelectMode = Shape.Oval;
                    HelpText = "Selecting circle area. Click & drag to draw.";
                }
                UpdateSelectMode();
            }
        }
        #endregion selection bools

        private bool _showPerimeter;
        public bool ShowPerimeter
        {
            get => _showPerimeter;
            set
            {
                if (value == _showPerimeter) return;
                _showPerimeter = value;
                OnPropertyChanged(nameof(ShowPerimeter));
                UpdateShapeSelection(SelectionShapeId);
            }
        }

        private Shape _selectMode;
        public Shape SelectMode
        {
            get => _selectMode;
            set
            {
                _selectMode = value;
            }
        }

        public ObservableCollection<HexEdge> ShapeSelection = [];

        private HexShapeId _selectionShape = HexShapeId.Empty;
        public HexShapeId SelectionShapeId
        {
            get => _selectionShape;
            private set
            {
                //if (value == _selectionShape) return;
                _selectionShape = value;
                OnPropertyChanged(nameof(SelectionShapeId));
                //UpdateShapeSelection();
            }
        }

        public string? HelpText
        {
            get => _helpText;
            set
            {
                if (value == _helpText) return;
                _helpText = value;
                OnPropertyChanged(nameof(HelpText));
            }
        }
        private string? _helpText;

        public string? SelectedText
        {
            get => _selectedText;
            set
            {
                if (value == _selectedText) return;
                _selectedText = value;
                OnPropertyChanged(nameof(SelectedText));
            }
        }
        private string? _selectedText;

        public HexGridVm()
        {
            _hexSize = new Point(30, 30);
            _layoutSize = new Point(14, 7);
            _origin = new Point(375, 250);
            _flatChecked = true;
            var style = Hex.Style.FlatTop;

            HexLayoutConfig config = new((PointD)_hexSize, (PointD)_layoutSize, 
                                         Hex.Units.Hexes, style, (PointD)_origin);

            Layout = new(config);
            Hexes = new(Layout.Hexes.Values);
            _hexEdges = new(Layout.Edges);

            Layout.HexLayoutChanged += HexViewModel_HexLayoutChanged;
        }

        public enum Shape
        {
            None = 0,
            Line = 1,
            Quad = 2,
            Oval = 3,
        }

        public override void UpdateCursorSelection(double x, double y)
        {
            var coords = Layout.GetHexCoordinates(new(x, y));
            var exists = Layout.ContainsHex(coords);
            HighlightedHex = exists ? coords : null;
        }

        public void ClearShape()
        {
            Layout.RemoveShape(SelectionShapeId);
            SelectionShapeId = HexShapeId.Empty;
            SelectedText = "";
        }

        public void AddShape(Shape shape, PointD start, PointD end)
        {
            ClearShape();
            var id = HexShapeId.NewId;

            IHexShape newShape = shape switch
            {
                Shape.Line => new HexLine(id, Layout),
                Shape.Quad => new HexQuad(id, Layout),
                Shape.Oval => new HexCircle(id, Layout),
                _ => throw new NotImplementedException(),
            };

            newShape.StartLocation = start;
            newShape.EndLocation = end;

            Layout.AddShape(newShape);
        }

        public void UpdateShapeSelection(HexShapeId id)
        {
            ShapeSelection = [];
            var shape = Layout.GetShape(id);
            if (shape is null) return;
            IReadOnlyCollection<Hex> hexes = ShowPerimeter && shape is IHex2dShape shape2d
                ? shape2d.Perimeter
                : shape.Hexes;
            AddEdges(hexes);
            SelectionShapeId = id;
            SelectedText = hexes.Count > 0 ? $"{hexes.Count} hexes selected" : "";
        }

        private void AddEdges(IReadOnlyCollection<Hex> hexes)
        {
            //TODO: An efficient way of getting edges of a collection of hexes
            foreach(var hex in hexes)
            {
                foreach (var edge in Layout.GetActualHexEdges(hex))
                {
                    ShapeSelection.Add(edge);
                }
            }
        }

        private void UpdateSelectMode()
        {
            if (!SelectLine &&
                !SelectQuad &&
                !SelectOval)
            {
                SelectMode = Shape.None;
                HelpText = string.Empty;
            }
        }

        public PointD GetHexCentre(PointD screenLoc)
        {
            return Layout.SnapToHex(screenLoc);
        }

        protected override void HexViewModel_HexLayoutChanged(object? sender,
                                                              HexLayoutChangedEventArgs e)
        {
            base.HexViewModel_HexLayoutChanged(sender, e);
            if (e.ChangeType == HexLayout.ChangeType.ShapesUpdated)
            {
                if (e.ShapesAdded.Count > 0) UpdateShapeSelection(e.ShapesAdded[0]);
                if (e.ShapesRemoved.Count > 0) UpdateShapeSelection(e.ShapesRemoved[0]);
            }
            else UpdateShapeSelection(SelectionShapeId);
        }
    }
}
