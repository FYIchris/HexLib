using System;
using System.Collections.Generic;
using System.Text;

namespace HexLib.Core
{
    public class HexLayoutChangedEventArgs(HexLayout.ChangeType? type = null,
                                       List<Hex>? hexesAdded = null,
                                       List<Hex>? hexesRemoved = null,
                                       List<HexShapeId>? shapesAdded = null,
                                       List<HexShapeId>? shapesRemoved = null,
                                       string? propertyName = null,
                                       Type? propertyType = null,
                                       object? oldValue = null,
                                       object? newValue = null) : EventArgs
    {
        public HexLayout.ChangeType ChangeType { get; set; } = type ??= HexLayout.ChangeType.None;

        public IReadOnlyList<Hex> HexesAdded { get; set; } = hexesAdded ??= [];
        public IReadOnlyList<Hex> HexesRemoved { get; set; } = hexesRemoved ??= [];

        public IReadOnlyList<HexShapeId> ShapesAdded { get; set; } = shapesAdded ??= [];
        public IReadOnlyList<HexShapeId> ShapesRemoved { get; set; } = shapesRemoved ??= [];

        public string PropertyName { get; set; } = propertyName ??= string.Empty;
        public Type PropertyType { get; set; } = propertyType ??= typeof(object);
        public object OldValue { get; set; } = oldValue ??= new();
        public object NewValue { get; set; } = newValue ??= new();

        public static HexLayoutChangedEventArgs EmptyArgs => new(HexLayout.ChangeType.None);
    }
}
