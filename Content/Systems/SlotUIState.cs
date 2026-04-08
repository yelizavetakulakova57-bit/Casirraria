using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;
using Terraria.UI;
using ReLogic.Content;
using Terraria.ID;
using Microsoft.Xna.Framework.Input;
using Terraria.Audio;
using Terraria.GameContent;

namespace Casirraria.Content.Systems
{
    public class SymbolImage : UIImage
    {
        public bool Highlighted = false;

        public SymbolImage(Asset<Texture2D> texture) : base(texture) { }

        public void ChangeTexture(Asset<Texture2D> newTexture)
        {
            typeof(UIImage)
                .GetField("_texture", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(this, newTexture);
        }

        public void SetHighlight(bool state) => Highlighted = state;

        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);

            if (Highlighted)
            {
                var rect = GetDimensions().ToRectangle();
                spriteBatch.Draw(TextureAssets.MagicPixel.Value, rect, Color.Yellow * 0.45f);
            }
        }
    }

    public class SlotUIState : UIState
    {
        public UIImage MainPanel;

        private List<SymbolImage> slotIcons = new();
        private int currentBet = 1;
        private UIText balanceText;
        private UIText betText;

        private readonly string[] fruitNames =
        {
            "Apple","Banana","Cherry","Coconut","Dragonfruit",
            "Lemon","Peach","Pineapple","Plum","Starfruit"
        };

        private readonly int[] payouts = {1,2,3,4,5,3,2,6,7,10};

        private class Reel { public bool spinning; }

        private List<Reel> reels = new();

        private bool isSpinning = false;
        private bool jackpotHit = false;

        private int[,] finalSymbols = new int[5,3];

        private float spinTimer = 0f;
        private float spinDuration = 1.5f;
        private float reelDelay = 0.2f;

        private readonly List<int[]> lines = new()
        {
            new int[]{0,0,0,0,0},
            new int[]{1,1,1,1,1},
            new int[]{2,2,2,2,2},
            new int[]{0,1,2,1,0},
            new int[]{2,1,0,1,2}
        };

        public override void OnInitialize()
        {
            MainPanel = new UIImage(ModContent.Request<Texture2D>("Casirraria/Content/Systems/SlotFrame"));
            MainPanel.Width.Set(600f, 0);
            MainPanel.Height.Set(369f, 0);
            MainPanel.HAlign = 0.5f;
            MainPanel.VAlign = 0.5f;
            Append(MainPanel);

            // ❌ КНОПКА ЗАКРЫТИЯ (добавлена обратно)
            var closeBtn = new UIImageButton(Main.Assets.Request<Texture2D>("Images/UI/ButtonDelete"));
            closeBtn.Width.Set(30,0);
            closeBtn.Height.Set(30,0);
            closeBtn.Left.Set(560,0);
            closeBtn.Top.Set(10,0);
            closeBtn.OnLeftClick += (evt, el) =>
            {
                SlotUISystem.CloseUI();
                SoundEngine.PlaySound(SoundID.MenuClose);
            };
            MainPanel.Append(closeBtn);

            float spacingX = 33f;
            float spacingY = 33f;
            float startX = (535f - (5*24 + 2*spacingX))/2f;
            float startY = 105f;

            for(int col=0; col<5; col++)
                for(int row=0; row<3; row++)
                {
                    var icon = new SymbolImage(ModContent.Request<Texture2D>("Casirraria/Content/Systems/Symbols/"+fruitNames[0]));
                    icon.Width.Set(24,0);
                    icon.Height.Set(26,0);
                    icon.Left.Set(startX + col*(24+spacingX),0);
                    icon.Top.Set(startY + row*(26+spacingY),0);
                    MainPanel.Append(icon);
                    slotIcons.Add(icon);
                }

            for(int i=0;i<5;i++) reels.Add(new Reel());

            var spinBtn = new UIImageButton(ModContent.Request<Texture2D>("Casirraria/Content/Systems/SpinButton"));
            spinBtn.Width.Set(200,0);
            spinBtn.Height.Set(86,0);
            spinBtn.Left.Set((600f-140f)/2f,0);
            spinBtn.Top.Set(300,0);
            spinBtn.OnLeftClick += (evt, el)=>Spin();
            MainPanel.Append(spinBtn);

            float rightX = 600f-120f;

            var minus = new UIImageButton(ModContent.Request<Texture2D>("Casirraria/Content/Systems/Btn_Minus"));
            minus.Width.Set(48,0);
            minus.Height.Set(48,0);
            minus.Left.Set(rightX,0);
            minus.Top.Set(290,0);
            minus.OnLeftClick += (evt,el)=>
            {
                currentBet = Math.Max(1,currentBet-1);
                betText.SetText(currentBet.ToString());
            };
            MainPanel.Append(minus);

            var plus = new UIImageButton(ModContent.Request<Texture2D>("Casirraria/Content/Systems/Btn_Plus"));
            plus.Width.Set(48,0);
            plus.Height.Set(48,0);
            plus.Left.Set(rightX+60,0);
            plus.Top.Set(290,0);
            plus.OnLeftClick += (evt,el)=>
            {
                currentBet = Math.Min(99,currentBet+1);
                betText.SetText(currentBet.ToString());
            };
            MainPanel.Append(plus);

            balanceText = new UIText("0",0.9f);
            balanceText.Left.Set(30,0);
            balanceText.Top.Set(320,0);
            MainPanel.Append(balanceText);

            betText = new UIText(currentBet.ToString(),1.1f);
            betText.Left.Set(600f-70f,0);
            betText.Top.Set(300,0);
            MainPanel.Append(betText);
        }

        private void DetermineResult()
        {
            jackpotHit = false;

            for(int col=0; col<5; col++)
                for(int row=0; row<3; row++)
                    finalSymbols[col,row]=Main.rand.Next(fruitNames.Length);

            if(Main.rand.NextFloat() < 0.2f)
            {
                int[] line = lines[Main.rand.Next(lines.Count)];
                int symbol = Main.rand.Next(fruitNames.Length);

                for(int c=0;c<5;c++)
                    finalSymbols[c,line[c]] = symbol;
            }

            int center = finalSymbols[0,1];
            jackpotHit = true;
            for(int i=1;i<5;i++)
                if(finalSymbols[i,1]!=center)
                    jackpotHit=false;
        }

        private void Spin()
        {
            if(isSpinning) return;

            if(!Main.LocalPlayer.BuyItem(Item.buyPrice(0,currentBet,0,0)))
                return;

            DetermineResult();

            foreach(var r in reels) r.spinning=true;

            isSpinning=true;
            spinTimer=0f;

            foreach(var icon in slotIcons)
                icon.SetHighlight(false);
        }

        private int CalculateWinnings(out bool isJackpot)
        {
            int total = 0;
            isJackpot = false;

            foreach(var line in lines)
            {
                int first = finalSymbols[0,line[0]];
                bool match = true;

                for(int c=1;c<5;c++)
                    if(finalSymbols[c,line[c]]!=first)
                        match=false;

                if(match)
                {
                    total += payouts[first]*currentBet;

                    for(int c=0;c<5;c++)
                        slotIcons[c*3+line[c]].SetHighlight(true);
                }
            }

            if(jackpotHit)
            {
                int sym = finalSymbols[0,1];
                total += payouts[sym]*currentBet*5;

                for(int c=0;c<5;c++)
                    slotIcons[c*3+1].SetHighlight(true);

                isJackpot = true;
            }

            return total;
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            float delta=(float)gameTime.ElapsedGameTime.TotalSeconds;
            spinTimer+=delta;

            for(int c=0;c<reels.Count;c++)
            {
                if(!reels[c].spinning) continue;

                if(spinTimer%0.05f<delta)
                    for(int r=0;r<3;r++)
                    {
                        int idx=c*3+r;
                        int rand=Main.rand.Next(fruitNames.Length);

                        slotIcons[idx].ChangeTexture(
                            ModContent.Request<Texture2D>("Casirraria/Content/Systems/Symbols/"+fruitNames[rand])
                        );
                    }

                if(spinTimer>spinDuration+c*reelDelay)
                {
                    for(int r=0;r<3;r++)
                    {
                        int idx=c*3+r;
                        int final=finalSymbols[c,r];

                        slotIcons[idx].ChangeTexture(
                            ModContent.Request<Texture2D>("Casirraria/Content/Systems/Symbols/"+fruitNames[final])
                        );
                    }

                    reels[c].spinning=false;
                }
            }

            if(isSpinning && reels.All(r=>!r.spinning))
            {
                isSpinning=false;

                bool isJackpot;
                int win = CalculateWinnings(out isJackpot);

                if(win>0)
                {
                    if(isJackpot)
                        SoundEngine.PlaySound(new SoundStyle("Casirraria/Content/Sounds/JackpotMusic"));
                    else
                        SoundEngine.PlaySound(new SoundStyle("Casirraria/Content/Sounds/LineWin"));

                    while(win>=100)
                    {
                        Item.NewItem(Main.LocalPlayer.GetSource_Misc("Slot"), Main.LocalPlayer.position, ItemID.PlatinumCoin, win/100);
                        win%=100;
                    }

                    if(win>0)
                        Item.NewItem(Main.LocalPlayer.GetSource_Misc("Slot"), Main.LocalPlayer.position, ItemID.GoldCoin, win);
                }
            }

            long gold=0;
            foreach(var item in Main.LocalPlayer.inventory)
            {
                if(item.type==ItemID.GoldCoin) gold+=item.stack;
                if(item.type==ItemID.PlatinumCoin) gold+=item.stack*100;
            }

            balanceText.SetText(gold.ToString());
        }
    }
}