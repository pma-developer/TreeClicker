using TMPro;
using UnityEngine;
using Utils;

[RequireComponent(typeof(TextMeshProUGUI))]
public class InventoryDetailsView : MonoBehaviour
{
    public void SetItem(ItemConfig item, bool inventoryFull)
    {
        var label = GetComponent<TextMeshProUGUI>();
        if (item == null)
        {
            label.text = "Select an item";
            return;
        }

        string bonus = TextUtils.FormatItemBonus(item);
        string color = ColorUtility.ToHtmlStringRGB(item.Rarity.LabelColor());
        label.text = $"<b>{item.DisplayName}</b>\n<color=#{color}>{item.Rarity}</color>\n\n{bonus}\n\nSell price {item.SellPrice} logs";
        if (inventoryFull)
            label.text += "\n\nFree an inventory slot first.";
    }
}
