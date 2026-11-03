using UnityEngine;
using TMPro;

public class CurrencyManager : MonoBehaviour
{
    [Header("Currency")]
    [SerializeField] private int startingMoney = 1000;
    [SerializeField] private int startingBet = 50;
    [SerializeField] private int minimumBet = 10;
    [SerializeField] private int betIncrement = 10;

    [Header("UI")]
    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private TMP_Text betText;

    [Header("Winning Symbols")]
    [SerializeField] private Sprite sevenSprite;
    [SerializeField] private Sprite barSprite;
    [SerializeField] private Sprite bellSprite;
    [SerializeField] private Sprite cherrySprite;

    private long currentMoney;
    private int betAmount;
    private long lastReward;

    public long CurrentMoney => currentMoney;
    public int BetAmount => betAmount;
    public long LastReward => lastReward;

    private void Awake()
    {
        currentMoney = Mathf.Max(0, startingMoney);
        betAmount = Mathf.Max(1, startingBet);
        betAmount = (int)Mathf.Min(betAmount, currentMoney);

        UpdateUI();
    }

    public void IncreaseBet()
    {
        if (betIncrement <= 0 || currentMoney <= 0)
            return;

        long newBet = (long)betAmount + betIncrement;
        betAmount = (int)Mathf.Min(newBet, currentMoney);

        UpdateUI();
        SoundManager.Instance?.PlayButtonClick();
    }

    public void DecreaseBet()
    {
        int lowestBet = (int)Mathf.Min(
            Mathf.Max(1, minimumBet),
            currentMoney
        );

        int newBet = betAmount - Mathf.Max(1, betIncrement);
        betAmount = Mathf.Max(lowestBet, newBet);

        UpdateUI();
        SoundManager.Instance?.PlayButtonClick();
    }

    public bool TryPlaceBet()
    {
        if (betAmount <= 0 || currentMoney < betAmount)
            return false;

        currentMoney -= betAmount;
        lastReward = 0;

        UpdateUI();

        return true;
    }

    public void CalculateReward(
        Sprite first,
        Sprite second,
        Sprite third)
    {
        lastReward = 0;

        if (first != null &&
            first == second &&
            second == third)
        {
            if (first == sevenSprite && sevenSprite != null)
                lastReward = (long)betAmount * 1000;

            else if (first == barSprite && barSprite != null)
                lastReward = (long)betAmount * 500;

            else if (first == bellSprite && bellSprite != null)
                lastReward = (long)betAmount * 100;

            else if (first == cherrySprite && cherrySprite != null)
                lastReward = (long)betAmount * 50;
        }

        currentMoney += lastReward;

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (moneyText != null)
            moneyText.text = "$ " + currentMoney.ToString("N0");

        if (betText != null)
            betText.text = "$ " + betAmount.ToString("N0");
    }
}