using TMPro;
using UnityEngine;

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

        string bonus = string.Empty;
        if (item.LogsPerClickBonus != 0)
            bonus += $"Logs per click +{item.LogsPerClickBonus}\n";
        if (item.DropChanceBonus != 0)
            bonus += $"Drop chance +{item.DropChanceBonus}%\n";

        label.text = $"<b>{item.DisplayName}</b>\n{item.Rarity}\n\n{bonus}\nSell price {item.SellPrice} logs";
        if (inventoryFull)
            label.text += "\n\nFree an inventory slot first.";
    }
}
