using System.Collections.Generic;
using Casirraria.Content.Machines;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace Casirraria.Content.Systems
{
    /// <summary> Opens, closes and draws the slot machine window. </summary>
    [Autoload(Side = ModSide.Client)]
    public class SlotUISystem : ModSystem
    {
        private const float MaxDistance = 10 * 16;

        private static UserInterface ui;
        private static SlotUIState state;
        private static Point machine;
        private static Point machineSize;
        private static int machineType;
        private static GameTime lastUpdate;

        public override void Load()
        {
            ui = new UserInterface();
            PreloadAssets();
        }

        // Everything the window needs is loaded together with the mod. Loading on first use would
        // freeze the game for a moment and fail if the mod file was rebuilt while playing.
        private static void PreloadAssets()
        {
            foreach (SlotMachineDef def in SlotMachineDef.All)
            {
                ModContent.Request<Texture2D>(def.FrameTexture);
                foreach (string button in new[] { "Spin", "Plus", "Minus" })
                    ModContent.Request<Texture2D>(def.ButtonTexture(button));
                for (int s = 0; s < def.Symbols.Length; s++)
                    ModContent.Request<Texture2D>(def.SymbolTexture(s));
            }

            foreach (string coin in new[] { "Silver", "Gold", "Platinum" })
                ModContent.Request<Texture2D>(SlotMachineDef.CoinTexture(coin));

            foreach (string sound in new[] { "SpinLoop", "LineWin", "JackpotMusic" })
                ModContent.Request<SoundEffect>(SlotMachineDef.Sound(sound));
        }

        public override void Unload()
        {
            ui = null;
            state = null;
            lastUpdate = null;
        }

        public static void Open(SlotMachineDef def, Point topLeft, Point size, int tileType)
        {
            bool sameMachine = state != null && machine == topLeft;
            Close();
            if (sameMachine)
                return;

            // Build the window first: if that fails, no half-made window is left behind.
            var window = new SlotUIState(def);
            window.Activate();

            machine = topLeft;
            machineSize = size;
            machineType = tileType;
            Main.playerInventory = false;
            state = window;
            ui.SetState(state);
            SoundEngine.PlaySound(SoundID.MenuOpen);
        }

        public static void Close()
        {
            if (state == null)
                return;

            state.FinishNow();
            state = null;
            ui.SetState(null);
            SoundEngine.PlaySound(SoundID.MenuClose);
        }

        // Runs before the character is saved, so a spin in progress is still paid out.
        public override void PreSaveAndQuit() => Close();

        public override void UpdateUI(GameTime gameTime)
        {
            lastUpdate = gameTime;
            if (state == null)
                return;

            if (ShouldClose())
                Close();
            else
                ui.Update(gameTime);
        }

        private static bool ShouldClose()
        {
            Player player = Main.LocalPlayer;
            if (player.dead || !player.active || Main.playerInventory)
                return true;

            Tile tile = Main.tile[machine.X, machine.Y];
            if (!tile.HasTile || tile.TileType != machineType)
                return true;

            var area = new Rectangle(machine.X * 16, machine.Y * 16,
                machineSize.X * 16, machineSize.Y * 16);
            return player.Distance(Vector2.Clamp(player.Center, area.TopLeft(), area.BottomRight())) > MaxDistance;
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
            if (index == -1)
                return;

            layers.Insert(index, new LegacyGameInterfaceLayer("Casirraria: Slot UI", () =>
            {
                if (state != null && lastUpdate != null)
                    ui.Draw(Main.spriteBatch, lastUpdate);
                return true;
            }, InterfaceScaleType.UI));
        }
    }
}
