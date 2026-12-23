using System.Linq;
using Casirraria.Content.Items;
using Casirraria.Content.Machines;
using Casirraria.Content.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Casirraria.Content.Tiles
{
    public abstract class SlotMachineTileBase : ModTile
    {
        protected abstract SlotMachineDef Def { get; }
        protected abstract int ItemType { get; }
        protected abstract Color MapColor { get; }

        public virtual Point SizeInTiles => new(8, 7);

        // Distance between the tile pieces in the texture.
        protected virtual int FrameStep => 16;

        public override string Texture => Def.TileTexture;

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;

            SetObjectData();
            TileObjectData.addTile(Type);

            AddMapEntry(MapColor, CreateMapEntryName());
        }

        protected virtual void SetObjectData()
        {
            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
            TileObjectData.newTile.Width = SizeInTiles.X;
            TileObjectData.newTile.Height = SizeInTiles.Y;
            TileObjectData.newTile.Origin = new Point16(4, 6);
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.CoordinateHeights = Enumerable.Repeat(16, SizeInTiles.Y).ToArray();
            TileObjectData.newTile.AnchorBottom =
                new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop, SizeInTiles.X, 0);
        }

        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;

        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType;
        }

        public override bool RightClick(int i, int j)
        {
            Tile tile = Main.tile[i, j];
            SlotUISystem.Open(Def, new Point(i - tile.TileFrameX / FrameStep, j - tile.TileFrameY / FrameStep), SizeInTiles, Type);
            return true;
        }
    }

    // The class names are stored in worlds. Do not rename them.

    /// <summary> The golden machine from version 0.1.1. Its size must stay the same for old worlds. </summary>
    public class SlotMachineTile : SlotMachineTileBase
    {
        protected override SlotMachineDef Def => SlotMachineDef.Fruit;
        protected override int ItemType => ModContent.ItemType<SlotMachine>();
        protected override Color MapColor => new(255, 215, 0);
        public override Point SizeInTiles => new(2, 3);
        protected override int FrameStep => 18;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.tileLavaDeath[Type] = false;
        }

        protected override void SetObjectData()
        {
            TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.Origin = new Point16(0, 2);
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16 };
            TileObjectData.newTile.LavaDeath = false;
        }
    }

    public class SlotMachineTile1 : SlotMachineTileBase
    {
        protected override SlotMachineDef Def => SlotMachineDef.Crimson;
        protected override int ItemType => ModContent.ItemType<SlotMachineItem1>();
        protected override Color MapColor => new(200, 50, 50);
    }

    public class SlotMachineTile2 : SlotMachineTileBase
    {
        protected override SlotMachineDef Def => SlotMachineDef.Skeletron;
        protected override int ItemType => ModContent.ItemType<SlotMachineItem2>();
        protected override Color MapColor => new(90, 130, 220);
    }

    public class SlotMachineTile3 : SlotMachineTileBase
    {
        protected override SlotMachineDef Def => SlotMachineDef.Hallowed;
        protected override int ItemType => ModContent.ItemType<SlotMachineItem3>();
        protected override Color MapColor => new(240, 150, 230);
    }

    public class SlotMachineTile4 : SlotMachineTileBase
    {
        protected override SlotMachineDef Def => SlotMachineDef.Luminite;
        protected override int ItemType => ModContent.ItemType<SlotMachineItem4>();
        protected override Color MapColor => new(60, 220, 180);
    }
}
