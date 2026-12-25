using System;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

[RequireComponent(typeof(Outline))]
public class InventorySlotView : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image _background;
    [SerializeField] private Sprite _equipmentBackground;
    [SerializeField] private Image _icon;
    [SerializeField] private TMP_Text _label;

    private Outline _outline;
    private int _index;
    private Action<int> _onClicked;

    public void Initialize(int index, bool equipped, Action<int> onClicked)
    {
        _index = index;
        _onClicked = onClicked;
        _outline = GetComponent<Outline>();
        if (equipped)
            _background.sprite = _equipmentBackground;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            _onClicked(_index);
    }

    public void SetSelected(bool selected) => _outline.enabled = selected;

    public void SetItem(ItemConfig item)
    {
        _icon.sprite = item?.Icon;
        _icon.enabled = _icon.sprite != null;
        _label.text = item?.Rarity.ToString() ?? string.Empty;
        if (item != null)
            _label.color = item.Rarity.LabelColor();
    }
}
