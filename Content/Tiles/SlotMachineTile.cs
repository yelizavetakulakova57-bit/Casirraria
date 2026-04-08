using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Casirraria.Content.Systems;

namespace Casirraria.Content.Tiles
{
    public class SlotMachineTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = false;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16 };
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(255, 215, 0), CreateMapEntryName());
        }

        public override bool RightClick(int i, int j)
        {
            if (Main.netMode != NetmodeID.Server)
            {
                Terraria.Audio.SoundEngine.PlaySound(SoundID.Mech);

                // ✅ ВОТ ПРАВИЛЬНЫЙ ВЫЗОВ
                SlotUISystem.ToggleUI();
            }

            return true;
        }
    }
}