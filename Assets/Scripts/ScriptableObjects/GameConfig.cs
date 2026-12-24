using UnityEngine;

namespace ScriptableObjects
{
    [CreateAssetMenu(menuName = "Tree Clicker/Game Config")]
    public class GameConfig : ScriptableObject
    {
        [Min(1)] public int LogGoal = 500;
    }
}
