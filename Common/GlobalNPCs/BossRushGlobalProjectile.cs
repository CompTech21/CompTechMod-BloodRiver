
using Terraria;
using Terraria.ModLoader;
using CompTechMod.Common.Systems;

namespace CompTechMod.Common.GlobalNPCs
{
    public class BossRushGlobalProjectile : GlobalProjectile
    {
        public override void ModifyHitPlayer(
            Projectile projectile,
            Player target,
            ref Player.HurtModifiers modifiers)
        {
            if (!BossRushSystem.Active)
                return;

            if (!projectile.hostile || projectile.friendly)
                return;

            modifiers.FinalDamage *= 10f;
        }
    }
}
