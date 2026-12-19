using Microsoft.Xna.Framework;

namespace GreenGuyGame;

public class RoomDefinition
{
    public int[,] Tiles { get; }
    public Vector2 Spawn { get; }

    public RoomDefinition(int[,] tiles, Vector2 spawn)
    {
        Tiles = tiles;
        Spawn = spawn;
    }
}