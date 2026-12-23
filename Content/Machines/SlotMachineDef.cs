namespace Casirraria.Content.Machines
{
    /// <summary> Everything that makes one slot machine different from another. </summary>
    public sealed record SlotMachineDef(string Item, string Tile, string Frame, string ButtonPrefix,
        string SymbolFolder, string[] Symbols, SlotMath Math, SlotMachineLayout Layout)
    {
        private const string Root = "Casirraria/Content/";

        /// <summary> V for vatrushki_world: the rarest symbol of every themed machine. </summary>
        private const string Mascot = "LetterV";

        // Symbols go from the most common to the rarest; the odds in MachineOdds use the same order.
        private static readonly string[] FruitSymbols =
        {
            "Apple", "Banana", "Cherry", "Lemon", "Peach",
            "Plum", "Coconut", "Pineapple", "Dragonfruit", "Starfruit"
        };

        private static readonly string[] CrimsonSymbols =
        {
            "Vertebra", "ViciousMushroom", "CrimtaneOre", "Ichor", "TissueSample",
            "Heart", "Eye", "Brain", "BloodButcherer", Mascot
        };

        private static readonly string[] SkeletronSymbols =
        {
            "Bone", "DungeonBrick", "WaterCandle", "GoldenKey", "WaterBolt",
            "GhostFlame", "Hand", "Muramasa", "Skull", Mascot
        };

        private static readonly string[] HallowedSymbols =
        {
            "PixieDust", "CrystalShard", "Butterfly", "SoulOfLight", "HallowedBar",
            "UnicornHorn", "FairyWings", "Rainbow", "Excalibur", Mascot
        };

        private static readonly string[] LuminiteSymbols =
        {
            "GlowingMushroom", "LuminiteOre", "SolarFragment", "VortexFragment", "NebulaFragment",
            "StardustFragment", "Moon", "Ufo", "MoonLordEye", Mascot
        };

        public static readonly SlotMachineDef Fruit = new("SlotMachine", "SlotMachineTile", "FruitFrame", "Fruit", "Fruit", FruitSymbols, MachineOdds.Fruit, SlotMachineLayout.Fruit);
        public static readonly SlotMachineDef Crimson = new("CrimsonSlotMachine", "CrimsonTile", "CrimsonFrame", "Crim", "Crimson", CrimsonSymbols, MachineOdds.Crimson, SlotMachineLayout.Themed);
        public static readonly SlotMachineDef Skeletron = new("SkeletronSlotMachine", "SkeletTile", "SkeletronFrame", "Skelet", "Skeletron", SkeletronSymbols, MachineOdds.Skeletron, SlotMachineLayout.Themed);
        public static readonly SlotMachineDef Hallowed = new("HallowedSlotMachine", "HallowTile", "HallowedFrame", "Hallow", "Hallowed", HallowedSymbols, MachineOdds.Hallowed, SlotMachineLayout.Themed);
        public static readonly SlotMachineDef Luminite = new("LuminiteSlotMachine", "LuminTile", "LuminiteFrame", "Lumin", "Luminite", LuminiteSymbols, MachineOdds.Luminite, SlotMachineLayout.Themed);

        public static readonly SlotMachineDef[] All = { Fruit, Crimson, Skeletron, Hallowed, Luminite };

        public string ItemTexture => Root + "Items/" + Item;
        public string TileTexture => Root + "Tiles/" + Tile;
        public string FrameTexture => Root + "Systems/SlotFrames/" + Frame;

        public string ButtonTexture(string button) => Root + "Systems/Buttons/" + ButtonPrefix + button + "Btn";
        public static string CoinTexture(string coin) => Root + "Systems/Buttons/Coin" + coin;
        public string SymbolTexture(int symbol) => Root + "Systems/Symbols/" + SymbolFolder + "/" + Symbols[symbol];
        public bool IsMascot(int symbol) => Symbols[symbol] == Mascot;
        public static string Sound(string name) => Root + "Sounds/" + name;
    }
}
