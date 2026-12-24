using System.Collections.Generic;

namespace Utils
{
    public class CompositeDisposable : IDisposable
    {
        private readonly List<IDisposable> _subscriptions = new();

        public void Add(IDisposable subscription)
        {
            _subscriptions.Add(subscription);
        }

        public void Dispose()
        {
            foreach (var subscription in _subscriptions)
                subscription.Dispose();

            _subscriptions.Clear();
        }
    }
}
