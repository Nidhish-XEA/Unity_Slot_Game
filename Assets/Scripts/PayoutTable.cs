using System.Collections.Generic;
using System.Linq;

namespace Underpin.SlotGame
{
    public readonly struct PayoutResult
    {
        public readonly bool IsWin;
        public readonly SlotSymbol WinningSymbol;
        public readonly int CreditsWon;
        public readonly string Message;

        public PayoutResult(bool isWin, SlotSymbol winningSymbol, int creditsWon, string message)
        {
            IsWin = isWin;
            WinningSymbol = winningSymbol;
            CreditsWon = creditsWon;
            Message = message;
        }
    }

    public sealed class PayoutTable
    {
        private readonly IReadOnlyDictionary<SlotSymbol, SlotSymbolData> symbolData;

        public PayoutTable(IEnumerable<SlotSymbolData> symbols)
        {
            symbolData = symbols.ToDictionary(symbol => symbol.Symbol);
        }

        public PayoutResult Evaluate(IReadOnlyList<SlotSymbol> stoppedSymbols, int wager)
        {
            if (stoppedSymbols == null || stoppedSymbols.Count == 0)
            {
                return new PayoutResult(false, SlotSymbol.Cherry, 0, "No symbols stopped.");
            }

            bool exactMatch = stoppedSymbols.All(symbol => symbol == stoppedSymbols[0]);
            if (exactMatch)
            {
                SlotSymbolData match = symbolData[stoppedSymbols[0]];
                int payout = wager * match.ThreeMatchPayout;
                string message = match.Symbol == SlotSymbol.Wild
                    ? "Triple Wild jackpot!"
                    : $"Three {match.DisplayName}s!";
                return new PayoutResult(true, match.Symbol, payout, message);
            }

            SlotSymbol? nonWildSymbol = null;
            bool wildAssistedMatch = true;

            foreach (SlotSymbol symbol in stoppedSymbols)
            {
                if (symbolData[symbol].IsWild)
                {
                    continue;
                }

                if (nonWildSymbol == null)
                {
                    nonWildSymbol = symbol;
                    continue;
                }

                if (nonWildSymbol.Value != symbol)
                {
                    wildAssistedMatch = false;
                    break;
                }
            }

            if (wildAssistedMatch && nonWildSymbol.HasValue)
            {
                SlotSymbolData match = symbolData[nonWildSymbol.Value];
                int payout = wager * match.ThreeMatchPayout * 2;
                return new PayoutResult(true, match.Symbol, payout, $"Wild bonus: {match.DisplayName} match doubled!");
            }

            return new PayoutResult(false, SlotSymbol.Cherry, 0, "No match. Try again.");
        }
    }
}
