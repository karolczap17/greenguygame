using GreenGuyGame.Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GreenGuyGame;

public class ItemFactory
{
    private readonly Texture2D _redSkin;
    private readonly Texture2D _redIcon;
    private readonly Texture2D _blueSkin;
    private readonly Texture2D _blueIcon;

    public ItemFactory(Texture2D redSkin, Texture2D redIcon, Texture2D blueSkin, Texture2D blueIcon)
    {
        _redSkin = redSkin;
        _redIcon = redIcon;
        _blueSkin = blueSkin;
        _blueIcon = blueIcon;
    }

    public Item CreateItem(int type, Rectangle rect)
    {
        switch (type)
        {
            case 4: return new RedLanternRing(rect, _redSkin, _redIcon);
            case 5: return new Coin(rect);
            case 9: return new BlueLanternRing(rect, _blueSkin, _blueIcon);
            default: return null;
        }
    }
}