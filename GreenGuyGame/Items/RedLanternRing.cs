using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GreenGuyGame;

public class RedLanternRing : Item
{
    private Texture2D _newSkin;

    private Texture2D _icon;

    public RedLanternRing(Rectangle hitbox, Texture2D newSkin, Texture2D icon) : base(hitbox)
    {
        _newSkin = newSkin;
        _icon = icon;
    }

    protected override void ApplyEffect(Player player)
    {
        player.ApplyTemporarySkin(_newSkin, 10f);
    }

    public override void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        if (IsCollected) return;
        spriteBatch.Draw(_icon, Hitbox, Color.White);
    }
}
