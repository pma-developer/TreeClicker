using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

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
        _rarity.color = item.Rarity.LabelColor();

        _bonus.text = TextUtils.FormatItemBonus(item);
        _sellPrice.text = $"Sell price\n{item.SellPrice} {TextUtils.LogSprite}";
    }
}
