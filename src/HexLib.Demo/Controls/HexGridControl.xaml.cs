using HexLib.Core;
using HexLib.Demo.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HexLib.Demo.Controls
{
    public partial class HexGridControl : UserControl
    {
        public HexGridControl()
        {
            InitializeComponent();
        }

        private HexGridVm? _viewModel;

        private readonly List<TextBlock> _coordinateDisplays = [];

        private bool _displayCoords;
        private bool _drawingSelection;

        private PointD _selectionStartPoint;
        private PointD _shapeStartLoc;
        private Shape? _selectionShape;

        private Point? _lastClick;

        private void Main_Loaded(object sender, RoutedEventArgs e)
        {
            _viewModel = (HexGridVm)DataContext;
            _viewModel.PropertyChanged += Main_PropertyChanged;
            DrawGrid();
        }

        private void DrawGrid()
        {
            SelectionLayer.Children.Clear();
            HexLayer.Children.Clear();
            foreach (var edge in _viewModel.HexEdges)
            {
                Line line = new()
                {
                    Stroke = new SolidColorBrush(Colors.Black),
                    X1 = edge.A.X,
                    Y1 = edge.A.Y,
                    X2 = edge.B.X,
                    Y2 = edge.B.Y,
                    StrokeThickness = 0.5
                };
                HexLayer.Children.Add(line);
            }
            if (_displayCoords)
            {
                RemoveCoords();
                DisplayCoords();
            }
            DrawSelectionLayer();
        }

        private async void HexLayer_MouseMove(object sender, MouseEventArgs e)
        {
            await Task.Delay(50);

            var loc = PointToPointD(e.GetPosition(SelectionLayer));

            if (e.LeftButton == MouseButtonState.Pressed)
            {
                if (!_drawingSelection && _viewModel.SelectMode != HexGridVm.Shape.None)
                {
                    StartSelection(loc);
                }
                else if (_drawingSelection)
                {
                    SelectionLayer.Children.Remove(_selectionShape);
                    switch (_viewModel.SelectMode)
                    {
                        case HexGridVm.Shape.Line: DrawLine(loc); break;
                        case HexGridVm.Shape.Quad: DrawQuad(loc); break;
                        case HexGridVm.Shape.Oval: DrawOval(loc); break;
                    }
                }
            }
            else if (e.LeftButton == MouseButtonState.Released && _drawingSelection)
            {
                StopSelection();
                if (loc == _selectionStartPoint)
                {
                    SelectionLayer.Children.Remove(_selectionShape);
                }
            }

            _viewModel.UpdateCursorSelection(loc.X, loc.Y);
        }

        private void HexLayer_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && _lastClick is null) 
            { 
                _lastClick = e.GetPosition(SelectionLayer); 
            }
        }

        private void HexLayer_MouseUp(object sender, MouseButtonEventArgs e)
        {
            var click = e.GetPosition(SelectionLayer); //TEST
            if (e.LeftButton == MouseButtonState.Released
                && _lastClick == e.GetPosition(SelectionLayer))
            {
                _viewModel.ClearShape();
                //DrawHighlightedHexes();
                _selectionShape = null;
            }
            _lastClick = null;
        }

        private void DrawSelectionLayer()
        {
            SelectionLayer.Children.Clear();
            DrawShape();
            DrawHighlightedHexes();
        }

        private void DrawHighlightedHexes()
        {
            foreach (var edge in _viewModel.ShapeSelection)
            {
                Line line = new()
                {
                    Stroke = new SolidColorBrush(Colors.Blue),
                    X1 = edge.A.X,
                    Y1 = edge.A.Y,
                    X2 = edge.B.X,
                    Y2 = edge.B.Y,
                    StrokeThickness = 1
                };
                SelectionLayer.Children.Add(line);
            }
            if (_selectionShape is null)
            {
                foreach (var edge in _viewModel.CursorSelection)
                {
                    Line line = new()
                    {
                        Stroke = new SolidColorBrush(Colors.Red),
                        X1 = edge.A.X,
                        Y1 = edge.A.Y,
                        X2 = edge.B.X,
                        Y2 = edge.B.Y,
                        StrokeThickness = 1
                    };
                    SelectionLayer.Children.Add(line);
                }
            }
            if (_displayCoords) DisplayCoords();
        }

        private void DisplayCoords(object sender, RoutedEventArgs e)
        {
            _displayCoords = true;
            DisplayCoords();
        }

        private void DisplayCoords()
        {
            foreach (var hex in _viewModel.Hexes)
            {
                var txt = new TextBlock() { Text = $"q{hex.Q} r{hex.R} s{hex.S}" };
                SelectionLayer.Children.Add(txt);
                var loc = _viewModel.GetScreenCoordinates(hex.Coordinates);
                var length = txt.Text.Length * 5;
                Canvas.SetLeft(txt, loc.Item1 - (length / 2));
                Canvas.SetTop(txt, loc.Item2 - 10);
                _coordinateDisplays.Add(txt);
                txt.IsHitTestVisible = false;
            }
        }

        private void RemoveCoords(object sender, RoutedEventArgs e)
        {
            RemoveCoords();
            _displayCoords = false;
        }

        private void RemoveCoords()
        {
            foreach (var txt in _coordinateDisplays)
            {
                SelectionLayer.Children.Remove(txt);
            }
        }

        private void StartSelection(PointD location)
        {
            _drawingSelection = true;
            _selectionStartPoint = location;
            _viewModel.ClearShape();
        }

        private void StopSelection()
        {
            SelectionLayer.Children.Remove(_selectionShape);
            _selectionShape = null;
            _drawingSelection = false;
        }

        private void DrawLine(PointD mouseLoc)
        {
            var snappedStartLoc = _viewModel.GetHexCentre(_selectionStartPoint);
            var snappedEndLoc = _viewModel.GetHexCentre(mouseLoc);
            _selectionShape = new Line()
            {
                Stroke = Brushes.Gray,
                X1 = snappedStartLoc.X,
                Y1 = snappedStartLoc.Y,
                X2 = snappedEndLoc.X,
                Y2 = snappedEndLoc.Y,
                StrokeThickness = 0.5,
                IsHitTestVisible = false
            };
            _shapeStartLoc = (PointD)(0, 0);
            _viewModel.AddShape(HexGridVm.Shape.Line, snappedStartLoc, snappedEndLoc);
        }

        private void DrawQuad(PointD location)
        {
            var snappedStartLoc = _viewModel.GetHexCentre(_selectionStartPoint);
            var snappedEndLoc = _viewModel.GetHexCentre(location);
            _selectionShape = new Rectangle()
            {
                Stroke = Brushes.Gray,
                Width = Math.Abs(snappedEndLoc.X - snappedStartLoc.X),
                Height = Math.Abs(snappedEndLoc.Y - snappedStartLoc.Y),
                Fill = Brushes.Transparent,
                StrokeThickness = 0.5,
                IsHitTestVisible = false
            };
            _shapeStartLoc = (PointD)(Math.Min(snappedStartLoc.X, snappedEndLoc.X), 
                                      Math.Min(snappedStartLoc.Y, snappedEndLoc.Y));
            _viewModel.AddShape(HexGridVm.Shape.Quad, 
                                _shapeStartLoc, 
                                new(_shapeStartLoc.X + _selectionShape.Width, 
                                    _shapeStartLoc.Y + _selectionShape.Height));
        }

        private void DrawOval(PointD location)
        {
            var snappedStartLoc = _viewModel.GetHexCentre(_selectionStartPoint);
            var snappedEndLoc = _viewModel.GetHexCentre(location);
            var radius = snappedStartLoc.DistanceFrom(snappedEndLoc);
            _selectionShape = new Ellipse()
            {
                Stroke = Brushes.Gray,
                Width = radius * 2,
                Height = radius * 2,
                Fill = Brushes.Transparent,
                StrokeThickness = 0.5,
                IsHitTestVisible = false
            };
            _shapeStartLoc = (PointD)(Math.Min(snappedStartLoc.X - radius, snappedEndLoc.X + radius),
                                      Math.Min(snappedStartLoc.Y - radius, snappedEndLoc.Y + radius));
            _viewModel.AddShape(HexGridVm.Shape.Oval, 
                                new(snappedStartLoc.X, snappedStartLoc.Y),
                                snappedEndLoc);
        }

        private void DrawShape()
        {
            if (_selectionShape is null) return;
            SelectionLayer.Children.Add(_selectionShape);
            Canvas.SetLeft(_selectionShape, _shapeStartLoc.X);
            Canvas.SetTop(_selectionShape, _shapeStartLoc.Y);
            _selectionShape.IsHitTestVisible = false;
        }

        private void Main_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case nameof(HexGridVm.HexEdges): 
                    DrawGrid(); break;
                case nameof(HexGridVm.HighlightedHex):
                    DrawSelectionLayer(); break;
                case nameof(HexGridVm.SelectionShapeId):
                    DrawSelectionLayer(); break;
            }
        }

        private PointD PointToPointD(Point point)
        {
            return new(point.X, point.Y);
        }
    }
}
