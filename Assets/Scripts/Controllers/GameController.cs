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

        public GameController(TreeView treeView, MainScreenView mainScreenView, PlayerResourcesData resources,
            InventoryData inventory, GameConfig config)
        {
            _treeView = treeView;
            _mainScreenView = mainScreenView;
            _resources = resources;
            _inventory = inventory;
            _config = config;

            _treeView.Clicked += ChopTree;
            _mainScreenView.PlayAgainClicked += PlayAgain;
        }

        private void ChopTree()
        {
            if (_resources.GoalReached)
                return;

            _resources.Logs.Value++;
            RollItemDrop();
        }

        private void RollItemDrop()
        {
            if (_inventory.IsFull || Random.Range(0, 100) >= _config.DropChance)
                return;

            int roll = Random.Range(0, 100);
            
            // make rarity chances config
            var rarity = roll < 60 ? Rarity.Common : roll < 90 ? Rarity.Rare : Rarity.Epic;
            var id = _config.Items.GetRandomItemId(rarity);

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
            _treeView.Clicked -= ChopTree;
            _mainScreenView.PlayAgainClicked -= PlayAgain;
        }
    }
}
