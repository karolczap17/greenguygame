using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GreenGuyGame;

public class EnemyAnimation
{
    private readonly Texture2D _sheet;
    private readonly Rectangle[] _frames;
    private readonly float _secondsPerFrame;
    private readonly int _tallestFrame;
    private float _elapsed;
    private int _frameIndex;

    public EnemyAnimation(Texture2D sheet, Rectangle[] frames, float secondsPerFrame)
    {
        _sheet = sheet;
        _frames = frames;
        _secondsPerFrame = secondsPerFrame;

        foreach (Rectangle frame in frames)
        {
            _tallestFrame = Math.Max(_tallestFrame, frame.Height);
        }
    }

    public void Update(GameTime gameTime)
    {
        _elapsed += (float)gameTime.ElapsedGameTime.TotalSeconds;

        while (_elapsed >= _secondsPerFrame)
        {
            _elapsed -= _secondsPerFrame;
            _frameIndex = (_frameIndex + 1) % _frames.Length;
        }
    }

    public void Draw(SpriteBatch spriteBatch, Rectangle hitbox, int direction)
    {
        Rectangle frame = _frames[_frameIndex];
        float scale = hitbox.Height * 1.4f / _tallestFrame;
        Vector2 origin = new Vector2(frame.Width / 2f, frame.Height);
        Vector2 anchor = new Vector2(hitbox.Center.X, hitbox.Bottom);

        SpriteEffects effects = direction < 0
            ? SpriteEffects.FlipHorizontally
            : SpriteEffects.None;

        spriteBatch.Draw(_sheet, anchor, frame, Color.White,
            0f, origin, scale, effects, 0f);
    }
}