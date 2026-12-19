using System;

namespace GreenGuyGame;

public class RedState : IPlayerState
{
    public void Shoot(Player player, Action<GreenShot> addShot)
    {
    }
    public bool Block(bool blockHeld) => false;
    public bool CanStomp => true;
}