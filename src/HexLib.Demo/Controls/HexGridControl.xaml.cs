using HexLib.Demo.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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

        private Point _selectionStartPoint;
        private Shape? _selectionShape;

        private Point _lastClick;

        private void Main_Loaded(object sender, RoutedEventArgs e)
        {
            _viewModel = (HexGridVm)DataContext;
            _viewModel.PropertyChanged += Main_PropertyChanged;
            DrawGrid();
        }

        private void DrawGrid()
        {
            SelectionLayer.Children.Clear();
            _viewModel.ClearShape();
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
        }

        private async void HexLayer_MouseMove(object sender, MouseEventArgs e)
        {
            await Task.Delay(50);

            var loc = e.GetPosition(SelectionLayer);

            //Drawing selection shape (start/stop)
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                if (!_drawingSelection && _viewModel.SelectModeState != HexGridVm.SelectMode.None)
                {
                    StartSelection(loc);
                }
                else if (_drawingSelection)
                {
                    SelectionLayer.Children.Remove(_selectionShape);
                    switch (_viewModel.SelectModeState)
                    {
                        case HexGridVm.SelectMode.Line: DrawLine(loc); break;
                        case HexGridVm.SelectMode.Quad: DrawQuad(loc); break;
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
            if (e.LeftButton == MouseButtonState.Pressed) _lastClick = e.GetPosition(SelectionLayer);
        }

        private void HexLayer_MouseUp(object sender, MouseButtonEventArgs e)
        {
            var click = e.GetPosition(SelectionLayer);
            if (e.LeftButton == MouseButtonState.Released
               && _lastClick == click
               && _selectionShape is not null)
            {
                _viewModel.ClearShape();
                DrawHighlightedHexes();
                _selectionShape = null;
            }
        }

        private void DrawHighlightedHexes()
        {
            SelectionLayer.Children.Clear();
            var highlightEdges = _viewModel.CursorSelection.Union(_viewModel.ShapeSelection);
            foreach (var edge in highlightEdges)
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
            if (_displayCoords) DisplayCoords();
        }

        //Display/remove coordinates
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

        //Shape-based selection
        private void StartSelection(Point location)
        {
            _drawingSelection = true;
            _selectionStartPoint = location;
            _viewModel.ClearShape();
        }

        private void StopSelection()
        {
            SelectionLayer.Children.Remove(_selectionShape);
            _drawingSelection = false;
        }

        private void DrawLine(Point location)
        {
            _selectionShape = new Line()
            {
                Stroke = Brushes.Gray,
                X1 = _selectionStartPoint.X,
                Y1 = _selectionStartPoint.Y,
                X2 = location.X,
                Y2 = location.Y,
                StrokeThickness = 0.5,
                IsHitTestVisible = false
            };
            SelectionLayer.Children.Add(_selectionShape);
            _viewModel.AddShape(HexGridVm.Shape.Line, new(_selectionStartPoint.X, _selectionStartPoint.Y),
                                                   new(location.X, location.Y));
        }

        private void DrawQuad(Point location)
        {
            _selectionShape = new Rectangle()
            {
                Stroke = Brushes.Gray,
                Width = Math.Abs(location.X - _selectionStartPoint.X),
                Height = Math.Abs(location.Y - _selectionStartPoint.Y),
                Fill = Brushes.Transparent,
                StrokeThickness = 0.5,
                IsHitTestVisible = false
            };
            SelectionLayer.Children.Add(_selectionShape);
            Canvas.SetLeft(_selectionShape, Math.Min(_selectionStartPoint.X, location.X));
            Canvas.SetTop(_selectionShape, Math.Min(_selectionStartPoint.Y, location.Y));
            _viewModel.AddShape(HexGridVm.Shape.Quad, new(_selectionStartPoint.X, _selectionStartPoint.Y),
                                                   new(location.X, location.Y));
        }

        //
        private void Main_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "HexEdges": DrawGrid(); break;
                case "HighlightedHex":
                case "SelectionShape":
                    DrawHighlightedHexes(); break;
            }
        }
    }
}
