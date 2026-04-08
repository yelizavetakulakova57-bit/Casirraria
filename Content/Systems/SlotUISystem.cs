using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace Casirraria.Content.Systems
{
    public class SlotUISystem : ModSystem
    {
        internal UserInterface MyInterface;
        internal SlotUIState MyState;

        public override void Load()
        {
            if (!Main.dedServ)
            {
                MyInterface = new UserInterface();
                MyState = new SlotUIState();
                MyState.Activate();
            }
        }

        public static void ShowUI()
        {
            var system = ModContent.GetInstance<SlotUISystem>();
            system.MyInterface?.SetState(system.MyState);
        }

        public static void CloseUI()
        {
            var system = ModContent.GetInstance<SlotUISystem>();
            system.MyInterface?.SetState(null);
        }

        public static void ToggleUI()
        {
            var system = ModContent.GetInstance<SlotUISystem>();

            if (system.MyInterface?.CurrentState == null)
                system.MyInterface?.SetState(system.MyState);
            else
                system.MyInterface?.SetState(null);
        }

        public override void UpdateUI(GameTime gameTime)
        {
            if (MyInterface?.CurrentState != null)
                MyInterface.Update(gameTime);
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));

            if (index != -1)
            {
                layers.Insert(index, new LegacyGameInterfaceLayer(
                    "Casirraria: Slot UI",
                    delegate
                    {
                        if (MyInterface?.CurrentState != null)
                        {
                            // FIX для tModLoader 1.4.4+
                            MyInterface.Draw(Main.spriteBatch, new GameTime());
                        }

                        return true;
                    },
                    InterfaceScaleType.UI)
                );
            }
        }
    }
}