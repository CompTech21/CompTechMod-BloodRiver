
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CompTechMod.Content.Players
{
    public class FurryEmberPlayer : ModPlayer
    {
        public bool furryEmberEquipped;

        private int snowballCooldown;

        public override void ResetEffects()
        {
            furryEmberEquipped = false;
        }

        public override void PostUpdate()
        {
            if (snowballCooldown > 0)
                snowballCooldown--;
        }

        public override void OnHurt(Player.HurtInfo info)
        {
            if (!furryEmberEquipped)
                return;

            if (Main.myPlayer != Player.whoAmI)
                return;

            if (snowballCooldown > 0)
                return;

            snowballCooldown = 60;

            for (int i = 0; i < 12; i++)
            {
                Vector2 spawnPosition = new Vector2(
                    Player.Center.X + Main.rand.Next(-250, 251),
                    Player.Center.Y - Main.rand.Next(800, 1101)
                );

                Vector2 velocity = new Vector2(
                    Main.rand.NextFloat(-1.5f, 1.5f),
                    Main.rand.NextFloat(9f, 12f)
                );

                Projectile.NewProjectile(
                    Player.GetSource_FromThis(),
                    spawnPosition,
                    velocity,
                    ProjectileID.SnowBallFriendly,
                    15,
                    2f,
                    Player.whoAmI
                );
            }
        }
    }
}
