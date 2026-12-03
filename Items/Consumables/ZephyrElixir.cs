using MotionRush.Buffs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MotionRush.Items.Consumables
{
    // 10-minute movement buff potion, bottled like vanilla food/ale recipes.
    public class ZephyrElixir : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 10;
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 30;
            Item.useStyle = ItemUseStyleID.DrinkLiquid;
            Item.useAnimation = 15;
            Item.useTime = 15;
            Item.useTurn = true;
            Item.UseSound = SoundID.Item3;
            Item.consumable = true;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 2);
            Item.buffType = ModContent.BuffType<Tailwind>();
            Item.buffTime = 36000; // 10 minutes
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.BottledWater);
            recipe.AddIngredient(ItemID.Blinkroot);
            recipe.AddIngredient(ItemID.Feather);
            recipe.AddTile(TileID.Bottles);
            recipe.Register();
        }
    }
}
