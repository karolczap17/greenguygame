using System;

namespace GreenGuyGame;

public interface IPlayerState
{
    void Shoot(Player player, Action<GreenShot> addShot);
    bool Block(bool blockHeld);
    bool CanStomp { get; }
}
