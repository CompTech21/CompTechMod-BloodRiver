using Terraria;
using Terraria.ModLoader;

namespace CompTechMod.Content.Players
{
    public class SoulOfDespairPlayer : ModPlayer
    {
        public bool soulOfDespairEquipped;

        public override void ResetEffects()
        {
            soulOfDespairEquipped = false;
        }

        public override void PostUpdateEquips()
        {
            if (!soulOfDespairEquipped)
                return;

            if (Player.statLife * 4 < Player.statLifeMax2)
            {
                Player.GetDamage(DamageClass.Generic) += 0.35f;
                Player.moveSpeed += 0.20f;
            }

            if (Player.statLife * 10 < Player.statLifeMax2)
            {
                Player.GetCritChance(DamageClass.Generic) += 15f;
            }
        }
    }
}