using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SlotMachineController : MonoBehaviour
{
    [Serializable]
    private class ReelColumn
    {
        [Header("Reel Symbols")]
        public Image topSymbol;
        public Image middleSymbol;
        public Image bottomSymbol;

        [NonSerialized] public Vector2 topPosition;
        [NonSerialized] public Vector2 middlePosition;
        [NonSerialized] public Vector2 bottomPosition;
        [NonSerialized] public float spacing;
    }

    private class SymbolLayout
    {
        public Vector2 sizeDelta;
        public Vector3 localScale;
    }

    [Header("Reels")]
    [SerializeField] private ReelColumn[] reels = new ReelColumn[3];
    [SerializeField] private Sprite[] symbolSprites;

    [Header("Spin Settings")]
    [SerializeField] private float spinSpeed = 900f;
    [SerializeField] private float spinDuration = 2.5f;
    [SerializeField] private float reelStopDelay = 0.6f;
    [SerializeField] private float settleDuration = 0.2f;

    [Header("Lever")]
    [SerializeField] private Button leverButton;
    [SerializeField] private Image normalLeverImage;
    [SerializeField] private Image pulledLeverImage;

    [Header("References")]
    [SerializeField] private CurrencyManager currencyManager;

    private readonly Dictionary<Image, SymbolLayout> symbolLayouts =
        new Dictionary<Image, SymbolLayout>();

    public bool IsSpinning { get; private set; }

    private void Awake()
    {
        if (leverButton == null && normalLeverImage != null)
            leverButton = normalLeverImage.GetComponent<Button>();

        if (leverButton != null)
            leverButton.onClick.AddListener(HandleLeverClick);

        if (normalLeverImage != null)
            normalLeverImage.gameObject.SetActive(true);

        if (pulledLeverImage != null)
            pulledLeverImage.gameObject.SetActive(false);

        InitializeReels();
    }

    private void OnDestroy()
    {
        if (leverButton != null)
            leverButton.onClick.RemoveListener(HandleLeverClick);
    }

    private void InitializeReels()
    {
        foreach (ReelColumn reel in reels)
        {
            if (!IsReelValid(reel))
                continue;

            SaveSymbolLayout(reel.topSymbol);
            SaveSymbolLayout(reel.middleSymbol);
            SaveSymbolLayout(reel.bottomSymbol);

            reel.topPosition =
                reel.topSymbol.rectTransform.anchoredPosition;

            reel.middlePosition =
                reel.middleSymbol.rectTransform.anchoredPosition;

            reel.bottomPosition =
                reel.bottomSymbol.rectTransform.anchoredPosition;

            reel.spacing = Mathf.Abs(
                reel.middlePosition.y - reel.bottomPosition.y
            );
        }
    }

    private bool IsReelValid(ReelColumn reel)
    {
        return reel != null &&
               reel.topSymbol != null &&
               reel.middleSymbol != null &&
               reel.bottomSymbol != null;
    }

    private void SaveSymbolLayout(Image symbol)
    {
        if (symbolLayouts.ContainsKey(symbol))
            return;

        RectTransform rect = symbol.rectTransform;

        symbolLayouts.Add(symbol, new SymbolLayout
        {
            sizeDelta = rect.sizeDelta,
            localScale = rect.localScale
        });
    }

    private void RestoreSymbolSize(Image symbol)
    {
        if (symbol == null ||
            !symbolLayouts.TryGetValue(symbol, out SymbolLayout layout))
            return;

        RectTransform rect = symbol.rectTransform;
        rect.sizeDelta = layout.sizeDelta;
        rect.localScale = layout.localScale;
    }

    private void HandleLeverClick()
    {
        if (IsSpinning || currencyManager == null)
            return;

        if (!currencyManager.TryPlaceBet())
            return;

        StartCoroutine(SpinMachine());
    }

    private IEnumerator SpinMachine()
    {
        IsSpinning = true;

        if (leverButton != null)
            leverButton.interactable = false;

        if (normalLeverImage != null)
            normalLeverImage.gameObject.SetActive(false);

        if (pulledLeverImage != null)
            pulledLeverImage.gameObject.SetActive(true);

        SoundManager.Instance?.PlayLeverPull();
        SoundManager.Instance?.PlayMachineRunning();

        for (int i = 0; i < reels.Length; i++)
        {
            yield return StartCoroutine(SpinReel(reels[i]));

            if (i < reels.Length - 1)
                yield return new WaitForSeconds(reelStopDelay);
        }

        SoundManager.Instance?.StopMachineRunning();

        CalculateResult();

        if (currencyManager.LastReward > 0)
            SoundManager.Instance?.PlayReward();

        if (pulledLeverImage != null)
            pulledLeverImage.gameObject.SetActive(false);

        if (normalLeverImage != null)
            normalLeverImage.gameObject.SetActive(true);

        if (leverButton != null)
            leverButton.interactable = true;

        IsSpinning = false;
    }

    private IEnumerator SpinReel(ReelColumn reel)
    {
        if (!IsReelValid(reel))
            yield break;

        float elapsed = 0f;
        float spacing = reel.spacing;

        float bottomLimit =
            reel.bottomPosition.y - spacing;

        while (elapsed < spinDuration)
        {
            float delta = Time.deltaTime;
            elapsed += delta;

            MoveSymbol(reel.topSymbol, delta, spacing, bottomLimit);
            MoveSymbol(reel.middleSymbol, delta, spacing, bottomLimit);
            MoveSymbol(reel.bottomSymbol, delta, spacing, bottomLimit);

            yield return null;
        }

        yield return StartCoroutine(SettleReel(reel));
    }

    private void MoveSymbol(
        Image symbol,
        float delta,
        float spacing,
        float bottomLimit)
    {
        RectTransform rect = symbol.rectTransform;

        Vector2 position = rect.anchoredPosition;
        position.y -= spinSpeed * delta;

        if (position.y < bottomLimit)
            position.y += spacing * 3f;

        rect.anchoredPosition = position;

        if (position.y < bottomLimit + spacing * 2f &&
            symbolSprites != null &&
            symbolSprites.Length > 0)
        {
            if (position.y >= bottomLimit &&
                position.y < bottomLimit + spinSpeed * delta)
            {
                symbol.sprite = symbolSprites[
                    UnityEngine.Random.Range(0, symbolSprites.Length)
                ];
            }
        }
    }

    private IEnumerator SettleReel(ReelColumn reel)
    {
        Image[] symbols =
        {
            reel.topSymbol,
            reel.middleSymbol,
            reel.bottomSymbol
        };

        Array.Sort(symbols, (a, b) =>
            b.rectTransform.anchoredPosition.y.CompareTo(
                a.rectTransform.anchoredPosition.y
            )
        );

        Vector2[] startPositions = new Vector2[3];

        Vector2[] targetPositions =
        {
            reel.topPosition,
            reel.middlePosition,
            reel.bottomPosition
        };

        for (int i = 0; i < symbols.Length; i++)
        {
            RestoreSymbolSize(symbols[i]);

            startPositions[i] =
                symbols[i].rectTransform.anchoredPosition;
        }

        float elapsed = 0f;

        while (elapsed < settleDuration)
        {
            elapsed += Time.deltaTime;

            float t = settleDuration > 0f
                ? Mathf.Clamp01(elapsed / settleDuration)
                : 1f;

            t = Mathf.SmoothStep(0f, 1f, t);

            for (int i = 0; i < symbols.Length; i++)
            {
                symbols[i].rectTransform.anchoredPosition =
                    Vector2.Lerp(
                        startPositions[i],
                        targetPositions[i],
                        t
                    );
            }

            yield return null;
        }

        for (int i = 0; i < symbols.Length; i++)
        {
            RectTransform rect = symbols[i].rectTransform;

            rect.anchoredPosition = targetPositions[i];
            RestoreSymbolSize(symbols[i]);
        }

        reel.topSymbol = symbols[0];
        reel.middleSymbol = symbols[1];
        reel.bottomSymbol = symbols[2];
    }

    private void CalculateResult()
    {
        if (reels == null || reels.Length < 3)
            return;

        Sprite first = reels[0].middleSymbol.sprite;
        Sprite second = reels[1].middleSymbol.sprite;
        Sprite third = reels[2].middleSymbol.sprite;

        currencyManager.CalculateReward(first, second, third);
    }
}