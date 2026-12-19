using System;

namespace GreenGuyGame;

public interface IPlayerAnimation
{
    int CurrentFrame {get;}
    void Update(bool isMoving);
}
