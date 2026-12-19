using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GreenGuyGame;

public class Level
{
    private const int TileSize = 100;

    public List<Block> Blocks { get; } = new List<Block>();
    public List<Enemy> Enemies { get; } = new List<Enemy>();
    public List<Item> Items { get; } = new List<Item>();
    public Rectangle ExitArea { get; private set; }

    public static Level Load(
    int[,] tiles,
    CollisionManager collisions,
    EnemyFactory enemyFactory,
    ItemFactory itemFactory)
    {
        Level level = new Level();

        for (int row = 0; row < tiles.GetLength(0); row++)
        {
            for (int column = 0; column < tiles.GetLength(1); column++)
            {
                int type = tiles[row, column];
                int x = column * TileSize;
                int y = row * TileSize;

                if (type == 6)
                {
                    level.ExitArea = new Rectangle(x + 25, y + 10, 50, 90);
                    continue;
                }

                Item item = itemFactory.CreateItem(
    type, new Rectangle(x + 30, y + 30, 40, 40));
                if (item != null)
                {
                    level.Items.Add(item);
                    collisions.AddCollidable(item);
                }

                Enemy enemy = enemyFactory.CreateEnemy(type, new Vector2(x + 25, y + 50));
                if (enemy != null)
                {
                    level.Enemies.Add(enemy);
                    collisions.AddCollidable(enemy);
                }

                Block block = BlockFactory.CreateBlock(
                    type, new Rectangle(x, y, TileSize, TileSize));
                if (block != null)
                {
                    level.Blocks.Add(block);
                    collisions.AddCollidable(block);
                }
            }
        }

        return level;
    }
}