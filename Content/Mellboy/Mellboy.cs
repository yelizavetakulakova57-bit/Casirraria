using System;
using System.IO;
using Casirraria.Content.Items;
using Casirraria.Content.Machines;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Casirraria.Content.Mellboy
{
    /// <summary>
    /// Early hardmode boss: a flying head with a money gun in one hand and a hookah in the other.
    /// Below half health it spins the reels and attacks with whatever lands.
    /// </summary>
    [AutoloadBossHead]
    public class Mellboy : ModNPC
    {
        private enum State { MoneyGun, Hookah, Dash, Rage, Reels, CoinRain, Sevens, SteamRing, Stunned }

        private const int BillDamage = 20;
        private const int SteamDamage = 22;
        private const int CoinDamage = 20;
        private const int SevenDamage = 23;

        private const int ReelsTime = 130;
        private const float VvvDamage = 0.05f;

        // Order of attacks after the reels: V V V is the rarest result.
        private static readonly State[] ReelResults = { State.CoinRain, State.Sevens, State.SteamRing, State.Stunned };
        private static readonly int[] ReelWeights = { 30, 28, 27, 15 };

        private static Asset<Texture2D> gunTexture;
        private static Asset<Texture2D> hookahTexture;
        private static Asset<Texture2D>[] reelTextures;

        private bool enraged;
        private byte attack;
        private byte reelResult;
        private float recoil;
        private int moveSoundIn;
        private bool saidLowLife;

        // These two are synced by the game itself.
        private State Current => (State)(int)NPC.ai[0];
        private ref float Timer => ref NPC.ai[1];

        private Player Target => Main.player[NPC.target];
        private int GunSide => Target.Center.X >= NPC.Center.X ? 1 : -1;
        private Vector2 GunPosition => NPC.Center + new Vector2(GunSide * 92, 34);
        private Vector2 HookahPosition => NPC.Center + new Vector2(-GunSide * 88, 24 + 5 * MathF.Sin(Main.GlobalTimeWrappedHourly * 3f));
        private static bool Authority => Main.netMode != NetmodeID.MultiplayerClient;

        public override void Load()
        {
            if (Main.dedServ)
                return;

            const string folder = "Casirraria/Content/Mellboy/";
            gunTexture = ModContent.Request<Texture2D>(folder + "MoneyGun");
            hookahTexture = ModContent.Request<Texture2D>(folder + "Hookah");
            reelTextures = new[]
            {
                ModContent.Request<Texture2D>(folder + "FallingCoin"),
                ModContent.Request<Texture2D>(folder + "Seven"),
                ModContent.Request<Texture2D>(folder + "ReelHookah"),
                ModContent.Request<Texture2D>("Casirraria/Content/Systems/Symbols/Crimson/LetterV")
            };
        }

        public override void Unload()
        {
            gunTexture = null;
            hookahTexture = null;
            reelTextures = null;
        }

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 2;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.TrailCacheLength[Type] = 6;
            NPCID.Sets.TrailingMode[Type] = 0;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 84;
            NPC.height = 96;
            NPC.damage = 55;
            NPC.defense = 18;
            NPC.lifeMax = 18000;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.lavaImmune = true;
            NPC.boss = true;
            NPC.npcSlots = 10f;
            NPC.aiStyle = -1;
            NPC.HitSound = MellboyVoice.Effect("Hit", 0.6f);
            NPC.DeathSound = MellboyVoice.Effect("Defeat", 0.7f);
            NPC.value = Item.buyPrice(gold: 15);
            Music = MusicID.Boss3;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.75f * balance * bossAdjustment);
            NPC.damage = (int)(NPC.damage * 0.8f);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry entry)
        {
            entry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.Casirraria.NPCs.Mellboy.Bestiary"));
        }

        public override void ModifyNPCLoot(NPCLoot loot)
        {
            loot.Add(ItemDropRule.Common(ModContent.ItemType<MellboyLuck>()));
            loot.Add(ItemDropRule.Common(ModContent.ItemType<CasinoChip>(), 1, 5, 10));
            loot.Add(ItemDropRule.Common(ModContent.ItemType<SlotMachine>(), 10));
        }

        public override void BossLoot(ref int potionType) => potionType = ItemID.GreaterHealingPotion;

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(enraged);
            writer.Write(attack);
            writer.Write(reelResult);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            enraged = reader.ReadBoolean();
            attack = reader.ReadByte();
            reelResult = reader.ReadByte();
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => Current is not (State.Rage or State.Reels or State.Stunned);

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => MellboyVoice.PlayerHit();

        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= Main.maxPlayers || Target.dead || !Target.active)
                NPC.TargetClosest();

            if (Target.dead || !Target.active || NPC.Distance(Target.Center) > 6000)
            {
                NPC.velocity.Y -= 0.3f;
                NPC.EncourageDespawn(60);
                return;
            }

            if (NPC.localAI[0] == 0)
            {
                NPC.localAI[0] = 1;
                Say("Start");
            }

            Timer++;
            recoil *= 0.85f;
            NPC.dontTakeDamage = Current == State.Rage;
            NPC.rotation = MathHelper.Lerp(NPC.rotation, NPC.velocity.X * 0.015f, 0.2f);

            if (!enraged && Current != State.Rage && NPC.life < NPC.lifeMax / 2)
            {
                Switch(State.Rage);
                return;
            }

            if (enraged && !saidLowLife && NPC.life < NPC.lifeMax * 0.15f)
            {
                saidLowLife = true;
                Say("LowLife");
                MellboyVoice.Interrupt("Red");
            }

            switch (Current)
            {
                case State.MoneyGun: MoneyGun(); break;
                case State.Hookah: Hookah(); break;
                case State.Dash: Dash(); break;
                case State.Rage: Rage(); break;
                case State.Reels: Reels(); break;
                case State.CoinRain: CoinRain(); break;
                case State.Sevens: Sevens(); break;
                case State.SteamRing: SteamRing(); break;
                case State.Stunned: Stunned(); break;
            }
        }

        private void MoneyGun()
        {
            Hover(new Vector2(-GunSide * 380, -160), 11f);
            int pause = enraged ? 7 : 10;

            // Bursts with breaks, so there is time to answer.
            if (Timer > 30 && Timer % 60 < 38 && Timer % pause == 0)
            {
                Vector2 direction = GunPosition.DirectionTo(Target.Center).RotatedByRandom(0.16f);
                Shoot<Bill>(GunPosition + direction * 44, direction * 10f, BillDamage);
                recoil = 10f;
                SoundEngine.PlaySound(SoundID.Item11 with { Volume = 0.6f, Pitch = 0.4f }, NPC.Center);
            }

            if (Timer >= 240)
                NextAttack();
        }

        private void Hookah()
        {
            Hover(new Vector2(-GunSide * 260, -240), 9f);

            if (Timer > 30 && Timer % (enraged ? 16 : 22) == 0)
            {
                Vector2 bowl = HookahPosition - new Vector2(0, 48);
                Shoot<Steam>(bowl, bowl.DirectionTo(Target.Center).RotatedByRandom(0.3f) * Main.rand.NextFloat(7f, 10f), SteamDamage, 1f);
                SoundEngine.PlaySound(SoundID.Item34 with { Volume = 0.6f }, NPC.Center);
            }

            if (Timer >= 210)
                NextAttack();
        }

        private void Dash()
        {
            const int cycle = 75;
            const int windUp = 35;
            int step = (int)Timer % cycle;

            if (step == 1)
                SoundEngine.PlaySound(MellboyVoice.Effect("WindUp", 0.6f), NPC.Center);

            if (step < windUp)
            {
                // Backs away and shakes before every dash.
                NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionFrom(Target.Center) * 4f, 0.12f);
                NPC.rotation = 0.12f * MathF.Sin(step * 1.2f);
            }
            else if (step == windUp)
            {
                NPC.velocity = NPC.DirectionTo(Target.Center) * (enraged ? 24f : 20f);
                NPC.netUpdate = true;
                SoundEngine.PlaySound(MellboyVoice.Effect("Dash", 0.9f), NPC.Center);
            }
            else if (step > windUp + 25)
            {
                NPC.velocity *= 0.9f;
            }

            if (Timer >= cycle * 3)
                NextAttack();
        }

        private void Rage()
        {
            NPC.velocity *= 0.9f;
            NPC.rotation = 0.08f * MathF.Sin(Timer * 1.5f);

            if (Timer == 2)
            {
                Say("Rage");
                MellboyVoice.Interrupt("NotPolite");
                SoundEngine.PlaySound(MellboyVoice.Effect("Rage", 0.35f), NPC.Center);
            }

            if (Timer >= 90)
            {
                enraged = true;
                attack = 0;
                Switch(State.Reels);
            }
        }

        private void Reels()
        {
            Hover(new Vector2(0, -250), 9f);

            if (Timer == 1 && Authority)
            {
                reelResult = PickReel();
                NPC.netUpdate = true;
            }

            if (Timer is 50 or 75 or 100)
                SoundEngine.PlaySound(SoundID.Tink with { Pitch = Timer / 200f }, NPC.Center);

            if (Timer >= ReelsTime)
            {
                Switch(ReelResults[reelResult]);
                Talk();
            }
        }

        private static byte PickReel()
        {
            int roll = Main.rand.Next(100);
            byte result = 0;
            while (roll >= ReelWeights[result])
                roll -= ReelWeights[result++];
            return result;
        }

        private void CoinRain()
        {
            Hover(new Vector2(0, -280), 7f);

            if (Timer % 5 == 0 && Timer < 200)
            {
                var position = Target.Center + new Vector2(Main.rand.NextFloat(-750, 750) + Target.velocity.X * 40, -620);
                Shoot<FallingCoin>(position, new Vector2(0, Main.rand.NextFloat(3f, 6f)), CoinDamage);
            }

            if (Timer >= 230)
                NextAttack();
        }

        private void Sevens()
        {
            Hover(new Vector2(-GunSide * 320, -200), 5f);

            if (Timer is 30 or 75 or 120)
            {
                const int count = 14;
                float offset = Timer == 75 ? MathHelper.Pi / count : 0;
                for (int i = 0; i < count; i++)
                    Shoot<Seven>(NPC.Center, (MathHelper.TwoPi * i / count + offset).ToRotationVector2() * 4.5f, SevenDamage);
                SoundEngine.PlaySound(SoundID.Item33 with { Volume = 0.7f }, NPC.Center);
            }

            if (Timer >= 170)
                NextAttack();
        }

        private void SteamRing()
        {
            NPC.velocity *= 0.92f;

            // A ring closes in on the target; the gap is the way out.
            if (Timer is 25 or 105 && Authority)
            {
                const int count = 16;
                int gap = Main.rand.Next(count);
                for (int i = 0; i < count; i++)
                {
                    if (i == gap || i == (gap + 1) % count || i == (gap + 2) % count)
                        continue;
                    Vector2 direction = (MathHelper.TwoPi * i / count).ToRotationVector2();
                    Shoot<Steam>(Target.Center + direction * 480, -direction * 8.5f, SteamDamage);
                }
            }

            if (Timer is 25 or 105)
                SoundEngine.PlaySound(SoundID.Item34, NPC.Center);

            if (Timer >= 210)
                NextAttack();
        }

        private void Stunned()
        {
            NPC.velocity = new Vector2(0, MathF.Sin(Timer * 0.1f));
            NPC.rotation = 0.35f * MathF.Sin(Timer * 0.15f);

            if (Timer == 1)
            {
                Say("Vvv");
                SoundEngine.PlaySound(new SoundStyle(SlotMachineDef.Sound("LineWin")) { Volume = 0.7f });
                for (int i = 0; i < 40; i++)
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.GoldCoin, Main.rand.NextFloat(-6, 6), Main.rand.NextFloat(-8, 2));
                if (Authority)
                    NPC.SimpleStrikeNPC((int)(NPC.lifeMax * VvvDamage), 0, crit: true);
            }

            if (Timer >= 150)
                NextAttack();
        }

        private void NextAttack()
        {
            attack++;
            if (enraged)
            {
                // Every ordinary attack is followed by the reels.
                Switch(attack % 2 == 0 ? State.Reels : (State)(attack / 2 % 3));
            }
            else
            {
                Switch((State)(attack % 3));
            }

            if (!Main.rand.NextBool(3))
                Talk();
        }

        // A phrase about the attack that has just begun. Some of them are voiced.
        private void Talk()
        {
            if (Current == State.Stunned)
                return;

            int line = Main.rand.Next(1, 4);
            Say(Current.ToString() + line);

            string voice = (Current, line) switch
            {
                (State.MoneyGun, 1) => "Bem1",
                (State.MoneyGun, 2) => "Bem2",
                (State.Dash, 1) => "Am",
                (State.Dash, 2) => "Faster",
                _ => null
            };
            if (voice != null)
                MellboyVoice.Line(voice);
        }

        private void Switch(State state)
        {
            NPC.ai[0] = (int)state;
            Timer = 0;
            NPC.netUpdate = true;
        }

        private void Hover(Vector2 offset, float speed)
        {
            Vector2 way = Target.Center + offset - NPC.Center;
            Vector2 wanted = way.SafeNormalize(Vector2.Zero) * MathF.Min(speed + way.Length() / 120f, way.Length() / 10f);
            NPC.velocity = Vector2.Lerp(NPC.velocity, wanted, 0.08f);

            if (--moveSoundIn <= 0 && NPC.velocity.Length() > 7f)
            {
                moveSoundIn = 50;
                SoundEngine.PlaySound(MellboyVoice.Effect("Move", 0.5f), NPC.Center);
            }
        }

        // Projectiles belong to the server or to the single player.
        private void Shoot<T>(Vector2 position, Vector2 velocity, int damage, float ai1 = 0f) where T : ModProjectile
        {
            if (Authority)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), position, velocity, ModContent.ProjectileType<T>(),
                    NPC.GetAttackDamage_ForProjectiles(damage, damage * 0.85f), 1f, Main.myPlayer, 0f, ai1);
        }

        // Every client sees the phrase in its own language. In multiplayer the server does not talk.
        public void Say(string key)
        {
            if (Main.dedServ)
                return;

            var area = new Rectangle((int)NPC.position.X, (int)NPC.position.Y - 60, NPC.width, 20);
            CombatText.NewText(area, Color.Gold, Language.GetTextValue("Mods.Casirraria.NPCs.Mellboy." + key), true);
        }

        // Unlike OnKill, this one also runs for the players on a server.
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life > 0)
                return;

            MellboyVoice.Interrupt("Island");
            for (int i = 0; i < 60; i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.GoldCoin, Main.rand.NextFloat(-8, 8), Main.rand.NextFloat(-10, 2));
        }

        public override void FindFrame(int frameHeight) =>
            NPC.frame.Y = enraged || Current == State.Rage ? frameHeight : 0;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[Type].Value;
            Vector2 origin = NPC.frame.Size() / 2f;

            if (Current == State.Dash)
                for (int i = NPC.oldPos.Length - 1; i > 0; i--)
                    spriteBatch.Draw(texture, NPC.oldPos[i] + NPC.Size / 2f - screenPos, NPC.frame, drawColor * (0.35f * (1f - i / (float)NPC.oldPos.Length)), NPC.rotation, origin, NPC.scale, SpriteEffects.None, 0f);

            spriteBatch.Draw(texture, NPC.Center - screenPos, NPC.frame, NPC.GetAlpha(drawColor), NPC.rotation, origin, NPC.scale, SpriteEffects.None, 0f);
            return false;
        }

        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (NPC.IsABestiaryIconDummy)
                return;

            float aim = GunPosition.DirectionTo(Target.Center).ToRotation();
            Texture2D gun = gunTexture.Value;
            spriteBatch.Draw(gun, GunPosition - aim.ToRotationVector2() * recoil - screenPos, null, drawColor, aim, gun.Size() / 2f, 1f,
                GunSide > 0 ? SpriteEffects.None : SpriteEffects.FlipVertically, 0f);

            Texture2D hookah = hookahTexture.Value;
            spriteBatch.Draw(hookah, HookahPosition - screenPos, null, drawColor, NPC.rotation, hookah.Size() / 2f, 1f, SpriteEffects.None, 0f);

            if (Current == State.Reels)
                DrawReels(spriteBatch, NPC.Top - new Vector2(0, 60) - screenPos);
        }

        private void DrawReels(SpriteBatch spriteBatch, Vector2 center)
        {
            for (int i = 0; i < 3; i++)
            {
                Vector2 cell = center + new Vector2((i - 1) * 60, 0);
                var box = new Rectangle((int)cell.X - 27, (int)cell.Y - 27, 54, 54);
                spriteBatch.Draw(TextureAssets.MagicPixel.Value, box, Color.Goldenrod);
                box.Inflate(-4, -4);
                spriteBatch.Draw(TextureAssets.MagicPixel.Value, box, Color.Ivory);

                bool stopped = Timer >= 50 + i * 25;
                int symbol = stopped ? reelResult : ((int)Timer / 4 + i) % reelTextures.Length;
                Texture2D texture = reelTextures[symbol].Value;
                spriteBatch.Draw(texture, cell, null, Color.White, 0f, texture.Size() / 2f, 42f / Math.Max(texture.Width, texture.Height), SpriteEffects.None, 0f);
            }
        }
    }
}
