using System;

namespace GreenGuyGame;

public class BlueState : IPlayerState
{
    public void Shoot(Player player, Action<GreenShot> addShot)
    {
    }
    public bool Block(bool blockHeld)
    {
        return blockHeld;
    }
    public bool CanStomp => false; 
}