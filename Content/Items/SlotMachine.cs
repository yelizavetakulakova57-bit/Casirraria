using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using System.Collections.Generic;

namespace Casirraria.Content.Items
{
    public class SlotMachine : ModItem
    {
        // Базовое название для крафта и мира (обычное)
        public override string Texture => "Casirraria/Content/Items/SlotMachine";

        public override void SetDefaults()
        {
            Item.width = 30; 
            Item.height = 30;
            Item.maxStack = 99;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = 15;
            Item.useTime = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true;
            Item.value = Item.buyPrice(0, 10, 0, 0);
            Item.createTile = ModContent.TileType<Tiles.SlotMachineTile>();
        }

        // Цветное название и тултип только в инвентаре
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            // Удаляем стандартное название
            tooltips.RemoveAll(t => t.Name == "ItemName");

            // Радужное название в инвентаре
            string rainbowName = "[c/FF0000:И][c/FF7F00:г][c/FFFF00:р][c/00FF00:о][c/0000FF:в][c/4B0082:о][c/9400D3:й] [c/FF0000:а][c/FF7F00:в][c/FFFF00:т][c/00FF00:о][c/0000FF:м][c/4B0082:а][c/9400D3:т]";
            tooltips.Insert(0, new TooltipLine(Mod, "ItemName", rainbowName));

         }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.IronBar, 10)
                .AddIngredient(ItemID.Wire, 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}