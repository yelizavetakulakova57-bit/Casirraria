using System;
using System.Collections.Generic;

namespace Casirraria.Content.Machines
{
    /// <summary>
    /// Rules of one slot machine: how often each symbol lands and what it pays.
    /// Has no Terraria dependencies, so the odds can be tested outside the game.
    /// </summary>
    public sealed class SlotMath
    {
        public int Reels { get; }
        public const int Rows = 3;


        private static readonly int[][] SixReelLines =
        {
            new[] { 0, 0, 0, 0, 0, 0 },
            new[] { 1, 1, 1, 1, 1, 1 },
            new[] { 2, 2, 2, 2, 2, 2 },
            new[] { 0, 1, 2, 2, 1, 0 },
            new[] { 2, 1, 0, 0, 1, 2 }
        };

        private static readonly int[][] FiveReelLines =
        {
            new[] { 0, 0, 0, 0, 0 },
            new[] { 1, 1, 1, 1, 1 },
            new[] { 2, 2, 2, 2, 2 },
            new[] { 0, 1, 2, 1, 0 },
            new[] { 2, 1, 0, 1, 2 }
        };

        private readonly int[] weights;
        private readonly int totalWeight;
        private readonly double[,] pays;

        /// <summary> Row index for every reel, one array per payline. </summary>
        public int[][] Lines { get; }

        public int SymbolCount => weights.Length;

        /// <summary> Shortest run of equal symbols (from the left reel) that pays. </summary>
        public int MinMatch { get; }

        /// <param name="weights">How often each symbol lands, relative to the others.</param>
        /// <param name="minMatch">Shortest run that pays.</param>
        /// <param name="growth">How many times more each extra matching symbol pays.</param>
        /// <param name="targetReturn">Average share of the bet that comes back (2 = 200%).</param>
        /// <param name="reels">Five or six.</param>
        public SlotMath(int[] weights, int minMatch, double growth, double targetReturn = 2.0, int reels = 6)
        {
            this.weights = weights;
            MinMatch = minMatch;
            Reels = reels;
            Lines = reels == 5 ? FiveReelLines : SixReelLines;
            foreach (int w in weights)
                totalWeight += w;

            // Rare symbols pay more. Then scale the whole table to hit the target return.
            pays = new double[weights.Length, Reels + 1];
            for (int s = 0; s < weights.Length; s++)
                for (int k = minMatch; k <= Reels; k++)
                    pays[s, k] = (double)totalWeight / weights[s] * Math.Pow(growth, k - minMatch);

            double scale = targetReturn / ExpectedReturn();
            for (int s = 0; s < weights.Length; s++)
                for (int k = minMatch; k <= Reels; k++)
                    pays[s, k] = Math.Max(0.1, Math.Round(pays[s, k] * scale, 1));
        }

        /// <summary> Win for a run of <paramref name="count"/> symbols, as a multiple of the bet. </summary>
        public double Pay(int symbol, int count) => pays[symbol, count];

        public double ExpectedReturn()
        {
            double sum = 0;
            for (int s = 0; s < weights.Length; s++)
            {
                double p = (double)weights[s] / totalWeight;
                for (int k = MinMatch; k <= Reels; k++)
                    sum += Math.Pow(p, k) * (k < Reels ? 1 - p : 1) * pays[s, k];
            }

            return sum * Lines.Length;
        }

        /// <param name="next">Returns a random integer from 0 up to, but not including, its argument.</param>
        public SpinResult Spin(Func<int, int> next)
        {
            var grid = new int[Reels, Rows];
            for (int c = 0; c < Reels; c++)
                for (int r = 0; r < Rows; r++)
                    grid[c, r] = RollSymbol(next);

            return Evaluate(grid);
        }

        /// <summary> Gives a second chance: a spin without a jackpot is rolled again, and only a jackpot replaces it. </summary>
        public SpinResult SpinLucky(Func<int, int> next)
        {
            SpinResult first = Spin(next);
            if (first.IsJackpot)
                return first;

            SpinResult second = Spin(next);
            return second.IsJackpot ? second : first;
        }

        public SpinResult Evaluate(int[,] grid)
        {
            var result = new SpinResult(grid, Reels);

            foreach (int[] line in Lines)
            {
                int symbol = grid[0, line[0]];
                int count = 1;
                while (count < Reels && grid[count, line[count]] == symbol)
                    count++;

                if (count < MinMatch)
                    continue;

                result.Multiplier += Pay(symbol, count);
                result.LongestMatch = Math.Max(result.LongestMatch, count);
                for (int c = 0; c < count; c++)
                    result.Winning.Add((c, line[c]));
            }

            return result;
        }

        private int RollSymbol(Func<int, int> next)
        {
            int roll = next(totalWeight);
            int s = 0;
            while (roll >= weights[s])
                roll -= weights[s++];

            return s;
        }
    }

    public sealed class SpinResult
    {
        public readonly int[,] Grid;
        public readonly HashSet<(int reel, int row)> Winning = new();
        public double Multiplier;
        public int LongestMatch;

        private readonly int reels;

        public SpinResult(int[,] grid, int reels)
        {
            Grid = grid;
            this.reels = reels;
        }

        public bool IsJackpot => LongestMatch >= Math.Max(5, reels - 1) || Multiplier >= 100;

        public long Payout(long stake) => (long)Math.Round(stake * Multiplier);
    }
}
