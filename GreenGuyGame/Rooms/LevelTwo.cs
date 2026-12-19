using Microsoft.Xna.Framework;

namespace GreenGuyGame;

public static class LevelTwo
{
    private static readonly int[,] FirstRoom =
    {
        { 1,1,1,1,1,1,1,1,1,1,1,1,1,1,1 },
        { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,1 },
        { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,1 },
        { 1,0,0,0,0,0,8,0,0,0,0,0,0,0,1 },
        { 1,0,0,0,0,0,0,5,0,0,0,0,0,0,1 },
        { 1,0,0,0,0,0,1,1,1,0,0,0,0,0,1 },
        { 1,0,0,5,0,2,0,0,0,0,7,0,0,6,1 },
        { 1,1,1,1,1,1,1,1,1,1,1,1,1,1,1 }
    };

    private static readonly int[,] SecondRoom =
    {
        { 1,1,1,1,1,1,1,1,1,1,1,1,1,1,1 },
        { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,1 },
        { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,1 },
        { 1,0,0,0,8,0,0,0,0,0,0,0,0,0,1 },
        { 1,0,0,0,0,0,0,0,5,0,0,0,0,0,1 },
        { 1,0,0,0,0,0,0,1,1,1,0,0,0,0,1 },
        { 1,0,0,0,3,0,0,0,0,0,0,7,5,6,1 },
        { 1,1,1,1,1,1,1,1,1,1,1,1,1,1,1 }
    };

    public static RoomDefinition[] CreateRooms()
    {
        return new[]
        {
            new RoomDefinition(FirstRoom, new Vector2(110, 600)),
            new RoomDefinition(SecondRoom, new Vector2(110, 600))
        };
    }
}