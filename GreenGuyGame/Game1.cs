using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace GreenGuyGame;

public class Game1 : Game
{
    private readonly List<GreenShot> _shots = new List<GreenShot>();
    private bool _shootWasHeld;
    private Texture2D _playerTexture;
    private Player player;
    private Texture2D _pixel;

    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private CollisionManager _collisionManager = new CollisionManager();
    private readonly IInputReader _inputReader = new KeyboardReader();
    private Texture2D _redSkin;
    private Texture2D _redRingIcon;
    private Texture2D _blueSkin;

    private Texture2D _blueRingIcon;
    private ScoreHud _scoreHud;
    private readonly HealthHud _healthHud = new HealthHud();
    private RingTimerHud _ringTimerHud;
    private LevelHud _levelHud;
    private Level _level;
    private int ground = 800;
    private EnemyFactory _enemyFactory;
    private ItemFactory _itemFactory;
    private readonly RoomDefinition[][] _levels =
{
    LevelOne.CreateRooms(),
    LevelTwo.CreateRooms()
};

    private int _levelIndex;
    private int _roomIndex;
    private bool _hasWon;
    private SpriteFont _hudFont;
    private void LoadRoom(int[,] board, Vector2 spawn)
    {
        _shots.Clear();
        player.EnterRoom(spawn);
        _collisionManager = new CollisionManager();
        _collisionManager.AddCollidable(player);
        _level = Level.Load(board, _collisionManager, _enemyFactory, _itemFactory);
    }
    private void UpdateShots()
    {
        for (int i = _shots.Count - 1; i >= 0; i--)
        {
            GreenShot shot = _shots[i];
            shot.Update();

            if (!GraphicsDevice.Viewport.Bounds.Intersects(shot.Hitbox) ||
                _level.Blocks.Exists(block => block.Hitbox.Intersects(shot.Hitbox)))
            {
                _shots.RemoveAt(i);
                continue;
            }

            Enemy enemy = _level.Enemies.Find(
                target => !target.IsDead && target.Hitbox.Intersects(shot.Hitbox));

            if (enemy != null)
            {
                enemy.TakeHit();
                _shots.RemoveAt(i);
            }
        }
    }
    private void RemoveDeadEnemies()
    {
        for (int i = _level.Enemies.Count - 1; i >= 0; i--)
        {
            Enemy enemy = _level.Enemies[i];

            if (enemy.IsDead)
            {
                _collisionManager.RemoveCollidable(enemy);
                _level.Enemies.RemoveAt(i);
                player.AddCoin();
            }
        }
    }
    private void RestartGame()
    {
        _levelIndex = 0;
        _roomIndex = 0;
        _hasWon = false;

        RoomDefinition firstRoom = _levels[0][0];
        player = new Player(firstRoom.Spawn, _playerTexture);
        LoadRoom(firstRoom.Tiles, firstRoom.Spawn);
    }

    private void AdvanceRoom()
    {
        if (_roomIndex + 1 < _levels[_levelIndex].Length)
        {
            _roomIndex++;
        }
        else if (_levelIndex + 1 < _levels.Length)
        {
            _levelIndex++;
            _roomIndex = 0;
        }
        else
        {
            _hasWon = true;
            return;
        }

        RoomDefinition room = _levels[_levelIndex][_roomIndex];
        LoadRoom(room.Tiles, room.Spawn);
    }
    private void WinScreen()
    {
        const string message = "You win! Press Enter to play again.";

        Vector2 center = new Vector2(
            GraphicsDevice.Viewport.Width / 2f,
            GraphicsDevice.Viewport.Height / 2f);

        Vector2 position = center - _hudFont.MeasureString(message) / 2f;
        _spriteBatch.DrawString(_hudFont, message, position, Color.White);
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

        _playerTexture = Content.Load<Texture2D>("greenguy");
        _redSkin = Content.Load<Texture2D>("redguy");
        _redRingIcon = Content.Load<Texture2D>("red-ring");
        _blueSkin = Content.Load<Texture2D>("blueguy");
        _blueRingIcon = Content.Load<Texture2D>("blue-ring");
        _enemyFactory = new EnemyFactory(
    Content.Load<Texture2D>("normal"),
    Content.Load<Texture2D>("tank"),
    Content.Load<Texture2D>("flying"));
        _itemFactory = new ItemFactory(_redSkin, _redRingIcon, _blueSkin, _blueRingIcon);
        RestartGame();
        _hudFont = Content.Load<SpriteFont>("ScoreFont");
        _scoreHud = new ScoreHud(_hudFont);
        _ringTimerHud = new RingTimerHud(_hudFont);
        _levelHud = new LevelHud(_hudFont);
    }

    protected override void Update(GameTime gameTime)
    {
        KeyboardState keys = Keyboard.GetState();

        if (keys.IsKeyDown(Keys.Escape))
        {
            Exit();
            return;
        }

        if (_hasWon)
        {
            if (keys.IsKeyDown(Keys.Enter))
                RestartGame();

            return;
        }

        PlayerInput input = _inputReader.ReadInput();

        bool shootPressed = input.ShootHeld && !_shootWasHeld;
        _shootWasHeld = input.ShootHeld;

        player.Update(
            input,
            GraphicsDevice.Viewport.Height,
            GraphicsDevice.Viewport.Width,
            gameTime);

        foreach (var enemy in _level.Enemies)
            enemy.Update(GraphicsDevice.Viewport.Width, _level.Blocks, gameTime);
        UpdateShots();
        _collisionManager.Update();
        RemoveDeadEnemies();
        if (player.IsDead)
        {
            RestartGame();
            return;
        }
        if (shootPressed)
        {
            player.Shoot(_shots.Add);
        }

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
            AdvanceRoom();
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
            enemy.Draw(_spriteBatch);

        if (!_level.ExitArea.IsEmpty)
        {
            _spriteBatch.Draw(_pixel, _level.ExitArea, Color.DeepSkyBlue);
        }
        foreach (GreenShot shot in _shots)
        {
            shot.Draw(_spriteBatch, _pixel);
        }
        player.Draw(_spriteBatch);
        player.DrawShield(_spriteBatch, _pixel);
        _scoreHud.Draw(_spriteBatch, _pixel, GraphicsDevice.Viewport, player.CoinCount);
        _healthHud.Draw(_spriteBatch, _pixel, player.Hearts);
        _ringTimerHud.Draw(
    _spriteBatch, GraphicsDevice.Viewport, player.RingSecondsRemaining);
        _levelHud.Draw(
    _spriteBatch,
    GraphicsDevice.Viewport,
    _levelIndex + 1,
    _roomIndex + 1);
        if (_hasWon)
        {
            WinScreen();
        }
        _spriteBatch.End();
        base.Draw(gameTime);
    }
}
