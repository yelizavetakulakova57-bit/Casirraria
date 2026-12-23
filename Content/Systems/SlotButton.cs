using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace Casirraria.Content.Systems
{
    /// <summary> Picture button. The clickable area always matches the picture. </summary>
    internal class SlotButton : UIElement
    {
        private readonly Asset<Texture2D> texture;
        private readonly Func<bool> isDown;
        private float press;

        /// <param name="isDown">While true, the button looks pressed and dimmed.</param>
        public SlotButton(string path, Func<bool> isDown = null)
        {
            texture = ModContent.Request<Texture2D>(path, AssetRequestMode.ImmediateLoad);
            this.isDown = isDown;
            Width.Set(texture.Width(), 0);
            Height.Set(texture.Height(), 0);
        }

        public override void LeftMouseDown(UIMouseEvent evt)
        {
            base.LeftMouseDown(evt);
            press = 1f;
        }

        public override void RightMouseDown(UIMouseEvent evt)
        {
            base.RightMouseDown(evt);
            press = 1f;
        }

        public override void MouseOver(UIMouseEvent evt)
        {
            base.MouseOver(evt);
            SoundEngine.PlaySound(SoundID.MenuTick);
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            float target = isDown?.Invoke() == true ? 1f : 0f;
            press = MathHelper.Lerp(press, target, 0.15f);
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            Color color = Color.Lerp(Color.White, Color.Gray, press * 0.7f);
            if (!IsMouseHovering)
                color *= 0.9f;

            spriteBatch.Draw(texture.Value, GetDimensions().Position() + new Vector2(0, press * 4f), color);
        }
    }
}
