using HexLib.Core;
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
    public partial class HexMapControl : UserControl
    {
        public HexMapControl()
        {
            InitializeComponent();
        }

        private readonly List<TextBlock> _coordinateDisplays = [];

        private bool _loaded;

        //private bool _displayBoundary = true;
        private bool _displayCoords;
        private bool _displayNearestHexes;
        private bool _hideCursorSelection;
        //private bool _drawingBoundary;
        //private bool _drawingBoundaryStarted;
        private bool _drawingPath;

        private Point? _tempStartPos;
        private PointD? _boundaryStartPos;

        //private Rectangle _boundary;
        //private Rectangle? _tempBoundary;

        private HexMapVm? _viewModel;

        private void Main_Loaded(object sender, RoutedEventArgs e)
        {
            _loaded = true;
            _viewModel = (HexMapVm)DataContext;
            _viewModel.PropertyChanged += Main_PropertyChanged;
            //DrawBoundary(_viewModel.BoundaryOrigin, _viewModel.BoundarySize);
            _viewModel.FlatTopChecked = true;
        }

        private void DrawGrid()
        {
            UpdateLayer.Children.Clear();
            StaticLayer.Children.Clear();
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
                StaticLayer.Children.Add(line);
            }
            if (_displayCoords)
            {
                RemoveCoords();
                DisplayCoords();
            }
            DrawUpdateLayer();
        }

        private void DrawUpdateLayer()
        {
            UpdateLayer.Children.Clear();
            DrawHighlightedHexes();
            //if (_displayBoundary)
            //{
            //    DrawBoundary(_viewModel.BoundaryOrigin, _viewModel.BoundarySize);
            //}
        }

        private void DrawHighlightedHexes()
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
                    StrokeThickness = 0.5
                };
                UpdateLayer.Children.Add(line);
            }
            if (_drawingPath)
            {
                foreach (var edge in _viewModel.PathHexEdges)
                {
                    Line line = new()
                    {
                        Stroke = new SolidColorBrush(Colors.Yellow),
                        X1 = edge.A.X,
                        Y1 = edge.A.Y,
                        X2 = edge.B.X,
                        Y2 = edge.B.Y,
                        StrokeThickness = 0.5
                    };
                    UpdateLayer.Children.Add(line);
                }
            }
            if (_displayNearestHexes)
            {
                foreach (var edge in _viewModel.NearestHexEdges)
                {
                    Line line = new()
                    {
                        Stroke = new SolidColorBrush(Colors.Blue),
                        X1 = edge.A.X,
                        Y1 = edge.A.Y,
                        X2 = edge.B.X,
                        Y2 = edge.B.Y,
                        StrokeThickness = 0.5
                    };
                    UpdateLayer.Children.Add(line);
                }
            }
            if (_displayCoords) DisplayCoords();
        }

        //private void ShowBoundary(PointD origin)
        //{
        //
        //    if (_tempBoundary is not null)
        //    {
        //        UpdateLayer.Children.Clear();
        //        UpdateLayer.Children.Add(_tempBoundary);
        //        Canvas.SetLeft(_tempBoundary, origin.X);
        //        Canvas.SetTop(_tempBoundary, origin.Y);
        //    }
        //    else
        //    {
        //        UpdateLayer.Children.Add(_boundary);
        //        Canvas.SetLeft(_boundary, origin.X);
        //        Canvas.SetTop(_boundary, origin.Y);
        //    }
        //}

        //private void DrawBoundary(PointD origin, PointD size)
        //{
        //    _boundary = GetBoundaryRect(size);
        //    ShowBoundary(origin);
        //}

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
                UpdateLayer.Children.Add(txt);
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
                UpdateLayer.Children.Remove(txt);
            }
        }

        //private void DisplayBoundary(object sender, RoutedEventArgs e)
        //{
        //    if (!_loaded) return;
        //    _displayBoundary = true;
        //    DrawUpdateLayer();
        //}
        //
        //private void RemoveBoundary(object sender, RoutedEventArgs e)
        //{
        //    _displayBoundary = false;
        //    DrawUpdateLayer();
        //}

        private void ShowNearestHexes(object sender, RoutedEventArgs e)
        {
            _displayNearestHexes = true;
        }

        private void HideNearestHexes(object sender, RoutedEventArgs e)
        {
            _displayNearestHexes = false;
        }

        private void ControlPanel_MouseEnter(object sender, MouseEventArgs e)
        {
            HelpText.Text = string.Empty;
            Mouse.OverrideCursor = Cursors.Arrow;
            _viewModel.HighlightedHex = null;
            _hideCursorSelection = true;
        }

        private void ControlPanel_MouseLeave(object sender, MouseEventArgs e)
        {
            _hideCursorSelection = false;
        }

        private void StaticLayer_MouseMove(object sender, MouseEventArgs e)
        {
            //if (_drawingBoundary)
            //{
            //    HelpText.Text = "Click & drag to redraw boundary";
            //    Mouse.OverrideCursor = Cursors.Cross;
            //    if (e.LeftButton == MouseButtonState.Pressed)
            //    {
            //        DrawingBoundary(e);
            //    }
            //    else if (e.LeftButton == MouseButtonState.Released)
            //    {
            //        if (_drawingBoundaryStarted)
            //        {
            //            EndDrawingBoundary();
            //        }
            //    }
            //    return;
            //}

            if (string.IsNullOrEmpty(HelpText.Text) && !_drawingPath)
            {
                HelpText.Text = "Click to add or remove hex";
            }

            if (_displayNearestHexes)
            {
                _viewModel.UpdateNearestHexes(PointToPointD(e.GetPosition(StaticLayer)));
            }

            Mouse.OverrideCursor = Cursors.Hand;
            UpdateCursorSelection(e.GetPosition(StaticLayer));
        }

        private void StaticLayer_MouseUp(object sender, MouseButtonEventArgs e)
        {
            //if (!_drawingBoundaryStarted && e.LeftButton == MouseButtonState.Released)
            if (e.LeftButton == MouseButtonState.Released)
            {
                if (_drawingPath)
                {
                    _viewModel.CreatePath();
                    if (_viewModel.Path.Item2 == null)
                    {
                        HelpText.Text = "Click point B to complete the path";
                    }
                    else HelpText.Text = string.Empty;
                }
                else _viewModel.ToggleHex();
            }
        }

        //private void DrawingBoundary(MouseEventArgs e)
        //{
        //    ControlPanel.IsHitTestVisible = false;
        //    _drawingBoundaryStarted = true;
        //    _tempStartPos ??= e.GetPosition(StaticLayer);
        //    var mousePos = e.GetPosition(StaticLayer);
        //    var startX = Math.Min(_tempStartPos.Value.X, mousePos.X);
        //    var startY = Math.Min(_tempStartPos.Value.Y, mousePos.Y);
        //    var endX = Math.Max(_tempStartPos.Value.X, mousePos.X);
        //    var endY = Math.Max(_tempStartPos.Value.Y, mousePos.Y);
        //    PointD start = new(startX, startY);
        //    PointD size = new(endX - startX, endY - startY);
        //    _tempBoundary = GetBoundaryRect(size);
        //    ShowBoundary(start);
        //    _boundaryStartPos = start;
        //}

        //private void EndDrawingBoundary(bool cancel = false)
        //{
        //    if (!cancel)
        //    {
        //        _viewModel.RedrawBoundary(new(_boundaryStartPos.Value.X, _boundaryStartPos.Value.Y),
        //                                  new(_tempBoundary.Width, _tempBoundary.Height));
        //    }
        //    _drawingBoundary = false;
        //    _drawingBoundaryStarted = false;
        //    _tempBoundary = null;
        //    _tempStartPos = null;
        //    _boundaryStartPos = null;
        //    RedrawBoundaryBtn.IsChecked = false;
        //    ControlPanel.IsHitTestVisible = true;
        //}
        //
        //private Rectangle GetBoundaryRect(PointD size)
        //{
        //    return new()
        //    {
        //        Stroke = Brushes.Red,
        //        Width = size.X,
        //        Height = size.Y,
        //        Fill = Brushes.Transparent,
        //        StrokeThickness = 0.5,
        //        IsHitTestVisible = false
        //    };
        //}

        private void UpdateCursorSelection(Point loc)
        {
            if (_hideCursorSelection) return;
            _viewModel.UpdateCursorSelection(loc.X, loc.Y);
        }

        private void Main_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "HexEdges":
                    DrawGrid(); break;
                case "HighlightedHex":
                    DrawUpdateLayer(); break;
                case "LastHexToggleSuccessful":
                    HelpText.Text = _viewModel.LastHexToggleSuccessful
                            ? string.Empty
                            : "Could not add hex, outside bounds. Please try again.";
                    break;
                case "BoundaryOrigin":
                case "BoundarySize":
                    DrawUpdateLayer(); break;
                case "FlatTopChecked":
                case "PointTopChecked":
                    FlatTopBtn.IsChecked = _viewModel.FlatTopChecked;
                    PointTopBtn.IsChecked = _viewModel.PointTopChecked; 
                    break;
            }
        }

        //private void RedrawBoundaryBtn_Checked(object sender, RoutedEventArgs e)
        //{
        //    _drawingBoundary = true;
        //}
        //
        //private void RedrawBoundaryBtn_Unchecked(object sender, RoutedEventArgs e)
        //{
        //    _drawingBoundary = false;
        //}

        private void ShowPathBtn_Checked(object sender, RoutedEventArgs e)
        {
            HelpText.Text = "Click point A to begin path";
            _drawingPath = true;
        }

        private void ShowPathBtn_Unchecked(object sender, RoutedEventArgs e)
        {
            _viewModel.Path = (null, null);
            _drawingPath = false;
        }

        //private void UserControl_KeyUp(object sender, KeyEventArgs e)
        //{
        //    if (e.Key == Key.Escape && _drawingBoundary)
        //    {
        //        HelpText.Text = string.Empty;
        //        EndDrawingBoundary(true);
        //    }
        //}

        private void CwButton_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.Rotate(true);
        }

        private void CcwButton_Click(object sender, RoutedEventArgs e)
        {

            _viewModel.Rotate(false);
        }

        private PointD PointToPointD(Point point)
        {
            return new(point.X, point.Y);
        }
    }
}
