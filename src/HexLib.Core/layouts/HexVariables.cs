using System;
using System.Collections.Generic;
using System.Text;

namespace HexLib.Core
{
    /// <summary>
    /// A record of variables used in computing hex values that depend on the hex's orientation style.
    /// </summary>
    /// <remarks>
    /// Used to abstract away setting/retrieving important variables for the <see cref="HexLayout"/> class.
    /// </remarks>
    public interface IHexVariables : IHexReadOnlyVariables
    {
        /// <summary>Resets the variables according to the style.</summary>
        /// <param name="style">The hex orientation style to use.</param>
        void Update(Hex.Style style);
    }

    public interface IHexReadOnlyVariables
    {
        double F0 { get; }
        double F1 { get; }
        double F2 { get; }
        double F3 { get; }
        double B0 { get; }
        double B1 { get; }
        double B2 { get; }
        double B3 { get; }
        double TH { get; }
        double HX { get; }
        double HY { get; }
        double BX { get; }
        double BY { get; }
        PointD BXY { get; }

        PointD[] CornerOffsets { get; }

        /// <summary>Maps a hex's immediate neighbours to an index.</summary>
        /// <remarks>
        /// Indices start from the top-right edge and increase clockwise.
        /// </remarks>
        Dictionary<HexCoordinates, int> DirectionIndex { get; }
    }

    /// <summary>Implementation of IHexVariables.</summary>
    public record HexVariables : IHexVariables
    {
        private Hex.Style _style;

        public double F0 { get; private set; } //TODO: descriptions of these
        public double F1 { get; private set; }
        public double F2 { get; private set; }
        public double F3 { get; private set; }
        public double B0 { get; private set; }
        public double B1 { get; private set; }
        public double B2 { get; private set; }
        public double B3 { get; private set; }
        public double TH { get; private set; }  //Starting angle (theta)
        public double HX { get; private set; }  //Hex width coefficient
        public double HY { get; private set; }  //Hex height coefficient
        public double BX { get; private set; }  //Bump X
        public double BY { get; private set; }  //Bump Y
        public PointD BXY { get; private set; }

        public PointD[] CornerOffsets { get; private set; } = [];

        public Dictionary<HexCoordinates, int> DirectionIndex { get; private set; } = [];

        public HexVariables(Hex.Style style)
        {
            Update(style);
        }

        //TODO: This could/should happen automatically. Subscribe to HexLayoutChanged.
        public void Update(Hex.Style style)
        {
            _style = style;
            Update();
        }

        private void Update()
        {
            SetVariables();
            CornerOffsets = GetCornerOffsets();
            DirectionIndex = GetDirections();
        }

        private void SetVariables()
        {
            switch (_style)
            {
                case Hex.Style.FlatTop:
                    F0 = 3.0 / 2.0;
                    F1 = 0.0;
                    F2 = Math.Sqrt(3.0) / 2.0;
                    F3 = Math.Sqrt(3.0);
                    B0 = 2.0 / 3.0;
                    B1 = 0.0;
                    B2 = -1.0 / 3.0;
                    B3 = Math.Sqrt(3.0) / 3.0;
                    TH = -1.0;
                    HX = 2.0;
                    HY = Math.Sqrt(3.0);
                    BX = 0.75;
                    BY = 0.5;
                    break;

                case Hex.Style.PointyTop:
                    F0 = Math.Sqrt(3.0);
                    F1 = Math.Sqrt(3.0) / 2.0;
                    F2 = 0.0;
                    F3 = 3.0 / 2.0;
                    B0 = Math.Sqrt(3.0) / 3.0;
                    B1 = -1.0 / 3.0;
                    B2 = 0.0;
                    B3 = 2.0 / 3.0;
                    TH = -0.5;
                    HX = Math.Sqrt(3.0);
                    HY = 2.0;
                    BX = 0.5;
                    BY = 0.75;
                    break;

                default:
                    F0 = 0.0;
                    F1 = 0.0;
                    F2 = 0.0;
                    F3 = 0.0;
                    B0 = 0.0;
                    B1 = 0.0;
                    B2 = 0.0;
                    B3 = 0.0;
                    TH = 0.0;
                    BX = 0.0;
                    BY = 0.0;
                    break;
            }
            BXY = new(BX, BY);
        }

        private PointD[] GetCornerOffsets()
        {
            PointD[] results = new PointD[6];
            for (int i = 0; i < 6; i++)
            {
                double angle = 2.0 * Math.PI * (TH + i) / 6;
                results[i] = new PointD(Math.Cos(angle), Math.Sin(angle));
            }
            return results;
        }

        private Dictionary<HexCoordinates, int> GetDirections()
        {
            Dictionary<HexCoordinates, int> dict = [];
            RotatingList<HexCoordinates> dirs = [.. Hex.Directions];
            if (_style == Hex.Style.PointyTop) dirs.Rotate();
            for(int i = 0; i < 6; i++)
            {
                dict.Add(dirs[i], i);
            }
            return dict;

            //return _style switch
            //{
            //    Hex.Style.FlatTop => new()
            //    {
            //        { new HexCoordinates(1, -1, 0), 0},
            //        { new HexCoordinates(1, 0, -1), 1},
            //        { new HexCoordinates(0, 1, -1), 2},
            //        { new HexCoordinates(-1, 1, 0), 3},
            //        { new HexCoordinates(-1, 0, 1), 4},
            //        { new HexCoordinates(0, -1, 1), 5},
            //    },
            //    Hex.Style.PointyTop => new()
            //    {
            //        { new HexCoordinates(1, 0, -1), 0},
            //        { new HexCoordinates(0, 1, -1), 1},
            //        { new HexCoordinates(-1, 1, 0), 2},
            //        { new HexCoordinates(-1, 0, 1), 3},
            //        { new HexCoordinates(0, -1, 1), 4},
            //        { new HexCoordinates(1, -1, 0), 5},
            //    },
            //    _ => [],
            //};
        }
    }
}
