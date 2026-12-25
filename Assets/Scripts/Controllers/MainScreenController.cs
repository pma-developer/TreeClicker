using Data;
using UnityEngine;
using Utils;

namespace Controllers
{
    public class MainScreenController : IDisposable
    {
        private readonly SoundController _sounds;
        private readonly GameController _game;
        private readonly TreeView _tree;
        private readonly PlayerResourcesData _resources;
        private readonly InventoryData _inventory;
        private readonly ItemsConfig _itemsConfig;
        private readonly FloatingTextController _floatingText;
        private readonly CompositeDisposable _subscriptions = new();

        public MainScreenController(MainScreenView view, TreeView tree, PlayerResourcesData resources,
            InventoryData inventory, ItemsConfig itemsConfig, FloatingTextController floatingText, GameController game,
            SoundController sounds)
        {
            _sounds = sounds;
            _game = game;
            _tree = tree;
            _resources = resources;
            _inventory = inventory;
            _itemsConfig = itemsConfig;
            _floatingText = floatingText;

            tree.Clicked += ShowLogs;
            inventory.ItemDropped += ShowDrop;
            game.GameRestart += OnRestart;

            bool won = false;
            resources.Logs.Subscribe(logs =>
            {
                view.SetProgress(logs, resources.LogGoal, resources.GoalReached);
                if (!won && resources.GoalReached)
                {
                    _sounds.StopAll();
                    _sounds.Play(SoundType.Goal);
                }
                won = resources.GoalReached;
            }).AddTo(_subscriptions);
            resources.Stats.Subscribe(stats =>
                view.SetStats(stats.LogsPerClick, stats.DropChance)).AddTo(_subscriptions);
            inventory.Items.Subscribe(_ => floatingText.SetWarning(inventory.IsFull
                ? "Inventory full — free a slot to resume drops."
                : null)).AddTo(_subscriptions);
        }

        private void OnRestart()
        {
            _floatingText.Clear();
            _sounds.StopAll();
            _sounds.Play(SoundType.Click);
        }

        private void ShowLogs(Vector2 screenPosition)
        {
            if (!_resources.GoalReached)
                _sounds.Play(SoundType.Chop);
            _floatingText.Show($"+{_resources.Stats.Value.LogsPerClick}", screenPosition);
        }

        private void ShowDrop(ItemId id)
        {
            if (!_resources.GoalReached)
                _sounds.Play(SoundType.Drop);
            var item = _itemsConfig.GetItem(id);
            _floatingText.ShowNotification($"{TextUtils.FormatRarity(item.Rarity)} {item.DisplayName} found!");
        }

        public void Dispose()
        {
            _tree.Clicked -= ShowLogs;
            _inventory.ItemDropped -= ShowDrop;
            _game.GameRestart -= OnRestart;
            _subscriptions.Dispose();
        }
    }
}
