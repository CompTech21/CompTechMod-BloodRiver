
using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using CompTechMod.Common.Systems;
using Terraria.DataStructures;

namespace CompTechMod.Common.GlobalNPCs
{
    public class BossRushGlobalNPC : GlobalNPC
    {
        private const int HealthMultiplier = 20;
        private const int DefenseMultiplier = 5;
        private const int BonusDefense = 20;

        private static bool IsBossRushTarget(NPC npc)
        {
            return npc.boss ||
                   npc.type == NPCID.EaterofWorldsHead ||
                   npc.type == NPCID.EaterofWorldsBody ||
                   npc.type == NPCID.EaterofWorldsTail ||
                   npc.type == NPCID.BrainofCthulhu;
        }

        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (!BossRushSystem.Active || !IsBossRushTarget(npc))
                return;

            npc.lifeMax *= HealthMultiplier;
            npc.life = npc.lifeMax;

            npc.defense = npc.defense * DefenseMultiplier + BonusDefense;
            npc.knockBackResist = 0f;

            npc.netUpdate = true;
        }

        public override void ModifyHitPlayer(
            NPC npc,
            Player target,
            ref Player.HurtModifiers modifiers)
        {
            if (!BossRushSystem.Active || npc.friendly)
                return;

            modifiers.FinalDamage *= 10f;
        }

        public override bool CheckActive(NPC npc)
        {
            if (!BossRushSystem.Active)
                return true;

            if (npc.type == NPCID.EaterofWorldsHead ||
                npc.type == NPCID.EaterofWorldsBody ||
                npc.type == NPCID.EaterofWorldsTail ||
                npc.type == NPCID.BrainofCthulhu)
            {
                npc.timeLeft = 750;
                return false;
            }

            return true;
        }

        public override void OnKill(NPC npc)
        {
            BossRushSystem.OnBossKilled(npc);
        }
    }
}
