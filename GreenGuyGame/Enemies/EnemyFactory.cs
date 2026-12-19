using GreenGuyGame.Enemies;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GreenGuyGame;

public class EnemyFactory
{
    private readonly Texture2D _normalSprite;
    private readonly Texture2D _tankSprite;
    private readonly Texture2D _flyingSprite;

    public EnemyFactory(Texture2D normalSprite, Texture2D tankSprite, Texture2D flyingSprite)
    {
        _normalSprite = normalSprite;
        _tankSprite = tankSprite;
        _flyingSprite = flyingSprite;
    }

    public Enemy CreateEnemy(int type, Vector2 position)
    {
        switch (type)
        {
            case 3: return new WalkingEnemy(position, _normalSprite);
            case 7: return new TankEnemy(position, _tankSprite);
            case 8: return new FlyingEnemy(position, _flyingSprite);
            default: return null;
        }
    }
}