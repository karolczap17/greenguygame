using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GreenGuyGame;

public class LevelHud
{
    private readonly SpriteFont _font;

    public LevelHud(SpriteFont font)
    {
        _font = font;
    }

    public void Draw(SpriteBatch spriteBatch, Viewport viewport, int levelNumber, int roomNumber)
    {
        const int margin = 20;
        string label = $"{levelNumber}-{roomNumber}";
        float textHeight = _font.MeasureString(label).Y;

        Vector2 position = new Vector2(
            margin,
            viewport.Height - margin - textHeight);

        spriteBatch.DrawString(_font, label, position, Color.White);
    }
}