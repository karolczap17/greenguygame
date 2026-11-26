using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace GreenGuyGame
{
    public class Player : ICollidable
    {
        private Texture2D _texture;
        private Vector2 positie;
        private Vector2 snelheid = Vector2.Zero;
        private SpriteEffects _flip = SpriteEffects.None;
        private bool isGrounded;

        private const float JumpForce = -15f;
        private const float Gravity = 0.7f;
        private const float Acc = 1.2f;
        private const float MaxSpeed = 8.5f;

        private int _frame, _teller;
        private const int TotalFrames = 5;
        private const int FrameDelay = 10;

        private int w, h;
        private int hitboxX, hitboxY, hitboxW, hitboxH;

        public Player(Vector2 startPositie, Texture2D texture)
        {
            positie = startPositie;
            _texture = texture;
            w = _texture.Width / 5;
            h = _texture.Height / 2;

            hitboxX = w / 4;
            hitboxW = w / 2;
            hitboxY = h / 6;
            hitboxH = h - hitboxY;
        }

        public Rectangle Hitbox =>
            new Rectangle((int)positie.X + hitboxX, (int)positie.Y + hitboxY, hitboxW, hitboxH);


        public void Update(KeyboardState keys, int groundY, int screenWidth)
        {
            // input
            bool moving = false;
            if (keys.IsKeyDown(Keys.Left))
            {
                snelheid.X -= Acc;
                moving = true;
                _flip = SpriteEffects.FlipHorizontally;
            }
            else if (keys.IsKeyDown(Keys.Right))
            {
                snelheid.X += Acc;
                moving = true;
                _flip = SpriteEffects.None;
            }
            else snelheid.X = 0f;

            snelheid.X = MathHelper.Clamp(snelheid.X, -MaxSpeed, MaxSpeed);

            // animatie
            if (moving)
            {
                _teller++;
                if (_teller >= FrameDelay)
                {
                    _teller = 0;
                    _frame = (_frame + 1) % TotalFrames;
                }
            }
            else
            {
                _frame = 0;
                _teller = 0;
            }

            // springen + zwaartekracht
            if (keys.IsKeyDown(Keys.Up) && isGrounded)
            {
                snelheid.Y = JumpForce;
                isGrounded = false;
            }
            snelheid.Y += Gravity;

            // X-collision
            positie.X += snelheid.X;

            // Y-collision
            positie.Y += snelheid.Y;
            isGrounded = false;
            

            // vloer
            if (positie.Y + hitboxY + hitboxH >= groundY)
            {
                positie.Y = groundY - hitboxY - hitboxH;
                snelheid.Y = 0f;
                isGrounded = true;
            }

            // schermranden
            positie.X = MathHelper.Clamp(positie.X, -hitboxX, screenWidth - hitboxX - hitboxW);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            Rectangle bron = new Rectangle(_frame * w, 0, w, h);
            spriteBatch.Draw(_texture, positie, bron, Color.White,
                0f, Vector2.Zero, 1f, _flip, 0f);
        }

        public void OnCollision(ICollidable other)
        {
            
            if (snelheid.Y > 0)
            {
                positie.Y = other.Hitbox.Top - hitboxY - hitboxH;
                isGrounded = true;
            }
            else if (snelheid.Y < 0)
            {
                positie.Y = other.Hitbox.Bottom - hitboxY;
            }
            snelheid.Y = 0;
        }
    }


}