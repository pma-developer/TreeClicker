using System;
using System.Collections.Generic;

namespace Utils
{
    public class ReactiveProperty<T> : IDisposable
    {
        private T _value;
        private event Action<T> Changed;

        public ReactiveProperty(T initialValue = default)
        {
            _value = initialValue;
        }

        public T Value
        {
            get => _value;
            set
            {
                if (EqualityComparer<T>.Default.Equals(_value, value))
                    return;

                _value = value;
                Changed?.Invoke(_value);
            }
        }

        public IDisposable Subscribe(Action<T> listener)
        {
            Changed += listener;
            listener(_value);
            return new Subscription(() => Changed -= listener);
        }

        public void Dispose()
        {
            Changed = null;
        }
    }
}
