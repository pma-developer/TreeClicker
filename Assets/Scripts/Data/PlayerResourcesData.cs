using Utils;

public class PlayerResourcesData
{
    public int LogGoal { get; }
    public ReactiveProperty<int> Logs = new();
    public bool GoalReached => Logs.Value >= LogGoal;

    public PlayerResourcesData(int logGoal)
    {
        LogGoal = logGoal;
    }
}
