using System.Collections.Generic;

public enum RunStatus { InProgress, GameOver, Graduated }

public struct TestSettings
{
    public TestSettings(double target, int submissions, int gradeLevel)
    {
        Target = target;
        Submissions = submissions;
        GradeLevel = gradeLevel;
    }
    public double Target;
    public int Submissions;
    public int GradeLevel;
}

// Everything the result screen will need to show
public struct RoundResult
{
    public List<GPAChange> Changes;
    public decimal FinalChange;
    public decimal InitialChange;
    public bool Passed;
    public RunStatus RunStatus;
}
public class RunState
{
    // State of Run
    public decimal CurrentGPA { get; private set; }
    public TestType CurrentTestType { get; private set; }
    public KeyHand CurrentHand { get; private set; }
    public RunStatus CurrentStatus { get; private set; }
    public TestSettings CurrentTestSettings { get; private set; }
    private Round activeRound;
    
    public RunState(decimal startingGPA, double startingTarget, int startingSubmissions, int startingGradeLevel = 5, System.Random rng = null)
    {
        CurrentGPA = startingGPA;
        CurrentTestType = TestType.Quiz;
        CurrentHand = new KeyHand(rng);
        CurrentStatus = RunStatus.InProgress;
        CurrentTestSettings = new TestSettings(startingTarget, startingSubmissions, startingGradeLevel);
    }
    
    // Actions
    // Create a new Round CurrentTestSettings Target and Submissions
    public Round StartRound()
    {
        if (CurrentStatus != RunStatus.InProgress) throw new System.InvalidOperationException("Round Started while Game Over");
        return activeRound = new Round(CurrentTestSettings.Target, CurrentTestSettings.Submissions);
    }

    public RoundResult EndRound(Round round)
    {
        if (round != activeRound) throw new System.ArgumentException("Wrong Round Open");
        round.UpdateStatus(); // End round and update status
        RoundResult ActiveRoundResult = new RoundResult();
        ActiveRoundResult.Changes = GPACalculator.GetGPAChanges(round.CurrentAns, round.TargetScore, round.SubmissionsLeft, round.Status == RoundStatus.Won);
        ActiveRoundResult.InitialChange = GPACalculator.CalculateInitialGPAChange(ActiveRoundResult.Changes);
        ActiveRoundResult.FinalChange = GPACalculator.CalculateFinalGPAChange(ActiveRoundResult.InitialChange, CurrentTestType);
        CurrentGPA += ActiveRoundResult.FinalChange;
        activeRound = null;
        if (CurrentTestType == TestType.Final && CurrentGPA < ProbationGPA)
            CurrentStatus = RunStatus.GameOver;
        if (CurrentTestSettings.GradeLevel == 12 && CurrentTestType == TestType.Final)
            CurrentStatus = RunStatus.Graduated;
        else CurrentTestType++;
        return ActiveRoundResult;
    }

    // Constants
    decimal ProbationGPA = 2.00m;
}
