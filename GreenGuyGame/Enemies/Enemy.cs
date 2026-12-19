using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GreenGuyGame;

public abstract class Enemy : ICollidable
{
    protected Vector2 positie;
    protected int breedte, hoogte;
    protected IMovement movement;

    public Rectangle Hitbox =>
        new Rectangle((int)positie.X, (int)positie.Y, breedte, hoogte);

    protected Enemy(Vector2 start, int breedte, int hoogte, IMovement movement)
    {
        positie = start;
        this.breedte = breedte;
        this.hoogte = hoogte;
        this.movement = movement;
    }

    public virtual void Update(int levelWidth, List<Block> blokken)
    {
        Vector2 oud = positie;
        positie = movement.Move(positie);

        if (positie.X < 0 || positie.X + breedte > levelWidth)
        {
            positie = oud;
            movement.OnBlocked();
            return;
        }

        int voorX = movement.Direction > 0 ? Hitbox.Right : Hitbox.Left - 1;
        Rectangle sensor = new Rectangle(voorX, Hitbox.Bottom + 1, 1, 1);

        bool vloer = false;
        foreach (Block b in blokken)
        {
            if (b.Hitbox.Intersects(sensor))
            {
                vloer = true;
                break;
            }
        }

        if (!vloer)
        {
            positie = oud;
            movement.OnBlocked();
        }
    }

    public virtual void OnCollision(ICollidable other)
    {
        if (other is Block)
        {
            Rectangle overlap = Rectangle.Intersect(Hitbox, other.Hitbox);
            if (Hitbox.Center.X < other.Hitbox.Center.X)
                positie.X -= overlap.Width;
            else
                positie.X += overlap.Width;

            movement.OnBlocked();
        }
        if(other is Player p)
        p.goToStart();
    }

    public abstract void Draw(SpriteBatch spriteBatch, Texture2D pixel);
}