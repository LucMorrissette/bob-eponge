using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace bob_eponge;

/// <summary>
/// KEY CONCEPT: Game States
/// Most games have multiple "screens" — a title screen, the gameplay,
/// a game over screen, etc. We model these as an enum and switch behavior
/// in Update() and Draw() based on the current state.
/// This is a simple state machine — the same pattern used in web apps
/// for routing or workflow management.
/// </summary>
public enum GameState
{
    Title,
    Playing,
    GameOver
}

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private Player _player;
    private TileMap _tileMap;
    private List<TrashBin> _trashBins;
    private SpriteFont _font;
    private SoundEffect _pickupSound;

    // Game state
    private GameState _gameState;
    private int _score;
    private string _message;
    private float _messageTimer;

    private KeyboardState _previousKeyboardState;

    // Tile ID aliases
    const int G = TileMap.GRASS;
    const int P = TileMap.PATH;
    const int W = TileMap.WALL;
    const int R = TileMap.ROOF;
    const int T = TileMap.TRASHBIN;
    const int D = TileMap.DOOR;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        var mapData = new int[,]
        {
            { G, R,R,R,R, G, G, G, G, G, G, G, G, G, G, R,R,R,R, G },
            { G, W,W,W,W, G, G, G, G, G, G, G, G, G, G, W,W,W,W, G },
            { G, W,W,D,W, G, G, G, G, G, G, G, G, G, G, W,D,W,W, G },
            { G, G,T,G,G, G, G, G, G, G, G, G, G, G, G, G,G,T,G, G },
            { P, P,P,P,P, P, P, P, P, P, P, P, P, P, P, P,P,P,P, P },
            { G, G,G,G,G, G, G, G, G, G, G, G, G, G, G, G,G,G,G, G },
            { G, G,G,G,G, G, G, G, G, G, G, G, G, G, G, G,G,G,G, G },
            { P, P,P,P,P, P, P, P, P, P, P, P, P, P, P, P,P,P,P, P },
            { G, G,G,T,G, G, G, G, G, G, G, G, G, G, G, G,T,G,G, G },
            { G, W,W,D,W, G, G, G, G, G, G, G, G, G, G, W,D,W,W, G },
            { G, W,W,W,W, G, G, G, G, G, G, G, G, G, G, W,W,W,W, G },
            { G, R,R,R,R, G, G, G, G, G, G, G, G, G, G, R,R,R,R, G },
        };

        _tileMap = new TileMap(mapData);
        _trashBins = _tileMap.FindTrashBins();

        _graphics.PreferredBackBufferWidth = _tileMap.MapWidth * TileMap.ScaledTileSize;
        _graphics.PreferredBackBufferHeight = _tileMap.MapHeight * TileMap.ScaledTileSize;
        _graphics.ApplyChanges();

        // Start on the title screen
        _gameState = GameState.Title;
        _score = 0;
        _message = "";
        _messageTimer = 0;

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        _tileMap.LoadContent(Content);
        _font = Content.Load<SpriteFont>("GameFont");
        _pickupSound = Content.Load<SoundEffect>("pickup");
        var footstepSound = Content.Load<SoundEffect>("footstep");

        var playerTexture = Content.Load<Texture2D>("player");
        var walkSheet = Content.Load<Texture2D>("player_walk");
        var startPosition = new Vector2(
            10 * TileMap.ScaledTileSize,
            5 * TileMap.ScaledTileSize
        );
        _player = new Player(playerTexture, walkSheet, footstepSound, startPosition);
    }

    protected override void Update(GameTime gameTime)
    {
        var currentKeyboardState = Keyboard.GetState();

        if (currentKeyboardState.IsKeyDown(Keys.Escape))
            Exit();

        // --- State machine: different logic for each game state ---
        switch (_gameState)
        {
            case GameState.Title:
                UpdateTitle(currentKeyboardState);
                break;

            case GameState.Playing:
                UpdatePlaying(gameTime, currentKeyboardState);
                break;

            case GameState.GameOver:
                UpdateGameOver(currentKeyboardState);
                break;
        }

        _previousKeyboardState = currentKeyboardState;
        base.Update(gameTime);
    }

    private void UpdateTitle(KeyboardState currentKeyboardState)
    {
        // Press ENTER to start the game
        if (currentKeyboardState.IsKeyDown(Keys.Enter) &&
            _previousKeyboardState.IsKeyUp(Keys.Enter))
        {
            _gameState = GameState.Playing;
            _message = "Find the trash! Press SPACE near a bin.";
            _messageTimer = 3f;
        }
    }

    private void UpdatePlaying(GameTime gameTime, KeyboardState currentKeyboardState)
    {
        _player.Update(gameTime, _tileMap);

        bool spaceJustPressed =
            currentKeyboardState.IsKeyDown(Keys.Space) &&
            _previousKeyboardState.IsKeyUp(Keys.Space);

        if (spaceJustPressed)
        {
            bool foundBin = false;
            foreach (var bin in _trashBins)
            {
                if (!bin.IsSearched && bin.IsPlayerNearby(_player.Bounds))
                {
                    int points = bin.Search();
                    _score += points;
                    _message = $"Found trash! +{points} points!";
                    _messageTimer = 2f;
                    foundBin = true;

                    // Play the pickup sound effect!
                    _pickupSound.Play();

                    break;
                }
            }

            if (!foundBin)
            {
                bool nearSearchedBin = false;
                foreach (var bin in _trashBins)
                {
                    if (bin.IsSearched && bin.IsPlayerNearby(_player.Bounds))
                    {
                        nearSearchedBin = true;
                        break;
                    }
                }

                _message = nearSearchedBin
                    ? "Already searched this bin!"
                    : "No trash bin nearby...";
                _messageTimer = 1.5f;
            }

            // Check win condition
            bool allSearched = true;
            foreach (var bin in _trashBins)
            {
                if (!bin.IsSearched)
                {
                    allSearched = false;
                    break;
                }
            }

            if (allSearched)
            {
                _gameState = GameState.GameOver;
            }
        }

        if (_messageTimer > 0)
            _messageTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
    }

    private void UpdateGameOver(KeyboardState currentKeyboardState)
    {
        // Press ENTER to restart
        if (currentKeyboardState.IsKeyDown(Keys.Enter) &&
            _previousKeyboardState.IsKeyUp(Keys.Enter))
        {
            // Reset everything
            _score = 0;
            _trashBins = _tileMap.FindTrashBins();
            _player.Position = new Vector2(
                10 * TileMap.ScaledTileSize,
                5 * TileMap.ScaledTileSize
            );
            _gameState = GameState.Playing;
            _message = "New game! Find the trash!";
            _messageTimer = 2f;
        }
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        switch (_gameState)
        {
            case GameState.Title:
                DrawTitle();
                break;

            case GameState.Playing:
                DrawPlaying();
                break;

            case GameState.GameOver:
                DrawGameOver();
                break;
        }

        _spriteBatch.End();
        base.Draw(gameTime);
    }

    private void DrawTitle()
    {
        // Draw the map as a background
        _tileMap.Draw(_spriteBatch);

        // Title text centered on screen
        string title = "RACCOON TRASH QUEST";
        string subtitle = "Press ENTER to start";
        string controls = "WASD/Arrows = Move | SPACE = Search bins";

        var titleSize = _font.MeasureString(title);
        var subtitleSize = _font.MeasureString(subtitle);
        var controlsSize = _font.MeasureString(controls);

        float centerX = _graphics.PreferredBackBufferWidth / 2f;
        float centerY = _graphics.PreferredBackBufferHeight / 2f;

        // Draw a dark overlay for readability
        // (We'll just draw the text with a shadow effect)
        DrawTextWithShadow(title, new Vector2(centerX - titleSize.X / 2, centerY - 60), Color.Yellow);
        DrawTextWithShadow(subtitle, new Vector2(centerX - subtitleSize.X / 2, centerY), Color.White);
        DrawTextWithShadow(controls, new Vector2(centerX - controlsSize.X / 2, centerY + 40), Color.LightGray);
    }

    private void DrawPlaying()
    {
        _tileMap.Draw(_spriteBatch);
        _player.Draw(_spriteBatch);

        // HUD
        DrawTextWithShadow($"Score: {_score}", new Vector2(10, 10), Color.White);

        int remaining = 0;
        foreach (var bin in _trashBins)
        {
            if (!bin.IsSearched) remaining++;
        }
        DrawTextWithShadow($"Bins left: {remaining}/{_trashBins.Count}", new Vector2(10, 40), Color.Yellow);

        if (_messageTimer > 0)
        {
            float alpha = MathHelper.Clamp(_messageTimer / 0.5f, 0f, 1f);
            _spriteBatch.DrawString(
                _font,
                _message,
                new Vector2(10, _graphics.PreferredBackBufferHeight - 40),
                Color.White * alpha
            );
        }
    }

    private void DrawGameOver()
    {
        _tileMap.Draw(_spriteBatch);
        _player.Draw(_spriteBatch);

        float centerX = _graphics.PreferredBackBufferWidth / 2f;
        float centerY = _graphics.PreferredBackBufferHeight / 2f;

        string congrats = "YOU FOUND ALL THE TRASH!";
        string scoreText = $"Final Score: {_score}";
        string restart = "Press ENTER to play again";

        var congratsSize = _font.MeasureString(congrats);
        var scoreSize = _font.MeasureString(scoreText);
        var restartSize = _font.MeasureString(restart);

        DrawTextWithShadow(congrats, new Vector2(centerX - congratsSize.X / 2, centerY - 60), Color.Gold);
        DrawTextWithShadow(scoreText, new Vector2(centerX - scoreSize.X / 2, centerY), Color.White);
        DrawTextWithShadow(restart, new Vector2(centerX - restartSize.X / 2, centerY + 40), Color.LightGray);
    }

    /// <summary>
    /// Draw text with a dark shadow behind it for readability over the game world.
    /// This is a common trick — draw the same text twice, offset by 2 pixels,
    /// first in black (the shadow) then in the desired color on top.
    /// </summary>
    private void DrawTextWithShadow(string text, Vector2 position, Color color)
    {
        _spriteBatch.DrawString(_font, text, position + new Vector2(2, 2), Color.Black * 0.7f);
        _spriteBatch.DrawString(_font, text, position, color);
    }
}
