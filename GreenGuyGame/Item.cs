using System;

namespace GreenGuyGame;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public abstract class Item : ICollidable
{
    public Rectangle Hitbox { get; }
    public bool IsCollected { get; private set; }

    protected Item(Rectangle hitbox)
    {
        Hitbox = hitbox;
    }

    public void OnCollision(ICollidable other)
    {
        if (IsCollected) return;

        if (other is Player p)
        {
            ApplyEffect(p);
            IsCollected = true;
        }
    }

    protected abstract void ApplyEffect(Player player);
    public abstract void Draw(SpriteBatch spriteBatch, Texture2D pixel);
}