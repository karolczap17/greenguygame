using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GreenGuyGame;

public class WalkingEnemy : Enemy
{
    private static readonly Rectangle[] RunningFrames =
    {
        new Rectangle(64, 57, 201, 260),
        new Rectangle(286, 76, 220, 258),
        new Rectangle(545, 93, 224, 255),
        new Rectangle(856, 83, 188, 270),
        new Rectangle(1102, 92, 198, 271)
    };

    public WalkingEnemy(Vector2 start, Texture2D spriteSheet)
        : base(start, 50, 50, new PatrolMovement(2f),
            new EnemyAnimation(spriteSheet, RunningFrames, 0.1f))
    {
    }
}