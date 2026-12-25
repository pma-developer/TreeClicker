using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CollectionItemView : MonoBehaviour
{
    [SerializeField] private Image _icon;
    [SerializeField] private TMP_Text _name;
    [SerializeField] private TMP_Text _rarity;
    [SerializeField] private TMP_Text _bonus;
    [SerializeField] private TMP_Text _sellPrice;

    public void SetItem(ItemConfig item)
    {
        _icon.sprite = item.Icon;
        _icon.enabled = item.Icon != null;
        _name.text = item.DisplayName;
        _rarity.text = item.Rarity.ToString();
        _rarity.color = item.Rarity switch
        {
            Rarity.Common => new Color(0.42f, 0.42f, 0.42f),
            Rarity.Rare => new Color(0.22f, 0.22f, 0.22f),
            _ => Color.black
        };

        string bonus = string.Empty;
        if (item.LogsPerClickBonus != 0)
            bonus = item.LogsPerClickBonus == 1 ? "+1 log per click" : $"+{item.LogsPerClickBonus} logs per click";
        if (item.DropChanceBonus != 0)
            bonus += $"\n+{item.DropChanceBonus}% drop chance";

        _bonus.text = bonus.TrimStart();
        _sellPrice.text = $"Sell price\n{item.SellPrice} logs";
    }
}
