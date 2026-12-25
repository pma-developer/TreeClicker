using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

[RequireComponent(typeof(TextMeshProUGUI))]
public class InventoryDetailsView : MonoBehaviour
{
    [SerializeField] private Image _icon;

    public void SetItem(ItemConfig item, bool inventoryFull)
    {
        var label = GetComponent<TextMeshProUGUI>();
        _icon.sprite = item?.Icon;
        _icon.enabled = _icon.sprite != null;
        if (item == null)
        {
            label.text = "Select an item";
            return;
        }

        string bonus = TextUtils.FormatItemBonus(item);
        label.text = $"<b>{item.DisplayName}</b>\n{TextUtils.FormatRarity(item.Rarity)}\n\n{bonus}";
        if (inventoryFull)
            label.text += "\n\nFree an inventory slot first.";
    }
}
