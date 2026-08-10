using System;
using System.Collections.Generic;
using System.Text;

namespace HexLib.Core
{
    /// <summary>Abstraction of layout dimensions & measurements: hex style, size, overall plan.</summary>
    public interface IHexTopology
    {
        Hex.Style HexStyle { get; set; }
        PointD HexSize { get; set; }
        RectD Plan { get; set; }
        public IHexReadOnlyVariables Variables { get; }
    }

    public interface IHexReadOnlyTopology
    {
        Hex.Style HexStyle { get; }
        public IHexReadOnlyVariables Variables { get; }
        PointD HexSize { get; }
        RectD Plan { get; }
    }

    /// <summary>Implementation of IHexTopology.</summary>
    public class HexTopology : IHexTopology, IHexReadOnlyTopology
    {
        public event EventHandler<HexLayoutChangedEventArgs>? HexLayoutChanged;

        public IHexReadOnlyVariables Variables { get => _vars as IHexReadOnlyVariables; }
        private readonly IHexVariables _vars;

        public Hex.Style HexStyle
        {
            get => _hexStyle;
            set
            {   //Validation
                if (_hexStyle == value) return;
                //Update self
                var storeValue = _hexStyle;
                _hexStyle = value;
                //Update others
                _vars.Update(value);
                HexWidth = HexSize.X * _vars.HX;
                HexHeight = HexSize.Y * _vars.HY;
                HexLayoutChangedEventArgs args = new()
                {
                    ChangeType = HexLayout.ChangeType.PropertyUpdated,
                    PropertyType = typeof(Hex.Style),
                    OldValue = storeValue,
                    NewValue = value
                };
                //if (value == Hex.Style.FlatTop)
                //{
                //    Rotate(1, null, false);
                //}
                //else
                //{
                //    Rotate(-1, null, false);
                //}
                OnHexTopologyChanged(args);
            }
        }
        private Hex.Style _hexStyle;

        public PointD HexSize
        {
            get => _hexSize;
            set
            {   //Validation
                if (value == _hexSize
                 || value.X == 0
                 || value.Y == 0) { return; } //TODO: error handling?
                //Update self
                var storeValue = _hexSize;
                _hexSize = value;
                //Update others
                HexWidth = value.X * _vars.HX;
                HexHeight = value.Y * _vars.HY;
                HexLayoutChangedEventArgs args = new()
                {
                    ChangeType = HexLayout.ChangeType.PropertyUpdated,
                    PropertyType = typeof(PointD),
                    PropertyName = nameof(HexSize),
                    OldValue = storeValue,
                    NewValue = value
                };
                OnHexTopologyChanged(args);
            }
        }
        private PointD _hexSize;

        public RectD Plan
        {
            get => _plan;
            set
            {   //Validation
                if (value == _plan
                 || value.Size.X < 1
                 || value.Size.Y < 1) return;
                //Update self
                var storeValue = _plan;
                _plan = value;
                //Update others                
                HexLayoutChangedEventArgs args = new()
                {
                    ChangeType = HexLayout.ChangeType.PropertyUpdated,
                    PropertyType = typeof(PointD),
                    PropertyName = nameof(Plan),
                    OldValue = storeValue,
                    NewValue = value
                };
                OnHexTopologyChanged(args);
            }
        }
        private RectD _plan;
        
        public double HexWidth { get; private set; }
        public double HexHeight { get; private set; }

        public HexTopology(Hex.Style style, PointD hexSize, RectD layout, IHexVariables vars)
        {
            _vars     = vars;
            _hexStyle = style;
            _hexSize  = hexSize;
            _plan = layout;
            HexWidth  = _hexSize.X * _vars.HX;
            HexHeight = _hexSize.Y * _vars.HY;
        }

        protected virtual void OnHexTopologyChanged(HexLayoutChangedEventArgs args)
        {
            HexLayoutChanged?.Invoke(this, args);
        }
    }
}