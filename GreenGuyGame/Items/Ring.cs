using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GreenGuyGame;

public abstract class Ring : Item
{
    private const int IconSize = 60;
    private readonly Texture2D _icon;

    protected Ring(Rectangle hitbox, Texture2D icon) : base(hitbox)
    {
        _icon = icon;
    }

    public override void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        if (IsCollected) return;

        Point center = Hitbox.Center;
        Rectangle drawBounds = new Rectangle(
            center.X - IconSize / 2,
            center.Y - IconSize / 2,
            IconSize,
            IconSize);

        spriteBatch.Draw(_icon, drawBounds, Color.White);
    }
}