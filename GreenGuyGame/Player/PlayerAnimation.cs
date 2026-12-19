using System;

namespace GreenGuyGame;

public class PlayerAnimation : IPlayerAnimation
{
    private const int TotalFrames = 5;
    private const int UpdatesPerFrame = 10;

    private int _updatesOnCurrentFrame;

    public int CurrentFrame { get; private set; }

    public void Update(bool isMoving)
    {
        if (!isMoving)
        {
            CurrentFrame = 0;
            _updatesOnCurrentFrame = 0;
            return;
        }

        _updatesOnCurrentFrame++;

        if (_updatesOnCurrentFrame >= UpdatesPerFrame)
        {
            _updatesOnCurrentFrame = 0;
            CurrentFrame = (CurrentFrame + 1) % TotalFrames;
        }
    }
}
