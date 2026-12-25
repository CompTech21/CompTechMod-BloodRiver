using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CompTechMod.Content.Players;

namespace CompTechMod.Content.Items
{
    public class ImpsTruceCharm : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 62;
            Item.accessory = true;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(gold: 3);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.buffImmune[BuffID.OnFire] = true;

            player.GetModPlayer<ImpsTruceCharmPlayer>().impsTruceCharmEquipped = true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            recipe.AddIngredient(ItemID.ObsidianRose, 1);
            recipe.AddIngredient(ItemID.HellstoneBar, 15);
            recipe.AddIngredient(ItemID.Fireblossom, 5);
            recipe.AddIngredient(ModContent.ItemType<ImpsPaw>(), 1);

            recipe.AddTile(TileID.Hellforge);
            recipe.Register();
        }
    }
}