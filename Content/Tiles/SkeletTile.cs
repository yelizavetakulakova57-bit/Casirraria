using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.Audio;
using Casirraria.Content.Systems;

namespace Casirraria.Content.Tiles
{
    public class SlotMachineTile2 : ModTile
    {
        public override string Texture => "Casirraria/Content/Tiles/SkeletTile";

        public override void SetStaticDefaults()
	{
    		Main.tileFrameImportant[Type] = true;
    		Main.tileNoAttach[Type] = true;
    		Main.tileLavaDeath[Type] = true;

    		// 1. Копируем поведение от крупного объекта (это исправляет много скрытых багов)
    		TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);

    		TileObjectData.newTile.Width = 8;
    		TileObjectData.newTile.Height = 7;

    		// Origin (4, 6) означает, что мышка держит автомат за 5-й нижний блок слева. Это нормально.
    		TileObjectData.newTile.Origin = new Point16(4, 6);
	
    		TileObjectData.newTile.CoordinateWidth = 16;
    		TileObjectData.newTile.CoordinatePadding = 0;
    		TileObjectData.newTile.CoordinateHeights = new int[]
    		{
        		16, 16, 16, 16, 16, 16, 16
    		};

    			// 2. ВАЖНО: Включаем умную проверку установки для больших кастомных спрайтов!
    			// Именно эта строка чаще всего лечит "дерганный" прицел.
    		TileObjectData.newTile.UsesCustomCanPlace = true;

    		// 3. Добавляем SolidWithTop, чтобы автомат можно было ставить на платформы
    		TileObjectData.newTile.AnchorBottom =
        		new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop, 8, 0);

    		TileObjectData.newTile.AnchorTop = AnchorData.Empty;
    		TileObjectData.newTile.AnchorLeft = AnchorData.Empty;
    		TileObjectData.newTile.AnchorRight = AnchorData.Empty;

    		TileObjectData.addTile(Type);

    		AddMapEntry(new Color(200, 50, 50));
	}



        public override bool RightClick(int i, int j)
	{
    		SlotUISystem.OpenUI(SlotType.Skeletron); // свой тип
    		return true;
	}



        
    }
}
