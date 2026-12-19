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

    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private CollisionManager _collisionManager = new CollisionManager();
    private readonly IInputReader _inputReader = new KeyboardReader();
    private Texture2D _ringSkin;
    private ScoreHud _scoreHud;
    private Level _level;
    private int ground = 800;
    private readonly int[,] _firstRoom = new int[,]
    {
    { 1,1,1,1,1,1,1,1,1,1,1,1,1,1,1 },
    { 1,0,0,0,0,0,0,0,4,0,1,1,5,3,1 },
    { 1,0,1,1,1,0,0,1,1,0,0,3,0,0,1 },
    { 1,0,0,0,3,0,1,0,0,0,1,1,1,0,1 },
    { 1,1,1,0,1,1,1,0,1,0,0,0,3,0,1 },
    { 1,5,0,0,0,0,0,0,1,1,1,0,1,1,1 },
    { 1,0,1,1,1,0,2,2,0,0,3,0,0,5,6 },
    { 1,1,1,1,1,1,1,1,1,1,1,1,1,1,1 }
    };
    private readonly int[,] _secondRoom =
    {
    { 1,1,1,1,1,1,1,1,1,1,1,1,1,1,1 },
    { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,1 },
    { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,1 },
    { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,1 },
    { 1,0,0,0,5,0,0,0,0,0,5,0,0,0,1 },
    { 1,0,0,1,1,1,0,0,0,1,1,1,0,0,1 },
    { 1,0,0,0,0,0,3,0,0,0,0,0,3,0,1 },
    { 1,1,1,1,1,1,1,1,1,1,1,1,1,1,1 }
};
    private void LoadRoom(int[,] board, Vector2 spawn)
    {
        player.EnterRoom(spawn);
        _collisionManager = new CollisionManager();
        _collisionManager.AddCollidable(player);
        _level = Level.Load(board, _ringSkin, _pixel, _collisionManager);
    }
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
        player = new Player(new Vector2(110, 100), texture);
        _collisionManager.AddCollidable(player);
        _ringSkin = Content.Load<Texture2D>("redguy");
        LoadRoom(_firstRoom, new Vector2(110, 100));
        _scoreHud = new ScoreHud(Content.Load<SpriteFont>("ScoreFont"));
    }

    protected override void Update(GameTime gameTime)
    {
        if (Keyboard.GetState().IsKeyDown(Keys.Escape)) Exit();

        player.Update(
    _inputReader.ReadInput(),
    GraphicsDevice.Viewport.Height,
    GraphicsDevice.Viewport.Width,
    gameTime);

        foreach (var enemy in _level.Enemies)
            enemy.Update(GraphicsDevice.Viewport.Width, _level.Blocks);

        _collisionManager.Update();

        for (int i = _level.Items.Count - 1; i >= 0; i--)
        {
            if (_level.Items[i].IsCollected)
            {
                _collisionManager.RemoveCollidable(_level.Items[i]);
                _level.Items.RemoveAt(i);
            }
        }

        if (!_level.ExitArea.IsEmpty && player.Hitbox.Intersects(_level.ExitArea))
        {
            LoadRoom(_secondRoom, new Vector2(110, 600));
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Palette.Space);
        _spriteBatch.Begin();

        foreach (var item in _level.Items)
            item.Draw(_spriteBatch, _pixel);

        foreach (Block blok in _level.Blocks)
            blok.Draw(_spriteBatch, _pixel);

        foreach (var enemy in _level.Enemies)
            enemy.Draw(_spriteBatch, _pixel);
        if (!_level.ExitArea.IsEmpty)
        {
            _spriteBatch.Draw(_pixel, _level.ExitArea, Color.DeepSkyBlue);
        }
        player.Draw(_spriteBatch);
        _scoreHud.Draw(_spriteBatch, _pixel, GraphicsDevice.Viewport, player.CoinCount);
        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
