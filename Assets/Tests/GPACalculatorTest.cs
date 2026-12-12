using System.Collections.Generic;
using NUnit.Framework;

public class GPACalculatorTest
{
    static int CountOf(List<GPAChange> changes, BonusType type)
    {
        int count = 0;
        foreach (GPAChange change in changes)
            if (change.Type == type) ++count;
        return count;
    }

    // --- GetGPAChanges: which line items a round produces ---

    [Test]
    public void PlainWin_GivesOnlyPassedTest()
    {
        var changes = GPACalculator.GetGPAChanges(12, 10, 0, true);

        Assert.AreEqual(1, changes.Count);
        Assert.AreEqual(1, CountOf(changes, BonusType.PassedTest));
        Assert.AreEqual(0.20m, GPACalculator.CalculateInitialGPAChange(changes));
    }

    [Test]
    public void ExactAnswer_AddsExactBonus()
    {
        var changes = GPACalculator.GetGPAChanges(10, 10, 0, true);

        Assert.AreEqual(1, CountOf(changes, BonusType.PassedTest));
        Assert.AreEqual(1, CountOf(changes, BonusType.ExactScore));
        Assert.AreEqual(0, CountOf(changes, BonusType.DoubleScore));
        Assert.AreEqual(0.50m, GPACalculator.CalculateInitialGPAChange(changes));
    }

    [Test]
    public void ExactAnswer_ToleratesTinyErrorOnEitherSide()
    {
        var above = GPACalculator.GetGPAChanges(10.0000001, 10, 0, true);
        var below = GPACalculator.GetGPAChanges(9.9999999, 10, 0, true);

        Assert.AreEqual(1, CountOf(above, BonusType.ExactScore));
        Assert.AreEqual(1, CountOf(below, BonusType.ExactScore));
    }

    [Test]
    public void AnswerClearlyAboveTarget_IsNotExact()
    {
        var changes = GPACalculator.GetGPAChanges(10.5, 10, 0, true);

        Assert.AreEqual(0, CountOf(changes, BonusType.ExactScore));
    }

    [Test]
    public void DoubleTheTarget_AddsDoubleBonus()
    {
        var changes = GPACalculator.GetGPAChanges(20, 10, 0, true);

        Assert.AreEqual(1, CountOf(changes, BonusType.DoubleScore));
        Assert.AreEqual(0, CountOf(changes, BonusType.ExactScore));
        Assert.AreEqual(0.40m, GPACalculator.CalculateInitialGPAChange(changes));
    }

    [Test]
    public void MoreThanDoubleTheTarget_StillAddsDoubleBonus()
    {
        var changes = GPACalculator.GetGPAChanges(35, 10, 0, true);

        Assert.AreEqual(1, CountOf(changes, BonusType.DoubleScore));
    }

    [Test]
    public void JustUnderDouble_GivesNoDoubleBonus()
    {
        var changes = GPACalculator.GetGPAChanges(19.9, 10, 0, true);

        Assert.AreEqual(0, CountOf(changes, BonusType.DoubleScore));
    }

    [Test]
    public void EachUnusedSubmission_AddsOneLineItem()
    {
        var changes = GPACalculator.GetGPAChanges(12, 10, 2, true);

        Assert.AreEqual(2, CountOf(changes, BonusType.UnusedSubmission));
        Assert.AreEqual(0.30m, GPACalculator.CalculateInitialGPAChange(changes));
    }

    [Test]
    public void ExactWithUnusedSubmissions_AddsUp()
    {
        var changes = GPACalculator.GetGPAChanges(10, 10, 3, true);

        // 0.20 passed + 0.30 exact + 3 * 0.05 unused
        Assert.AreEqual(0.65m, GPACalculator.CalculateInitialGPAChange(changes));
    }

    [Test]
    public void Loss_GivesOnlyTheFailurePenalty()
    {
        var changes = GPACalculator.GetGPAChanges(3, 10, 2, false);

        Assert.AreEqual(1, changes.Count);
        Assert.AreEqual(1, CountOf(changes, BonusType.FailedTest));
        Assert.AreEqual(-0.50m, GPACalculator.CalculateInitialGPAChange(changes));
    }

    [Test]
    public void Loss_IgnoresBonusesEvenForAMatchingAnswer()
    {
        // The caller decides win or loss. A loss never earns bonuses.
        var changes = GPACalculator.GetGPAChanges(10, 10, 3, false);

        Assert.AreEqual(1, changes.Count);
        Assert.AreEqual(1, CountOf(changes, BonusType.FailedTest));
    }

    [Test]
    public void EmptyList_AddsUpToZero()
    {
        Assert.AreEqual(0m, GPACalculator.CalculateInitialGPAChange(new List<GPAChange>()));
    }

    // --- CalculateFinalGPAChange: test type multiplier and rounding ---

    [Test]
    public void Quiz_MultiplierIsOne()
    {
        Assert.AreEqual(1.00m, GPACalculator.CalculateFinalGPAChange(1.00m, TestType.Quiz));
    }

    [Test]
    public void Exam_MultiplierIsOnePointOneFive()
    {
        Assert.AreEqual(1.15m, GPACalculator.CalculateFinalGPAChange(1.00m, TestType.Exam));
    }

    [Test]
    public void Final_MultiplierIsOnePointThree()
    {
        Assert.AreEqual(1.30m, GPACalculator.CalculateFinalGPAChange(1.00m, TestType.Final));
    }

    [Test]
    public void Final_Midpoint_RoundsAwayFromZero()
    {
        // 0.25 * 1.3 = 0.325. Banker's rounding would give 0.32.
        Assert.AreEqual(0.33m, GPACalculator.CalculateFinalGPAChange(0.25m, TestType.Final));
        // 0.05 * 1.3 = 0.065. Banker's rounding would give 0.06.
        Assert.AreEqual(0.07m, GPACalculator.CalculateFinalGPAChange(0.05m, TestType.Final));
    }

    [Test]
    public void Final_NegativeMidpoint_RoundsAwayFromZero()
    {
        // -0.05 * 1.3 = -0.065. Banker's rounding would give -0.06.
        Assert.AreEqual(-0.07m, GPACalculator.CalculateFinalGPAChange(-0.05m, TestType.Final));
    }

    [Test]
    public void Multiplier_AlsoScalesThePenalty()
    {
        Assert.AreEqual(-0.50m, GPACalculator.CalculateFinalGPAChange(-0.50m, TestType.Quiz));
        Assert.AreEqual(-0.58m, GPACalculator.CalculateFinalGPAChange(-0.50m, TestType.Exam));
        Assert.AreEqual(-0.65m, GPACalculator.CalculateFinalGPAChange(-0.50m, TestType.Final));
    }

    [Test]
    public void UnknownTestType_Throws()
    {
        Assert.Throws<System.ArgumentOutOfRangeException>(
            () => GPACalculator.CalculateFinalGPAChange(0.50m, (TestType)99));
    }

    [Test]
    public void UnknownBonusType_Throws()
    {
        Assert.Throws<System.ArgumentOutOfRangeException>(
            () => new GPAChange((BonusType)99));
    }

    // --- Whole pipeline ---

    [Test]
    public void FinalWithPlainWinAndOneUnusedSubmission_IsRoundedAwayFromZero()
    {
        var changes = GPACalculator.GetGPAChanges(12, 10, 1, true);
        decimal added = GPACalculator.CalculateInitialGPAChange(changes);

        Assert.AreEqual(0.25m, added);
        Assert.AreEqual(0.33m, GPACalculator.CalculateFinalGPAChange(added, TestType.Final));
    }

    [Test]
    public void ExamLoss_ScalesAndRoundsThePenalty()
    {
        var changes = GPACalculator.GetGPAChanges(3, 10, 0, false);
        decimal added = GPACalculator.CalculateInitialGPAChange(changes);

        // -0.50 * 1.15 = -0.575, which rounds away from zero to -0.58.
        Assert.AreEqual(-0.58m, GPACalculator.CalculateFinalGPAChange(added, TestType.Exam));
    }
}
