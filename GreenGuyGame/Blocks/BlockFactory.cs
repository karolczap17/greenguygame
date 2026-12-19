using System;
using Microsoft.Xna.Framework;

namespace GreenGuyGame;

class BlockFactory
{
    public static Block CreateBlock(int type, Rectangle rect)
    {
        switch (type)
        {
            case 1: 
            return new NormalBlock(rect);
            case 2:
            return new TrapBlock(rect);//aanpassen indien nieuwe blokken als nodig?
            default: 
            return null;                
        }
    }
}