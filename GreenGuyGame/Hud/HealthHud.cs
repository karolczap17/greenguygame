using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GreenGuyGame;

public class HealthHud
{
    private static readonly string[] HeartShape =
    {
        ".##.##.",
        "#######",
        "#######",
        ".#####.",
        "..###..",
        "...#..."
    };

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel, int hearts)
    {
        const int margin = 20;
        const int scale = 3;
        const int gap = 8;
        int heartWidth = HeartShape[0].Length * scale;

        for (int heart = 0; heart < hearts; heart++)
        {
            int left = margin + heart * (heartWidth + gap);

            for (int row = 0; row < HeartShape.Length; row++)
            {
                for (int column = 0; column < HeartShape[row].Length; column++)
                {
                    if (HeartShape[row][column] == '#')
                    {
                        Rectangle square = new Rectangle(
                            left + column * scale,
                            margin + row * scale,
                            scale,
                            scale);

                        spriteBatch.Draw(pixel, square, Color.Crimson);
                    }
                }
            }
        }
    }
}