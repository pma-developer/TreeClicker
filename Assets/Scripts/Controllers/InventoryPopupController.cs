using Utils;

namespace Controllers
{
    public class InventoryPopupController : IDisposable
    {
        private readonly MainScreenView _mainScreen;
        private readonly InventoryPopupView _popup;
        private readonly InventoryData _inventory;
        private readonly ItemsConfig _itemsConfig;
        private readonly CompositeDisposable _subscriptions = new();

        public InventoryPopupController(MainScreenView mainScreen, InventoryPopupView popup,
            InventoryData inventory, ItemsConfig itemsConfig)
        {
            _mainScreen = mainScreen;
            _popup = popup;
            _inventory = inventory;
            _itemsConfig = itemsConfig;
            _popup.Initialize(inventory.Items.Count);
            _mainScreen.InventoryClicked += _popup.Open;
            _popup.SlotClicked += inventory.SelectSlot;
            _popup.Closed += inventory.ClearSelection;

            inventory.Items.Subscribe(items =>
            {
                for (int i = 0; i < items.Count; i++)
                {
                    var id = items[i];
                    _popup.SetItem(i, id.HasValue ? itemsConfig.GetItem(id.Value) : null);
                }

                if (inventory.SelectedSlot.Value.HasValue)
                    UpdateSelection(inventory.SelectedSlot.Value);
            }).AddTo(_subscriptions);
            inventory.SelectedSlot.Subscribe(UpdateSelection).AddTo(_subscriptions);
        }

        private void UpdateSelection(int? index)
        {
            var id = index.HasValue ? _inventory.Items[index.Value] : null;
            if (index.HasValue && !id.HasValue)
            {
                _inventory.ClearSelection();
                return;
            }

            _popup.SetSelection(index, id.HasValue ? _itemsConfig.GetItem(id.Value) : null);
        }

        public void Dispose()
        {
            _mainScreen.InventoryClicked -= _popup.Open;
            _popup.SlotClicked -= _inventory.SelectSlot;
            _popup.Closed -= _inventory.ClearSelection;
            _subscriptions.Dispose();
        }
    }
}
