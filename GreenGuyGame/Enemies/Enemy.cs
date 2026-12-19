using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GreenGuyGame;

public abstract class Enemy : ICollidable
{
    private readonly Health _health;
    public bool IsDead => _health.IsDead;

    protected Vector2 positie;
    protected int breedte, hoogte;
    protected IMovement movement;
    private readonly EnemyAnimation _animation;
    protected virtual bool RequiresGround => true;
    public Rectangle Hitbox =>
        new Rectangle((int)positie.X, (int)positie.Y, breedte, hoogte);

    protected Enemy(
    Vector2 start,
    int breedte,
    int hoogte,
    IMovement movement,
    EnemyAnimation animation,
    int startingHearts = 1)
    {
        positie = start;
        this.breedte = breedte;
        this.hoogte = hoogte;
        this.movement = movement;
        _animation = animation;
        _health = new Health(startingHearts);
    }

    public virtual void Update(int levelWidth, List<Block> blokken, GameTime gameTime)
    {
        _animation.Update(gameTime);

        Vector2 oud = positie;
        positie = movement.Move(positie);

        if (positie.X < 0 || positie.X + breedte > levelWidth)
        {
            positie = oud;
            movement.OnBlocked();
            return;
        }

        if (!RequiresGround)
            return;

        int voorX = movement.Direction > 0 ? Hitbox.Right : Hitbox.Left - 1;
        Rectangle sensor = new Rectangle(voorX, Hitbox.Bottom + 1, 1, 1);

        bool vloer = false;

        foreach (Block block in blokken)
        {
            if (block.Hitbox.Intersects(sensor))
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
        if (IsDead) return;

        if (other is Block)
        {
            Rectangle overlap = Rectangle.Intersect(Hitbox, other.Hitbox);
            if (Hitbox.Center.X < other.Hitbox.Center.X)
                positie.X -= overlap.Width;
            else
                positie.X += overlap.Width;

            movement.OnBlocked();
        }
        if (other is Player p)
        {
            if (p.TryStomp(this))
                return;
                
            if (p.IsBlocking)
            {
                int away = Hitbox.Center.X <= p.Hitbox.Center.X ? -1 : 1;

                if (movement.Direction != away)
                    movement.OnBlocked();

                return;
            }

            p.GetHit();
        }

    }

    public void Draw(SpriteBatch spriteBatch)
    {
        _animation.Draw(spriteBatch, Hitbox, movement.Direction);
    }
    public void TakeHit()
    {
        _health.LoseHeart();
    }
}