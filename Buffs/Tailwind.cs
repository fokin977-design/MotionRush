using Terraria;
using Terraria.ModLoader;

namespace MotionRush.Buffs
{
    // Tailwind — a gentle mobility buff: a bit of speed, acceleration, jump height
    // and a pinch of extra flight time. Vanilla-comparable to Swiftness + Featherfall.
    public class Tailwind : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.moveSpeed += 0.2f;
            player.runAcceleration += 0.04f;
            player.jumpSpeedBoost += 0.8f;
            player.wingTimeMax += 15;

            // Light wind dust while moving, purely cosmetic.
            if (player.velocity.X != 0f && Main.rand.NextBool(25))
            {
                Dust dust = Dust.NewDustDirect(player.position + new Microsoft.Xna.Framework.Vector2(0f, player.height * 0.4f),
                    player.width, player.height / 2, Terraria.ID.DustID.Cloud, -player.velocity.X * 0.25f, 0f, 100);
                dust.noGravity = true;
                dust.scale = 0.9f;
            }
        }
    }
}
