namespace Utils
{
    public static class TextUtils
    {
        public static string FormatItemBonus(ItemConfig item)
        {
            string bonus = string.Empty;
            if (item.LogsPerClickBonus != 0)
                bonus = item.LogsPerClickBonus == 1 ? "+1 log per click" : $"+{item.LogsPerClickBonus} logs per click";

            if (item.DropChanceBonus != 0)
                bonus += $"\n+{item.DropChanceBonus}% drop chance";

            return bonus.TrimStart();
        }
    }
}
