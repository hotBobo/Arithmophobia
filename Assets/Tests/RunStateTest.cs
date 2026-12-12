using NUnit.Framework;

// Targets are GradeLevel * 10 * (Quiz 1, Exam 1.5, Final 2).
// With one submission per round there are no unused-submission bonuses,
// so a plain win pays 0.20 and a loss costs 0.50, before the test type multiplier.
public class RunStateTest
{
    static RoundResult Play(RunState run, double answer)
    {
        Round round = run.StartRound();
        round.UpdateSubmit(answer);
        return run.EndRound();
    }

    // 1.5x the target: above it, but neither exact nor double.
    static RoundResult Win(RunState run)
    {
        return Play(run, run.CurrentTestSettings.TargetAnswer * 1.5);
    }

    static RoundResult Lose(RunState run)
    {
        return Play(run, run.CurrentTestSettings.TargetAnswer * 0.5);
    }

    // --- Starting state ---

    [Test]
    public void NewRun_StartsWithTheGivenValues()
    {
        var run = new RunState(3.00m, 3);

        Assert.AreEqual(3.00m, run.CurrentGPA);
        Assert.AreEqual(3, run.MaxSubmissions);
        Assert.AreEqual(1, run.GradeLevel);
        Assert.AreEqual(TestType.Quiz, run.CurrentTestSettings.CurrentTestType);
        Assert.AreEqual(RunStatus.InProgress, run.CurrentStatus);
        Assert.IsNotNull(run.CurrentHand);
    }

    [Test]
    public void Target_UsesGradeLevelAndTestType()
    {
        Assert.AreEqual(10, new RunState(3.00m, 1, 1, TestType.Quiz).CurrentTestSettings.TargetAnswer);
        Assert.AreEqual(30, new RunState(3.00m, 1, 2, TestType.Exam).CurrentTestSettings.TargetAnswer);
        Assert.AreEqual(60, new RunState(3.00m, 1, 3, TestType.Final).CurrentTestSettings.TargetAnswer);
    }

    [Test]
    public void StartRound_UsesCurrentTargetAndMaxSubmissions()
    {
        var run = new RunState(3.00m, 3);

        Round round = run.StartRound();

        Assert.AreEqual(10, round.TargetScore);
        Assert.AreEqual(3, round.SubmissionsLeft);
        Assert.AreEqual(RoundStatus.InProgress, round.Status);
    }

    // --- GPA changes ---

    [Test]
    public void QuizWin_AddsGpa()
    {
        var run = new RunState(3.00m, 1);

        RoundResult result = Win(run);

        Assert.IsTrue(result.Passed);
        Assert.AreEqual(0.20m, result.InitialChange);
        Assert.AreEqual(0.20m, result.FinalChange);
        Assert.AreEqual(3.20m, run.CurrentGPA);
        Assert.AreEqual(RunStatus.InProgress, result.RunStatus);
    }

    [Test]
    public void QuizLoss_SubtractsGpa()
    {
        var run = new RunState(3.00m, 1);

        RoundResult result = Lose(run);

        Assert.IsFalse(result.Passed);
        Assert.AreEqual(-0.50m, result.FinalChange);
        Assert.AreEqual(2.50m, run.CurrentGPA);
    }

    [Test]
    public void ExamMultiplier_IsApplied()
    {
        var win = new RunState(3.00m, 1, 1, TestType.Exam);
        var loss = new RunState(3.00m, 1, 1, TestType.Exam);

        Assert.AreEqual(0.23m, Win(win).FinalChange);
        Assert.AreEqual(-0.58m, Lose(loss).FinalChange);
    }

    [Test]
    public void FinalMultiplier_IsApplied()
    {
        var win = new RunState(3.00m, 1, 1, TestType.Final);
        var loss = new RunState(3.00m, 1, 1, TestType.Final);

        Assert.AreEqual(0.26m, Win(win).FinalChange);
        Assert.AreEqual(-0.65m, Lose(loss).FinalChange);
    }

    [Test]
    public void UnusedSubmissions_AreCounted()
    {
        var run = new RunState(3.00m, 3);

        RoundResult result = Win(run); // 1 of 3 submissions used

        // 0.20 passed + 2 * 0.05 unused
        Assert.AreEqual(0.30m, result.FinalChange);
        Assert.AreEqual(3.30m, run.CurrentGPA);
    }

    [Test]
    public void Result_ListsTheGpaLineItems()
    {
        var run = new RunState(3.00m, 1);

        RoundResult result = Win(run);

        Assert.AreEqual(1, result.Changes.Count);
        Assert.AreEqual(BonusType.PassedTest, result.Changes[0].Type);
    }

    [Test]
    public void EndRound_ResolvesTheRoundStatus()
    {
        var run = new RunState(3.00m, 1);
        Round round = run.StartRound();
        round.UpdateSubmit(15);

        run.EndRound();

        Assert.AreEqual(RoundStatus.Won, round.Status);
    }

    [Test]
    public void NegativeGpa_IsAllowed()
    {
        var run = new RunState(0.30m, 1);

        Lose(run);

        Assert.AreEqual(-0.20m, run.CurrentGPA);
        Assert.AreEqual(RunStatus.InProgress, run.CurrentStatus);
    }

    // --- Advancing through tests ---

    [Test]
    public void QuizThenExamThenFinal()
    {
        var run = new RunState(3.00m, 1);

        Win(run);
        Assert.AreEqual(TestType.Exam, run.CurrentTestSettings.CurrentTestType);

        Win(run);
        Assert.AreEqual(TestType.Final, run.CurrentTestSettings.CurrentTestType);
    }

    [Test]
    public void AfterFinal_WrapsBackToQuiz()
    {
        var run = new RunState(3.00m, 1, 1, TestType.Final);

        Win(run);

        Assert.AreEqual(TestType.Quiz, run.CurrentTestSettings.CurrentTestType);
    }

    [Test]
    public void LossStillAdvancesToTheNextTest()
    {
        var run = new RunState(3.00m, 1);

        Lose(run);

        Assert.AreEqual(TestType.Exam, run.CurrentTestSettings.CurrentTestType);
    }

    [Test]
    public void GradeLevel_OnlyRisesAfterAFinal()
    {
        var run = new RunState(3.00m, 1);

        Win(run); // quiz
        Assert.AreEqual(1, run.GradeLevel);
        Win(run); // exam
        Assert.AreEqual(1, run.GradeLevel);
        Win(run); // final
        Assert.AreEqual(2, run.GradeLevel);
    }

    [Test]
    public void TargetsAreRecomputedWhenTheTestAdvances()
    {
        var run = new RunState(3.00m, 1);
        Assert.AreEqual(10, run.CurrentTestSettings.TargetAnswer); // grade 1 quiz

        Win(run);
        Assert.AreEqual(15, run.CurrentTestSettings.TargetAnswer); // grade 1 exam

        Win(run);
        Assert.AreEqual(20, run.CurrentTestSettings.TargetAnswer); // grade 1 final

        Win(run);
        Assert.AreEqual(20, run.CurrentTestSettings.TargetAnswer); // grade 2 quiz
    }

    [Test]
    public void HandPersistsBetweenRounds()
    {
        var run = new RunState(3.00m, 1);
        KeyHand hand = run.CurrentHand;

        Win(run);
        Lose(run);

        Assert.AreSame(hand, run.CurrentHand);
    }

    // --- Probation, game over, graduation ---

    [Test]
    public void GpaBelowProbation_DoesNotEndTheRunBeforeAFinal()
    {
        var run = new RunState(2.10m, 1);

        RoundResult result = Lose(run); // 2.10 - 0.50 = 1.60 on a quiz

        Assert.AreEqual(1.60m, run.CurrentGPA);
        Assert.AreEqual(RunStatus.InProgress, run.CurrentStatus);
        Assert.AreEqual(RunStatus.InProgress, result.RunStatus);
    }

    [Test]
    public void GpaBelowProbation_AfterAFinal_IsGameOver()
    {
        var run = new RunState(2.10m, 1, 1, TestType.Final);

        RoundResult result = Lose(run); // 2.10 - 0.65 = 1.45

        Assert.AreEqual(RunStatus.GameOver, run.CurrentStatus);
        Assert.AreEqual(RunStatus.GameOver, result.RunStatus);
    }

    [Test]
    public void ExactlyProbationGpa_AfterAFinal_IsNotGameOver()
    {
        var run = new RunState(1.74m, 1, 1, TestType.Final);

        Win(run); // 1.74 + 0.26 = 2.00

        Assert.AreEqual(2.00m, run.CurrentGPA);
        Assert.AreEqual(RunStatus.InProgress, run.CurrentStatus);
    }

    [Test]
    public void StartRound_AfterGameOver_Throws()
    {
        var run = new RunState(2.10m, 1, 1, TestType.Final);
        Lose(run);

        Assert.Throws<System.InvalidOperationException>(() => run.StartRound());
    }

    [Test]
    public void PassingTheLastGradeFinal_Graduates()
    {
        var run = new RunState(3.00m, 1, 12, TestType.Final);

        RoundResult result = Win(run);

        Assert.AreEqual(RunStatus.Graduated, run.CurrentStatus);
        Assert.AreEqual(RunStatus.Graduated, result.RunStatus);
        Assert.AreEqual(13, run.GradeLevel);
    }

    [Test]
    public void BeforeTheLastGrade_FinalDoesNotGraduate()
    {
        var run = new RunState(3.00m, 1, 11, TestType.Final);

        Win(run);

        Assert.AreEqual(RunStatus.InProgress, run.CurrentStatus);
    }

    [Test]
    public void AfterGraduating_RoundsCanStillBePlayed()
    {
        var run = new RunState(3.00m, 1, 12, TestType.Final);
        Win(run);

        Assert.DoesNotThrow(() => run.StartRound());
    }

    [Test]
    public void FailingTheLastFinalBelowProbation_IsGameOverNotGraduation()
    {
        var run = new RunState(2.00m, 1, 12, TestType.Final);

        Lose(run); // 2.00 - 0.65 = 1.35

        Assert.AreEqual(RunStatus.GameOver, run.CurrentStatus);
    }

    // --- Guarding the active round ---

    // These expect RunState.EndRound() to throw InvalidOperationException when
    // there is no active round. It needs a guard at the top of EndRound:
    //     if (activeRound == null) throw new System.InvalidOperationException(...);
    // Without it, the call dies with a NullReferenceException instead.

    [Test]
    public void EndRound_BeforeAnyRoundStarted_Throws()
    {
        var run = new RunState(3.00m, 1);

        Assert.Throws<System.InvalidOperationException>(() => run.EndRound());
    }

    [Test]
    public void EndRound_Twice_Throws()
    {
        var run = new RunState(3.00m, 1);
        Round round = run.StartRound();
        round.UpdateSubmit(15);
        run.EndRound();

        Assert.Throws<System.InvalidOperationException>(() => run.EndRound());
        Assert.AreEqual(3.20m, run.CurrentGPA);
    }
}
