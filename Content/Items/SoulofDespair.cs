using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CompTechMod.Content.Players;

namespace CompTechMod.Content.Items
{
    public class SoulOfDespair : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.accessory = true;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 15);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<SoulOfDespairPlayer>().soulOfDespairEquipped = true;
        }

        public override void AddRecipes()
        {
            Recipe recipe1 = CreateRecipe();

            recipe1.AddIngredient(ModContent.ItemType<ImpsPaw>(), 8);
            recipe1.AddIngredient(ItemID.ObsidianRose, 1);
            recipe1.AddIngredient(ItemID.HellstoneBar, 25);
            recipe1.AddIngredient(ItemID.BeeWax, 20);
            recipe1.AddRecipeGroup("CompTechMod:EvilBar", 12);
            recipe1.AddIngredient(ItemID.ShadowScale, 15);
            recipe1.AddIngredient(ItemID.Bone, 10);
            recipe1.AddTile(TileID.Hellforge);
            recipe1.Register();

            Recipe recipe2 = CreateRecipe();

            recipe2.AddIngredient(ModContent.ItemType<ImpsPaw>(), 8);
            recipe2.AddIngredient(ItemID.ObsidianRose, 1);
            recipe2.AddIngredient(ItemID.HellstoneBar, 25);
            recipe2.AddIngredient(ItemID.BeeWax, 20);
            recipe2.AddRecipeGroup("CompTechMod:EvilBar", 12);
            recipe2.AddIngredient(ItemID.TissueSample, 15);
            recipe2.AddIngredient(ItemID.Bone, 10);
            recipe2.AddTile(TileID.Hellforge);
            recipe2.Register();
        }
    }
}