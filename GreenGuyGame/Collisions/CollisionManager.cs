using System;
using System.Collections.Generic;

namespace GreenGuyGame
{
    public class CollisionManager
    {
        private List<ICollidable> collidables = new List<ICollidable>();
        public void AddCollidable(ICollidable o)
        {
            collidables.Add(o);
        }
        public void RemoveCollidable(ICollidable c)
        {
            collidables.Remove(c);   // pas de veldnaam aan naar die van jou
        }
        public void Update()
        {
            for (int i = 0; i < collidables.Count; i++)
            {
                for (int j = i + 1; j < collidables.Count; j++)
                {
                    if (collidables[i].Hitbox.Intersects(collidables[j].Hitbox))
                    {
                        collidables[i].OnCollision(collidables[j]);
                        collidables[j].OnCollision(collidables[i]);
                    }
                }
            }
        }
    }
}
