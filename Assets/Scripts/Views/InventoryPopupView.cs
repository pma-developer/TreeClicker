using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

public class InventoryPopupView : MonoBehaviour
{
    [SerializeField] private Button _closeButton;
    [SerializeField] private Button _backdropButton;
    [SerializeField] private Transform _grid;
    [SerializeField] private Transform _equipmentGrid;
    [SerializeField] private InventorySlotView _slotPrefab;
    [SerializeField] private Button _equipButton;
    [SerializeField] private Button _sellButton;
    [SerializeField] private Button _sellAllButton;
    [SerializeField] private InventoryDetailsView _details;
    [SerializeField] private TMP_Text _equipLabel;
    [SerializeField] private TMP_Text _sellLabel;
    [SerializeField] private TMP_Text _sellAllLabel;

    private InventorySlotView[] _slots;
    private InventorySlotView[] _equipment;

    public event Action<int, bool> SlotClicked;
    public event Action Closed;
    public event Action EquipClicked;
    public event Action SellClicked;
    public event Action SellAllClicked;

    public void Initialize(int slotCount, int equipmentCount)
    {
        _slots = CreateSlots(_grid, slotCount, false);
        _equipment = CreateSlots(_equipmentGrid, equipmentCount, true);
    }

    private InventorySlotView[] CreateSlots(Transform parent, int count, bool equipped)
    {
        var slots = new InventorySlotView[count];
        for (int i = 0; i < count; i++)
        {
            slots[i] = Instantiate(_slotPrefab, parent);
            slots[i].Initialize(i, equipped, index => SlotClicked?.Invoke(index, equipped));
        }
        return slots;
    }

    private void OnEnable()
    {
        _closeButton.onClick.AddListener(Close);
        _backdropButton.onClick.AddListener(Close);
        _equipButton.onClick.AddListener(OnEquip);
        _sellButton.onClick.AddListener(OnSell);
        _sellAllButton.onClick.AddListener(OnSellAll);
    }

    private void OnDisable()
    {
        _closeButton.onClick.RemoveListener(Close);
        _backdropButton.onClick.RemoveListener(Close);
        _equipButton.onClick.RemoveListener(OnEquip);
        _sellButton.onClick.RemoveListener(OnSell);
        _sellAllButton.onClick.RemoveListener(OnSellAll);
    }

    private void OnEquip() => EquipClicked?.Invoke();
    private void OnSell() => SellClicked?.Invoke();
    private void OnSellAll() => SellAllClicked?.Invoke();

    public void Open() => gameObject.SetActive(true);

    public void Close()
    {
        Closed?.Invoke();
        gameObject.SetActive(false);
    }

    public void SetSelection(int? index, bool equipped, ItemConfig item, bool canMove)
    {
        for (int i = 0; i < _slots.Length; i++)
            _slots[i].SetSelected(!equipped && i == index);
        for (int i = 0; i < _equipment.Length; i++)
            _equipment[i].SetSelected(equipped && i == index);

        _equipLabel.text = equipped ? "Unequip" : "Equip";
        _equipButton.interactable = canMove;
        _sellLabel.text = item == null ? "Sell" : $"Sell {item.SellPrice} {TextUtils.LogSprite}";
        _sellButton.interactable = item != null;
        _details.SetItem(item, equipped && !canMove);
    }

    public void SetSellAll(bool hasItems, int payout)
    {
        _sellAllButton.interactable = hasItems;
        _sellAllLabel.text = $"Sell all   (+{payout} {TextUtils.LogSprite})";
    }

    public void SetItem(int index, ItemConfig item) => _slots[index].SetItem(item);
    public void SetEquipment(int index, ItemConfig item) => _equipment[index].SetItem(item);
}
