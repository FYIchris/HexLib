using HexLib.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text;

namespace HexLib.Demo.ViewModels
{
    public class HexBlobVm : HexVm, INotifyPropertyChanged
    {
        protected override HexBlob Layout { get; }

        public readonly HashSet<HexCoordinates> CurrentHexes = [];

        public HexBlobVm()
        {
            _hexSize = new Point(30, 30);
            _layoutSize = new Point(1, 1);
            _origin = new Point(375, 250);
            _flatChecked = true;
            var style = Hex.Style.FlatTop;

            HexLayoutConfig config = new(_hexSize, _layoutSize, Hex.Units.Points, style, _origin);

            Layout = new(config);
            Hexes = new(Layout.Hexes.Values);
            _hexEdges = new(Layout.Edges);

            Layout.HexLayoutChanged += HexViewModel_HexLayoutChanged;
        }

        public void AddHex()
        {

        }

        public void RemoveHex()
        {

        }

        public bool ContainsHighlightedHex
        {
            get => HighlightedHex is not null && CurrentHexes.Contains(HighlightedHex);
        }

        public override void UpdateCursorSelection(double x, double y)
        {
            HighlightedHex = Layout.GetHexCoordinates(x, y);
        }

        protected override void UpdateCursorSelection()
        {
            CursorSelection = HighlightedHex is null
                ? []
                : new(Layout.GetHexEdges(HighlightedHex));
        }

        protected override void HexViewModel_HexLayoutChanged(object? sender,
                                                              HexLayoutChangedEventArgs e)
        {
            base.HexViewModel_HexLayoutChanged(sender, e);
            switch (e.ChangeType)
            {
                case HexLayout.ChangeType.HexesAdded:
                    foreach (var hex in e.HexesAdded) CurrentHexes.Add(hex.Coordinates); break;
                case HexLayout.ChangeType.HexesRemoved:
                    foreach (var hex in e.HexesRemoved) CurrentHexes.Remove(hex.Coordinates); break;
                case HexLayout.ChangeType.HexesRemovedAll:
                    CurrentHexes.Clear(); break;
                case HexLayout.ChangeType.PropertyUpdated:
                    switch (e.PropertyName)
                    {
                        //case nameof(BoundaryOrigin):
                        //case nameof(BoundarySize):
                        //    BoundarySize = Layout.BoundarySize;
                        //    BoundaryOrigin = Layout.BoundaryOrigin;
                        //    break;
                    }
                    break;
            }
        }
    }
}
