using Terraria;
using Terraria.ModLoader;
using CompTechMod.Content.Players;

namespace CompTechMod.Common.GlobalNPCs
{
    public class SoulOfDespairGlobalNPC : GlobalNPC
    {
        public override void OnKill(NPC npc)
        {
            if (Main.netMode == Terraria.ID.NetmodeID.MultiplayerClient)
                return;

            int playerIndex = npc.lastInteraction;

            if (playerIndex < 0 || playerIndex >= Main.maxPlayers)
                return;

            Player player = Main.player[playerIndex];

            if (!player.active || player.dead)
                return;

            if (!player.GetModPlayer<SoulOfDespairPlayer>().soulOfDespairEquipped)
                return;

            player.Heal(8);
        }
    }
}