using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CompTechMod.Content.Players
{
    public class ImpsTruceCharmPlayer : ModPlayer
    {
        public bool impsTruceCharmEquipped;

        public override void ResetEffects()
        {
            impsTruceCharmEquipped = false;
        }

        public override void ModifyHurt(ref Player.HurtModifiers modifiers)
        {
            if (!impsTruceCharmEquipped)
                return;

            if (modifiers.CooldownCounter == ImmunityCooldownID.Lava)
            {
                modifiers.FinalDamage *= 0.6f;
            }
        }

        public override void PostUpdate()
        {
            if (!impsTruceCharmEquipped)
                return;

            if (Player.statLife * 4 < Player.statLifeMax2)
            {
                Player.AddBuff(BuffID.Inferno, 2);
            }
        }
    }
}