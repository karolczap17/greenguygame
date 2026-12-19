using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GreenGuyGame.Items;

public class BlueLanternRing : Ring
{
    private readonly Texture2D _newSkin;

    public BlueLanternRing(Rectangle hitbox, Texture2D newSkin, Texture2D icon)
        : base(hitbox, icon)
    {
        _newSkin = newSkin;
    }

    protected override void ApplyEffect(Player player)
    {
        player.ApplyRing(new BlueState(), _newSkin, 10f);
    }
}