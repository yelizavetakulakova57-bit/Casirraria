using System;
using System.Linq;
using Casirraria.Content.Machines;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace Casirraria.Content.Systems
{
    /// <summary> The reels: spinning, stopping one by one and highlighting wins. </summary>
    internal class ReelsElement : UIElement
    {

        private const float FirstStop = 0.8f;
        private const float StopDelay = 0.25f;
        private const float FlickerTime = 0.06f;

        private readonly SlotMath math;
        private readonly Asset<Texture2D>[] textures;
        private readonly SlotMachineLayout layout;
        private readonly int[,] shown;

        private SpinResult result;
        private float time;
        private float flicker;
        private int stopped;

        public bool Spinning => stopped < math.Reels;

        public ReelsElement(SlotMachineDef def)
        {
            math = def.Math;
            layout = def.Layout;
            shown = new int[math.Reels, SlotMath.Rows];
            stopped = math.Reels;
            textures = Enumerable.Range(0, math.SymbolCount)
                .Select(s => ModContent.Request<Texture2D>(def.SymbolTexture(s), AssetRequestMode.ImmediateLoad))
                .ToArray();
            Width.Set(0, 1f);
            Height.Set(0, 1f);
            Shuffle(0);
        }

        public void Start(SpinResult spin)
        {
            result = spin;
            time = 0;
            flicker = 0;
            stopped = 0;
        }

        /// <summary> Moves the animation forward. Returns true on the frame when the last reel stops. </summary>
        public bool Advance(float dt)
        {
            if (!Spinning)
                return false;

            time += dt;
            flicker += dt;
            while (Spinning && time >= FirstStop + stopped * StopDelay)
            {
                for (int r = 0; r < SlotMath.Rows; r++)
                    shown[stopped, r] = result.Grid[stopped, r];
                stopped++;
                SoundEngine.PlaySound(SoundID.Tink with { Pitch = stopped * 0.1f, Volume = 0.6f });
            }

            if (flicker >= FlickerTime)
            {
                flicker = 0;
                Shuffle(stopped);
            }

            return !Spinning;
        }

        private void Shuffle(int firstReel)
        {
            for (int c = firstReel; c < math.Reels; c++)
                for (int r = 0; r < SlotMath.Rows; r++)
                    shown[c, r] = Main.rand.Next(math.SymbolCount);
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            Vector2 origin = GetDimensions().Position();
            bool showWin = !Spinning && result != null && result.Winning.Count > 0;
            float pulse = 0.5f + 0.5f * MathF.Sin(Main.GlobalTimeWrappedHourly * 6f);

            for (int c = 0; c < math.Reels; c++)
            {
                for (int r = 0; r < SlotMath.Rows; r++)
                {
                    Vector2 center = origin + new Vector2(layout.ColumnX[c], layout.RowY[r]);
                    var cell = new Rectangle((int)center.X - layout.Cell.X / 2, (int)center.Y - layout.Cell.Y / 2, layout.Cell.X, layout.Cell.Y);
                    bool wins = showWin && result.Winning.Contains((c, r));

                    if (wins)
                        spriteBatch.Draw(TextureAssets.MagicPixel.Value, cell, Color.Gold * (0.25f + 0.25f * pulse));

                    Texture2D texture = textures[shown[c, r]].Value;
                    Color color = showWin && !wins ? Color.White * 0.45f : Color.White;
                    float scale = layout.SymbolScale * (wins ? 1f + 0.1f * pulse : 1f);
                    spriteBatch.Draw(texture, center, null, color, 0f, texture.Size() / 2f, scale, SpriteEffects.None, 0f);
                }
            }
        }
    }
}
