using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GreenGuyGame;

public class RedLanternRing : Ring
{
    private readonly Texture2D _newSkin;

    public RedLanternRing(Rectangle hitbox, Texture2D newSkin, Texture2D icon)
        : base(hitbox, icon)
    {
        _newSkin = newSkin;
    }

    protected override void ApplyEffect(Player player)
    {
       player.ApplyRing(new RedState(), _newSkin, 10f);
    }
}