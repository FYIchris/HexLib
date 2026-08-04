using HexLib.Core;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Text;

namespace HexLib.Demo.ViewModels
{
    public abstract class HexVm : INotifyPropertyChanged
    {
        protected abstract HexLayout Layout { get; }

        public event PropertyChangedEventHandler? PropertyChanged;

        public IncreaseCommand IncreaseCmd { get; }
        public DecreaseCommand DecreaseCmd { get; }

        protected Point _hexSize;
        public string HexSizeX
        {
            get => _hexSize.X.ToString();
            set
            {
                if (Int32.TryParse(value, out var intVal))
                {
                    if (intVal == 0 || intVal == _hexSize.X) return;
                    _hexSize.X = intVal;
                    OnPropertyChanged(nameof(HexSizeX));
                    Layout.HexSize = new PointD(intVal, Layout.HexSize.Y);
                }
            }
        }
        public string HexSizeY
        {
            get => _hexSize.Y.ToString();
            set
            {
                if (Int32.TryParse(value, out var intVal))
                {
                    if (intVal == 0 || intVal == _hexSize.Y) return;
                    _hexSize.Y = intVal;
                    OnPropertyChanged(nameof(HexSizeY));
                    Layout.HexSize = new PointD(Layout.HexSize.X, intVal);
                }
            }
        }

        protected Point _layoutSize;
        public string LayoutSizeX
        {
            get => _layoutSize.X.ToString();
            set
            {
                if (Int32.TryParse(value, out var intVal))
                {
                    if (intVal < 1 || _layoutSize.X == intVal) return;
                    _layoutSize.X = intVal;
                    OnPropertyChanged(nameof(LayoutSizeX));
                    Layout.Size = new PointD(intVal, Layout.Size.Y);
                }
            }
        }
        public string LayoutSizeY
        {
            get => _layoutSize.Y.ToString();
            set
            {
                if (Int32.TryParse(value, out var intVal))
                {
                    if (intVal < 1 || _layoutSize.Y == intVal) return;
                    _layoutSize.Y = intVal;
                    OnPropertyChanged(nameof(LayoutSizeY));
                    Layout.Size = new PointD(Layout.Size.X, intVal);
                }
            }
        }

        protected Point _origin;
        public string OriginX
        {
            get => _origin.X.ToString();
            set
            {
                if (Int32.TryParse(value, out var intVal))
                {
                    if (_origin.X == intVal) return;
                    _origin.X = intVal;
                    OnPropertyChanged(nameof(OriginX));
                    Layout.Origin = new PointD(intVal, Layout.Origin.Y);
                }
            }
        }
        public string OriginY
        {
            get => _origin.Y.ToString();
            set
            {
                if (Int32.TryParse(value, out var intVal))
                {
                    if (_origin.Y == intVal) return;
                    _origin.Y = intVal;
                    OnPropertyChanged(nameof(OriginY));
                    Layout.Origin = new PointD(Layout.Origin.X, intVal);
                }
            }
        }

        #region selection bools
        protected bool _flatChecked;
        public bool FlatTopChecked
        {
            get => _flatChecked;
            set
            {
                if (value == _flatChecked) return;
                _flatChecked = value;
                OnPropertyChanged(nameof(FlatTopChecked));
                if (value == false) return;
                Layout.HexStyle = Hex.Style.FlatTop;
                PointTopChecked = false;
            }
        }

        protected bool _pointChecked;
        public bool PointTopChecked
        {
            get => _pointChecked;
            set
            {
                if (value == _pointChecked) return;
                _pointChecked = value;
                OnPropertyChanged(nameof(PointTopChecked));
                if (value == false) return;
                Layout.HexStyle = Hex.Style.PointyTop;
                FlatTopChecked = false;
            }
        }
        #endregion selection bools

        #region collections
        private ObservableCollection<Hex> _hexes = [];
        public ObservableCollection<Hex> Hexes
        {
            get => _hexes;
            protected set
            {
                _hexes = value;
                OnPropertyChanged(nameof(Hexes));
            }
        }

        protected ObservableCollection<HexEdge> _hexEdges = [];
        public ObservableCollection<HexEdge> HexEdges
        {
            get => _hexEdges;
            private set
            {
                _hexEdges = value;
                OnPropertyChanged(nameof(HexEdges));
            }
        }

        public ObservableCollection<HexEdge> CursorSelection = [];
        #endregion collections

        protected HexCoordinates? _highlightedHex;
        public HexCoordinates? HighlightedHex
        {
            get => _highlightedHex;
            set
            {
                if (value == _highlightedHex) return;
                _highlightedHex = value;
                UpdateCursorSelection();
                OnPropertyChanged(nameof(HighlightedHex));
            }
        }

        protected HexVm()
        {
            IncreaseCmd = new(this);
            DecreaseCmd = new(this);
        }

        public (double, double) GetScreenCoordinates(HexCoordinates coords)
        {
            var loc = Layout.GetHexLocation(coords);
            return (loc.X, loc.Y);
        }

        public abstract void UpdateCursorSelection(double x, double y);

        protected virtual void UpdateCursorSelection()
        {
            if (HighlightedHex is null)
            {
                CursorSelection = [];
            }
            else
            {
                var edges = Layout.GetActualHexEdges(HighlightedHex);
                CursorSelection = new(edges);
            }
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected virtual void HexViewModel_HexLayoutChanged(object? sender,
                                                             HexLayoutChangedEventArgs e)
        {
            Hexes = new(Layout.Hexes.Values);
            HexEdges = new(Layout.Edges);
        }
    }
}
