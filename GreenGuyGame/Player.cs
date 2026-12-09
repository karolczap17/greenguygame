using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace GreenGuyGame
{
    public class Player : ICollidable
    {
        private Texture2D _originalTexture;
        private float _skinTimer;
        private const float Scale = 0.3f;
        private Texture2D _texture;
        private Vector2 positie;
        private Vector2 snelheid = Vector2.Zero;
        private SpriteEffects _flip = SpriteEffects.None;
        private bool isGrounded;

        private const float JumpForce = -20f;
        private const float Gravity = 0.7f;
        private const float Acc = 1.2f;
        private const float MaxSpeed = 8.5f;

        private int _frame, _teller;
        private const int TotalFrames = 5;
        private const int FrameDelay = 10;

        private int w, h;
        private int hitboxX, hitboxY, hitboxW, hitboxH;
        Vector2 startPos;

        public Player(Vector2 startPositie, Texture2D texture)
        {
            positie = startPositie;
            startPos = startPositie;
            _originalTexture = texture;
            ChangeTexture(texture);
        }
        public Rectangle Hitbox =>
            new Rectangle((int)Math.Round(positie.X) + hitboxX, (int)Math.Round(positie.Y) + hitboxY, hitboxW, hitboxH);


        public void Update(KeyboardState keys, int groundY, int screenWidth, GameTime gameTime)
        {
            if (_skinTimer > 0)
            {
                _skinTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (_skinTimer <= 0)
                {
                    _skinTimer = 0;
                    ChangeTexture(_originalTexture);
                }
            }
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

            positie.X += snelheid.X;

            positie.Y += snelheid.Y;
            isGrounded = false;


            // vloer
            if (positie.Y + hitboxY + hitboxH >= groundY)
            {
                positie.Y = groundY - hitboxH - hitboxY;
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
                0f, Vector2.Zero, Scale, _flip, 0f);
        }

        public void OnCollision(ICollidable other)
        {
            if (other is Item) return;   // items zijn geen muur

            Rectangle player = Hitbox;
            Rectangle entity = other.Hitbox;
            Rectangle overlap = Rectangle.Intersect(player, entity);
            if (overlap.IsEmpty) return;

            if (overlap.Width < overlap.Height)
            {
                if (player.Center.X < entity.Center.X)
                    positie.X -= overlap.Width;

                else
                    positie.X += overlap.Width;

                snelheid.X = 0f;
            }
            else
            {
                if (player.Center.Y < entity.Center.Y)
                {
                    positie.Y = entity.Top - hitboxY - hitboxH;
                    if (snelheid.Y > 0)
                        snelheid.Y = 0f;
                    isGrounded = true;
                }
                else
                {
                    positie.Y = entity.Bottom - hitboxY;
                    if (snelheid.Y < 0)
                        snelheid.Y = 0f;
                }
            }
        }
        public void goToStart()
        {
            positie = startPos;
            snelheid = Vector2.Zero;
            _skinTimer = 0;
            ChangeTexture(_originalTexture);
        }
        public void ChangeTexture(Texture2D texture)
        {
            _texture = texture;
            w = _texture.Width / 5;
            h = _texture.Height / 2;

            hitboxX = (int)(w / 4 * Scale);
            hitboxW = (int)(w / 2 * Scale);
            hitboxY = (int)(h / 6 * Scale);
            hitboxH = (int)((h - h / 6) * Scale);
        }
        public void ApplyTemporarySkin(Texture2D skin, float seconds)
        {
            ChangeTexture(skin);
            _skinTimer = seconds;
        }
    }


}