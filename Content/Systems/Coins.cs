using System;
using Terraria;
using Terraria.ID;

namespace Casirraria.Content.Systems
{
    internal static class Coins
    {
        public const int Silver = 100;
        public const int Gold = 100 * Silver;
        public const int Platinum = 100 * Gold;

        /// <summary> Coins carried by the player, in copper. </summary>
        public static long Carried(Player player)
        {
            long total = 0;
            foreach (Item item in player.inventory)
            {
                total += item.type switch
                {
                    ItemID.CopperCoin => item.stack,
                    ItemID.SilverCoin => (long)item.stack * Silver,
                    ItemID.GoldCoin => (long)item.stack * Gold,
                    ItemID.PlatinumCoin => (long)item.stack * Platinum,
                    _ => 0
                };
            }

            return total;
        }

        /// <summary>
        /// Puts coins straight into the inventory and drops only what does not fit.
        /// Safe to call on a multiplayer client.
        /// </summary>
        public static void Give(Player player, long copper)
        {
            GiveStack(player, ItemID.PlatinumCoin, copper / Platinum);
            GiveStack(player, ItemID.GoldCoin, copper % Platinum / Gold);
            GiveStack(player, ItemID.SilverCoin, copper % Gold / Silver);
            GiveStack(player, ItemID.CopperCoin, copper % Silver);
        }

        private static void GiveStack(Player player, int type, long amount)
        {
            while (amount > 0)
            {
                var item = new Item(type);
                item.stack = (int)Math.Min(amount, item.maxStack);
                amount -= item.stack;

                Item rest = player.GetItem(player.whoAmI, item, GetItemSettings.NPCEntityToPlayerInventorySettings);
                if (!rest.IsAir)
                    player.QuickSpawnItem(player.GetSource_Misc("SlotMachine"), rest, rest.stack);
            }
        }
    }
}
