using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GreenGuyGame;

public class NormalBlock : Block
{
    public NormalBlock(Rectangle hitbox) : base(hitbox) { }
    public override void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        spriteBatch.Draw(pixel, Hitbox, Color.Cornsilk);
    }

    public override void OnCollision(ICollidable other)
    {
        
    }
}
