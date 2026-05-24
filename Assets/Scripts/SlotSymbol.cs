using System;
using UnityEngine;

namespace Underpin.SlotGame
{
    public enum SlotSymbol
    {
        Cherry,
        Lemon,
        Bell,
        Diamond,
        Seven,
        Wild
    }

    [Serializable]
    public sealed class SlotSymbolData
    {
        public SlotSymbol Symbol;
        public string DisplayName;
        public string Glyph;
        public Color Color;
        public int ThreeMatchPayout;
        public bool IsWild;

        public SlotSymbolData(SlotSymbol symbol, string displayName, string glyph, Color color, int payout, bool isWild = false)
        {
            Symbol = symbol;
            DisplayName = displayName;
            Glyph = glyph;
            Color = color;
            ThreeMatchPayout = payout;
            IsWild = isWild;
        }
    }
}
