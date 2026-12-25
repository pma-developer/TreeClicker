using System.Linq;
using Data;
using Utils;

namespace Controllers
{
    public class InventoryPopupController : IDisposable
    {
        private readonly MainScreenView _mainScreen;
        private readonly InventoryPopupView _popup;
        private readonly InventoryData _inventory;
        private readonly ItemsConfig _itemsConfig;
        private readonly PlayerResourcesData _resources;
        private readonly CompositeDisposable _subscriptions = new();

        public InventoryPopupController(MainScreenView mainScreen, InventoryPopupView popup,
            InventoryData inventory, ItemsConfig itemsConfig, PlayerResourcesData resources)
        {
            _mainScreen = mainScreen;
            _popup = popup;
            _inventory = inventory;
            _itemsConfig = itemsConfig;
            _resources = resources;

            popup.Initialize(inventory.Items.Count, inventory.Equipment.Count);
            mainScreen.InventoryClicked += Open;
            popup.SlotClicked += inventory.SelectSlot;
            popup.Closed += inventory.ClearSelection;
            popup.EquipClicked += inventory.MoveSelected;
            popup.SellClicked += Sell;
            popup.SellAllClicked += SellAll;

            inventory.Items.Subscribe(_ => RefreshItems()).AddTo(_subscriptions);
            inventory.Equipment.Subscribe(_ => RefreshEquipment()).AddTo(_subscriptions);
            inventory.SelectedSlot.Subscribe(_ => RefreshSelection()).AddTo(_subscriptions);
            resources.Logs.Subscribe(_ =>
            {
                if (resources.GoalReached)
                    popup.Close();
            }).AddTo(_subscriptions);
        }

        private void Open()
        {
            if (!_resources.GoalReached)
                _popup.Open();
        }

        private ItemConfig GetItem(ItemId? id) => id.HasValue ? _itemsConfig.GetItem(id.Value) : null;

        private void RefreshItems()
        {
            for (int i = 0; i < _inventory.Items.Count; i++)
                _popup.SetItem(i, GetItem(_inventory.Items[i]));

            bool hasItems = _inventory.Items.Any(id => id.HasValue);
            _popup.SetSellAll(hasItems, GetAllItemsSellPrice());
            RefreshSelection();
        }

        private int GetAllItemsSellPrice()
        {
            return _inventory.Items.Sum(id => GetItem(id)?.SellPrice ?? 0);
        }

        private void RefreshEquipment()
        {
            for (int i = 0; i < _inventory.Equipment.Count; i++)
                _popup.SetEquipment(i, GetItem(_inventory.Equipment[i]));
        }

        private void RefreshSelection()
        {
            _popup.SetSelection(_inventory.SelectedSlot.Value?.Index, _inventory.IsEquipped,
                GetItem(_inventory.SelectedItem), _inventory.CanMove);
        }

        private void Sell()
        {
            int sellPrice = _itemsConfig.GetItem(_inventory.SelectedItem.Value).SellPrice;
            _inventory.RemoveSelected();
            _resources.Logs.Value += sellPrice;
        }

        private void SellAll()
        {
            int allItemsSellPrice = GetAllItemsSellPrice();
            _inventory.ClearItems();
            _resources.Logs.Value += allItemsSellPrice;
        }

        public void Dispose()
        {
            _mainScreen.InventoryClicked -= Open;
            _popup.SlotClicked -= _inventory.SelectSlot;
            _popup.Closed -= _inventory.ClearSelection;
            _popup.EquipClicked -= _inventory.MoveSelected;
            _popup.SellClicked -= Sell;
            _popup.SellAllClicked -= SellAll;
            _subscriptions.Dispose();
        }
    }
}
