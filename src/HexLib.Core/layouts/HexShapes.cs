using System;
using System.Collections.Generic;
using System.Text;
using static HexLib.Core.HexLayout;

namespace HexLib.Core
{
    /// <summary>Abstraction of shape-based operations.</summary>
    public interface IHexShapes
    {
        bool AddShape(IHexShape shape);
        IHexShape? GetShape(HexShapeId id);
        IReadOnlyList<IHexShape> GetAllShapes();
        void RemoveShape(HexShapeId id);
    }

    /// <summary> Implementation of IHexShapes. </summary>
    public class HexShapes : IHexShapes
    {
        private readonly Dictionary<HexShapeId, IHexShape> _shapes = [];

        public IReadOnlyList<IHexShape> GetAllShapes() => [.. _shapes.Values];

        public bool AddShape(IHexShape shape)
        {
            bool exists = false;
            if (_shapes.TryGetValue(shape.ShapeId, out var _))
            {
                _shapes.Remove(shape.ShapeId);
                exists = true;
            }
            shape.Update();
            _shapes.Add(shape.ShapeId, shape);
            return exists;
        }

        public IHexShape? GetShape(HexShapeId id)
        {
            if (_shapes.TryGetValue(id, out var shape))
            {
                return shape;
            }
            return null;
        }

        public void RemoveShape(HexShapeId id)
        {
            if (!_shapes.ContainsKey(id)) return;
            _shapes.Remove(id);
        }
    }
}
