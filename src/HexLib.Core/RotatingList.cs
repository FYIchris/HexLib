using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace HexLib.Core
{
    /// <summary>A collection that maintains a list of items that can be rotated through.</summary>
    public struct RotatingList<T> : IEnumerable<T>
    {
        private readonly List<T> _items = [];
        private int _offset = 0;

        public readonly void Add(T item) => _items.Add(item);
        public readonly void Add(List<T> items) => _items.AddRange(items);
        public readonly bool Remove(T item) => _items.Remove(item);
        public readonly bool RemoveAt(int index) => Remove(_items[index]);
        public readonly void Clear() => _items.Clear();

        /// <summary>Rotate the current collection.</summary>
        /// <param name="steps">The number of rotations to occur.</param>
        /// <remarks>+ve steps rotates items right to left, -ve does opposite.</remarks>
        public void Rotate(int steps = 1)
        {
            if (steps == 0) return;
            _offset = RotateIndex(steps);
        }

        private readonly int RotateIndex(int i)
        {
            var count = _items.Count;

            if (count == 0) return 0;

            if (i > -1) return (_offset + i) % count;

            return ((_offset + i) % count + count) % count;
        }

        public RotatingList() { }
        public RotatingList(IReadOnlyList<T> items)
        {
            _items.AddRange(items);
        }

        /// <summary>Returns the item at the specified index.</summary>
        /// <param name="index">The index of the item to return.</param>
        /// <exception cref="InvalidOperationException"></exception>
        /// <remarks>
        /// Specifying an index out of bounds will cause the index to loop back to the start.
        /// Negative indices are permitted.
        /// </remarks>
        public readonly T this[int index]
        {
            get
            {
                if (_items.Count == 0) throw new InvalidOperationException();
                return _items[RotateIndex(index)];
            }
        }

        public readonly IEnumerator<T> GetEnumerator()
        {
            for (int i=0; i < _items.Count; i++)
            {
                yield return _items[RotateIndex(i)];
            }
        }
        readonly IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
