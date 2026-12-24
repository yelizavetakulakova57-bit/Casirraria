using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Casirraria.Content.Systems
{
    /// <summary> Lets a recipe accept whichever ore the world has. </summary>
    public class RecipeGroups : ModSystem
    {
        /// <summary> Crimtane bars in a crimson world, demonite bars in a corrupt one. </summary>
        public const string EvilBar = "Casirraria:EvilBar";

        public const string GoldBar = "Casirraria:GoldBar";

        public override void AddRecipeGroups()
        {
            RecipeGroup.RegisterGroup(EvilBar, new RecipeGroup(
                () => Language.GetTextValue("Mods.Casirraria.RecipeGroups.EvilBar"),
                ItemID.CrimtaneBar, ItemID.DemoniteBar));
            RecipeGroup.RegisterGroup(GoldBar, new RecipeGroup(
                () => Language.GetTextValue("Mods.Casirraria.RecipeGroups.GoldBar"),
                ItemID.GoldBar, ItemID.PlatinumBar));
        }
    }
}
