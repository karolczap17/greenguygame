using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GreenGuyGame;

public class RingTimerHud
{
    private readonly SpriteFont _font;

    public RingTimerHud(SpriteFont font)
    {
        _font = font;
    }

    public void Draw(SpriteBatch spriteBatch, Viewport viewport, float secondsRemaining)
    {
        if (secondsRemaining <= 0f)
            return;

        int seconds = (int)Math.Ceiling(secondsRemaining);
        string text = $"Ring: {seconds}s";

        const int margin = 20;
        float textWidth = _font.MeasureString(text).X;
        Vector2 position = new Vector2(viewport.Width - margin - textWidth, margin);

        spriteBatch.DrawString(_font, text, position, Color.White);
    }
}