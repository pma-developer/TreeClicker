using Data;
using ScriptableObjects;
using UnityEngine;
using Utils;

namespace Controllers
{
    public class GameController : IDisposable
    {
        private readonly TreeView _treeView;
        private readonly MainScreenView _mainScreenView;
        private readonly PlayerResourcesData _resources;
        private readonly InventoryData _inventory;
        private readonly GameConfig _config;
        private readonly IDisposable _equipmentSubscription;

        public GameController(TreeView treeView, MainScreenView mainScreenView, PlayerResourcesData resources,
            InventoryData inventory, GameConfig config)
        {
            _treeView = treeView;
            _mainScreenView = mainScreenView;
            _resources = resources;
            _inventory = inventory;
            _config = config;

            _equipmentSubscription = inventory.Equipment.Subscribe(equipment =>
            {
                int logsPerClick = GameConstants.BaseLogsPerClick;
                int dropChance = config.DropChance;
                foreach (var id in equipment)
                {
                    if (id is not ItemId itemId)
                        continue;

                    var item = config.Items.GetItem(itemId);
                    logsPerClick += item.LogsPerClickBonus;
                    dropChance += item.DropChanceBonus;
                }
                resources.Stats.Value = (logsPerClick, dropChance);
            });

            _treeView.Clicked += ChopTree;
            _mainScreenView.PlayAgainClicked += PlayAgain;
        }

        private void ChopTree(Vector2 _)
        {
            if (_resources.GoalReached)
                return;

            _resources.Logs.Value += _resources.Stats.Value.LogsPerClick;
            if (!_resources.GoalReached)
                RollItemDrop();
        }

        private void RollItemDrop()
        {
            if (_inventory.IsFull || Random.Range(0, 100) >= _resources.Stats.Value.DropChance)
                return;

            var id = _config.Items.GetRandomItemId(_config.RollRarity());

            if (_inventory.TryAddItem(id))
                _inventory.LatestDrop.Value = id;
        }

        private void PlayAgain()
        {
            _inventory.Reset();
            _resources.Logs.Value = 0;
        }

        public void Dispose()
        {
            _equipmentSubscription.Dispose();
            _treeView.Clicked -= ChopTree;
            _mainScreenView.PlayAgainClicked -= PlayAgain;
        }
    }
}
