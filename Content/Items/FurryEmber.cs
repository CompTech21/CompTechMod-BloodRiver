
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CompTechMod.Content.Players;

namespace CompTechMod.Content.Items
{
    public class FurryEmber : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 32;
            Item.accessory = true;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(gold: 1);
            Item.defense = 2;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.buffImmune[44] = true;
            player.buffImmune[46] = true;

            if (player.ZoneSnow)
            {
                player.lifeRegen += 1;
            }

            player.GetModPlayer<FurryEmberPlayer>().furryEmberEquipped = true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            recipe.AddIngredient(ItemID.FlinxFur, 6);
            recipe.AddRecipeGroup("CompTechMod:GoldBar", 4);
            recipe.AddIngredient(ItemID.Torch, 20);
            recipe.AddIngredient(ItemID.Silk, 3);

            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
