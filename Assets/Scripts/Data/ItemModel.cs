namespace Data
{
    public struct ItemModel
    {
        public int id;
        public ItemStats stats;
    }
    
    public struct ItemStats
    {
        public readonly int logsPerClickBonus;
        public readonly int dropChanceBonus;
    }
}