using System;
using System.Numerics;
using Microsoft.Xna.Framework.Input;

namespace GreenGuyGame
{
    class KeyboardReader : IInputReader
    {
        public PlayerInput ReadInput()
        {
            KeyboardState keys = Keyboard.GetState();

            int horizontal = 0;
            if (keys.IsKeyDown(Keys.Left))
                horizontal = -1;
            else if (keys.IsKeyDown(Keys.Right))
                horizontal = 1;

            return new PlayerInput(
     horizontal,
     keys.IsKeyDown(Keys.Up),
     keys.IsKeyDown(Keys.Space),
     keys.IsKeyDown(Keys.Down));
        }
    }
}
