using System;
using Microsoft.Xna.Framework;

namespace GreenGuyGame;

public static class EnemyFactory
{
    public static Enemy CreateEnemy(int type, Vector2 positie)
    {
        switch (type)
        {
            case 3: return new WalkingEnemy(positie);
            default: return null;
        }
    }
}
