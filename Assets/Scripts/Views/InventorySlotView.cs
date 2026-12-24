using System;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Outline))]
public class InventorySlotView : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image _icon;
    [SerializeField] private TMP_Text _label;

    private Outline _outline;
    private int _index;
    private Action<int> _onClicked;

    public void Initialize(int index, Action<int> onClicked)
    {
        _index = index;
        _onClicked = onClicked;
        _outline = GetComponent<Outline>();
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
        _label.rectTransform.offsetMin = new Vector2(_icon.enabled ? 34 : 0, 0);

        _label.text = item == null ? string.Empty : $"{item.DisplayName}\n{item.Rarity}";
    }
}
