using Data;
using UnityEngine;
using Utils;

namespace Controllers
{
    public class MainScreenController : IDisposable
    {
        private readonly MainScreenView _view;
        private readonly TreeView _tree;
        private readonly PlayerResourcesData _resources;
        private readonly InventoryData _inventory;
        private readonly ItemsConfig _itemsConfig;
        private readonly FloatingTextController _floatingText;
        private readonly CompositeDisposable _subscriptions = new();

        public MainScreenController(MainScreenView view, TreeView tree, PlayerResourcesData resources,
            InventoryData inventory, ItemsConfig itemsConfig, FloatingTextController floatingText)
        {
            _view = view;
            _tree = tree;
            _resources = resources;
            _inventory = inventory;
            _itemsConfig = itemsConfig;
            _floatingText = floatingText;

            tree.Clicked += ShowLogs;
            inventory.ItemDropped += ShowDrop;
            view.PlayAgainClicked += floatingText.Clear;

            resources.Logs.Subscribe(logs =>
                view.SetProgress(logs, resources.LogGoal, resources.GoalReached)).AddTo(_subscriptions);
            resources.Stats.Subscribe(stats =>
                view.SetStats(stats.LogsPerClick, stats.DropChance)).AddTo(_subscriptions);
            inventory.Items.Subscribe(_ => floatingText.SetWarning(inventory.IsFull
                ? "Inventory full — free a slot to resume drops."
                : null)).AddTo(_subscriptions);
        }

        private void ShowLogs(Vector2 screenPosition)
        {
            if (!_resources.GoalReached)
                _floatingText.Show($"+{_resources.Stats.Value.LogsPerClick}", screenPosition);
        }

        private void ShowDrop(ItemId id)
        {
            var item = _itemsConfig.GetItem(id);
            _floatingText.ShowNotification($"{item.Rarity} {item.DisplayName} found!");
        }

        public void Dispose()
        {
            _tree.Clicked -= ShowLogs;
            _inventory.ItemDropped -= ShowDrop;
            _view.PlayAgainClicked -= _floatingText.Clear;
            _subscriptions.Dispose();
        }
    }
}
