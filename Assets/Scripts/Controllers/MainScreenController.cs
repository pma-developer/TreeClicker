using Utils;

namespace Controllers
{
    public class MainScreenController : IDisposable
    {
        private readonly CompositeDisposable _subscriptions = new();

        public MainScreenController(MainScreenView view, PlayerResourcesData resources, InventoryData inventory, ItemsConfig itemsConfig)
        {
            resources.Logs.Subscribe(logs =>
                view.SetProgress(logs, resources.LogGoal, resources.GoalReached)).AddTo(_subscriptions);
            inventory.LatestDrop.Subscribe(id =>
                view.SetLatestDrop(id.HasValue ? itemsConfig.GetItem(id.Value) : null)).AddTo(_subscriptions);
        }

        public void Dispose()
        {
            _subscriptions.Dispose();
        }
    }
}
