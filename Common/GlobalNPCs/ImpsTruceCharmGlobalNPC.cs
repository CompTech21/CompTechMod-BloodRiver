
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using CompTechMod.Content.Players;

namespace CompTechMod.Common.GlobalNPCs
{
    public class ImpsTruceCharmGlobalNPC : GlobalNPC
    {
        public override bool PreAI(NPC npc)
        {
            if (npc.type != NPCID.FireImp)
                return true;

            if (Main.netMode == NetmodeID.MultiplayerClient)
                return true;

            int target = -1;
            float closestDistance = float.MaxValue;

            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];

                if (!player.active || player.dead)
                    continue;

                if (player.GetModPlayer<ImpsTruceCharmPlayer>().impsTruceCharmEquipped)
                    continue;

                float distance = Vector2.DistanceSquared(npc.Center, player.Center);

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    target = i;
                }
            }

            if (target != -1 && npc.target != target)
            {
                npc.target = target;
                npc.netUpdate = true;
            }

            return true;
        }

        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            if (npc.type != NPCID.FireImp && npc.type != NPCID.BurningSphere)
                return true;

            if (target.GetModPlayer<ImpsTruceCharmPlayer>().impsTruceCharmEquipped)
                return false;

            return true;
        }
    }
}
