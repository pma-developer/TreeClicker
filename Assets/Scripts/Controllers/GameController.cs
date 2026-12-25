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

        public event System.Action GameRestart;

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
            _mainScreenView.PlayAgainClicked += Restart;
        }

        private void ChopTree(Vector2 _)
        {
            _resources.Logs.Value += _resources.Stats.Value.LogsPerClick;
            RollItemDrop();
        }

        private void RollItemDrop()
        {
            if (_inventory.IsFull || Random.Range(0, 100) >= _resources.Stats.Value.DropChance)
                return;

            var id = _config.Items.GetRandomItemId(_config.RollRarity());
            _inventory.AddDrop(id);
        }

        private void Restart()
        {
            _inventory.Reset();
            _resources.Logs.Value = 0;
            GameRestart?.Invoke();
        }

        public void Dispose()
        {
            _equipmentSubscription.Dispose();
            _treeView.Clicked -= ChopTree;
            _mainScreenView.PlayAgainClicked -= Restart;
        }
    }
}
