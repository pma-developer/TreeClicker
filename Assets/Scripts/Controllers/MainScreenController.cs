using Utils;

namespace Controllers
{
    public class MainScreenController : IDisposable
    {
        private readonly MainScreenView _view;
        private readonly PlayerResourcesData _resources;
        private readonly IDisposable _logsSubscription;

        public MainScreenController(MainScreenView view, PlayerResourcesData resources)
        {
            _view = view;
            _resources = resources;
            _view.TreeClicked += OnTreeClicked;
            _logsSubscription = _resources.Logs.Subscribe(_view.SetLogs);
        }

        private void OnTreeClicked()
        {
            _resources.Logs.Value++;
        }

        public void Dispose()
        {
            _view.TreeClicked -= OnTreeClicked;
            _logsSubscription.Dispose();
        }
    }
}
