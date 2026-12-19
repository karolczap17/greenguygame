namespace GreenGuyGame;

public class PlayerInput
{
    public int Horizontal { get; }
    public bool JumpHeld { get; }
    public bool ShootHeld { get; }
    public bool BlockHeld { get; }

    public PlayerInput(int horizontal, bool jumpHeld, bool shootHeld, bool blockHeld)
    {
        Horizontal = horizontal;
        JumpHeld = jumpHeld;
        ShootHeld = shootHeld;
        BlockHeld = blockHeld;
    }
}