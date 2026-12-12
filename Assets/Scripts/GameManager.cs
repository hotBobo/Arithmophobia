using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Controllers")]
    public KeypadController Keypad;
    [Header("Screens")]
    public GameObject GameScreen, ResultScreen;
    [Header("Text Fields")]
    public TMP_Text PassFailDisplay, RoundSummaryText;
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
        GameScreen.SetActive(true);
        Keypad.BeginRound(runState.CurrentHand, runState.StartRound());
    }

    // End the round and make TurnIn checks
    // Assumes Status is InProgress to start
    public void OnRoundEnded()
    {
        RoundResult roundResult = runState.EndRound();

        PassFailDisplay.text = "You " + (roundResult.Passed ? "Passed!" : "Failed!");
        RoundSummaryText.text = roundResult.Display() + "\nGPA: " + runState.CurrentGPA.ToString("F2"); // Format
        GameScreen.SetActive(false);
        ResultScreen.SetActive(true);
    }

    public void OnContinuePressed() // Button
    {
        if (runState.CurrentStatus == RunStatus.GameOver) return;
        StartRound();
    }
}
