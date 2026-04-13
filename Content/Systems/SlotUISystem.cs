using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;
using System.Collections.Generic;

namespace Casirraria.Content.Systems
{
    public enum SlotType
    {
        Crimson = 0,
        Skeletron = 1,
        Hallowed = 2,
        Luminite = 3
    }

    public class SlotUISystem : ModSystem
    {
        internal static UserInterface SlotInterface;
        internal static UIState CurrentState;

        private static GameTime _lastUpdate;

        public override void Load()
        {
            SlotInterface = new UserInterface();
        }

        public override void Unload()
        {
            SlotInterface = null;
            CurrentState = null;
        }

        // 🔥 ГЛАВНЫЙ МЕТОД ОТКРЫТИЯ
        public static void OpenUI(SlotType type)
        {
            // ❗ не открывать, если уже открыт
            if (CurrentState != null)
                return;

            UIState newState = type switch
            {
                SlotType.Crimson => new SlotUIState1(),
                SlotType.Skeletron => new SlotUIState2(),
                SlotType.Hallowed => new SlotUIState3(),
                SlotType.Luminite => new SlotUIState4(),
                _ => null
            };

            if (newState == null)
                return;

            CurrentState = newState;
            CurrentState.Activate();
            SlotInterface?.SetState(CurrentState);
        }

        public static void CloseUI()
        {
            SlotInterface?.SetState(null);
            CurrentState = null;
        }

        public override void UpdateUI(GameTime gameTime)
        {
            _lastUpdate = gameTime;

            if (SlotInterface?.CurrentState != null)
                SlotInterface.Update(gameTime);
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");

            if (index != -1)
            {
                layers.Insert(index, new LegacyGameInterfaceLayer(
                    "Casirraria: Slot UI",
                    delegate
                    {
                        if (SlotInterface?.CurrentState != null)
                        {
                            SlotInterface.Draw(Main.spriteBatch, _lastUpdate);
                        }
                        return true;
                    },
                    InterfaceScaleType.UI
                ));
            }
        }
    }
}