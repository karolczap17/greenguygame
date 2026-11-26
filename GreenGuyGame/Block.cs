using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GreenGuyGame
{
    public class Block : ICollidable
    {
        public Rectangle Hitbox { get; }

        public Block(Rectangle hitbox)
        {
            Hitbox = hitbox;
        }

        public void OnCollision(ICollidable other)
        {

        }
        public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
        {
            spriteBatch.Draw(pixel, Hitbox, Color.SaddleBrown);
        }
    }
}
