using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GreenGuyGame.Enemies;

public class FlyingEnemy : Enemy
{
    private static readonly Rectangle[] FlightFrames =
    {
        new Rectangle(511, 114, 266, 242),
        new Rectangle(791, 107, 256, 244),
        new Rectangle(1052, 117, 243, 244)
    };

    protected override bool RequiresGround => false;

    public FlyingEnemy(Vector2 start, Texture2D spriteSheet)
        : base(start, 50, 50, new FlyingMovement(start.Y),
            new EnemyAnimation(spriteSheet, FlightFrames, 0.12f))
    {
    }
}