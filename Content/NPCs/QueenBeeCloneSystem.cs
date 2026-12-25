
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent.ItemDropRules;
using Microsoft.Xna.Framework;
using System;

namespace CompTechMod.Content.NPCs
{
    public class QueenBeeCloneSystem : GlobalNPC
    {
        private bool isClone = false;
        private int linkedOriginal = -1;

        private int attackTimer = 0;
        private int currentPhase = -1;
        private int patternCycle = 0;

        public override bool InstancePerEntity => true;

        public override void AI(NPC npc)
        {
            if (npc.type != NPCID.QueenBee)
                return;

            if (!isClone && npc.life < npc.lifeMax * 0.3f && !AlreadySpawnedClone())
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int index = NPC.NewNPC(
                        npc.GetSource_FromAI(),
                        (int)npc.Center.X + 100,
                        (int)npc.Center.Y,
                        NPCID.QueenBee
                    );

                    if (index >= 0 && index < Main.maxNPCs)
                    {
                        NPC clone = Main.npc[index];

                        if (clone.TryGetGlobalNPC(out QueenBeeCloneSystem cloneData))
                        {
                            cloneData.isClone = true;
                            cloneData.linkedOriginal = npc.whoAmI;
                        }

                        if (Main.netMode == NetmodeID.Server)
                            NetMessage.SendData(MessageID.SyncNPC, number: index);
                    }
                }
            }

            if (isClone)
            {
                if (linkedOriginal < 0 || linkedOriginal >= Main.maxNPCs ||
                    !Main.npc[linkedOriginal].active ||
                    Main.npc[linkedOriginal].type != NPCID.QueenBee)
                {
                    npc.active = false;
                    npc.life = 0;
                    npc.netUpdate = true;
                    return;
                }
            }

            if (!isClone)
                UpdateAttackPatterns(npc);
        }

        private void UpdateAttackPatterns(NPC npc)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            if (npc.target < 0 || npc.target >= Main.maxPlayers ||
                !Main.player[npc.target].active || Main.player[npc.target].dead)
            {
                npc.TargetClosest();

                if (npc.target < 0 || npc.target >= Main.maxPlayers ||
                    !Main.player[npc.target].active || Main.player[npc.target].dead)
                    return;
            }

            float lifeRatio = (float)npc.life / npc.lifeMax;

            int phase;

            if (lifeRatio > 0.70f)
                phase = 0;
            else if (lifeRatio > 0.40f)
                phase = 1;
            else if (lifeRatio > 0.15f)
                phase = 2;
            else
                phase = 3;

            if (phase != currentPhase)
            {
                currentPhase = phase;
                attackTimer = 0;
                patternCycle = 0;
            }

            attackTimer++;

            switch (phase)
            {
                case 0:
                    PhaseOne(npc);
                    break;

                case 1:
                    PhaseTwo(npc);
                    break;

                case 2:
                    PhaseThree(npc);
                    break;

                case 3:
                    PhaseFour(npc);
                    break;
            }
        }

        private void PhaseOne(NPC npc)
        {
            if (attackTimer >= 100)
            {
                attackTimer = 0;
                patternCycle++;

                Player target = Main.player[npc.target];
                float baseAngle = (target.Center - npc.Center).ToRotation();

                for (int i = 0; i < 7; i++)
                {
                    if (i == 3)
                        continue;

                    float angle = baseAngle + MathHelper.Lerp(-0.65f, 0.65f, i / 6f);
                    SpawnStinger(npc, angle, 10f);
                }
            }
        }

        private void PhaseTwo(NPC npc)
        {
            if (attackTimer >= 105)
            {
                attackTimer = 0;
                patternCycle++;

                Player target = Main.player[npc.target];
                float baseAngle = (target.Center - npc.Center).ToRotation();

                float offset = patternCycle % 2 == 0 ? -0.35f : 0.35f;

                for (int i = 0; i < 7; i++)
                {
                    float angle = baseAngle + offset +
                        MathHelper.Lerp(-0.85f, 0.85f, i / 6f);

                    SpawnStinger(npc, angle, 10.5f);
                }
            }
        }

        private void PhaseThree(NPC npc)
        {
            Player target = Main.player[npc.target];

            if (attackTimer == 1 || attackTimer == 18)
            {
                float baseAngle = (target.Center - npc.Center).ToRotation();
                float offset = attackTimer == 1 ? -0.25f : 0.25f;

                for (int i = 0; i < 5; i++)
                {
                    float angle = baseAngle + offset +
                        MathHelper.Lerp(-0.65f, 0.65f, i / 4f);

                    SpawnStinger(npc, angle, 11.5f);
                }
            }

            if (attackTimer >= 110)
            {
                attackTimer = 0;
                patternCycle++;
            }
        }

        private void PhaseFour(NPC npc)
        {
            Player target = Main.player[npc.target];

            if (attackTimer == 1)
            {
                float targetAngle = (target.Center - npc.Center).ToRotation();

                for (int i = 0; i < 12; i++)
                {
                    float angle = MathHelper.TwoPi * i / 12f;
                    float difference = MathHelper.WrapAngle(angle - targetAngle);

                    if (Math.Abs(difference) < 0.30f)
                        continue;

                    SpawnStinger(npc, angle, 10f);
                }
            }

            if (attackTimer == 25)
            {
                float baseAngle = (target.Center - npc.Center).ToRotation();

                for (int i = 0; i < 5; i++)
                {
                    float angle = baseAngle +
                        MathHelper.Lerp(-0.55f, 0.55f, i / 4f);

                    SpawnStinger(npc, angle, 12.5f);
                }
            }

            if (attackTimer >= 120)
            {
                attackTimer = 0;
                patternCycle++;
            }
        }

        private void SpawnStinger(NPC npc, float angle, float speed)
        {
            Vector2 velocity = new Vector2(
                (float)Math.Cos(angle),
                (float)Math.Sin(angle)
            ) * speed;

            int damage = Main.masterMode ? 66 : Main.expertMode ? 44 : 22;

            int projectileIndex = Projectile.NewProjectile(
                npc.GetSource_FromAI(),
                npc.Center,
                velocity,
                ProjectileID.QueenBeeStinger,
                damage,
                0f,
                255
            );

            if (projectileIndex >= 0 && projectileIndex < Main.maxProjectiles)
            {
                Projectile projectile = Main.projectile[projectileIndex];
                projectile.hostile = true;
                projectile.friendly = false;
                projectile.netUpdate = true;
            }
        }

        public override bool CheckDead(NPC npc)
        {
            if (npc.type == NPCID.QueenBee && isClone)
            {
                npc.life = 0;
                npc.active = false;
                npc.netUpdate = true;
                return false;
            }

            return base.CheckDead(npc);
        }

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            if (npc.type == NPCID.QueenBee && isClone)
            {
            }
        }

        private bool AlreadySpawnedClone()
        {
            int count = 0;

            foreach (NPC npc in Main.npc)
            {
                if (npc.active && npc.type == NPCID.QueenBee)
                    count++;
            }

            return count > 1;
        }

        public override void OnKill(NPC npc)
        {
            if (npc.type == NPCID.QueenBee && !isClone)
            {
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC other = Main.npc[i];

                    if (other.active &&
                        other.type == NPCID.QueenBee &&
                        other.TryGetGlobalNPC(out QueenBeeCloneSystem otherData) &&
                        otherData.isClone)
                    {
                        other.active = false;
                        other.life = 0;
                        other.netUpdate = true;
                    }
                }
            }
        }
    }
}
