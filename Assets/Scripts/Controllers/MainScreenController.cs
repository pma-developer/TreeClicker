using Utils;

namespace Controllers
{
    public class MainScreenController : IDisposable
    {
        private readonly IDisposable _logsSubscription;

        public MainScreenController(MainScreenView view, PlayerResourcesData resources)
        {
            _logsSubscription = resources.Logs.Subscribe(logs =>
                view.SetProgress(logs, resources.LogGoal, resources.GoalReached));
        }

        public void Dispose()
        {
            _logsSubscription.Dispose();
        }
    }
}
