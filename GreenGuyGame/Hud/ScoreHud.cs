using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GreenGuyGame;

public class ScoreHud
{
    private readonly SpriteFont _font;

    public ScoreHud(SpriteFont font)
    {
        _font = font;
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel, Viewport viewport, int score)
    {
        const int margin = 20;
        const int iconSize = 18;
        const int gap = 8;

        string text = $"Score: {score}";
        Vector2 textSize = _font.MeasureString(text);

        Vector2 textPosition = new Vector2(
            viewport.Width - margin - textSize.X,
            viewport.Height - margin - textSize.Y);

        Rectangle iconBounds = new Rectangle(
            (int)textPosition.X - gap - iconSize,
            (int)(textPosition.Y + (textSize.Y - iconSize) / 2),
            iconSize,
            iconSize);

        Coin.DrawIcon(spriteBatch, pixel, iconBounds);
        spriteBatch.DrawString(_font, text, textPosition, Color.White);
    }
}