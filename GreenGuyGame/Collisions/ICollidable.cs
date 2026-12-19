using System;
using Microsoft.Xna.Framework;

namespace GreenGuyGame
{
    public interface ICollidable
    {
        Rectangle Hitbox { get; }
        void OnCollision(ICollidable other);
    }
}
