using UnityEngine;

namespace Utils
{
    public static class TextUtils
    {
        public const string LogSprite = "<sprite=\"logs\" index=0>";

        public static Color LabelColor(this Rarity rarity) => rarity switch
        {
            Rarity.Rare => new Color32(23, 80, 161, 255),
            Rarity.Epic => new Color32(118, 38, 158, 255),
            _ => new Color32(80, 78, 89, 255)
        };

        public static string FormatRarity(Rarity rarity)
        {
            string color = ColorUtility.ToHtmlStringRGB(rarity.LabelColor());
            return $"<color=#{color}>{rarity}</color>";
        }

        public static string FormatItemBonus(ItemConfig item)
        {
            string bonus = string.Empty;
            if (item.LogsPerClickBonus != 0)
                bonus = $"+{item.LogsPerClickBonus} {LogSprite} per click";

            if (item.DropChanceBonus != 0)
                bonus += $"\n+{item.DropChanceBonus}% drop chance";

            return bonus.TrimStart();
        }
    }
}
