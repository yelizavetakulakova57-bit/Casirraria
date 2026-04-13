using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using System.Collections.Generic;
using Casirraria.Content.Systems;

namespace Casirraria.Content.Items
{
    public class SlotMachineItem1 : ModItem
    {
        // 🔴 👉 ЗАМЕНИ ПУТЬ К ТЕКСТУРЕ
        public override string Texture => "Casirraria/Content/Items/CrimsonSlotMachine";

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 30;
            Item.maxStack = 1;

            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = 15;
            Item.useTime = 10;
            Item.useStyle = ItemUseStyleID.Swing;

            Item.consumable = true;
            Item.value = Item.buyPrice(0, 10, 0, 0);

            Item.createTile = ModContent.TileType<Tiles.SlotMachineTile1>();
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            tooltips.RemoveAll(t => t.Name == "ItemName");
            tooltips.Insert(0, new TooltipLine(Mod, "ItemName", "Багряная Возня"));
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.CrimtaneBar, 10)
                .AddIngredient(RecipeGroupID.Wood, 10)
                .AddTile(TileID.Anvils)
                .Register();
        }

        
    }
}