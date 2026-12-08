
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CompTechMod.Content.Items
{
    public class CrimsonOmniboots : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 54;
            Item.height = 55;
            Item.accessory = true;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(platinum: 5);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.accRunSpeed = 7.5f;
            player.moveSpeed += 0.5f;
            player.maxRunSpeed += 2f;

            player.jumpSpeedBoost += 1.2f;
            player.autoJump = true;

            player.rocketBoots = 3;
            player.wingTimeMax = (int)(player.wingTimeMax * 1.5f);

            player.waterWalk = true;
            player.fireWalk = true;
            player.lavaMax += 420;
            player.lavaTime = player.lavaMax;

            player.noFallDmg = true;
            player.iceSkate = true;
            player.desertBoots = true;

            player.flowerBoots = true;

            player.GetModPlayer<CrimsonOmnibootsPlayer>().omnibootsEquipped = true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.TerrasparkBoots);
            recipe.AddIngredient(ItemID.SandBoots);
            recipe.AddIngredient(ItemID.AmphibianBoots);
            recipe.AddIngredient(ItemID.FairyBoots);
            recipe.AddIngredient(ItemID.HellfireTreads);
            recipe.AddIngredient(ItemID.BadgersHat, 1);
            recipe.AddIngredient(ItemID.CreativeWings, 1);
            recipe.AddIngredient(ItemID.LunarBar, 40);
            recipe.AddIngredient(ModContent.ItemType<BleedingBar>(), 40);
            recipe.AddIngredient(ModContent.ItemType<CongealedBlood>(), 500);
            recipe.AddIngredient(ItemID.FragmentSolar, 35);
            recipe.AddIngredient(ItemID.FragmentVortex, 35);
            recipe.AddIngredient(ItemID.FragmentNebula, 35);
            recipe.AddIngredient(ItemID.FragmentStardust, 35);
            recipe.AddTile(TileID.LunarCraftingStation);
            recipe.Register();
        }
    }

    public class CrimsonOmnibootsPlayer : ModPlayer
    {
        public bool omnibootsEquipped;

        public override void ResetEffects()
        {
            omnibootsEquipped = false;
        }

        public override void PostUpdate()
        {
            if (!omnibootsEquipped)
                return;

            if (Main.dedServ)
                return;

            if (Player.whoAmI != Main.myPlayer)
                return;

            if (Player.dead || Player.velocity.X == 0f)
                return;

            Player.DoBootsEffect(Player.DoBootsEffect_PlaceFlowersOnTile);

            Player.DoBootsEffect(Player.DoBootsEffect_PlaceFlamesOnTile);
        }
    }
}
