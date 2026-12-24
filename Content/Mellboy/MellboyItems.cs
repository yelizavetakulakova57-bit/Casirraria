using Casirraria.Content.Systems;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Casirraria.Content.Mellboy
{
    /// <summary> Sometimes comes with a win on any slot machine. </summary>
    public class CasinoChip : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(silver: 20);
        }
    }

    /// <summary> Summons Mellboy in hardmode. </summary>
    public class StreamInvite : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 3;
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 12;
        }

        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 40;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.LightRed;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
        }

        public override bool CanUseItem(Player player) => Main.hardMode && !NPC.AnyNPCs(ModContent.NPCType<Mellboy>());

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
                return true;

            SoundEngine.PlaySound(MellboyVoice.Effect("Invite", 0.65f) with { PitchVariance = 0f }, player.position);
            int type = ModContent.NPCType<Mellboy>();
            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            else
                NPC.SpawnOnPlayer(player.whoAmI, type);
            return true;
        }

        public override void AddRecipes() => CreateRecipe()
            .AddIngredient<CasinoChip>(5)
            .AddRecipeGroup(RecipeGroups.GoldBar, 5)
            .AddIngredient(ItemID.SoulofLight, 3)
            .AddIngredient(ItemID.SoulofNight, 3)
            .AddTile(TileID.Anvils)
            .Register();
    }

    /// <summary> Makes jackpots land about twice as often while worn. </summary>
    public class MellboyLuck : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 32;
            Item.accessory = true;
            Item.rare = ItemRarityID.Expert;
            Item.value = Item.sellPrice(gold: 5);
        }

        public override void UpdateAccessory(Player player, bool hideVisual) =>
            player.GetModPlayer<CasinoPlayer>().Lucky = true;
    }

    public class CasinoPlayer : ModPlayer
    {
        public bool Lucky;
        private int nextShotIn;

        public override void ResetEffects() => Lucky = false;

        /// <summary> Shortens the invincibility after a shot of the boss, so that the next shot counts too. </summary>
        public void AllowNextShot(int ticks) => nextShotIn = ticks;

        public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)
        {
            int boss = NPC.FindFirstNPC(ModContent.NPCType<Mellboy>());
            if (boss < 0)
                return;

            MellboyVoice.Interrupt("Money");
            ((Mellboy)Main.npc[boss].ModNPC).Say("Kill");
        }

        // The game sets its own time after the hit hooks, so ours is applied at the end of the frame.
        public override void PostUpdate()
        {
            if (nextShotIn == 0)
                return;

            ref int cooldown = ref Player.hurtCooldowns[ImmunityCooldownID.Bosses];
            cooldown = System.Math.Min(cooldown, nextShotIn);
            nextShotIn = 0;
        }
    }
}
