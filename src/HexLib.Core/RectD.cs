using System;
using System.Collections.Generic;
using System.Text;

namespace HexLib.Core
{
    /// <summary>
    /// Represents a rectangle measured using <see cref="PointD"/> units.
    /// </summary>
    public readonly record struct RectD
    {
        /// <summary>
        /// Start location of rect
        /// </summary>
        public PointD Origin { get; }

        /// <summary>
        /// Width & height of rect
        /// </summary>
        public PointD Size { get; }

        /// <summary>
        /// End location of rect
        /// </summary>
        public PointD End { get => Origin + Size; }

        /// <summary>
        /// Internal area covered by rect
        /// </summary>
        public Double Area { get => Size.X * Size.Y; }

        /// <summary>
        /// Full outside length of rect
        /// </summary>
        public Double Perimeter { get=> Size.X * 2 + Size.Y * 2; }

        public RectD(PointD origin, PointD size)
        {
            if (size.X >= 0.0 && size.Y >= 0.0)
            {
                Origin = origin;
                Size = size;
                return;
            }
            var end = origin + size;
            Origin = new(Math.Min(origin.X, end.X), Math.Min(origin.Y, end.Y));
            Size = new(Math.Abs(size.X), Math.Abs(size.Y));
        }

        public RectD(double originX, double originY, double sizeX, double sizeY) : 
            this(new(originX, originY), new(sizeX, sizeY)) { }

        /// <summary>
        /// Get a default value of RectD
        /// </summary>
        /// <returns>A new instance of RectD initialised to origin = 0,0 size = 1,1</returns>
        public static RectD Default => new(new(0, 0), new(1.0, 1.0));
    }
}
