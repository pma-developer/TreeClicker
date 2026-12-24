using System;
using UnityEngine;
using UnityEngine.UI;

public class InventoryPopupView : MonoBehaviour
{
    [SerializeField] private Button _closeButton;
    [SerializeField] private Button _backdropButton;
    [SerializeField] private Transform _grid;
    [SerializeField] private InventorySlotView _slotPrefab;

    private InventorySlotView[] _slots;

    private InventoryDetailsView _details;

    public event Action<int> SlotClicked;
    public event Action Closed;

    public void Initialize(int slotCount)
    {
        _details = GetComponentInChildren<InventoryDetailsView>(true);
        _slots = new InventorySlotView[slotCount];
        for (int i = 0; i < slotCount; i++)
        {
            _slots[i] = i < _grid.childCount
                ? _grid.GetChild(i).GetComponent<InventorySlotView>()
                : Instantiate(_slotPrefab, _grid);
            _slots[i].Initialize(i, OnSlotClicked);
        }
    }

    private void OnEnable()
    {
        _closeButton.onClick.AddListener(Close);
        _backdropButton.onClick.AddListener(Close);
    }

    private void OnDisable()
    {
        _closeButton.onClick.RemoveListener(Close);
        _backdropButton.onClick.RemoveListener(Close);
    }

    public void Open() => gameObject.SetActive(true);

    private void Close()
    {
        Closed?.Invoke();
        gameObject.SetActive(false);
    }

    private void OnSlotClicked(int index) => SlotClicked?.Invoke(index);

    public void SetSelection(int? index, ItemConfig item)
    {
        for (int i = 0; i < _slots.Length; i++)
            _slots[i].SetSelected(i == index);

        _details.SetItem(item);
    }

    public void SetItem(int index, ItemConfig item) => _slots[index].SetItem(item);
}
