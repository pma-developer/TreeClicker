using Utils;

public class PlayerResourcesData
{
    public readonly int LogGoal;
    public readonly ReactiveProperty<int> Logs = new();
    public readonly ReactiveProperty<(int LogsPerClick, int DropChance)> Stats = new();
    public bool GoalReached => Logs.Value >= LogGoal;

    public PlayerResourcesData(int logGoal)
    {
        LogGoal = logGoal;
    }
}
