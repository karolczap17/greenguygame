using System;

namespace GreenGuyGame;

public class PlayerInput
{
    public int Horizontal {get;}
    public bool JumpHeld {get;}

    public PlayerInput(int horizontal, bool jumpHeld)
    {
        Horizontal=horizontal;
        JumpHeld=jumpHeld;
    }
}
