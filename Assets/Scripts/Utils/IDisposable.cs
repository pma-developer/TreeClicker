using System;

namespace Utils
{
    public interface IDisposable
    {
        void Dispose();
    }

    public static class DisposableExtensions
    {
        public static void AddTo(this IDisposable subscription, CompositeDisposable disposables)
        {
            disposables.Add(subscription);
        }
    }

    internal sealed class Subscription : IDisposable
    {
        private Action _unsubscribe;

        public Subscription(Action unsubscribe)
        {
            _unsubscribe = unsubscribe;
        }

        public void Dispose()
        {
            _unsubscribe?.Invoke();
            _unsubscribe = null;
        }
    }
}
