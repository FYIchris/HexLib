using HexLib.Core;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Text;

namespace HexLib.Demo.ViewModels
{
    public class HexMapVm : HexVm, INotifyPropertyChanged
    {
        protected override HexMap Layout { get; }

        public readonly HashSet<HexCoordinates> CurrentHexes = [];

        public ObservableCollection<HexEdge> NearestHexEdges = [];

        private bool _lastHexToggleSuccessful;
        public bool LastHexToggleSuccessful
        {
            get => _lastHexToggleSuccessful;
            set
            {
                //if (_lastHexToggleSuccessful == value) return;
                _lastHexToggleSuccessful = value;
                OnPropertyChanged(nameof(LastHexToggleSuccessful));
            }
        }

        public PointD BoundaryOrigin
        {
            get => _boundaryOrigin;
            set
            {
                if (_boundaryOrigin == value) return;
                _boundaryOrigin = value;
                OnPropertyChanged(nameof(BoundaryOrigin));
            }
        }
        private PointD _boundaryOrigin;

        public PointD BoundarySize
        {
            get => _boundarySize;
            set
            {
                if (_boundarySize == value) return;
                _boundarySize = value;
                OnPropertyChanged(nameof(BoundarySize));
            }
        }
        private PointD _boundarySize;

        public (Hex?, Hex?) Path
        {
            get => _path;
            set
            {
                if (_path == value) return;
                _path = value;
                OnPropertyChanged(nameof(Path));
                PathHexEdges = [];
                if (value.Item1 == null || value.Item2 == null) return;
                var path = Layout.GetPath(value.Item1, value.Item2);
                foreach(var hex in path)
                {
                    foreach(var edge in Layout.GetActualHexEdges(hex))
                    {
                        PathHexEdges.Add(edge);
                    }
                }
            }
        }
        private (Hex?, Hex?) _path;

        public ObservableCollection<HexEdge> PathHexEdges = [];

        public bool ContainsHighlightedHex
        {
            get => HighlightedHex is not null && CurrentHexes.Contains(HighlightedHex);
        }

        public HexMapVm()
        {
            _hexSize = new Point(30, 30);
            _layoutSize = new Point(635, 385);
            _origin = new Point(375, 250);
            var origin = new Point(50, 50);
            _flatChecked = true;
            var style = Hex.Style.FlatTop;

            HexLayoutConfig config = new((PointD)_hexSize, (PointD)_layoutSize, Hex.Units.Points, style, (PointD)origin);

            Layout = new(config);

            Layout.Origin = (PointD)_origin;

            _boundaryOrigin = Layout.Boundary.Origin;
            _boundarySize = Layout.Boundary.Size;

            Layout.HexLayoutChanged += HexViewModel_HexLayoutChanged;
        }

        public void CreatePath()
        {
            if (HighlightedHex is not null && Layout.TryGetHex(HighlightedHex, out var hex))
            {
                if (Path.Item1 is null)
                {
                    Path = (hex, null);
                }
                else Path = (Path.Item1, hex);
            }
        }

        public void ToggleHex()
        {
            LastHexToggleSuccessful = Layout.ToggleHex(HighlightedHex);
        }

        public override void UpdateCursorSelection(double x, double y)
        {
            HighlightedHex = Layout.GetHexCoordinates(new(x, y));
        }

        public void UpdateNearestHexes(PointD loc)
        {
            var nearestHexes = Layout.GetNearestHexes(loc);
            if (nearestHexes.Count == 1 
                && nearestHexes[0].Coordinates == HighlightedHex) 
            {
                NearestHexEdges.Clear();
                return; 
            }
            HashSet<HexEdge> edges = [];
            foreach (var hex in nearestHexes)
            {
                foreach(var edge in Layout.GetHexEdges(hex))
                {
                    edges.Add(edge);
                }
            }
            NearestHexEdges = new(edges);
        }

        public void RedrawBoundary(PointD origin, PointD size)
        {
            Layout.Boundary = new(origin, size);
        }

        protected override void UpdateCursorSelection()
        {
            CursorSelection = HighlightedHex is null
                ? []
                : new(Layout.GetHexEdges(HighlightedHex));
        }

        public void Rotate(bool clockWise)
        {
            var rotations = clockWise ? 1 : -1;
            Layout.Rotate(rotations);
        }

        protected override void HexViewModel_HexLayoutChanged(object? sender,
                                                              HexLayoutChangedEventArgs e)
        {
            base.HexViewModel_HexLayoutChanged(sender, e);
            switch (e.ChangeType)
            {
                case HexLayout.ChangeType.HexesAdded:
                    foreach (var hex in e.HexesAdded) CurrentHexes.Add(hex.Coordinates);
                    break;
                case HexLayout.ChangeType.HexesRemoved:
                    foreach (var hex in e.HexesRemoved) CurrentHexes.Remove(hex.Coordinates);
                    break;
                case HexLayout.ChangeType.HexesRemovedAll:
                    CurrentHexes.Clear();
                    break;
                case HexLayout.ChangeType.PropertyUpdated:
                    switch (e.PropertyName)
                    {
                        case nameof(HexLayout.Boundary):
                            BoundarySize = Layout.Boundary.Size;
                            BoundaryOrigin = Layout.Boundary.Origin;
                            break;
                    }
                    break;
            }
        }
    }
}

