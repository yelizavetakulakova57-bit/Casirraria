using Casirraria.Content.Machines;
using ReLogic.Utilities;
using Terraria;
using Terraria.Audio;

namespace Casirraria.Content.Mellboy
{
    /// <summary> The voice of the boss. One line at a time, and laughs are not too frequent. </summary>
    public static class MellboyVoice
    {
        private const int LaughPause = 240;

        private static SlotId current;
        private static uint lastLaugh;

        /// <summary> The player got hit: a clap every time and a laugh once in a while. </summary>
        public static void PlayerHit()
        {
            SoundEngine.PlaySound(Effect("Clap" + Main.rand.Next(1, 5), 0.7f));
            Laugh();
        }

        private static void Laugh()
        {
            if (Main.GameUpdateCount - lastLaugh < LaughPause || SoundEngine.TryGetActiveSound(current, out _))
                return;

            lastLaugh = Main.GameUpdateCount;
            Play("Laugh" + Main.rand.Next(1, 5), 0.8f);
        }

        /// <summary> A phrase that is skipped if the boss is already talking. </summary>
        public static void Line(string name)
        {
            if (!SoundEngine.TryGetActiveSound(current, out _))
                Interrupt(name);
        }

        /// <summary> An important phrase: cuts off whatever is being said. </summary>
        public static void Interrupt(string name)
        {
            lastLaugh = Main.GameUpdateCount;
            Play(name, 0.9f);
        }

        /// <summary> A sound that is not a voice: moves, dashes, hits. </summary>
        public static SoundStyle Effect(string name, float volume) =>
            new(SlotMachineDef.Sound("Mellboy/" + name)) { Volume = volume, PitchVariance = 0.12f, MaxInstances = 3 };

        private static void Play(string name, float volume)
        {
            if (Main.dedServ)
                return;

            if (SoundEngine.TryGetActiveSound(current, out ActiveSound previous))
                previous.Stop();
            current = SoundEngine.PlaySound(new SoundStyle(SlotMachineDef.Sound("Mellboy/" + name)) { Volume = volume });
        }
    }
}
