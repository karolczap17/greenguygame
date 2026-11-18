using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace GreenGuyGame;

public class Game1 : Game
{
    private int _frame = 0;
    private int _counter = 0;
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _texture;

       int w;
        int h;
    private Vector2 _positie = new Vector2(0, 50);

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _texture = Content.Load<Texture2D>("greenguy");
        w = _texture.Width / 5;
        h = _texture.Height / 2;
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        if (_positie.X > GraphicsDevice.Viewport.Width)
            _positie.X = 0;
        _positie.X += 1;

        _counter++;
        if (_counter >= 14)
        {
            _counter = 0;
            _frame = (_frame + 1) % 5;
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
     
        Rectangle bron = new Rectangle(_frame * w, 0, w, h);

        _spriteBatch.Begin();
        _spriteBatch.Draw(_texture, _positie, bron, Color.White);
        _spriteBatch.End();

        base.Draw(gameTime);
    }
}