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
    public partial class HexBlobControl : UserControl
    {
        public HexBlobControl()
        {
            InitializeComponent();
        }

        private readonly List<TextBlock> _coordinateDisplays = [];

        private bool _dragging;
        private bool _displayBoundary;
        private bool _displayCoords;
        private bool _hideCursorSelection;

        private Rectangle _boundary;

        //private HexBlobVm? _viewModel;

        private void Main_Loaded(object sender, RoutedEventArgs e)
        {
            //_viewModel = (HexBlobVm)DataContext;
            //_viewModel.PropertyChanged += Main_PropertyChanged;
        }

        private void DrawGrid()
        {
            UpdateLayer.Children.Clear();
            StaticLayer.Children.Clear();
            //foreach (var edge in _viewModel.HexEdges)
            //{
            //    Line line = new()
            //    {
            //        Stroke = new SolidColorBrush(Colors.Black),
            //        X1 = edge.A.X,
            //        Y1 = edge.A.Y,
            //        X2 = edge.B.X,
            //        Y2 = edge.B.Y,
            //        StrokeThickness = 0.5
            //    };
            //    StaticLayer.Children.Add(line);
            //}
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
            //var highlightEdges = _viewModel.CursorSelection;
            //foreach (var edge in highlightEdges)
            //{
            //    Line line = new()
            //    {
            //        Stroke = new SolidColorBrush(Colors.Red),
            //        X1 = edge.A.X,
            //        Y1 = edge.A.Y,
            //        X2 = edge.B.X,
            //        Y2 = edge.B.Y,
            //        StrokeThickness = 0.5
            //    };
            //    UpdateLayer.Children.Add(line);
            //}
            if (_displayCoords) DisplayCoords();
        }

        private void DrawBoundary(PointD origin, PointD size)
        {
            _boundary = GetBoundaryRect(size);
            UpdateLayer.Children.Add(_boundary);
            Canvas.SetLeft(_boundary, origin.X);
            Canvas.SetTop(_boundary, origin.Y);
        }

        private void DisplayCoords(object sender, RoutedEventArgs e)
        {
            _displayCoords = true;
            DisplayCoords();
        }

        private void DisplayCoords()
        {
            //foreach (var hex in _viewModel.Hexes)
            //{
            //    var txt = new TextBlock() { Text = $"q{hex.Q} r{hex.R} s{hex.S}" };
            //    UpdateLayer.Children.Add(txt);
            //    var loc = _viewModel.GetScreenCoordinates(hex.Coordinates);
            //    var length = txt.Text.Length * 5;
            //    Canvas.SetLeft(txt, loc.Item1 - (length / 2));
            //    Canvas.SetTop(txt, loc.Item2 - 10);
            //    _coordinateDisplays.Add(txt);
            //    txt.IsHitTestVisible = false;
            //}
        }

        private void HideCoords(object sender, RoutedEventArgs e)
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

        private void DisplayBoundary(object sender, RoutedEventArgs e)
        {
            _displayBoundary = true;
            DrawUpdateLayer();
        }

        private void HideBoundary(object sender, RoutedEventArgs e)
        {
            _displayBoundary = false;
            DrawUpdateLayer();
        }

        private void ControlPanel_MouseEnter(object sender, MouseEventArgs e)
        {
            HelpText.Text = string.Empty;
            Mouse.OverrideCursor = Cursors.Arrow;
            //_viewModel.HighlightedHex = null;
            _hideCursorSelection = true;
        }

        private void ControlPanel_MouseLeave(object sender, MouseEventArgs e)
        {
            _hideCursorSelection = false;
        }

        private void StaticLayer_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Released && _dragging)
            {
                _dragging = false;
            }

            UpdateCursorSelection(e.GetPosition(StaticLayer));

            //if (_viewModel.ContainsHighlightedHex)
            //{
            //    Mouse.OverrideCursor = Cursors.Hand;
            //    if (e.LeftButton == MouseButtonState.Pressed && !_dragging)
            //    {
            //        _viewModel.RemoveHex();
            //        _dragging = true;
            //        DragDrop.DoDragDrop(StaticLayer, () => _viewModel.AddHex(), DragDropEffects.Copy);
            //    }
            //}
            //else Mouse.OverrideCursor = Cursors.Arrow;
        }

        private Rectangle GetBoundaryRect(PointD size)
        {
            return new()
            {
                Stroke = Brushes.Red,
                Width = size.X,
                Height = size.Y,
                Fill = Brushes.Transparent,
                StrokeThickness = 0.5,
                IsHitTestVisible = false
            };
        }

        private void UpdateCursorSelection(Point loc)
        {
            if (_hideCursorSelection) return;
            //await Task.Delay(50);
            //if (_hideCursorSelection) return;
            //_viewModel.UpdateCursorSelection(loc.X, loc.Y);
        }

        private void StaticLayer_DragOver(object sender, DragEventArgs e)
        {
            UpdateCursorSelection(e.GetPosition(StaticLayer));
            if (!_dragging) return;
            //if (_viewModel.ContainsHighlightedHex)
            //{
            //    e.Effects = DragDropEffects.None;
            //    Mouse.OverrideCursor = Cursors.No;
            //}
            else e.Effects |= DragDropEffects.Copy;
            e.Handled = true;
        }

        private void StaticLayer_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(typeof(Action)) is Action action)
            {
                action.Invoke();
            }
            _dragging = false;
            Mouse.OverrideCursor = Cursors.Arrow;
        }

        private void AddHexButton_MouseEnter(object sender, MouseEventArgs e)
        {
            if (!_dragging) Mouse.OverrideCursor = Cursors.Hand;
        }

        private void AddHexButton_MouseLeave(object sender, MouseEventArgs e)
        {
            if (!_dragging) Mouse.OverrideCursor = Cursors.Arrow;
        }

        private void AddHexButton_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && !_dragging)
            {
                _dragging = true;
                //DragDrop.DoDragDrop(AddHexButton, () => _viewModel.AddHex(), DragDropEffects.Copy);
            }
        }

        private void Main_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "HexEdges":
                case "CurrentHexes":
                    DrawGrid(); break;
                case "HighlightedHex":
                case "BoundaryOrigin":
                case "BoundarySize":
                    DrawUpdateLayer(); break;
            }
        }
    }
}
