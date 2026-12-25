using Terraria;
using Terraria.ModLoader;

namespace CompTechMod.Common.GlobalNPCs
{
    public class SuperCritGlobalNPC : GlobalNPC
    {
        private static void ApplySuperCrit(float critChance, ref NPC.HitModifiers modifiers)
        {
            if (critChance <= 100f)
                return;

            modifiers.SetCrit();

            float excess = critChance - 100f;
            float multiplier = 2f;

            if (excess >= 100f)
            {
                multiplier = 3f;
                excess -= 100f;

                if (excess > 0f && Main.rand.NextFloat(100f) < excess)
                    multiplier = 4f;
            }
            else
            {
                if (Main.rand.NextFloat(100f) < excess)
                    multiplier = 3f;
            }

            if (multiplier > 2f)
                modifiers.CritDamage += multiplier - 2f;
        }

        public override void ModifyHitByItem(
            NPC npc,
            Player player,
            Item item,
            ref NPC.HitModifiers modifiers)
        {
            float critChance = player.GetWeaponCrit(item);

            ApplySuperCrit(critChance, ref modifiers);
        }

        public override void ModifyHitByProjectile(
            NPC npc,
            Projectile projectile,
            ref NPC.HitModifiers modifiers)
        {
            float critChance = projectile.CritChance;

            ApplySuperCrit(critChance, ref modifiers);
        }
    }
}