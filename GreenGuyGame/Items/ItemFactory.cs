using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GreenGuyGame;

public static class ItemFactory
{
    public static Item CreateItem(int type, Rectangle rect, Texture2D skin, Texture2D icon)
    {
        switch (type)
        {
            case 4:
                return new RedLanternRing(rect, skin, icon);
            case 5:
                return new Coin(rect);
            default: return null;

        }
    }
}
