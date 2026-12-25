using System.Linq;
using Data;
using Utils;

namespace Controllers
{
    public class InventoryPopupController : IDisposable
    {
        private readonly SoundController _sounds;
        private readonly MainScreenView _mainScreen;
        private readonly InventoryPopupView _popup;
        private readonly InventoryData _inventory;
        private readonly ItemsConfig _itemsConfig;
        private readonly PlayerResourcesData _resources;
        private readonly GameController _game;
        private readonly CompositeDisposable _subscriptions = new();

        public InventoryPopupController(MainScreenView mainScreen, InventoryPopupView popup,
            InventoryData inventory, ItemsConfig itemsConfig, PlayerResourcesData resources, GameController game,
            SoundController sounds)
        {
            _sounds = sounds;
            _mainScreen = mainScreen;
            _popup = popup;
            _inventory = inventory;
            _itemsConfig = itemsConfig;
            _resources = resources;
            _game = game;

            popup.Initialize(inventory.Items.Count, inventory.Equipment.Count);
            mainScreen.InventoryClicked += popup.Open;
            mainScreen.InventoryClicked += PlayClick;
            game.GameRestart += popup.Close;
            popup.SlotClicked += SelectSlot;
            popup.Closed += inventory.ClearSelection;
            popup.Closed += PlayClick;
            popup.EquipClicked += MoveSelected;
            popup.SellClicked += Sell;
            popup.SellAllClicked += SellAll;

            inventory.Items.Subscribe(_ => RefreshItems()).AddTo(_subscriptions);
            inventory.Equipment.Subscribe(_ => RefreshEquipment()).AddTo(_subscriptions);
            inventory.SelectedSlot.Subscribe(_ => RefreshSelection()).AddTo(_subscriptions);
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

        private void PlayClick() => _sounds.Play(SoundType.Click);

        private void SelectSlot(int index, bool equipped)
        {
            _inventory.SelectSlot(index, equipped);
            _sounds.Play(SoundType.Select);
        }

        private void MoveSelected()
        {
            _inventory.MoveSelected();
            _sounds.Play(SoundType.Equip);
        }

        private void Sell()
        {
            int sellPrice = _itemsConfig.GetItem(_inventory.SelectedItem.Value).SellPrice;
            _inventory.RemoveSelected();
            AwardSale(sellPrice);
        }

        private void SellAll()
        {
            int allItemsSellPrice = GetAllItemsSellPrice();
            _inventory.ClearItems();
            AwardSale(allItemsSellPrice);
        }

        private void AwardSale(int price)
        {
            _resources.Logs.Value += price;
            if (!_resources.GoalReached)
                _sounds.Play(SoundType.Sell);
        }

        public void Dispose()
        {
            _mainScreen.InventoryClicked -= _popup.Open;
            _mainScreen.InventoryClicked -= PlayClick;
            _game.GameRestart -= _popup.Close;
            _popup.SlotClicked -= SelectSlot;
            _popup.Closed -= _inventory.ClearSelection;
            _popup.Closed -= PlayClick;
            _popup.EquipClicked -= MoveSelected;
            _popup.SellClicked -= Sell;
            _popup.SellAllClicked -= SellAll;
            _subscriptions.Dispose();
        }
    }
}
