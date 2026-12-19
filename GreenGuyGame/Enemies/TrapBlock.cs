using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GreenGuyGame;

public class TrapBlock : Block
{
    public TrapBlock(Rectangle hitbox) : base(hitbox) { }

    public override void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        spriteBatch.Draw(pixel, Hitbox, Color.DarkRed);

        int spikeCount = 10;
        int spikeWidth = Hitbox.Width / spikeCount;
        int spikeHeight = Hitbox.Height / 2;

        for (int i = 0; i < spikeCount; i++)
        {
            Rectangle spike = new Rectangle(
                Hitbox.X + i * spikeWidth + spikeWidth / 4,
                Hitbox.Y,
                spikeWidth / 2,
                spikeHeight);

            spriteBatch.Draw(pixel, spike, Palette.ImperialGreen);
        }
    }

    public override void OnCollision(ICollidable other)
    {
       if(other is Player p)
       p.goToStart();
    }
}

