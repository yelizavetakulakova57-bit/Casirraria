using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Casirraria.Content.Mellboy
{
    public abstract class MellboyProjectile : ModProjectile
    {
        protected void Setup(int size, int time)
        {
            Projectile.width = size;
            Projectile.height = size;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = time;
            // Own invincibility timer: touching the boss does not make the player immune to his shots.
            CooldownSlot = ImmunityCooldownID.Bosses;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => MellboyVoice.PlayerHit();

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;
    }

    /// <summary> A banknote from the money gun. Flutters a little on its way. </summary>
    public class Bill : MellboyProjectile
    {
        public override void SetDefaults() => Setup(16, 240);

        public override void AI()
        {
            Projectile.ai[0]++;
            Projectile.position += Projectile.velocity.RotatedBy(MathHelper.PiOver2) * 0.12f * MathF.Cos(Projectile.ai[0] * 0.15f);
            Projectile.rotation = Projectile.velocity.ToRotation() + 0.3f * MathF.Sin(Projectile.ai[0] * 0.2f);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            base.OnHitPlayer(target, info);
            target.GetModPlayer<CasinoPlayer>().AllowNextShot(5);
            Projectile.Kill();
        }
    }

    /// <summary> A hookah cloud: slows down, hangs in the air and melts away. With ai[1] = 1 it drifts after the player. </summary>
    public class Steam : MellboyProjectile
    {
        private const int FadeIn = 10;
        private const int FadeOut = 30;

        public override void SetDefaults()
        {
            Setup(44, 200);
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            Projectile.ai[0]++;
            Projectile.velocity *= 0.985f;
            if (Projectile.ai[1] == 1)
            {
                Player target = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
                Projectile.velocity += Projectile.DirectionTo(target.Center) * 0.05f;
            }
            Projectile.rotation += 0.01f;
            Projectile.Opacity = Math.Min(1f, Math.Min(Projectile.ai[0] / FadeIn, Projectile.timeLeft / (float)FadeOut)) * 0.9f;
        }

        // A cloud that can hardly be seen does not hurt.
        public override bool CanHitPlayer(Player target) => Projectile.Opacity > 0.4f;

        // Smoke gets under the armor.
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers) => modifiers.ArmorPenetration += 25;

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            base.OnHitPlayer(target, info);
            target.GetModPlayer<CasinoPlayer>().AllowNextShot(30);
        }
    }

    /// <summary> Rain of coins. </summary>
    public class FallingCoin : MellboyProjectile
    {
        public override void SetDefaults() => Setup(18, 200);

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.12f, 11f);
            Projectile.rotation += 0.15f;
            if (Main.rand.NextBool(6))
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GoldCoin);
        }
    }

    /// <summary> A lucky seven. Unlucky for the player: speeds up as it flies. </summary>
    public class Seven : MellboyProjectile
    {
        public override void SetDefaults() => Setup(20, 180);

        public override void AI()
        {
            if (Projectile.velocity.Length() < 12f)
                Projectile.velocity *= 1.015f;
            Projectile.rotation = 0.25f * MathF.Sin(Projectile.timeLeft * 0.2f);
        }
    }
}
