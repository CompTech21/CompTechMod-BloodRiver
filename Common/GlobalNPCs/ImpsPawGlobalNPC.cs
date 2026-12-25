using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent.ItemDropRules;
using CompTechMod.Content.Items;

namespace CompTechMod.Common.GlobalNPCs
{
    public class ImpsPawGlobalNPC : GlobalNPC
    {
        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            if (npc.type == NPCID.FireImp)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ImpsPaw>(), 100 / 15));
            }
        }
    }
}