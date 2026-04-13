using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using System.Collections.Generic;
using Casirraria.Content.Systems;

namespace Casirraria.Content.Items
{
    public class SlotMachineItem3 : ModItem
    {
        // 🔴 👉 ЗАМЕНИ ПУТЬ К ТЕКСТУРЕ
        public override string Texture => "Casirraria/Content/Items/HallowedSlotMachine";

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

            Item.createTile = ModContent.TileType<Tiles.SlotMachineTile3>();
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            tooltips.RemoveAll(t => t.Name == "ItemName");
            tooltips.Insert(0, new TooltipLine(Mod, "ItemName", "Святая Зевсятинка"));
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HallowedBar, 10)
                .AddIngredient(ItemID.Wire, 15)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }

       
    }
}