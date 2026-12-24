using System;
using System.Collections;
using System.Collections.Generic;

namespace Utils
{
    public class ReactiveList<T> : IReadOnlyList<T>, IDisposable
    {
        private readonly List<T> _items = new();
        private event Action<IReadOnlyList<T>> Changed;

        public int Count => _items.Count;

        public T this[int index]
        {
            get => _items[index];
            set
            {
                if (EqualityComparer<T>.Default.Equals(_items[index], value))
                    return;

                _items[index] = value;
                Changed?.Invoke(this);
            }
        }

        public int? IndexOf(T item)
        {
            int index = _items.IndexOf(item);
            return index >= 0 ? index : null;
        }

        public void Add(T item)
        {
            _items.Add(item);
            Changed?.Invoke(this);
        }

        public bool Remove(T item)
        {
            if (!_items.Remove(item))
                return false;

            Changed?.Invoke(this);
            return true;
        }

        public void RemoveAt(int index)
        {
            _items.RemoveAt(index);
            Changed?.Invoke(this);
        }

        public void Clear()
        {
            if (_items.Count == 0)
                return;

            _items.Clear();
            Changed?.Invoke(this);
        }

        public IDisposable Subscribe(Action<IReadOnlyList<T>> listener)
        {
            Changed += listener;
            listener(this);
            return new Subscription(() => Changed -= listener);
        }

        public IEnumerator<T> GetEnumerator() => _items.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public void Dispose()
        {
            Changed = null;
        }
    }
}
