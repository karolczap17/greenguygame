using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GreenGuyGame
{
    public abstract class Block : ICollidable
    {
        public Rectangle Hitbox { get; }

        protected Block(Rectangle hitbox)
        {
            Hitbox = hitbox;
        }

        public abstract void OnCollision(ICollidable other);
        public abstract void Draw(SpriteBatch spriteBatch, Texture2D pixel);
    }
}