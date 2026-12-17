using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [Header("Controllers")]
    public KeypadController Keypad;
    [Header("Screens")]
    public GameObject GameScreen;
    public GameObject ResultScreen;
    public GameObject RunOverScreen;
    public GameObject ShopScreen;
    [Header("Text Fields")]
    public TMP_Text PassFailDisplay;
    public TMP_Text RoundSummaryText;
    public TMP_Text TestLevelDisplay;
    public TMP_Text GradeLevelDisplay;
    public TMP_Text GPADisplay;
    public TMP_Text FinalGrade;
    [Header("Shop")]
    public Transform ItemsContainer;
    public Button ButtonPrefab;
    private readonly List<Button> ShopItemsButtons = new List<Button>();
    [Header("Start Settings")]
    public float StartingGPA = 2.5f; // Unity has problem with decimal
    public int StartingSubmissions = 4;
    public int MaxShopItems = 3;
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
        ShopScreen.SetActive(false);
        GameScreen.SetActive(true);
        Keypad.BeginRound(runState.CurrentHand, runState.StartRound(), runState.RoundRules);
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
        if (!runState.Shop.Restock(runState, MaxShopItems)) Debug.LogError("Failed to stock entire shop");
        ShowShopScreen();
    }

    public void OnBuyPressed(ShopItem item)
    {
        if (runState.Buy(item))
        {
            UpdateDisplays();
            RefreshShopScreen();
        }
    }

    // Could make it's own ShopManager script honestly, but for now it's not too big, so this is faster
    private void ShowShopScreen()
    {
        ResultScreen.SetActive(false);
        ShopScreen.SetActive(true);
        ShopItemsButtons.Clear();
        foreach (Transform child in ItemsContainer)
            Destroy(child.gameObject);
        for (int i = 0; i < runState.Shop.Items.Count; ++i)
        {
            Button button = Instantiate(ButtonPrefab, ItemsContainer);
            ShopItemsButtons.Add(button);
            ShopItem item = runState.Shop.Items[i];
            button.onClick.AddListener(() => OnBuyPressed(item));
        }
        RefreshShopScreen();
    }

    private void RefreshShopScreen()
    {
        for(int i = 0; i < ShopItemsButtons.Count; ++i)
        {
            ShopItem item = runState.Shop.Items[i];
            ShopItemsButtons[i].GetComponentInChildren<TMP_Text>().text = !runState.OwnedItems.Contains(item) ? item.Name + "\n" + item.Cost.ToString("F2") : "SOLD";
            ShopItemsButtons[i].interactable = runState.CanBuy(item);
        }
    }

    private void UpdateDisplays()
    {
        TestLevelDisplay.text = runState.CurrentTestSettings.GetTestType();
        GradeLevelDisplay.text = runState.GradeLevel.ToString();
        GPADisplay.text = runState.CurrentGPA.ToString("F2");
    }
}
