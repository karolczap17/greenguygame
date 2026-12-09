using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace GreenGuyGame;

public class Game1 : Game
{
    private List<Enemy> _enemies = new List<Enemy>();
    private void CreateBlocks()
    {
        int tileSize = 100;

        for (int l = 0; l < gameboard.GetLength(0); l++)
        {
            for (int c = 0; c < gameboard.GetLength(1); c++)
            {
                int type = gameboard[l, c];
                Item item = ItemFactory.CreateItem(type,
    new Rectangle(c * tileSize + 30, l * tileSize + 30, 40, 40),
    _redTexture, _itemIcon);
                if (item != null)
                {
                    _items.Add(item);
                    _collisionManager.AddCollidable(item);
                }

                // enemy?
                Enemy enemy = EnemyFactory.CreateEnemy(type, new Vector2(c * tileSize + 25, l * tileSize + 50));
                if (enemy != null)
                {
                    _enemies.Add(enemy);
                    _collisionManager.AddCollidable(enemy);
                }

                // blok?
                Rectangle rect = new Rectangle(c * tileSize, l * tileSize, tileSize, tileSize);
                Block blok = BlockFactory.CreateBlock(type, rect);
                if (blok != null)
                {
                    _blokken.Add(blok);
                    _collisionManager.AddCollidable(blok);
                }
            }
        }
    }
    private Player player;
    private Texture2D _pixel;
    private List<Block> _blokken = new List<Block>();
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private CollisionManager _collisionManager = new CollisionManager();
    private Texture2D _redTexture;
    private List<Item> _items = new List<Item>();
    private Texture2D _itemIcon;


    private int ground = 800;
    int[,] gameboard = new int[,]
    {
    { 1,1,1,1,1,1,1,1,1,1,1,1,1,1,1 },
    { 1,0,0,0,0,0,0,0,4,0,1,1,0,3,1 },
    { 1,0,1,1,1,0,0,1,1,0,0,3,0,0,1 },
    { 1,0,0,0,3,0,1,0,0,0,1,1,1,0,1 },
    { 1,1,1,0,1,1,1,0,1,0,0,0,3,0,1 },
    { 1,0,0,0,0,0,0,0,1,1,1,0,1,1,1 },
    { 1,0,1,1,1,0,2,2,0,0,3,0,0,0,0 },
    { 1,1,1,1,1,1,1,1,1,1,1,1,1,1,1 }
    };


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
        _redTexture = Content.Load<Texture2D>("redguy");
        _itemIcon= _pixel;
        // _itemIcon = Content.Load<Texture2D>("ring"); aanpassen wanneer ik foto vind
        CreateBlocks();
    }

    protected override void Update(GameTime gameTime)
    {
        if (Keyboard.GetState().IsKeyDown(Keys.Escape)) Exit();

        player.Update(Keyboard.GetState(),
            GraphicsDevice.Viewport.Height, GraphicsDevice.Viewport.Width, gameTime);

        foreach (var enemy in _enemies)
            enemy.Update(GraphicsDevice.Viewport.Width, _blokken);

        _collisionManager.Update();

        for (int i = _items.Count - 1; i >= 0; i--)
        {
            if (_items[i].IsCollected)
            {
                _collisionManager.RemoveCollidable(_items[i]);
                _items.RemoveAt(i);
            }
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        _spriteBatch.Begin();

        foreach (var item in _items)
            item.Draw(_spriteBatch, _pixel);

        foreach (Block blok in _blokken)
            blok.Draw(_spriteBatch, _pixel);

        foreach (var enemy in _enemies)
            enemy.Draw(_spriteBatch, _pixel);

        player.Draw(_spriteBatch);

        _spriteBatch.End();
        base.Draw(gameTime);
    }
}
