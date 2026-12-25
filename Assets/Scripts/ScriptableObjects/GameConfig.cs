using UnityEngine;

namespace ScriptableObjects
{
    [CreateAssetMenu(menuName = "Tree Clicker/Game Config")]
    public class GameConfig : ScriptableObject
    {
        [Min(1)] public int LogGoal = 500;
        [Range(0, 100)] public int DropChance = 10;
        public ItemsConfig Items;

        [Header("Rarity weights")]
        [Min(0)] public int CommonWeight = 60;
        [Min(0)] public int RareWeight = 30;
        [Min(0)] public int EpicWeight = 10;

        public Rarity RollRarity()
        {
            int total = CommonWeight + RareWeight + EpicWeight;
            if (total == 0)
                throw new System.InvalidOperationException("At least one rarity weight must be positive.");

            int roll = Random.Range(0, total);
            if (roll < CommonWeight)
                return Rarity.Common;

            return roll < CommonWeight + RareWeight ? Rarity.Rare : Rarity.Epic;
        }
    }
}
