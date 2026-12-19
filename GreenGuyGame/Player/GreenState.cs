using System;

namespace GreenGuyGame;

public class GreenState : IPlayerState
{
    public void Shoot(Player player, Action<GreenShot> addShot)
    {
        addShot(new GreenShot(player.Hitbox.Center, player.FacingDirection));
    }
    public bool Block(bool blockHeld) => false;
    public bool CanStomp => false;
}
