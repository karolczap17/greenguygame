using System;

namespace GreenGuyGame;

public class Health
{
    public int Hearts { get; private set; }
    public bool IsDead => Hearts == 0;

    public Health(int startingHearts)
    {
        Hearts = startingHearts;
    }
    public void LoseHeart()
    {
        if (Hearts > 0)
        Hearts--;
    }
}
