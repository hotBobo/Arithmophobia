using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Controllers")]
    public KeypadController Keypad;
    [Header("Screens")]
    public GameObject GameScreen;
    public GameObject ResultScreen;
    public GameObject RunOverScreen;
    [Header("Text Fields")]
    public TMP_Text PassFailDisplay;
    public TMP_Text RoundSummaryText;
    public TMP_Text TestLevelDisplay;
    public TMP_Text GradeLevelDisplay;
    public TMP_Text GPADisplay;
    public TMP_Text FinalGrade;
    [Header("Start Settings")]
    public float StartingGPA = 2.5f; // Unity has problem with decimal
    public int StartingSubmissions = 4;
    private RunState runState;

    void Start()
    {
        runState = new RunState((decimal)StartingGPA, StartingSubmissions);
        Keypad.RoundEnded += OnRoundEnded;
        StartRound();
    }

    void OnDestroy()
    {
        Keypad.RoundEnded -= OnRoundEnded;
    }

    public void StartRound()
    {
        ResultScreen.SetActive(false);
        RunOverScreen.SetActive(false);
        GameScreen.SetActive(true);
        Keypad.BeginRound(runState.CurrentHand, runState.StartRound());
        UpdateDisplays();
    }

    // End the round and make TurnIn checks
    // Assumes Status is InProgress to start
    public void OnRoundEnded()
    {
        RoundResult roundResult = runState.EndRound();

        PassFailDisplay.text = "You " + (roundResult.Passed ? "Passed!" : "Failed!");
        RoundSummaryText.text = roundResult.Display() + "\nGPA: " + runState.CurrentGPA.ToString("F2"); // Format
        UpdateDisplays();
        GameScreen.SetActive(false);
        ResultScreen.SetActive(true);
    }

    public void OnContinuePressed() // Button
    {
        if (runState.CurrentStatus == RunStatus.GameOver)
        {
            FinalGrade.text = runState.GradeLevel.ToString();
            RunOverScreen.SetActive(true);
            return;
        }
        StartRound();
    }

    private void UpdateDisplays()
    {
        TestLevelDisplay.text = runState.CurrentTestSettings.GetTestType();
        GradeLevelDisplay.text = runState.GradeLevel.ToString();
        GPADisplay.text = runState.CurrentGPA.ToString("F2");
    }
}
