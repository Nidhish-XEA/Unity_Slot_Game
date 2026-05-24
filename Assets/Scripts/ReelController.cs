using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Underpin.SlotGame
{
    public sealed class ReelController : MonoBehaviour
    {
        private Text symbolText;
        private Image panelImage;
        private SlotSymbolData[] symbols;
        private System.Random rng;

        public SlotSymbol CurrentSymbol { get; private set; }

        public void Initialize(Font font, SlotSymbolData[] availableSymbols, System.Random random)
        {
            symbols = availableSymbols;
            rng = random;

            panelImage = gameObject.AddComponent<Image>();
            panelImage.color = new Color(0.11f, 0.12f, 0.16f, 1f);

            GameObject textObject = new GameObject("SymbolText", typeof(RectTransform));
            textObject.transform.SetParent(transform, false);

            RectTransform textRect = textObject.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            symbolText = textObject.AddComponent<Text>();
            symbolText.alignment = TextAnchor.MiddleCenter;
            symbolText.font = font;
            symbolText.fontSize = 46;
            symbolText.fontStyle = FontStyle.Bold;
            symbolText.resizeTextForBestFit = true;
            symbolText.resizeTextMinSize = 20;
            symbolText.resizeTextMaxSize = 52;

            SetSymbol(symbols[rng.Next(symbols.Length)].Symbol);
        }

        public IEnumerator SpinTo(SlotSymbol target, float duration, int minimumCycles)
        {
            float elapsed = 0f;
            float nextTick = 0f;
            int ticks = 0;

            while (elapsed < duration || ticks < minimumCycles)
            {
                elapsed += Time.deltaTime;
                float progress = Mathf.Clamp01(elapsed / duration);
                float eased = 1f - Mathf.Pow(1f - progress, 3f);
                float tickRate = Mathf.Lerp(0.035f, 0.18f, eased);

                if (Time.time >= nextTick)
                {
                    SlotSymbolData randomSymbol = symbols[rng.Next(symbols.Length)];
                    SetSymbol(randomSymbol.Symbol);
                    ticks++;
                    nextTick = Time.time + tickRate;
                }

                float pulse = 1f + Mathf.Sin(elapsed * 32f) * Mathf.Lerp(0.12f, 0.02f, progress);
                symbolText.rectTransform.localScale = new Vector3(pulse, pulse, 1f);
                yield return null;
            }

            SetSymbol(target);
            yield return SettleBounce();
        }

        private IEnumerator SettleBounce()
        {
            const float settleTime = 0.18f;
            float elapsed = 0f;

            while (elapsed < settleTime)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / settleTime;
                float scale = Mathf.Lerp(1.18f, 1f, 1f - Mathf.Pow(1f - t, 2f));
                symbolText.rectTransform.localScale = new Vector3(scale, scale, 1f);
                yield return null;
            }

            symbolText.rectTransform.localScale = Vector3.one;
        }

        private void SetSymbol(SlotSymbol symbol)
        {
            CurrentSymbol = symbol;
            SlotSymbolData data = Array.Find(symbols, item => item.Symbol == symbol);
            symbolText.text = data.Glyph;
            symbolText.color = data.Color;
            panelImage.color = Color.Lerp(new Color(0.10f, 0.11f, 0.15f, 1f), data.Color, 0.18f);
        }
    }
}
