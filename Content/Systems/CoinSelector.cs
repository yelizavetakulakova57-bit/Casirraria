using Terraria.ID;

namespace Casirraria.Content.Systems
{
    public enum CoinType
    {
        Silver,
        Gold,
        Platinum
    }

    public static class CoinSelector
    {
        public static CoinType SelectedCoin = CoinType.Gold;

        // 💰 РЕАЛЬНАЯ СТОИМОСТЬ МОНЕТ В TERRARIA
        public static int GetCoinValue()
        {
            return SelectedCoin switch
            {
                CoinType.Silver => 100,        // 1 silver = 100 copper
                CoinType.Gold => 10000,        // 1 gold = 100 silver
                CoinType.Platinum => 1000000,  // 1 plat = 100 gold
                _ => 10000
            };
        }

        // 🪙 КАКОЙ ПРЕДМЕТ СПАВНИТЬ / СПИСАТЬ
        public static int GetCoinItem()
        {
            return SelectedCoin switch
            {
                CoinType.Silver => ItemID.SilverCoin,
                CoinType.Gold => ItemID.GoldCoin,
                CoinType.Platinum => ItemID.PlatinumCoin,
                _ => ItemID.GoldCoin
            };
        }
    }
}