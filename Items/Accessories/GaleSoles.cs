using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MotionRush.Items.Accessories
{
    // Sprint accessory one tier above Hermes Boots: faster top speed, snappier
    // acceleration and slightly higher jumps. Numbers are tuned to stay inside
    // the vanilla movement curve so it never feels out of place.
    public class GaleSoles : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.accessory = true;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(gold: 1);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            // Vanilla Hermes gives accRunSpeed ~4.6; Lightning 4.6 + faster accel.
            player.accRunSpeed += 0.9f;
            player.maxRunSpeed += 0.6f;
            player.runAcceleration += 0.05f;
            player.jumpSpeedBoost += 1.4f;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.HermesBoots);
            recipe.AddIngredient(ItemID.Feather, 6);
            recipe.AddIngredient(ItemID.Silk, 4);
            recipe.AddTile(TileID.TinkerersWorkbench);
            recipe.Register();
        }
    }
}
