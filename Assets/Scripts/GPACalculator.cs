using System.Collections.Generic;

public enum TestType
{
    Quiz,
    Exam,
    Final
}

public enum BonusType
{
    PassedTest,
    ExactScore,
    DoubleScore,
    UnusedSubmission,
    FailedTest
}

public struct GPAChange
{
    public GPAChange(BonusType bonus)
    {
        Type = bonus;
        switch (bonus)
        {
            case BonusType.PassedTest:
                Amount = 0.20m;
                break;
            case BonusType.ExactScore:
                Amount = 0.30m;
                break;
            case BonusType.DoubleScore:
                Amount = 0.20m;
                break;
            case BonusType.UnusedSubmission:
                Amount = 0.05m;
                break;
            case BonusType.FailedTest:
                Amount = -0.50m;
                break;
            default:
                throw new System.ArgumentOutOfRangeException("Unknown BonusType");
        }
    }
    public readonly BonusType Type;
    public readonly decimal Amount; // Floating point errors shenanagins
}

public static class GPACalculator
{
    // Return the base GPA changes that occur based on 
    // the answer, submissions left, and passing/failing
    public static List<GPAChange> GetGPAChanges(double answerSubmitted, double correctAnswer, int submissionsLeft, bool passedTest)
    {
        List<GPAChange> GPAChanges = new List<GPAChange>();
        if (!passedTest)
        {
            GPAChanges.Add(new GPAChange(BonusType.FailedTest));
            return GPAChanges;
        }
        GPAChanges.Add(new GPAChange(BonusType.PassedTest));

        if (System.Math.Abs(answerSubmitted - correctAnswer) < Tolerance.Margin)
            GPAChanges.Add(new GPAChange(BonusType.ExactScore));

        else if (answerSubmitted >= (2 * correctAnswer) - Tolerance.Margin)
            GPAChanges.Add(new GPAChange(BonusType.DoubleScore));

        for (int i = 0; i < submissionsLeft; ++i)
            GPAChanges.Add(new GPAChange(BonusType.UnusedSubmission));

        return GPAChanges;
    }

    // Calculate added GPA based on list GPAChanges
    public static decimal CalculateInitialGPAChange(List<GPAChange> GPAChanges)
    {
        decimal addedChange = 0;
        foreach(GPAChange change in GPAChanges)
            addedChange += change.Amount;

        return addedChange;
    }
    // Calculate final GPA based on given added GPA and testType
    public static decimal CalculateFinalGPAChange(decimal addedChange, TestType testType)
    {
        decimal changeMultiplier;
        switch (testType)
        {
            case TestType.Quiz:
                changeMultiplier = 1m;
                break;
            case TestType.Exam:
                changeMultiplier = 1.15m;
                break;
            case TestType.Final:
                changeMultiplier = 1.3m;
                break;
            default:
                throw new System.ArgumentOutOfRangeException("Unknown TestType");
        }
        return System.Math.Round(addedChange * changeMultiplier, 2, System.MidpointRounding.AwayFromZero);
    }
}
