using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MotionRush.Items.Accessories
{
    // Dash accessory. Uses the vanilla Tabi dash (dash through enemies) so the
    // behaviour, sound and dust are completely consistent with the base game.
    public class VeilstepCloak : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 26;
            Item.accessory = true;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 3);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            // dashType is the field that grants a dash (dash is overwritten by
            // the game every frame). Never downgrade a Solar Flare dash.
            if (player.dashType != DashID.SolarFlare)
            {
                player.dashType = DashID.Tabi;
            }
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Silk, 10);
            recipe.AddIngredient(ItemID.SoulofNight, 5);
            recipe.AddIngredient(ItemID.TatteredCloth, 2);
            recipe.AddTile(TileID.TinkerersWorkbench);
            recipe.Register();
        }
    }
}
