using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GreenGuyGame.Enemies;

public class TankEnemy : Enemy
{
    private static readonly Rectangle[] RunningFrames =
    {
        new Rectangle(62, 66, 215, 254),
        new Rectangle(284, 86, 237, 251),
        new Rectangle(542, 100, 238, 253),
        new Rectangle(851, 91, 193, 265),
        new Rectangle(1099, 101, 204, 263)
    };

    public TankEnemy(Vector2 start, Texture2D spriteSheet)
        : base(start, 60, 50, new PatrolMovement(1f),
            new EnemyAnimation(spriteSheet, RunningFrames, 0.16f),
            startingHearts: 3)
    {
    }
}