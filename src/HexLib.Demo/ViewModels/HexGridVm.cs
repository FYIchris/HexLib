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
                if (value == true)
                {
                    SelectQuad = false;
                    SelectModeState = SelectMode.Line;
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
                if (value == true)
                {
                    SelectLine = false;
                    SelectModeState = SelectMode.Quad;
                }
                UpdateSelectMode();
            }
        }
        #endregion selection bools        

        public enum SelectMode
        {
            None = 0,
            Path = 1,
            Line = 2,
            Quad = 3,
            Oval = 4,
        }

        private SelectMode _selectMode;
        public SelectMode SelectModeState
        {
            get => _selectMode;
            set
            {
                _selectMode = value;
            }
        }

        public ObservableCollection<HexEdge> ShapeSelection = [];

        private HexShapeId _selectionShape = HexShapeId.Empty;
        public HexShapeId SelectionShape
        {
            get => _selectionShape;
            private set
            {
                //if (value == _selectionShape) return;
                _selectionShape = value;
                UpdateShapeSelection();
            }
        }

        public HexGridVm()
        {
            _hexSize = new Point(30, 30);
            _layoutSize = new Point(14, 7);
            _origin = new Point(375, 250);
            _flatChecked = true;
            var style = Hex.Style.FlatTop;

            HexLayoutConfig config = new(_hexSize, _layoutSize, Hex.Units.Hexes, style, _origin);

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
        }

        public override void UpdateCursorSelection(double x, double y)
        {
            var coords = Layout.GetHexCoordinates(x, y);
            var exists = Layout.ContainsHex(coords);
            HighlightedHex = exists ? coords : null;
        }

        public void ClearShape()
        {
            SelectionShape = HexShapeId.Empty;
        }

        public void AddShape(Shape shape, HexPoint start, HexPoint end)
        {
            var id = SelectionShape == HexShapeId.Empty
                ? HexShapeId.NewId
                : SelectionShape;

            IHexShape newShape = shape switch
            {
                Shape.Line => new HexLine(id),
                Shape.Quad => new HexQuad(id),
                _ => throw new NotImplementedException(),
            };

            newShape.StartLocation = start;
            newShape.EndLocation = end;

            Layout.AddShape(newShape);
            SelectionShape = new(newShape.Id);
        }

        public void UpdateShapeSelection()
        {
            ShapeSelection = [];
            var shape = Layout.GetShape(_selectionShape);
            if (shape is null) return;
            var hexes = shape.GetHexes();
            foreach (var hex in hexes)
            {
                foreach (var edge in Layout.GetActualHexEdges(hex))
                {
                    ShapeSelection.Add(edge);
                }
            }
        }

        private void UpdateSelectMode()
        {
            if (SelectLine == false &&
                SelectQuad == false)
            {
                SelectModeState = SelectMode.None;
            }
        }
    }
}
