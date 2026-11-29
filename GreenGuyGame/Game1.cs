using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace GreenGuyGame;

public class Game1 : Game
{
    private Player player;
    private Texture2D _pixel;
    private List<Block> _blokken = new List<Block>();
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private CollisionManager _collisionManager = new CollisionManager();
    private int ground = 800;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = 1500,
            PreferredBackBufferHeight = ground
        };

        Content.RootDirectory = "Content";
        IsMouseVisible = true;

        Window.AllowUserResizing = false;
    }
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });

        Texture2D texture = Content.Load<Texture2D>("greenguy");
        player = new Player(new Vector2(100, 0), texture);
                _collisionManager.AddCollidable(player);
        _blokken.Add(new Block(new Rectangle(200, ground - 60, 160, 60)));
        _blokken.Add(new Block(new Rectangle(900, ground - 350, 160, 20)));
        _blokken.Add(new Block(new Rectangle(1400, ground - 220, 160, 20)));
        _blokken.Add(new Block(new Rectangle(1200, ground - 120, 160, 20)));
        _blokken.Add(new Block(new Rectangle(500, ground - 400, 160, 20)));
        foreach (var item in _blokken)
        {
            _collisionManager.AddCollidable(item);
        }
    }

    protected override void Update(GameTime gameTime)
    {
        if (Keyboard.GetState().IsKeyDown(Keys.Escape)) Exit();

        player.Update(Keyboard.GetState(),
    GraphicsDevice.Viewport.Height, GraphicsDevice.Viewport.Width);
                _collisionManager.Update();

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        _spriteBatch.Begin();
        
        foreach (Block blok in _blokken)
            blok.Draw(_spriteBatch, _pixel);

        player.Draw(_spriteBatch);

        _spriteBatch.End();
        base.Draw(gameTime);
    }
}


//class player implement IColladible
//andere rechthoek ook
//Collision manager alle colladibles checken
//in game update checken