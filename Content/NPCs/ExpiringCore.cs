using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using CompTechMod.Content.Projectiles;
using CompTechMod.Content.Items;
using CompTechMod.Common.Systems;
using System;

namespace CompTechMod.Content.NPCs
{
    [AutoloadBossHead]
    public class ExpiringCore : ModNPC
    {
        private int phase;
        private int currentPhase = -1;
        private int attackTimer;
        private int attackCycle;
        private int despawnTimer;
        private int dashTimer;
        private int projectileIndex;
        private float rotationAngle;
        private float orbitDirection = 1f;

        private static readonly int[] HostileProjectiles =
        {
            ProjectileID.QueenBeeStinger,
            ProjectileID.CursedFlameHostile,
            ProjectileID.DeathLaser,
            ProjectileID.CultistBossFireBall,
            ProjectileID.CultistBossLightningOrb,
            ProjectileID.PhantasmalBolt,
            ProjectileID.PhantasmalSphere,
            ProjectileID.NebulaSphere,
            ProjectileID.VortexAcid,
            ProjectileID.MoonlordBullet,
            ProjectileID.SaucerLaser,
            ProjectileID.SaucerMissile,
            ProjectileID.DD2JavelinHostile,
            ProjectileID.DD2OgreSpit,
            ProjectileID.DeerclopsRangedProjectile,
            ProjectileID.InfernoHostileBolt,
            ProjectileID.InfernoHostileBlast,
            ProjectileID.LostSoulHostile,
            ProjectileID.UnholyTridentHostile,
            ProjectileID.SandnadoHostile
        };

        private static readonly int[] MinionTypes =
        {
            NPCID.Creeper,
            NPCID.Probe,
            NPCID.SolarCorite,
            NPCID.SolarSroller,
            NPCID.NebulaHeadcrab,
            NPCID.NebulaSoldier,
            NPCID.VortexRifleman,
            NPCID.VortexSoldier,
            NPCID.StardustCellSmall,
            NPCID.StardustSoldier
        };

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 1;
        }

        public override void SetDefaults()
        {
            NPC.width = 110;
            NPC.height = 110;

            NPC.damage = 650;
            NPC.defense = 40;
            NPC.lifeMax = 5000000;

            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;

            NPC.value = Item.buyPrice(platinum: 5);
            NPC.npcSlots = 20f;

            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;

            Music = MusicLoader.GetMusicSlot(Mod, "Assets/Music/ExpiringCoreOst");
            SceneEffectPriority = SceneEffectPriority.BossHigh;
        }

        public override void ApplyDifficultyAndPlayerScaling(
            int numPlayers,
            float balance,
            float bossAdjustment)
        {
            if (Main.masterMode)
            {
                NPC.lifeMax = 25000000;
            }
            else if (Main.expertMode)
            {
                NPC.lifeMax = 15000000;
            }
            else
            {
                NPC.lifeMax = 5000000;
            }
        }

        public override void AI()
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                if (!AnyAlivePlayer())
                {
                    DespawnBehavior();
                    return;
                }
            }

            if (NPC.target < 0 ||
                NPC.target >= Main.maxPlayers ||
                !Main.player[NPC.target].active ||
                Main.player[NPC.target].dead ||
                Main.player[NPC.target].ghost)
            {
                NPC.TargetClosest();
            }

            if (NPC.target < 0 ||
                NPC.target >= Main.maxPlayers ||
                !Main.player[NPC.target].active ||
                Main.player[NPC.target].dead ||
                Main.player[NPC.target].ghost)
            {
                NPC.dontTakeDamage = true;
                return;
            }

            Player player = Main.player[NPC.target];

            despawnTimer = 0;
            NPC.dontTakeDamage = false;

            float pulse = (float)Math.Sin(Main.GameUpdateCount * 0.12f) * 0.5f + 0.5f;

            Lighting.AddLight(
                NPC.Center,
                1.8f * pulse,
                0.05f,
                0.05f
            );

            float lifeRatio = (float)NPC.life / NPC.lifeMax;

            int newPhase;

            if (lifeRatio <= 0.10f)
                newPhase = 4;
            else if (lifeRatio <= 0.35f)
                newPhase = 3;
            else if (lifeRatio <= 0.65f)
                newPhase = 2;
            else
                newPhase = 1;

            if (newPhase != currentPhase)
            {
                currentPhase = newPhase;
                phase = newPhase;

                attackTimer = 0;
                attackCycle = 0;
                dashTimer = 0;

                NPC.netUpdate = true;

                if (Main.netMode != NetmodeID.MultiplayerClient)
                    PhaseTransition();
            }

            rotationAngle += 0.045f + phase * 0.018f;

            UpdateMovement(player);
            UpdateAttacks(player);
        }

        private bool AnyAlivePlayer()
        {
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];

                if (player.active && !player.dead && !player.ghost)
                    return true;
            }

            return false;
        }

        private void DespawnBehavior()
        {
            despawnTimer++;

            NPC.dontTakeDamage = true;

            NPC.velocity = Vector2.Lerp(
                NPC.velocity,
                new Vector2(0f, -18f),
                0.04f
            );

            NPC.rotation += 0.08f;

            if (despawnTimer > 180 &&
                Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.active = false;
                NPC.netUpdate = true;
            }
        }

        private void PhaseTransition()
        {
            SoundEngine.PlaySound(SoundID.Roar, NPC.Center);

            int count = 24 + phase * 8;

            for (int i = 0; i < count; i++)
            {
                float angle = MathHelper.TwoPi * i / count;

                Vector2 velocity = Vector2.UnitX.RotatedBy(angle) *
                    (10f + phase * 1.5f);

                SpawnProjectile(
                    ProjectileID.PhantasmalBolt,
                    NPC.Center,
                    velocity,
                    200 + phase * 35
                );
            }

            SpawnMinions(phase * 3);

            attackTimer = 0;
            attackCycle = 0;
        }

        private void UpdateMovement(Player player)
        {
            if (dashTimer > 0)
            {
                dashTimer--;
                NPC.rotation = NPC.velocity.X * 0.025f;
                return;
            }

            float distance = Vector2.Distance(NPC.Center, player.Center);

            if (distance > 850f)
            {
                Vector2 chaseDirection =
                    (player.Center - NPC.Center).SafeNormalize(Vector2.UnitX);

                float chaseSpeed = 24f + phase * 2f;

                NPC.velocity = Vector2.Lerp(
                    NPC.velocity,
                    chaseDirection * chaseSpeed,
                    0.14f
                );

                NPC.rotation = NPC.velocity.X * 0.02f;
                return;
            }

            if (distance > 1500f &&
                Main.netMode != NetmodeID.MultiplayerClient)
            {
                Vector2 offset = new Vector2(
                    player.direction == 1 ? -380f : 380f,
                    -100f
                );

                NPC.Center = player.Center + offset;
                NPC.velocity = Vector2.Zero;
                NPC.netUpdate = true;

                RadialAttack(16 + phase * 4, 9f + phase);
                return;
            }

            float radius = 270f - phase * 25f;
            float height = -180f + phase * 20f;

            Vector2 targetPosition = player.Center + new Vector2(
                (float)Math.Cos(rotationAngle * orbitDirection) * radius,
                height + (float)Math.Sin(rotationAngle * 1.5f) * 95f
            );

            Vector2 direction = targetPosition - NPC.Center;

            float speed = 17f + phase * 2f;

            Vector2 desiredVelocity =
                direction.SafeNormalize(Vector2.UnitY) * speed;

            NPC.velocity = Vector2.Lerp(
                NPC.velocity,
                desiredVelocity,
                0.09f + phase * 0.025f
            );

            float maxSpeed = 24f + phase * 2f;

            if (NPC.velocity.Length() > maxSpeed)
                NPC.velocity = Vector2.Normalize(NPC.velocity) * maxSpeed;

            NPC.rotation = NPC.velocity.X * 0.018f;
        }

        private void UpdateAttacks(Player player)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            attackTimer++;

            switch (phase)
            {
                case 1:
                    PhaseOneAttacks(player);
                    break;

                case 2:
                    PhaseTwoAttacks(player);
                    break;

                case 3:
                    PhaseThreeAttacks(player);
                    break;

                case 4:
                    PhaseFourAttacks(player);
                    break;
            }
        }

        private void PhaseOneAttacks(Player player)
        {
            if (attackTimer == 35)
                FanAttack(player, 9, 0.85f, 10f);

            if (attackTimer == 85)
                RingAttack(player, 16, 10f, 0.35f);

            if (attackTimer == 140)
                RainAttack(player, 7, 10f);

            if (attackTimer == 195)
                CrossAttack(player, 10f);

            if (attackTimer == 230)
                DashAtPlayer(player, 27f);

            if (attackTimer >= 300)
                EndAttackCycle(4);
        }

        private void PhaseTwoAttacks(Player player)
        {
            if (attackTimer == 25)
                DoubleFanAttack(player, 9, 0.8f, 10.5f);

            if (attackTimer == 65)
                RingAttack(player, 20, 11f, 0.30f);

            if (attackTimer == 105)
                RainAttack(player, 9, 11f);

            if (attackTimer == 145)
                DashAtPlayer(player, 31f);

            if (attackTimer == 175)
                SpiralAttack(18, 10f);

            if (attackTimer == 215)
                CrossAttack(player, 12f);

            if (attackTimer >= 265)
                EndAttackCycle(5);
        }

        private void PhaseThreeAttacks(Player player)
        {
            if (attackTimer == 15)
                DoubleFanAttack(player, 11, 0.95f, 12f);

            if (attackTimer == 50)
                RingAttack(player, 24, 11f, 0.25f);

            if (attackTimer == 85)
                RainAttack(player, 11, 12f);

            if (attackTimer == 120)
                DashAtPlayer(player, 34f);

            if (attackTimer == 155)
                SpiralAttack(24, 11f);

            if (attackTimer == 185)
                HomingPressureAttack(player, 9, 13f);

            if (attackTimer == 220)
                CrossAttack(player, 13f);

            if (attackTimer >= 255)
                EndAttackCycle(6);
        }

        private void PhaseFourAttacks(Player player)
        {
            if (attackTimer == 10)
                DoubleFanAttack(player, 13, 1.1f, 13f);

            if (attackTimer == 40)
                RingAttack(player, 30, 12f, 0.20f);

            if (attackTimer == 70)
                RainAttack(player, 14, 13f);

            if (attackTimer == 100)
                DashAtPlayer(player, 38f);

            if (attackTimer == 130)
                SpiralAttack(30, 12f);

            if (attackTimer == 160)
                HomingPressureAttack(player, 12, 14f);

            if (attackTimer == 190)
                CrossAttack(player, 15f);

            if (attackTimer == 215)
            {
                RadialAttack(24, 13f);
                SpawnMinions(4);
            }

            if (attackTimer >= 245)
                EndAttackCycle(8);
        }

        private void EndAttackCycle(int minions)
        {
            attackTimer = 0;
            attackCycle++;

            if (attackCycle % 2 == 0)
                SpawnMinions(minions);

            orbitDirection *= -1f;

            NPC.netUpdate = true;
        }

        private void FanAttack(
            Player player,
            int count,
            float spread,
            float speed)
        {
            float baseAngle =
                (player.Center - NPC.Center).ToRotation();

            for (int i = 0; i < count; i++)
            {
                float amount = (float)i / (count - 1);

                float angle = baseAngle +
                    MathHelper.Lerp(-spread, spread, amount);

                Vector2 velocity =
                    Vector2.UnitX.RotatedBy(angle) * speed;

                SpawnNextProjectile(
                    NPC.Center,
                    velocity,
                    160 + phase * 30
                );
            }
        }

        private void DoubleFanAttack(
            Player player,
            int count,
            float spread,
            float speed)
        {
            float baseAngle =
                (player.Center - NPC.Center).ToRotation();

            for (int wave = 0; wave < 2; wave++)
            {
                float offset = wave == 0 ? -0.22f : 0.22f;

                for (int i = 0; i < count; i++)
                {
                    float amount = (float)i / (count - 1);

                    float angle = baseAngle +
                        offset +
                        MathHelper.Lerp(-spread, spread, amount);

                    Vector2 velocity =
                        Vector2.UnitX.RotatedBy(angle) *
                        (speed + wave * 1.5f);

                    SpawnNextProjectile(
                        NPC.Center,
                        velocity,
                        180 + phase * 30
                    );
                }
            }
        }

        private void RingAttack(
            Player player,
            int count,
            float speed,
            float safeAngle)
        {
            float targetAngle =
                (player.Center - NPC.Center).ToRotation();

            float corridorAngle = targetAngle +
                (attackCycle % 2 == 0 ? safeAngle : -safeAngle);

            for (int i = 0; i < count; i++)
            {
                float angle = MathHelper.TwoPi * i / count;

                float difference =
                    MathHelper.WrapAngle(angle - corridorAngle);

                if (Math.Abs(difference) < 0.30f)
                    continue;

                Vector2 velocity =
                    Vector2.UnitX.RotatedBy(angle) * speed;

                SpawnNextProjectile(
                    NPC.Center,
                    velocity,
                    170 + phase * 35
                );
            }
        }

        private void SpiralAttack(int count, float speed)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = rotationAngle +
                    MathHelper.TwoPi * i / count;

                Vector2 velocity =
                    Vector2.UnitX.RotatedBy(angle) * speed;

                SpawnNextProjectile(
                    NPC.Center,
                    velocity,
                    180 + phase * 35
                );
            }
        }

        private void RadialAttack(int count, float speed)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = MathHelper.TwoPi * i / count;

                Vector2 velocity =
                    Vector2.UnitX.RotatedBy(angle) * speed;

                SpawnNextProjectile(
                    NPC.Center,
                    velocity,
                    180 + phase * 35
                );
            }
        }

        private void RainAttack(Player player, int count, float speed)
        {
            for (int i = 0; i < count; i++)
            {
                float offset = (i - (count - 1) / 2f) *
                    (100f - phase * 7f);

                Vector2 spawnPosition = new Vector2(
                    player.Center.X + offset,
                    player.Center.Y - 800f - Main.rand.Next(0, 250)
                );

                Vector2 direction =
                    (player.Center - spawnPosition).SafeNormalize(Vector2.UnitY);

                SpawnNextProjectile(
                    spawnPosition,
                    direction * speed,
                    180 + phase * 35
                );
            }
        }

        private void CrossAttack(Player player, float speed)
        {
            float baseAngle =
                (player.Center - NPC.Center).ToRotation();

            for (int i = 0; i < 4; i++)
            {
                float angle =
                    baseAngle + MathHelper.PiOver2 * i;

                Vector2 velocity =
                    Vector2.UnitX.RotatedBy(angle) * speed;

                SpawnNextProjectile(
                    NPC.Center,
                    velocity,
                    190 + phase * 35
                );
            }

            for (int i = 0; i < 8; i++)
            {
                float angle =
                    baseAngle +
                    MathHelper.TwoPi * i / 8f +
                    MathHelper.PiOver4;

                Vector2 velocity =
                    Vector2.UnitX.RotatedBy(angle) * (speed * 0.75f);

                SpawnNextProjectile(
                    NPC.Center,
                    velocity,
                    180 + phase * 35
                );
            }
        }

        private void HomingPressureAttack(
            Player player,
            int count,
            float speed)
        {
            float baseAngle =
                (player.Center - NPC.Center).ToRotation();

            for (int i = 0; i < count; i++)
            {
                float amount = (float)i / (count - 1);

                float angle = baseAngle +
                    MathHelper.Lerp(-0.65f, 0.65f, amount);

                Vector2 velocity =
                    Vector2.UnitX.RotatedBy(angle) * speed;

                SpawnNextProjectile(
                    NPC.Center,
                    velocity,
                    210 + phase * 35
                );
            }
        }

        private void DashAtPlayer(Player player, float speed)
        {
            Vector2 direction =
                (player.Center - NPC.Center).SafeNormalize(Vector2.UnitX);

            NPC.velocity = direction * speed;

            dashTimer = 22 + phase * 3;

            NPC.netUpdate = true;

            SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
        }

        private void SpawnMinions(int count)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            int activeMinions = 0;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.whoAmI == NPC.whoAmI)
                    continue;

                for (int j = 0; j < MinionTypes.Length; j++)
                {
                    if (npc.type == MinionTypes[j])
                    {
                        activeMinions++;
                        break;
                    }
                }
            }

            if (activeMinions >= 18)
                return;

            count = Math.Min(count, 18 - activeMinions);

            for (int i = 0; i < count; i++)
            {
                int type = MinionTypes[
                    Main.rand.Next(MinionTypes.Length)
                ];

                Vector2 spawnPosition = NPC.Center +
                    Main.rand.NextVector2Circular(450f, 300f);

                int index = NPC.NewNPC(
                    NPC.GetSource_FromAI(),
                    (int)spawnPosition.X,
                    (int)spawnPosition.Y,
                    type
                );

                if (index < 0 || index >= Main.maxNPCs)
                    continue;

                NPC minion = Main.npc[index];

                minion.target = NPC.target;

                minion.damage = (int)(minion.damage * (1.5f + phase * 0.15f));
                minion.defense += 30 + phase * 10;

                minion.lifeMax = (int)(
                    minion.lifeMax * (1.5f + phase * 0.15f)
                );

                minion.life = minion.lifeMax;
                minion.netUpdate = true;

                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(
                        MessageID.SyncNPC,
                        number: index
                    );
                }
            }
        }

        private void SpawnNextProjectile(
            Vector2 position,
            Vector2 velocity,
            int damage)
        {
            int type = HostileProjectiles[
                projectileIndex % HostileProjectiles.Length
            ];

            projectileIndex++;

            SpawnProjectile(
                type,
                position,
                velocity,
                damage
            );
        }

        private void SpawnProjectile(
            int type,
            Vector2 position,
            Vector2 velocity,
            int damage)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            int index = Projectile.NewProjectile(
                NPC.GetSource_FromAI(),
                position,
                velocity,
                type,
                damage,
                2f,
                255
            );

            if (index < 0 || index >= Main.maxProjectiles)
                return;

            Projectile projectile = Main.projectile[index];

            projectile.hostile = true;
            projectile.friendly = false;
            projectile.damage = damage;
            projectile.netUpdate = true;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(
                ItemID.PlatinumCoin,
                1,
                3,
                5
            ));

            npcLoot.Add(ItemDropRule.Common(
                ModContent.ItemType<BloodEssence>(),
                1,
                8,
                16
            ));

            npcLoot.Add(ItemDropRule.Common(
                ModContent.ItemType<CongealedBlood>(),
                1,
                100,
                150
            ));

            npcLoot.Add(ItemDropRule.Common(
                ItemID.FragmentSolar,
                1,
                20,
                25
            ));

            npcLoot.Add(ItemDropRule.Common(
                ItemID.FragmentVortex,
                1,
                20,
                25
            ));

            npcLoot.Add(ItemDropRule.Common(
                ItemID.FragmentNebula,
                1,
                20,
                25
            ));

            npcLoot.Add(ItemDropRule.Common(
                ItemID.FragmentStardust,
                1,
                20,
                25
            ));
        }

        public override void OnKill()
        {
            CompTechModSystem.downedExpiringCore = true;
        }
    }
}