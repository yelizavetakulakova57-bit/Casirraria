using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using System;
using System.Collections.Generic;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;
using Terraria.UI;
using ReLogic.Content;
using Terraria.GameContent;
using Terraria.ID;

namespace Casirraria.Content.Systems
{
    public class SlotUIState2 : UIState
    {
        private const string FRAME_PATH = "Casirraria/Content/Systems/SlotFrames/SkeletronFrame";
        private const string SYMBOL_PATH = "Casirraria/Content/Systems/Symbols/Skeletron/";
        private const string BUTTON_PATH = "Casirraria/Content/Systems/Buttons/";

        private UIImage panel;

        private UIImageButton spin;
        private UIImageButton plus;
        private UIImageButton minus;

        private UIImageButton coinSilver;
        private UIImageButton coinGold;
        private UIImageButton coinPlatinum;

        private float silverAnim;
        private float goldAnim;
        private float platAnim;

        private UIText betText;

        private int bet = 1;
        private bool spinning;
        private float timer;

        private float spinAnim;
        private float plusAnim;
        private float minusAnim;

        private Vector2 spinBase;
        private Vector2 plusBase;
        private Vector2 minusBase;

        private Vector2 silverBase;
        private Vector2 goldBase;
        private Vector2 platBase;

        private readonly string[] symbolNames =
        {
            "Apple","Banana","Cherry","Coconut","Dragonfruit",
            "Lemon","Peach","Pineapple","Plum","Starfruit"
        };

        private readonly List<SymbolImage> symbols = new();
        private int[,] finalSymbols = new int[5, 3];

        public class SymbolImage : UIImage
        {
            public bool Highlighted;

            public SymbolImage(Asset<Texture2D> tex) : base(tex) { }

            public void ChangeTexture(Asset<Texture2D> tex)
            {
                SetImage(tex);
            }

            public override void Draw(SpriteBatch spriteBatch)
            {
                base.Draw(spriteBatch);

                if (Highlighted)
                {
                    var rect = GetDimensions().ToRectangle();
                    spriteBatch.Draw(TextureAssets.MagicPixel.Value, rect, Color.Red * 0.4f);
                }
            }
        }

        public override void OnInitialize()
        {
            panel = new UIImage(ModContent.Request<Texture2D>(FRAME_PATH));
            panel.Width.Set(650, 0);
            panel.Height.Set(400, 0);
            panel.HAlign = 0.5f;
            panel.VAlign = 0.5f;
            Append(panel);

            var close = new UIImageButton(Main.Assets.Request<Texture2D>("Images/UI/ButtonDelete"));
            close.Left.Set(600, 0);
            close.Top.Set(10, 0);
            close.OnLeftClick += (_, _) => SlotUISystem.CloseUI();
            panel.Append(close);

            int startX = 70;
            int startY = 100;
            int spacingX = 70;
            int spacingY = 60;

            for (int c = 0; c < 5; c++)
            {
                for (int r = 0; r < 3; r++)
                {
                    var img = new SymbolImage(
                        ModContent.Request<Texture2D>(SYMBOL_PATH + symbolNames[0])
                    );

                    img.Width.Set(48, 0);
                    img.Height.Set(48, 0);

                    img.Left.Set(startX + c * spacingX, 0);
                    img.Top.Set(startY + r * spacingY, 0);

                    panel.Append(img);
                    symbols.Add(img);
                }
            }

            spin = new UIImageButton(ModContent.Request<Texture2D>(BUTTON_PATH + "SkeletSpinBtn"));
            spin.Width.Set(225, 0);
            spin.Height.Set(75, 0);
            panel.Append(spin);

            plus = new UIImageButton(ModContent.Request<Texture2D>(BUTTON_PATH + "SkeletPlusBtn"));
            plus.Width.Set(75, 0);
            plus.Height.Set(75, 0);
            Append(plus);

            minus = new UIImageButton(ModContent.Request<Texture2D>(BUTTON_PATH + "SkeletMinusBtn"));
            minus.Width.Set(75, 0);
            minus.Height.Set(75, 0);
            Append(minus);

            coinSilver = new UIImageButton(ModContent.Request<Texture2D>(BUTTON_PATH + "CoinSilver"));
            coinGold = new UIImageButton(ModContent.Request<Texture2D>(BUTTON_PATH + "CoinGold"));
            coinPlatinum = new UIImageButton(ModContent.Request<Texture2D>(BUTTON_PATH + "CoinPlatinum"));

            coinSilver.Width.Set(60, 0);
            coinSilver.Height.Set(60, 0);
            coinGold.Width.Set(60, 0);
            coinGold.Height.Set(60, 0);
            coinPlatinum.Width.Set(60, 0);
            coinPlatinum.Height.Set(60, 0);

            Append(coinSilver);
            Append(coinGold);
            Append(coinPlatinum);

            betText = new UIText("1");
            Append(betText);

            spin.OnLeftClick += (_, _) =>
            {
                if (spinning) return;

                int cost = bet * CoinSelector.GetCoinValue();

                if (!Main.LocalPlayer.BuyItem(cost))
                    return;

                spinAnim = 1f;
                spinning = true;
                timer = 0f;

                GenerateResult();
            };

            plus.OnLeftClick += (_, _) =>
            {
                plusAnim = 1f;
                bet = Math.Min(99, bet + 1);
                betText.SetText(bet.ToString());
            };

            minus.OnLeftClick += (_, _) =>
            {
                minusAnim = 1f;
                bet = Math.Max(1, bet - 1);
                betText.SetText(bet.ToString());
            };

            coinSilver.OnLeftClick += (_, _) => CoinSelector.SelectedCoin = CoinType.Silver;
            coinGold.OnLeftClick += (_, _) => CoinSelector.SelectedCoin = CoinType.Gold;
            coinPlatinum.OnLeftClick += (_, _) => CoinSelector.SelectedCoin = CoinType.Platinum;

            spinBase = new Vector2(212, 305);
            plusBase = new Vector2(780, 300);
            minusBase = new Vector2(670, 300);

            silverBase = new Vector2(-90, 120);
            goldBase = new Vector2(-90, 200);
            platBase = new Vector2(-90, 280);
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            timer += dt;

            if (spinning)
            {
                if (timer % 0.05f < dt)
                {
                    foreach (var s in symbols)
                    {
                        int rand = Main.rand.Next(symbolNames.Length);
                        s.ChangeTexture(ModContent.Request<Texture2D>(SYMBOL_PATH + symbolNames[rand]));
                    }
                }

                if (timer >= 1.5f)
                {
                    spinning = false;
                    ApplyResult();
                    GiveReward();
                }
            }

            spinAnim = spinning ? 1f : MathHelper.Lerp(spinAnim, 0f, 0.1f);
            plusAnim = MathHelper.Lerp(plusAnim, 0f, 0.2f);
            minusAnim = MathHelper.Lerp(minusAnim, 0f, 0.2f);

            silverAnim = MathHelper.Lerp(silverAnim, CoinSelector.SelectedCoin == CoinType.Silver ? 1f : 0f, 0.1f);
            goldAnim   = MathHelper.Lerp(goldAnim,   CoinSelector.SelectedCoin == CoinType.Gold ? 1f : 0f, 0.1f);
            platAnim   = MathHelper.Lerp(platAnim,   CoinSelector.SelectedCoin == CoinType.Platinum ? 1f : 0f, 0.1f);

            UpdateButton(spin, spinBase, spinAnim, true);
            UpdateButton(plus, plusBase, plusAnim, false);
            UpdateButton(minus, minusBase, minusAnim, false);

            UpdateButton(coinSilver, silverBase, silverAnim, false);
            UpdateButton(coinGold, goldBase, goldAnim, false);
            UpdateButton(coinPlatinum, platBase, platAnim, false);

            PositionUI();
        }

        private void UpdateButton(UIImageButton btn, Vector2 basePos, float anim, bool isSpin)
        {
            float offset = anim * 4f;

            btn.Left.Pixels = basePos.X;
            btn.Top.Pixels = basePos.Y + offset;

            float alpha = isSpin
                ? (spinning ? 0.6f : 1f)
                : (anim > 0.05f ? 0.6f : 1f);

            btn.SetVisibility(alpha, alpha);
        }

        private void PositionUI()
        {
            var panelPos = panel.GetDimensions();

            plus.Left.Pixels = panelPos.X + panelPos.Width + 20f;
            plus.Top.Pixels = panelPos.Y + 300f;

            minus.Left.Pixels = panelPos.X + panelPos.Width + 110f;
            minus.Top.Pixels = panelPos.Y + 300f;

            betText.Left.Pixels = panelPos.X + panelPos.Width + 97f;
            betText.Top.Pixels = panelPos.Y + 280f;

            coinSilver.Left.Pixels = panelPos.X + panelPos.Width - 905f;
            coinSilver.Top.Pixels = panelPos.Y + 120f;

            coinGold.Left.Pixels = panelPos.X + panelPos.Width - 905f;
            coinGold.Top.Pixels = panelPos.Y + 200f;

            coinPlatinum.Left.Pixels = panelPos.X + panelPos.Width - 905f;
            coinPlatinum.Top.Pixels = panelPos.Y + 280f;
        }
	private void GenerateResult()
	{
    		for (int c = 0; c < 5; c++)
        		for (int r = 0; r < 3; r++)
            			finalSymbols[c, r] = Main.rand.Next(symbolNames.Length);
	}
        private void ApplyResult()
        {
            for (int c = 0; c < 5; c++)
                for (int r = 0; r < 3; r++)
                {
                    int idx = c * 3 + r;
                    symbols[idx].ChangeTexture(
                        ModContent.Request<Texture2D>(
                            SYMBOL_PATH + symbolNames[finalSymbols[c, r]]
                        )
                    );
                }
        }

        private void GiveReward()
        {
            int win = Main.rand.Next(0, 5) * bet;
            if (win <= 0) return;

            int coinItem = CoinSelector.GetCoinItem();

            Item.NewItem(
                Main.LocalPlayer.GetSource_Misc("Slot"),
                Main.LocalPlayer.position,
                coinItem,
                win
            );
        }
    }
}