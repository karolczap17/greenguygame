using System;
using Microsoft.Xna.Framework;

namespace GreenGuyGame.Enemies;

public class FlyingMovement : IMovement
{
    private readonly float _centerY;
    private float _phase;

    public int Direction { get; private set; } = 1;

    public FlyingMovement(float centerY)
    {
        _centerY = centerY;
    }

    public Vector2 Move(Vector2 position)
    {
        _phase = (_phase + 0.04f) % MathHelper.TwoPi;
        float y = _centerY + MathF.Sin(_phase) * 12f;

        return new Vector2(position.X + 1.5f * Direction, y);
    }

    public void OnBlocked()
    {
        Direction *= -1;
    }
}