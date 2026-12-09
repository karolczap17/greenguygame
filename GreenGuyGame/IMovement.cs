using System;
using Microsoft.Xna.Framework;

namespace GreenGuyGame;

public interface IMovement
{
   Vector2 Move(Vector2 positie);
    void OnBlocked();
    int Direction { get; }
}
