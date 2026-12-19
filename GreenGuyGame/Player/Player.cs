using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace GreenGuyGame
{
    public class Player : ICollidable
    {
        public bool IsDead { get; private set; } = false;
        private Health _health;
        public int Hearts => _health.Hearts;
        public float RingSecondsRemaining => _skinTimer;
        private Texture2D _originalTexture;
        private float _skinTimer;
        private const float Scale = 0.3f;
        private Texture2D _texture;
        private Vector2 positie;
        private Vector2 snelheid = Vector2.Zero;
        private SpriteEffects _flip = SpriteEffects.None;
        private bool isGrounded;
        private IPlayerState _state;

        private IPlayerState green;
        private IPlayerState red;
        private IPlayerState blue;
        private bool _blockHeld;
        public bool IsBlocking => !IsDead && _state.Block(_blockHeld);
        private int _previousBottom;

        private const float JumpForce = -20f;
        private const float Gravity = 0.7f;
        private const float Acc = 1.2f;
        private const float MaxSpeed = 8.5f;
        public int CoinCount { get; private set; }
        private float _hitCooldown;
        public int FacingDirection => _flip == SpriteEffects.FlipHorizontally ? -1 : 1;

        private readonly IPlayerAnimation _animation = new PlayerAnimation();

        private int w, h;
        private int hitboxX, hitboxY, hitboxW, hitboxH;
        Vector2 startPos;

        public Player(Vector2 startPositie, Texture2D texture)
        {
            positie = startPositie;
            startPos = startPositie;
            _originalTexture = texture;
            ChangeTexture(texture);
            _health = new Health(3);
            green = new GreenState();
            red = new RedState();
            blue = new BlueState();
            _state = green;
        }
        public Rectangle Hitbox =>
            new Rectangle((int)Math.Round(positie.X) + hitboxX, (int)Math.Round(positie.Y) + hitboxY, hitboxW, hitboxH);


        public void Update(PlayerInput input, int groundY, int screenWidth, GameTime gameTime)
        {
            _blockHeld = input.BlockHeld;
            _hitCooldown = Math.Max(
    0f, _hitCooldown - (float)gameTime.ElapsedGameTime.TotalSeconds);
            if (_skinTimer > 0)
            {
                _skinTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (_skinTimer <= 0)
                {
                    _skinTimer = 0;
                    ChangeTexture(_originalTexture);
                    _state = green;
                }
            }

            // input
            bool moving = false;
            if (input.Horizontal < 0)
            {
                snelheid.X -= Acc;
                moving = true;
                _flip = SpriteEffects.FlipHorizontally;
            }
            else if (input.Horizontal > 0)
            {
                snelheid.X += Acc;
                moving = true;
                _flip = SpriteEffects.None;
            }
            else snelheid.X = 0f;

            snelheid.X = MathHelper.Clamp(snelheid.X, -MaxSpeed, MaxSpeed);

            // animatie
            _animation.Update(moving);

            // springen + zwaartekracht
            if (input.JumpHeld && isGrounded)
            {
                snelheid.Y = JumpForce;
                isGrounded = false;
            }
            snelheid.Y += Gravity;

            _previousBottom = Hitbox.Bottom;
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
            Rectangle bron = new Rectangle(_animation.CurrentFrame * w, 0, w, h);

            bool faded = _hitCooldown > 0f && (int)(_hitCooldown * 10) % 2 == 0;
            Color tint = faded ? Color.White * 0.35f : Color.White;

            spriteBatch.Draw(_texture, positie, bron, tint,
                0f, Vector2.Zero, Scale, _flip, 0f);
        }

        public void OnCollision(ICollidable other)
        {
            if (other is Item || other is Enemy)
                return;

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
        public void LoseAllHearts()
        {
            IsDead = true;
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
        public void ApplyRing(IPlayerState state, Texture2D skin, float seconds)
        {
            _state = state;
            ChangeTexture(skin);
            _skinTimer = seconds;
        }
        public void AddCoin()
        {
            CoinCount++;
        }
        public void EnterRoom(Vector2 spawn)
        {
            startPos = spawn;
            positie = spawn;
            snelheid = Vector2.Zero;
            isGrounded = false;
        }
        public void GetHit()
        {
            if (IsDead || IsBlocking || _hitCooldown > 0f)
                return;

            _health.LoseHeart();
            _hitCooldown = 1f;

            if (_health.IsDead)
                LoseAllHearts();
        }
        public void Shoot(Action<GreenShot> addShot)
        {
            if (!IsDead)
                _state.Shoot(this, addShot);
        }
        public void DrawShield(SpriteBatch spriteBatch, Texture2D pixel)
        {
            if (!IsBlocking)
                return;

            Point center = Hitbox.Center;
            float radius = Math.Max(Hitbox.Width, Hitbox.Height) / 2f + 10f;
            const int points = 128;
            const int size = 4;
            Color color = Color.DeepSkyBlue * 0.8f;

            for (int i = 0; i < points; i++)
            {
                float angle = MathHelper.TwoPi * i / points;
                int x = center.X + (int)MathF.Round(MathF.Cos(angle) * radius);
                int y = center.Y + (int)MathF.Round(MathF.Sin(angle) * radius);

                Rectangle dot = new Rectangle(x - size / 2, y - size / 2, size, size);
                spriteBatch.Draw(pixel, dot, color);
            }
        }
        public bool TryStomp(Enemy enemy)
        {
            if (IsDead || enemy.IsDead || !_state.CanStomp || snelheid.Y <= 0f)
                return false;

            Rectangle enemyHitbox = enemy.Hitbox;

            if (_previousBottom > enemyHitbox.Top + 2 ||
                !Hitbox.Intersects(enemyHitbox))
            {
                return false;
            }

            enemy.TakeHit();

            positie.Y = enemyHitbox.Top - hitboxY - hitboxH;
            snelheid.Y = -12f;
            isGrounded = false;

            return true;
        }
    }


}
