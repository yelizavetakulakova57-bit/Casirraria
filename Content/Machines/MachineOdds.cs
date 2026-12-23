namespace Casirraria.Content.Machines
{
    /// <summary>
    /// The themed machines return the same 200% on average; they differ in how it arrives.
    /// Weights follow the order of <see cref="SlotMachineDef.Symbols"/>.
    /// </summary>
    public static class MachineOdds
    {
        // The first machine keeps the odds of version 0.1.1: a win in every fifth spin, 173% back.
        public static readonly SlotMath Fruit = new(new[] { 31, 22, 15, 10, 6, 5, 4, 3, 2, 2 }, 3, 3, targetReturn: 1.73, reels: 5);

        // Generous: pays from two in a row, small and often.
        public static readonly SlotMath Crimson = new(new[] { 28, 24, 16, 9, 6, 5, 4, 3, 3, 2 }, 2, 1.8);

        // Balanced.
        public static readonly SlotMath Skeletron = new(new[] { 33, 24, 14, 8, 5, 5, 4, 3, 2, 2 }, 3, 2.5);

        // Wins less often, but they are bigger.
        public static readonly SlotMath Hallowed = new(new[] { 28, 21, 14, 10, 7, 5, 4, 4, 4, 3 }, 3, 4);

        // Mostly silence, then a mountain of coins.
        public static readonly SlotMath Luminite = new(new[] { 20, 17, 14, 11, 9, 8, 6, 5, 5, 5 }, 3, 8);
    }
}
