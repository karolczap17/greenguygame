using System;
using System.Data.Common;
using System.IO.Compression;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace GreenGuyGame;

public class Game1 : Game
{
    private SpriteEffects _flipEffect = SpriteEffects.None;
    float jumpForce = -12f;
    float gravity = 0.5f;
    float groundY;
    float maxSpeed = 3.5f;

    private Vector2 snelheid = Vector2.Zero;
    private float acc = 0.2f;
    private Vector2 positie = new Vector2(100, 0);
    private int _frame = 0;
    private int _totalFrames = 5;
    private int _frameDelay = 5;
    private int _teller = 0;

    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _texture;


    int w;
    int h;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        _graphics.ApplyChanges();

        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _texture = Content.Load<Texture2D>("greenguy");
        w = _texture.Width / 5;
        h = _texture.Height / 2;

        groundY = GraphicsDevice.Viewport.Height - h;
        positie = new Vector2(100, groundY);
    }
        bool isGrounded = true;
        bool movingHorizontally;
    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
            Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        KeyboardState keebState = Keyboard.GetState();
        movingHorizontally= false;


        if (keebState.IsKeyDown(Keys.Left))
        {
            snelheid.X -= acc;
            movingHorizontally = true;
            _flipEffect = SpriteEffects.FlipHorizontally;
        }
        else if (keebState.IsKeyDown(Keys.Right))
        {
            snelheid.X += acc;
            movingHorizontally = true;
            _flipEffect = SpriteEffects.None;

        }
        else
        {
            snelheid.X = 0f;
        }

        if (movingHorizontally)
        {
            _teller++;
            if (_teller >= _frameDelay)
            {
                _teller = 0;
                _frame++;

                if (_frame >= _totalFrames)
                {
                    _frame = 0;
                }
            }
        }
        else
        {
            _frame = 0;
            _teller = 0;
        }

        snelheid.X = MathHelper.Clamp(snelheid.X, -maxSpeed, maxSpeed);


        //springen
        if (keebState.IsKeyDown(Keys.Up) && isGrounded)
        {
            snelheid.Y = jumpForce;
            isGrounded = false;
        }

        snelheid.Y += gravity;

        positie += snelheid;


        if (positie.Y >= groundY)
        {
            positie.Y = groundY;
            snelheid.Y = 0f;
            isGrounded = true;
        }

        positie.X = MathHelper.Clamp(positie.X, 0f, GraphicsDevice.Viewport.Width - w);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {

        GraphicsDevice.Clear(Color.CornflowerBlue);

        Rectangle bron = new Rectangle(_frame * w,0, w, h);

        _spriteBatch.Begin();
        _spriteBatch.Draw(
            _texture,
            positie,
            bron,
            Color.White,
            0f,             // geen rotatie
            Vector2.Zero,   // origin linkerbovenhoek
            1f,             // schaal 1x
            _flipEffect,    // hier wordt hij gespiegeld bij links lopen
            0f              // layerDepth
        );
        _spriteBatch.End();

        base.Draw(gameTime);

    }
}
