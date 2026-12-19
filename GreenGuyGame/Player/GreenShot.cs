using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GreenGuyGame;

public class GreenShot
{
    private Rectangle _hitbox;
    private readonly int _direction;

    public Rectangle Hitbox => _hitbox;

    public GreenShot(Point start, int direction)
    {
        _hitbox = new Rectangle(start.X - 6, start.Y - 3, 12, 6);
        _direction = direction;
    }

    public void Update()
    {
        _hitbox.X += 10 * _direction;
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        spriteBatch.Draw(pixel, _hitbox, Color.LimeGreen);
    }
}