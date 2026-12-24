using UnityEngine;

namespace ScriptableObjects
{
    [CreateAssetMenu(menuName = "Tree Clicker/Game Config")]
    public class GameConfig : ScriptableObject
    {
        [Min(1)] public int LogGoal = 500;
        [Range(0, 100)] public int DropChance = 10;
        public ItemsConfig Items;
    }
}
