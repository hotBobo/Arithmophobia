using System.Collections.Generic;

public enum RunStatus { InProgress, GameOver, Graduated }

public struct TestSettings
{
    public TestSettings(int gradeLevel, TestType testType)
    {
        CurrentTestType = testType;
        double testMult = CurrentTestType switch
        {
            TestType.Quiz => 1,
            TestType.Exam => 1.5,
            TestType.Final => 2,
            _ => throw new System.ArgumentOutOfRangeException("Unknown TestType"),
        };
        TargetAnswer = gradeLevel * BaseVal * testMult;
    }
    public TestType GetIncrementedTestType()
    {
        int count = System.Enum.GetValues(typeof(TestType)).Length;
        return (TestType)((int)(CurrentTestType + 1) % count); // Goofy ahh wrap around
    }
    public string GetTestType()
    {
        return CurrentTestType switch
        {
            TestType.Quiz => "Quiz",
            TestType.Exam => "Exam",
            TestType.Final => "Final",
            _ => throw new System.ArgumentOutOfRangeException("Unknown TestType"),
        };
    }
    public TestType CurrentTestType { get; private set; }
    public double TargetAnswer { get; private set; }
    private const double BaseVal = 10;
}

// Everything the result screen will need to show
// Split up so that we can show separate text 
// calculating the score for the player to see
public struct RoundResult
{
    public List<GPAChange> Changes;
    public decimal FinalChange;
    public decimal InitialChange;
    public bool Passed;
    public RunStatus RunStatus;

    public string Display()
    {
        string display = "";
        foreach (GPAChange change in Changes)
        {
            display += change.Amount.ToString("+0.00;-0.00") + " "; // Best way to do this apperantly
        }
        display += "\n" + InitialChange + " -> " + FinalChange;
        return display;
    }
}
public class EquationRules
{
    public EquationRules(int maxTokens, int maxNumberLength)
    {
        MaxTokens = maxTokens;
        MaxDigits = maxNumberLength;
    }
    public void IncrementMaxTokens()
    {
        ++MaxTokens;
    }
    public void IncrementMaxDigits()
    {
        ++MaxDigits;
    }
    public int MaxTokens { get; private set; }
    public int MaxDigits { get; private set; }
}
public class RunState
{
    // State of Run
    public int MaxSubmissions { get; private set; }
    public int GradeLevel { get; private set; }
    public decimal CurrentGPA { get; private set; }
    public EquationRules RoundRules { get; private set; }
    public KeyHand CurrentHand { get; private set; }
    public RunStatus CurrentStatus { get; private set; }
    public TestSettings CurrentTestSettings { get; private set; }
    public Round ActiveRound { get; private set; }
    public Shop Shop { get; private set; } = new Shop();
    public List<ShopItem> OwnedItems { get; private set; } = new List<ShopItem>();
    public System.Random Rng { get; private set; }
    
    public RunState(decimal startingGPA, int startingSubmissions, int startingGradeLevel = 1, TestType startingTestType = TestType.Quiz, System.Random rng = null, int startingMaxTokens = 4, int startingDigits = 1)
    {
        MaxSubmissions = startingSubmissions;
        GradeLevel = startingGradeLevel;
        CurrentGPA = startingGPA;
        RoundRules = new EquationRules(startingMaxTokens, startingDigits);
        Rng = rng ?? new System.Random();
        CurrentHand = new KeyHand(Rng);
        CurrentStatus = RunStatus.InProgress;
        CurrentTestSettings = new TestSettings(GradeLevel, startingTestType);
    }
    
    // Actions

    // Create and returns a new Round based on 
    // CurrentTestSettings Target and Submissions
    public Round StartRound()
    {
        if (CurrentStatus == RunStatus.GameOver) throw new System.InvalidOperationException("Round Started while Game Over");
        return ActiveRound = new Round(CurrentTestSettings.TargetAnswer, MaxSubmissions);
    }
    // Ends the Round, setting ActiveRound to null,
    // and returning a RoundResult with GPA Changes
    public RoundResult EndRound()
    {
        if (ActiveRound == null) throw new System.InvalidOperationException("No active round to end");
        ActiveRound.UpdateStatus(); // End ActiveRound and update status
        // Create an fill in RoundResult
        RoundResult ActiveRoundResult = new RoundResult();
        ActiveRoundResult.Passed = ActiveRound.Status == RoundStatus.Won;
        ActiveRoundResult.Changes = GPACalculator.GetGPAChanges(ActiveRound.CurrentAns, ActiveRound.TargetScore, ActiveRound.SubmissionsLeft, ActiveRoundResult.Passed);
        ActiveRoundResult.InitialChange = GPACalculator.CalculateInitialGPAChange(ActiveRoundResult.Changes);
        ActiveRoundResult.FinalChange = GPACalculator.CalculateFinalGPAChange(ActiveRoundResult.InitialChange, CurrentTestSettings.CurrentTestType);
        // Final RunState changes
        CurrentGPA += ActiveRoundResult.FinalChange;
        ActiveRound = null;

        // Win/Lose Checks
        if (CurrentTestSettings.CurrentTestType == TestType.Final)
        {
            if (CurrentGPA < ProbationGPA)
            {
                CurrentStatus = ActiveRoundResult.RunStatus = RunStatus.GameOver;
                return ActiveRoundResult;
            }
            if (GradeLevel == FinalGradeLevel)
                CurrentStatus = ActiveRoundResult.RunStatus = RunStatus.Graduated;
            ++GradeLevel;
        }
        // Get new testSettings
        CurrentTestSettings = new TestSettings(GradeLevel, CurrentTestSettings.GetIncrementedTestType());
        return ActiveRoundResult;
    }

    // Buys an item, applies it's effect
    // True if bought successfull, false otherwise
    public bool Buy(ShopItem item)
    {
        if (!CanBuy(item)) return false;
        CurrentGPA -= item.Cost;
        item.Apply(this);
        OwnedItems.Add(item);
        return true;
    }

    public bool CanBuy(ShopItem item)
    {
        if (!Shop.Items.Contains(item)) return false;
        if (OwnedItems.Contains(item)) return false;
        if (!item.CanApply(this)) return false;
        if (CurrentGPA - item.Cost <= 0) return false;
        return true;
    }

    // Constants
    const decimal ProbationGPA = 2.00m;
    const int FinalGradeLevel = 12;
}
