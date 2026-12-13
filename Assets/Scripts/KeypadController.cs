using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class KeypadController : MonoBehaviour
{
    public event System.Action RoundEnded;
    [Header("Text")]
    public TMP_Text EquationDisplay;
    public TMP_Text CurrentAnsDisplay;
    public TMP_Text TargetScoreDisplay;
    public TMP_Text SubsLeftDisplay;
    [Header("Buttons")]
    public Button ButtonPrefab;
    public Transform OperatorContainer;
    public Transform OperandContainer;
    private KeyHand hand;
    private Round round;
    private bool isNewEquation = true; // Flag to indicate if a new equation is being entered
    private readonly List<Button> operatorButtons = new List<Button>();
    private readonly List<Button> operandButtons = new List<Button>();
    private readonly List<Token> currentTokens = new List<Token>();

    public void BeginRound(KeyHand keyHand, Round newRound)
    {
        EquationDisplay.text = "";
        hand = keyHand;
        round = newRound;
        operatorButtons.Clear();
        operandButtons.Clear();
        currentTokens.Clear();
        hand.UnspendAll();
        hand.Refresh(true);
        isNewEquation = true;
        // Destroy old
        foreach (Transform child in OperatorContainer)
            Destroy(child.gameObject);
        foreach (Transform child in OperandContainer)
            Destroy(child.gameObject);
        // Create new
        CreateButtons(OperatorContainer, hand.OperatorHandSize, operatorButtons, OnOperatorPressed);
        CreateButtons(OperandContainer, hand.OperandHandSize, operandButtons, OnOperandPressed);

        RefreshAllStates();
    }
    public void OnOperandPressed(int slot)
    {
        if (hand.IsOperandSpent(slot) || round.Status != RoundStatus.InProgress) return;
        // Handle the digit button press event here
        if (currentTokens.Count > 0 && currentTokens[currentTokens.Count - 1].Type == TokenType.Number)
        {
            // If the last token is a number, we need to combine it with the new digit
            double temp = currentTokens[currentTokens.Count - 1].Value;
            temp = temp * 10 + hand.GetOperand(slot).Value; // Combine the digits
            currentTokens[currentTokens.Count - 1] = Token.CreateNumber(temp); // Update the last token
        }
        else currentTokens.Add(hand.GetOperand(slot)); // Add the new digit as a token
        hand.SpendOperand(slot);
        AppendToDisplay(hand.GetOperand(slot).Symbol);
        RefreshAllStates();
    }
    public void OnOperatorPressed(int slot)
    {
        if (hand.IsOperatorSpent(slot) || round.Status != RoundStatus.InProgress) return;
        // Handle the operator button press event here
        hand.SpendOperator(slot);
        AppendToDisplay(hand.GetOperator(slot).Symbol);
        currentTokens.Add(hand.GetOperator(slot));
        RefreshAllStates();
    }
    public void OnAnsPressed()
    {
        if (round.Status != RoundStatus.InProgress) return;
        // Handle the ANS button press event here
        AppendToDisplay("ANS");
        currentTokens.Add(Token.CreateAns());
    }
    public void OnLParPressed()
    {
        if (round.Status != RoundStatus.InProgress) return;
        AppendToDisplay("(");
        currentTokens.Add(Token.CreateLeftParen());
    }
    public void OnRParPressed()
    {
        if (round.Status != RoundStatus.InProgress) return;
        AppendToDisplay(")");
        currentTokens.Add(Token.CreateRightParen());
    }  
    public void OnSubmitPressed()
    {
        if (round.Status != RoundStatus.InProgress) return;
        // Handle the submit event here
        EvaluationResult result = EquationEvaluator.EvaluateTokens(currentTokens, round.CurrentAns);
        if (result.Status == EvaluationStatus.Success)
        {
            round.UpdateSubmit(result.Value);
            EquationDisplay.text = "Res: " + result.Value;
        }
        else 
        {
            EquationDisplay.text = "Err: " + result.ErrorMessage;
            hand.UnspendAll();
        }
        currentTokens.Clear(); // Clear the current tokens after evaluation
        isNewEquation = true; // Reset the flag for a new equation
        hand.Refresh();
        RefreshAllStates();

        if (round.SubmissionsLeft <= 0) RoundEnded?.Invoke();
    }
    public void OnTurnInPressed()
    {
        if (round.Status != RoundStatus.InProgress) return;
        RoundEnded?.Invoke();
    }
    public void OnClearPressed()
    {
        if (round.Status != RoundStatus.InProgress) return;
        currentTokens.Clear();
        isNewEquation = true;
        EquationDisplay.text = "";
        hand.UnspendAll();
        RefreshAllStates();
    }

    // Update if buttons are spent and display text to match the tokens
    void RefreshAllStates()
    {
        for(int i = 0; i < operandButtons.Count; ++i)
        {
            operandButtons[i].GetComponentInChildren<TMP_Text>().text = hand.GetOperand(i).Symbol;
            operandButtons[i].interactable = !hand.IsOperandSpent(i);
        }
        for(int i = 0; i < operatorButtons.Count; ++i)
        {
            operatorButtons[i].GetComponentInChildren<TMP_Text>().text = hand.GetOperator(i).Symbol;
            operatorButtons[i].interactable = !hand.IsOperatorSpent(i);
        }
        CurrentAnsDisplay.text = "CurrentAns: " + round.CurrentAns;
        TargetScoreDisplay.text = "Target Score: " + round.TargetScore;
        SubsLeftDisplay.text = "Submissions Left: " + round.SubmissionsLeft;
    }
    // Add text to equation display, if newEquation then replace text
    void AppendToDisplay(string text)
    {
        if (isNewEquation)
        {
            EquationDisplay.text = text; // Clear the display for a new equation
            isNewEquation = false;
        }
        else EquationDisplay.text += text;
    }
    void CreateButtons(Transform container, int count, List<Button> list, System.Action<int> action)
    {
        for (int i = 0; i < count; ++i)
        {
            Button button = Instantiate(ButtonPrefab, container);
            list.Add(button);
            int slot = i; // Otherwise, these will all see the final value of i
            button.onClick.AddListener(() => action(slot)); // For some reason, wan't something with no args
        }
    }
}
