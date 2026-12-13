public enum RoundStatus
{
    InProgress,
    Won,
    Lost
}

public static class Tolerance
{
    public const double Margin = 0.000001;
}
public class Round
{
    public Round(double target, int submissions)
    {
        TargetScore = target;
        SubmissionsLeft = submissions;
    }
    // Updates the CurrentAns to submit
    // and decrements SubmissionsLeft
    // Requires Status = InProgress
    public void UpdateSubmit(double submit)
    {
        if (Status != RoundStatus.InProgress) return;
        CurrentAns = submit;
        --SubmissionsLeft;
    }
    // Checks if CurrentAns is >= TargetScore and
    // changes Status respectively, ending the round
    // Requires Status = InProgress
    public void UpdateStatus()
    {
        if (Status != RoundStatus.InProgress) return;
        if (System.Math.Abs(CurrentAns) >= TargetScore - Tolerance.Margin)
            Status = RoundStatus.Won;
        else
            Status = RoundStatus.Lost;
    }
    public double TargetScore {get; private set;}
    public double CurrentAns {get; private set;} = 0;
    public int SubmissionsLeft {get; private set;}
    public RoundStatus Status {get; private set;} = RoundStatus.InProgress;
}
