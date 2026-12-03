using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace MotionRush.Items.Accessories
{
    // Combined endgame mobility accessory: sprint stats + dash + wings in one slot.
    // The wings come from the AutoloadEquip + WingStats registration, like any
    // other pair of wings.
    [AutoloadEquip(EquipType.Wings)]
    public class KineticEmblem : ModItem
    {
        public override void SetStaticDefaults()
        {
            // Fly time: 180 ticks, horizontal speed 10, acceleration x2.5
            ArmorIDs.Wing.Sets.Stats[Item.wingSlot] = new WingStats(180, 10f, 2.5f);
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
            if (player.dashType != DashID.SolarFlare)
            {
                player.dashType = DashID.Tabi;
            }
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
