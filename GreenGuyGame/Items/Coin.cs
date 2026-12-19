using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GreenGuyGame;

public class Coin : Item
{
    public Coin(Rectangle hitbox) : base(hitbox)
    {
    }

    protected override void ApplyEffect(Player player)
    {
        player.AddCoin();
    }

    public override void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        if (IsCollected) return;

        DrawIcon(spriteBatch, pixel, Hitbox);
    }

    public static void DrawIcon(SpriteBatch spriteBatch, Texture2D pixel, Rectangle bounds)
    {
        int radius = (Math.Min(bounds.Width, bounds.Height) - 1) / 2;
        Point center = bounds.Center;

        for (int y = -radius; y <= radius; y++)
        {
            int halfWidth = (int)Math.Sqrt(radius * radius - y * y);
            Rectangle row = new Rectangle(
                center.X - halfWidth, center.Y + y, halfWidth * 2 + 1, 1);

            spriteBatch.Draw(pixel, row, Color.Gold);
        }
    }
}