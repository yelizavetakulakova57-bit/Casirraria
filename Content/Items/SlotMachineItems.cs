using Casirraria.Content.Machines;
using Casirraria.Content.Systems;
using Casirraria.Content.Tiles;
using System.Collections.Generic;
using System.Text;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Casirraria.Content.Items
{
    public abstract class SlotMachineItem : ModItem
    {
        protected abstract SlotMachineDef Def { get; }
        protected abstract int TileType { get; }

        public override string Texture => Def.ItemTexture;

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType);
            Item.width = 30;
            Item.height = 30;
            Item.maxStack = 1;
            Item.value = Item.buyPrice(gold: 10);
        }
    }

    // The class names are stored in worlds and characters. Do not rename them.

    /// <summary> The golden machine from version 0.1.1. </summary>
    public class SlotMachine : SlotMachineItem
    {
        private static readonly string[] Rainbow = { "FF0000", "FF7F00", "FFFF00", "00FF00", "0000FF", "4B0082", "9400D3" };

        protected override SlotMachineDef Def => SlotMachineDef.Fruit;
        protected override int TileType => ModContent.TileType<SlotMachineTile>();

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.maxStack = 99;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            TooltipLine name = tooltips.Find(line => line.Mod == "Terraria" && line.Name == "ItemName");
            if (name == null)
                return;

            var text = new StringBuilder();
            int color = 0;
            foreach (char letter in name.Text)
            {
                if (char.IsLetter(letter))
                    text.Append("[c/").Append(Rainbow[color++ % Rainbow.Length]).Append(':').Append(letter).Append(']');
                else
                    text.Append(letter);
            }

            name.Text = text.ToString();
        }

        // The group accepts both iron and lead.
        public override void AddRecipes() => CreateRecipe()
            .AddRecipeGroup(RecipeGroupID.IronBar, 10)
            .AddIngredient(ItemID.Wire, 10)
            .AddTile(TileID.Anvils)
            .Register();
    }

    public class SlotMachineItem1 : SlotMachineItem
    {
        protected override SlotMachineDef Def => SlotMachineDef.Crimson;
        protected override int TileType => ModContent.TileType<SlotMachineTile1>();

        public override void AddRecipes() => CreateRecipe()
            .AddRecipeGroup(RecipeGroups.EvilBar, 10)
            .AddRecipeGroup(RecipeGroupID.Wood, 10)
            .AddTile(TileID.Anvils)
            .Register();
    }

    public class SlotMachineItem2 : SlotMachineItem
    {
        protected override SlotMachineDef Def => SlotMachineDef.Skeletron;
        protected override int TileType => ModContent.TileType<SlotMachineTile2>();

        public override void AddRecipes() => CreateRecipe()
            .AddIngredient(ItemID.Bone, 20)
            .AddIngredient(ItemID.Wire, 15)
            .AddTile(TileID.Anvils)
            .Register();
    }

    public class SlotMachineItem3 : SlotMachineItem
    {
        protected override SlotMachineDef Def => SlotMachineDef.Hallowed;
        protected override int TileType => ModContent.TileType<SlotMachineTile3>();

        public override void AddRecipes() => CreateRecipe()
            .AddIngredient(ItemID.HallowedBar, 10)
            .AddIngredient(ItemID.Wire, 15)
            .AddTile(TileID.MythrilAnvil)
            .Register();
    }

    public class SlotMachineItem4 : SlotMachineItem
    {
        protected override SlotMachineDef Def => SlotMachineDef.Luminite;
        protected override int TileType => ModContent.TileType<SlotMachineTile4>();

        public override void AddRecipes() => CreateRecipe()
            .AddIngredient(ItemID.LunarBar, 10)
            .AddIngredient(ItemID.Wire, 15)
            .AddTile(TileID.LunarCraftingStation)
            .Register();
    }
}
