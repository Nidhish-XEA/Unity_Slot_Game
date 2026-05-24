using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Underpin.SlotGame
{
    public sealed class SlotMachineController : MonoBehaviour
    {
        private const int ReelCount = 3;
        private const int StartingCredits = 500;
        private const int Wager = 25;

        private readonly List<ReelController> reels = new List<ReelController>();
        private SlotSymbolData[] symbols;
        private PayoutTable payoutTable;
        private System.Random rng;

        private int credits = StartingCredits;
        private Text creditsText;
        private Text resultText;
        private Button spinButton;

        private void Awake()
        {
            rng = new System.Random();
            symbols = CreateSymbolData();
            payoutTable = new PayoutTable(symbols);
            BuildInterface();
            RefreshHud("Ready to spin.");
        }

        private void BuildInterface()
        {
            Font font = Resources.GetBuiltinResource<Font>("Arial.ttf");

            GameObject canvasObject = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;

            GameObject root = CreatePanel("Root", canvasObject.transform, new Color(0.055f, 0.06f, 0.075f, 1f));
            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.offsetMin = Vector2.zero;
            rootRect.offsetMax = Vector2.zero;

            Text title = CreateText("Title", root.transform, font, "LUCKY REELS", 50, FontStyle.Bold, Color.white);
            SetRect(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -72f), new Vector2(700f, 80f));

            creditsText = CreateText("Credits", root.transform, font, string.Empty, 24, FontStyle.Bold, new Color(0.94f, 0.90f, 0.74f, 1f));
            SetRect(creditsText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -132f), new Vector2(700f, 44f));

            GameObject reelRow = new GameObject("ReelRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            reelRow.transform.SetParent(root.transform, false);
            RectTransform reelRowRect = reelRow.GetComponent<RectTransform>();
            SetRect(reelRowRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(720f, 190f));

            HorizontalLayoutGroup rowLayout = reelRow.GetComponent<HorizontalLayoutGroup>();
            rowLayout.spacing = 22f;
            rowLayout.childAlignment = TextAnchor.MiddleCenter;
            rowLayout.childForceExpandWidth = true;
            rowLayout.childForceExpandHeight = true;

            for (int i = 0; i < ReelCount; i++)
            {
                GameObject reelObject = CreatePanel($"Reel_{i + 1}", reelRow.transform, new Color(0.10f, 0.11f, 0.15f, 1f));
                LayoutElement layoutElement = reelObject.AddComponent<LayoutElement>();
                layoutElement.preferredWidth = 210f;
                layoutElement.preferredHeight = 170f;

                ReelController reel = reelObject.AddComponent<ReelController>();
                reel.Initialize(font, symbols, rng);
                reels.Add(reel);
            }

            resultText = CreateText("Result", root.transform, font, string.Empty, 26, FontStyle.Bold, new Color(0.78f, 0.86f, 1f, 1f));
            SetRect(resultText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -105f), new Vector2(760f, 50f));

            spinButton = CreateButton("SpinButton", root.transform, font, "SPIN", new Color(0.96f, 0.54f, 0.18f, 1f));
            SetRect(spinButton.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 92f), new Vector2(220f, 62f));
            spinButton.onClick.AddListener(() => StartCoroutine(SpinRoutine()));

            Text payouts = CreateText("Payouts", root.transform, font, "Cherry 3x  |  Lemon 4x  |  Bell 6x  |  Diamond 10x  |  Seven 20x  |  Wild doubles a matching pair", 20, FontStyle.Normal, new Color(0.68f, 0.72f, 0.82f, 1f));
            SetRect(payouts.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 32f), new Vector2(980f, 42f));

            EnsureEventSystem();
        }

        private IEnumerator SpinRoutine()
        {
            if (credits < Wager)
            {
                RefreshHud("Not enough credits to spin.");
                yield break;
            }

            spinButton.interactable = false;
            credits -= Wager;
            RefreshHud("Spinning...");

            SlotSymbol[] result = GenerateOutcome();
            List<Coroutine> runningSpins = new List<Coroutine>();

            for (int i = 0; i < reels.Count; i++)
            {
                float duration = 0.9f + (i * 0.35f);
                runningSpins.Add(StartCoroutine(reels[i].SpinTo(result[i], duration, 18 + i * 8)));
            }

            foreach (Coroutine spin in runningSpins)
            {
                yield return spin;
            }

            PayoutResult payout = payoutTable.Evaluate(result, Wager);
            credits += payout.CreditsWon;
            RefreshHud(payout.IsWin ? $"{payout.Message} +{payout.CreditsWon} credits" : payout.Message);
            spinButton.interactable = true;
        }

        private SlotSymbol[] GenerateOutcome()
        {
            SlotSymbol[] outcome = new SlotSymbol[ReelCount];
            for (int i = 0; i < outcome.Length; i++)
            {
                // System.Random is kept as the single RNG source so outcomes are unbiased and easy to test.
                outcome[i] = symbols[rng.Next(symbols.Length)].Symbol;
            }

            return outcome;
        }

        private void RefreshHud(string result)
        {
            creditsText.text = $"Credits: {credits}    Wager: {Wager}";
            resultText.text = result;
        }

        private static SlotSymbolData[] CreateSymbolData()
        {
            return new[]
            {
                new SlotSymbolData(SlotSymbol.Cherry, "Cherry", "CHERRY", new Color(1.00f, 0.20f, 0.28f, 1f), 3),
                new SlotSymbolData(SlotSymbol.Lemon, "Lemon", "LEMON", new Color(1.00f, 0.88f, 0.22f, 1f), 4),
                new SlotSymbolData(SlotSymbol.Bell, "Bell", "BELL", new Color(1.00f, 0.63f, 0.20f, 1f), 6),
                new SlotSymbolData(SlotSymbol.Diamond, "Diamond", "GEM", new Color(0.36f, 0.84f, 1.00f, 1f), 10),
                new SlotSymbolData(SlotSymbol.Seven, "Seven", "SEVEN", new Color(0.93f, 0.20f, 1.00f, 1f), 20),
                new SlotSymbolData(SlotSymbol.Wild, "Wild", "WILD", new Color(0.55f, 1.00f, 0.60f, 1f), 50, true)
            };
        }

        private static GameObject CreatePanel(string name, Transform parent, Color color)
        {
            GameObject panel = new GameObject(name, typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(parent, false);
            panel.GetComponent<Image>().color = color;
            return panel;
        }

        private static Text CreateText(string name, Transform parent, Font font, string value, int size, FontStyle style, Color color)
        {
            GameObject textObject = new GameObject(name, typeof(RectTransform));
            textObject.transform.SetParent(parent, false);

            Text text = textObject.AddComponent<Text>();
            text.text = value;
            text.font = font;
            text.fontSize = size;
            text.fontStyle = style;
            text.color = color;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 14;
            text.resizeTextMaxSize = size;
            return text;
        }

        private static Button CreateButton(string name, Transform parent, Font font, string label, Color color)
        {
            GameObject buttonObject = CreatePanel(name, parent, color);
            Button button = buttonObject.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = color;
            colors.highlightedColor = Color.Lerp(color, Color.white, 0.16f);
            colors.pressedColor = Color.Lerp(color, Color.black, 0.12f);
            colors.disabledColor = new Color(0.36f, 0.36f, 0.40f, 1f);
            button.colors = colors;

            Text text = CreateText("Label", buttonObject.transform, font, label, 28, FontStyle.Bold, Color.white);
            RectTransform textRect = text.rectTransform;
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            return button;
        }

        private static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 size)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;
        }

        private static void EnsureEventSystem()
        {
            if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() != null)
            {
                return;
            }

            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }
    }
}
