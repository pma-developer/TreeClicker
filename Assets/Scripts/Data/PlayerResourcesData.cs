using Utils;

public class PlayerResourcesData
{
    public int LogGoal { get; }
    public ReactiveProperty<int> Logs = new();
    public readonly ReactiveProperty<(int LogsPerClick, int DropChance)> Stats = new();
    public bool GoalReached => Logs.Value >= LogGoal;

    public PlayerResourcesData(int logGoal)
    {
        LogGoal = logGoal;
    }
}
