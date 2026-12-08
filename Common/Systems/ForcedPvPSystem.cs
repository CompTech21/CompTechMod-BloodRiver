
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CompTechMod.Content.NPCs;

namespace CompTechMod.Common.Systems
{
    public class ForcedPvPSystem : ModSystem
    {
        private static bool IsMainBossAlive()
        {
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active)
                    continue;

                switch (npc.type)
                {
                    case NPCID.KingSlime:
                    case NPCID.EyeofCthulhu:

                    case NPCID.EaterofWorldsHead:
                    case NPCID.EaterofWorldsBody:
                    case NPCID.EaterofWorldsTail:
                    case NPCID.BrainofCthulhu:

                    case NPCID.QueenBee:
                    case NPCID.SkeletronHead:
                    case NPCID.Deerclops:
                    case NPCID.WallofFlesh:

                    case NPCID.QueenSlimeBoss:

                    case NPCID.TheDestroyer:
                    case NPCID.Retinazer:
                    case NPCID.Spazmatism:
                    case NPCID.SkeletronPrime:

                    case NPCID.Plantera:
                    case NPCID.Golem:
                    case NPCID.HallowBoss:
                    case NPCID.DukeFishron:

                    case NPCID.CultistBoss:
                    case NPCID.MoonLordCore:

                    case NPCID.LunarTowerSolar:
                    case NPCID.LunarTowerVortex:
                    case NPCID.LunarTowerNebula:
                    case NPCID.LunarTowerStardust:
                        return true;
                }

                if (npc.type == ModContent.NPCType<ExpiringCore>())
                    return true;
            }

            return false;
        }

        public override void PostUpdateWorld()
        {
            if (Main.netMode != NetmodeID.Server)
                return;

            bool bossAlive = IsMainBossAlive();
            bool shouldHavePvP = !bossAlive;

            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];

                if (!player.active)
                    continue;

                if (player.hostile == shouldHavePvP)
                    continue;

                player.hostile = shouldHavePvP;

                NetMessage.SendData(
                    MessageID.TogglePVP,
                    -1,
                    -1,
                    null,
                    player.whoAmI,
                    shouldHavePvP ? 1f : 0f
                );
            }
        }
    }
}
