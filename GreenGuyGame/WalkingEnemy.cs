using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GreenGuyGame;
public class WalkingEnemy : Enemy
{
    public WalkingEnemy(Vector2 start): base(start, 50, 50, new PatrolMovement(2f)) { }

    public override void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        spriteBatch.Draw(pixel, Hitbox, Color.Purple);
    }

}