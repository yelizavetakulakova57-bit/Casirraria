using System;
using System.Linq;
using Casirraria.Content.Machines;
using Casirraria.Content.Mellboy;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using ReLogic.Utilities;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace Casirraria.Content.Systems
{
    /// <summary> The slot machine window. One class serves every machine. </summary>
    internal class SlotUIState : UIState
    {
        private const int MaxBet = 99;
        private const int LosePhrases = 3;

        // One win out of this many also brings a casino chip.
        private const int ChipChance = 10;

        // How long auto spin shows a result before the next spin, in seconds.
        private const float LosePause = 0.8f;
        private const float WinPause = 1.8f;
        private const float JackpotPause = 12.5f; // the length of the jackpot music

        // Below this width the side controls would leave the screen, so they go under the frame.
        private const int WideLayoutWidth = 1180;

        // Remembered between openings.
        private static int coinValue = Coins.Gold;
        private static int bet = 1;

        private readonly SlotMachineDef def;

        private ReelsElement reels;
        private UIText betText;
        private UIText balanceText;
        private UIText resultText;

        private SpinResult pending;
        private long pendingStake;
        private SlotId spinSound;
        private UITextPanel<string> autoButton;
        private bool autoSpin;
        private float autoDelay;

        public SlotUIState(SlotMachineDef def) => this.def = def;

        private static string Text(string key, params object[] args) =>
            Language.GetTextValue("Mods.Casirraria.UI." + key, args);

        public override void OnInitialize()
        {
            SlotMachineLayout layout = def.Layout;
            var panel = new UIImage(ModContent.Request<Texture2D>(def.FrameTexture, AssetRequestMode.ImmediateLoad));
            Place(panel, 0, 0, layout.Size.X, layout.Size.Y);
            Append(panel);

            reels = new ReelsElement(def);
            panel.Append(reels);

            var close = new UIImageButton(Main.Assets.Request<Texture2D>("Images/UI/ButtonDelete", AssetRequestMode.ImmediateLoad));
            close.Left.Set(layout.CloseButton.X, 0);
            close.Top.Set(layout.CloseButton.Y, 0);
            close.OnLeftClick += (_, _) => SlotUISystem.Close();
            panel.Append(close);

            var spin = new SlotButton(def.ButtonTexture("Spin"), () => reels.Spinning);
            spin.Left.Set(layout.SpinButton.X, 0);
            spin.Top.Set(layout.SpinButton.Y, 0);
            spin.OnLeftClick += (_, _) => Spin();
            panel.Append(spin);

            bool wide = PlayerInput.RealScreenWidth / Main.UIScale >= WideLayoutWidth;

            AddCoin("Silver", Coins.Silver, wide ? new Vector2(-450, -55) : new Vector2(-215, 235));
            AddCoin("Gold", Coins.Gold, wide ? new Vector2(-450, 5) : new Vector2(-10, 235));
            AddCoin("Platinum", Coins.Platinum, wide ? new Vector2(-450, 65) : new Vector2(205, 235));

            Vector2 betCenter = wide ? new Vector2(450, 137) : new Vector2(0, 300);
            AddBetButton("Minus", -1, betCenter + new Vector2(-75, 0));
            AddBetButton("Plus", 1, betCenter + new Vector2(75, 0));

            AddAutoButton(wide ? new Vector2(450, 200) : new Vector2(230, 300));

            betText = AddText(betCenter, 1.4f);
            balanceText = AddText(wide ? new Vector2(450, 15) : new Vector2(-230, 310), 0.85f);
            resultText = AddText(new Vector2(0, -layout.Size.Y / 2 - 28), 1.3f);
            RefreshTexts();
        }

        // Positions an element by its center, relative to the center of the screen.
        private static void Place(UIElement element, float x, float y, float width, float height)
        {
            element.HAlign = 0.5f;
            element.VAlign = 0.5f;
            element.Left.Set(x, 0);
            element.Top.Set(y, 0);
            element.Width.Set(width, 0);
            element.Height.Set(height, 0);
        }

        private UIText AddText(Vector2 center, float scale)
        {
            var text = new UIText("", scale) { IgnoresMouseInteraction = true };
            text.HAlign = 0.5f;
            text.VAlign = 0.5f;
            text.Left.Set(center.X, 0);
            text.Top.Set(center.Y, 0);
            Append(text);
            return text;
        }

        private void AddButton(SlotButton button, Vector2 center)
        {
            Place(button, center.X, center.Y, button.Width.Pixels, button.Height.Pixels);
            Append(button);
        }

        private void AddCoin(string name, int value, Vector2 center)
        {
            var button = new SlotButton(SlotMachineDef.CoinTexture(name), () => coinValue == value);
            button.OnLeftClick += (_, _) =>
            {
                if (!reels.Spinning)
                    coinValue = value;
            };
            AddButton(button, center);
        }

        private void AddBetButton(string name, int direction, Vector2 center)
        {
            var button = new SlotButton(def.ButtonTexture(name));
            button.OnLeftClick += (_, _) => ChangeBet(direction);
            button.OnRightClick += (_, _) => ChangeBet(direction * 10);
            AddButton(button, center);
        }

        private void AddAutoButton(Vector2 center)
        {
            autoButton = new UITextPanel<string>("");
            Place(autoButton, center.X, center.Y, 160, 40);
            autoButton.OnLeftClick += (_, _) =>
            {
                SetAutoSpin(!autoSpin);
                SoundEngine.PlaySound(SoundID.MenuTick);
            };
            Append(autoButton);
            SetAutoSpin(false);
        }

        private void SetAutoSpin(bool on)
        {
            autoSpin = on;
            autoDelay = 0;
            autoButton.SetText(Text(on ? "AutoOn" : "AutoOff"));
            autoButton.BackgroundColor = (on ? Color.ForestGreen : new Color(63, 82, 151)) * 0.85f;
        }

        private void ChangeBet(int amount)
        {
            if (!reels.Spinning)
                bet = Math.Clamp(bet + amount, 1, MaxBet);
        }

        private void Spin()
        {
            if (reels.Spinning)
                return;

            long stake = (long)bet * coinValue;
            if (!Main.LocalPlayer.BuyItem(stake))
            {
                resultText.SetText(Text("NoMoney"));
                resultText.TextColor = Color.Tomato;
                if (autoSpin)
                    SetAutoSpin(false);
                SoundEngine.PlaySound(SoundID.MenuClose);
                return;
            }

            // The stake and the outcome are fixed here; nothing pressed later can change them.
            pendingStake = stake;
            bool lucky = Main.LocalPlayer.GetModPlayer<CasinoPlayer>().Lucky;
            pending = lucky ? def.Math.SpinLucky(Main.rand.Next) : def.Math.Spin(Main.rand.Next);
            reels.Start(pending);
            resultText.SetText("");
            spinSound = SoundEngine.PlaySound(new SoundStyle(SlotMachineDef.Sound("SpinLoop")) { IsLooped = true, Volume = 0.5f });
        }

        /// <summary> Pays for an unfinished spin right away, for example when the window closes. </summary>
        public void FinishNow()
        {
            StopSpinSound();
            if (pending == null)
                return;

            long payout = pending.Payout(pendingStake);
            pending = null;
            if (payout > 0)
                Coins.Give(Main.LocalPlayer, payout);
        }

        private void ShowResult()
        {
            long payout = pending.Payout(pendingStake);
            if (payout > 0)
            {
                bool jackpot = pending.IsJackpot;
                bool mascot = pending.Winning.Any(cell => def.IsMascot(pending.Grid[cell.reel, cell.row]));
                string message = mascot ? "MascotWin" : jackpot ? "Jackpot" : "Win";
                resultText.SetText(Text(message, Main.ValueToCoins(payout)));
                resultText.TextColor = mascot ? Color.HotPink : jackpot ? Color.Gold : Color.LightGreen;
                autoDelay = jackpot ? JackpotPause : WinPause;
                if (Main.rand.NextBool(ChipChance))
                    Main.LocalPlayer.QuickSpawnItem(Main.LocalPlayer.GetSource_Misc("SlotMachine"), ModContent.ItemType<CasinoChip>());
                SoundEngine.PlaySound(new SoundStyle(SlotMachineDef.Sound(jackpot ? "JackpotMusic" : "LineWin")) { Volume = 0.7f });
            }
            else
            {
                resultText.SetText(Text("Lose" + Main.rand.Next(1, LosePhrases + 1)));
                resultText.TextColor = Color.LightGray;
                autoDelay = LosePause;
            }

            FinishNow();
        }

        private void StopSpinSound()
        {
            if (SoundEngine.TryGetActiveSound(spinSound, out ActiveSound sound))
                sound.Stop();
            spinSound = SlotId.Invalid;
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (reels.Advance(dt))
                ShowResult();
            else if (autoSpin && !reels.Spinning && (autoDelay -= dt) <= 0)
                Spin();

            RefreshTexts();

            foreach (UIElement child in Children)
                if (!child.IgnoresMouseInteraction && child.ContainsPoint(Main.MouseScreen))
                    Main.LocalPlayer.mouseInterface = true;
        }

        private void RefreshTexts()
        {
            SetIfChanged(betText, bet.ToString());
            long carried = Coins.Carried(Main.LocalPlayer);
            SetIfChanged(balanceText, BalanceColumn(carried));
        }

        // One kind of coin per line, so the text stays narrow and never covers the frame.
        private static string BalanceColumn(long copper)
        {
            string text = Text("Balance");
            if (copper == 0)
                return text + "\n0";

            AddLine("Platinum", copper / Coins.Platinum);
            AddLine("Gold", copper % Coins.Platinum / Coins.Gold);
            AddLine("Silver", copper % Coins.Gold / Coins.Silver);
            AddLine("Copper", copper % Coins.Silver);
            return text;

            void AddLine(string coin, long amount)
            {
                if (amount > 0)
                    text += "\n" + Text("Coins." + coin, amount);
            }
        }

        private static void SetIfChanged(UIText element, string text)
        {
            if (element.Text != text)
                element.SetText(text);
        }
    }
}
