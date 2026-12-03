using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MotionRush.Items.Accessories
{
    // Mid-tier wings (Demon/Angel flight time) with slightly better horizontal
    // speed, crafted from vanilla souls like every other pair of wings.
    public class ZephyrWings : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.EquipType = EquipType.Wings;
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 26;
            Item.accessory = true;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(gold: 2, silver: 50);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.wingTimeMax = 120; // same flight time as Angel/Demon wings
        }

        public override void VerticalWingSpeeds(Player player, ref float ascentWhenFalling, ref float ascentWhenRising,
            ref float maxCanAscendMultiplier, ref float maxAscentMultiplier, ref float constantAscend)
        {
            ascentWhenFalling = 0.85f;
            ascentWhenRising = 0.15f;
            maxCanAscendMultiplier = 1f;
            maxAscentMultiplier = 3f;
            constantAscend = 0.135f;
        }

        public override void HorizontalWingSpeeds(Player player, ref float speed, ref float acceleration)
        {
            speed = 9f;                 // a touch above vanilla mid-tier wings
            acceleration *= 2.5f;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.SoulofFlight, 12);
            recipe.AddIngredient(ItemID.Feather, 8);
            recipe.AddIngredient(ItemID.Cloud, 15);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}
