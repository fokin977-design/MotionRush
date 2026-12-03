using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MotionRush.Items.Accessories
{
    // Combined endgame mobility accessory: sprint stats + dash + wings in one slot.
    // Rarity sits right at the vanilla "Light Purple" tier to keep the progression honest.
    public class KineticEmblem : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.accessory = true;
            Item.rare = ItemRarityID.LightPurple;
            Item.value = Item.sellPrice(gold: 8);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            // Gale Soles
            player.accRunSpeed += 0.9f;
            player.maxRunSpeed += 0.6f;
            player.runAcceleration += 0.05f;
            player.jumpSpeedBoost += 1.4f;

            // Veilstep Cloak
            if (player.dash != DashID.SolarFlare)
            {
                player.dash = DashID.Tabi;
            }

            // Zephyr Wings
            player.wingTimeMax = 120;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<GaleSoles>();
            recipe.AddIngredient<VeilstepCloak>();
            recipe.AddIngredient<ZephyrWings>();
            recipe.AddIngredient(ItemID.SoulofFlight, 10);
            recipe.AddTile(TileID.TinkerersWorkbench);
            recipe.Register();
        }
    }
}
