using Terraria;
using Terraria.ModLoader;
using Terraria.UI;
using Microsoft.Xna.Framework;

namespace Casirraria
{
    public class Casirraria : Mod
    {
        public static UserInterface SlotUI;

        public override void Load()
        {
            SlotUI = new UserInterface();
        }

       
     }
}