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
            resources.Stats.Subscribe(stats =>
                view.SetStats(stats.LogsPerClick, stats.DropChance)).AddTo(_subscriptions);
            inventory.Items.Subscribe(_ => view.SetInventoryFull(inventory.IsFull)).AddTo(_subscriptions);
            inventory.LatestDrop.Subscribe(id =>
                view.SetLatestDrop(id.HasValue ? itemsConfig.GetItem(id.Value) : null)).AddTo(_subscriptions);
        }

        public void Dispose()
        {
            _subscriptions.Dispose();
        }
    }
}
