using GreenGuyGame;
using Microsoft.Xna.Framework;

public class PatrolMovement : IMovement
{
    private float _speed;
    private int _direction = 1;
    public int Direction => _direction;

    public PatrolMovement(float speed)
    {
        _speed = speed;
    }

    public Vector2 Move(Vector2 positie)
    {
        return new Vector2(positie.X + _speed * _direction, positie.Y);
    }

    public void OnBlocked()
    {
        _direction *= -1;
    }
}