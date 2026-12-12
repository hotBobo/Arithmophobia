using NUnit.Framework;

public class RoundTest
{
    [Test]
    public void NewRound_StartsInProgress()
    {
        var round = new Round(10, 3);

        Assert.AreEqual(RoundStatus.InProgress, round.Status);
        Assert.AreEqual(10, round.TargetScore);
        Assert.AreEqual(3, round.SubmissionsLeft);
        Assert.AreEqual(0, round.CurrentAns);
    }

    [Test]
    public void UpdateSubmit_SetsAnswerAndUsesOneSubmission()
    {
        var round = new Round(10, 3);

        round.UpdateSubmit(4);

        Assert.AreEqual(4, round.CurrentAns);
        Assert.AreEqual(2, round.SubmissionsLeft);
        Assert.AreEqual(RoundStatus.InProgress, round.Status);
    }

    [Test]
    public void ReachingTarget_DoesNotEndRound()
    {
        var round = new Round(10, 3);

        round.UpdateSubmit(15);

        Assert.AreEqual(RoundStatus.InProgress, round.Status);
    }

    [Test]
    public void LaterWorseAnswer_ReplacesBetterOne()
    {
        var round = new Round(10, 3);

        round.UpdateSubmit(15);
        round.UpdateSubmit(3);
        round.UpdateStatus();

        Assert.AreEqual(3, round.CurrentAns);
        Assert.AreEqual(RoundStatus.Lost, round.Status);
    }

    [Test]
    public void UpdateStatus_AboveTarget_Wins()
    {
        var round = new Round(10, 3);
        round.UpdateSubmit(25);

        round.UpdateStatus();

        Assert.AreEqual(RoundStatus.Won, round.Status);
    }

    [Test]
    public void UpdateStatus_ExactlyAtTarget_Wins()
    {
        var round = new Round(10, 3);
        round.UpdateSubmit(10);

        round.UpdateStatus();

        Assert.AreEqual(RoundStatus.Won, round.Status);
    }

    [Test]
    public void UpdateStatus_BelowTarget_Loses()
    {
        var round = new Round(10, 3);
        round.UpdateSubmit(9);

        round.UpdateStatus();

        Assert.AreEqual(RoundStatus.Lost, round.Status);
    }

    [Test]
    public void TurnInWithNoSubmissions_Loses()
    {
        // The starting answer is 0, which is below any positive target.
        var round = new Round(10, 3);

        round.UpdateStatus();

        Assert.AreEqual(RoundStatus.Lost, round.Status);
        Assert.AreEqual(3, round.SubmissionsLeft);
    }

    [Test]
    public void AfterRoundEnds_UpdateSubmitIsIgnored()
    {
        var round = new Round(10, 3);
        round.UpdateSubmit(12);
        round.UpdateStatus();

        round.UpdateSubmit(1);

        Assert.AreEqual(RoundStatus.Won, round.Status);
        Assert.AreEqual(12, round.CurrentAns);
        Assert.AreEqual(2, round.SubmissionsLeft);
    }

    [Test]
    public void UpdateStatus_JustBelowTargetWithinTolerance_Wins()
    {
        // Floating-point noise should not turn an exact answer into a loss.
        var round = new Round(10, 3);
        round.UpdateSubmit(10 - Tolerance.Margin / 2);

        round.UpdateStatus();

        Assert.AreEqual(RoundStatus.Won, round.Status);
    }

    [Test]
    public void UpdateStatus_BelowTargetBeyondTolerance_Loses()
    {
        var round = new Round(10, 3);
        round.UpdateSubmit(10 - Tolerance.Margin * 10);

        round.UpdateStatus();

        Assert.AreEqual(RoundStatus.Lost, round.Status);
    }

    [Test]
    public void AfterRoundEnds_UpdateStatusIsIgnored()
    {
        var round = new Round(10, 3);
        round.UpdateSubmit(2);
        round.UpdateStatus();

        round.UpdateStatus();

        Assert.AreEqual(RoundStatus.Lost, round.Status);
    }
}
