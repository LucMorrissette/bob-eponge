using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace bob_eponge;

/// <summary>
/// Represents the player character with directional sprite animation.
/// 
/// KEY CONCEPT: Directional Sprite Sheets
/// Classic JRPGs use a single sprite sheet organized as a grid:
///   - Rows = directions (down, right, left, up)
///   - Columns = animation frames (stand, step1, stand, step2)
/// 
/// The source rectangle slides across the sheet to pick the right
/// frame for the current direction and animation state.
/// 
/// For left-facing, we reuse the right-facing row but flip it
/// horizontally with SpriteEffects — a common optimization.
/// </summary>
public enum Direction
{
    Down = 0,   // Row 0 in the sprite sheet
    Right = 1,  // Row 1
    Left = 2,   // Row 2 (flipped right)
    Up = 3      // Row 3
}

public class Player
{
    private Texture2D _texture;       // Standing front sprite
    private Texture2D _walkSheet;     // Directional walk sprite sheet
    private SoundEffect _footstepSound;

    // Animation state
    private int _frameWidth = 32;
    private int _frameHeight = 48;
    private int _totalFrames = 4;
    private int _currentFrame = 0;
    private float _frameTimer = 0f;
    private float _frameInterval = 0.15f;
    private bool _isMoving = false;

    // Direction the player is facing
    private Direction _facing = Direction.Down;

    public Vector2 Position;
    public float Speed = 150f;
    public float Scale = 2f;

    public Rectangle Bounds => new Rectangle(
        (int)Position.X,
        (int)Position.Y,
        (int)(_frameWidth * Scale),
        (int)(_frameHeight * Scale)
    );

    public Player(Texture2D texture, Texture2D walkSheet, SoundEffect footstepSound, Vector2 startPosition)
    {
        _texture = texture;
        _walkSheet = walkSheet;
        _footstepSound = footstepSound;
        Position = startPosition;
    }

    public void Update(GameTime gameTime, TileMap tileMap)
    {
        var keyboardState = Keyboard.GetState();

        var direction = Vector2.Zero;

        if (keyboardState.IsKeyDown(Keys.W) || keyboardState.IsKeyDown(Keys.Up))
        {
            direction.Y -= 1;
            _facing = Direction.Up;
        }
        if (keyboardState.IsKeyDown(Keys.S) || keyboardState.IsKeyDown(Keys.Down))
        {
            direction.Y += 1;
            _facing = Direction.Down;
        }
        if (keyboardState.IsKeyDown(Keys.A) || keyboardState.IsKeyDown(Keys.Left))
        {
            direction.X -= 1;
            _facing = Direction.Left;
        }
        if (keyboardState.IsKeyDown(Keys.D) || keyboardState.IsKeyDown(Keys.Right))
        {
            direction.X += 1;
            _facing = Direction.Right;
        }

        _isMoving = direction != Vector2.Zero;

        if (_isMoving)
            direction.Normalize();

        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        var movement = direction * Speed * deltaTime;

        // Animation update
        if (_isMoving)
        {
            _frameTimer += deltaTime;
            if (_frameTimer >= _frameInterval)
            {
                _frameTimer -= _frameInterval;
                _currentFrame = (_currentFrame + 1) % _totalFrames;

                if (_currentFrame == 1 || _currentFrame == 3)
                {
                    _footstepSound.Play(0.025f, 0f, 0f);
                }
            }
        }
        else
        {
            _currentFrame = 0;
            _frameTimer = 0f;
        }

        // Collision detection (X and Y separately for wall sliding)
        var newPosition = Position;
        newPosition.X += movement.X;
        var testBounds = new Rectangle(
            (int)newPosition.X, (int)newPosition.Y,
            (int)(_frameWidth * Scale), (int)(_frameHeight * Scale)
        );
        if (!tileMap.CollidesWithSolid(testBounds))
            Position.X = newPosition.X;

        newPosition = Position;
        newPosition.Y += movement.Y;
        testBounds = new Rectangle(
            (int)newPosition.X, (int)newPosition.Y,
            (int)(_frameWidth * Scale), (int)(_frameHeight * Scale)
        );
        if (!tileMap.CollidesWithSolid(testBounds))
            Position.Y = newPosition.Y;

        int mapPixelWidth = tileMap.MapWidth * TileMap.ScaledTileSize;
        int mapPixelHeight = tileMap.MapHeight * TileMap.ScaledTileSize;
        Position.X = MathHelper.Clamp(Position.X, 0, mapPixelWidth - _frameWidth * Scale);
        Position.Y = MathHelper.Clamp(Position.Y, 0, mapPixelHeight - _frameHeight * Scale);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        if (_isMoving)
        {
            // Determine which row in the sprite sheet based on direction
            // For left-facing, we use the right-facing row (1) and flip
            int sheetRow = _facing == Direction.Left ? 1 : (int)_facing;

            var sourceRect = new Rectangle(
                _currentFrame * _frameWidth,
                sheetRow * _frameHeight,
                _frameWidth,
                _frameHeight
            );

            // Flip horizontally when facing left
            var effect = _facing == Direction.Left
                ? SpriteEffects.FlipHorizontally
                : SpriteEffects.None;

            spriteBatch.Draw(
                _walkSheet,
                Position,
                sourceRect,
                Color.White,
                0f,
                Vector2.Zero,
                Scale,
                effect,
                0f
            );
        }
        else
        {
            // Standing still — use the first frame of the current direction
            int sheetRow = _facing == Direction.Left ? 1 : (int)_facing;

            var sourceRect = new Rectangle(
                0,  // First frame (standing)
                sheetRow * _frameHeight,
                _frameWidth,
                _frameHeight
            );

            var effect = _facing == Direction.Left
                ? SpriteEffects.FlipHorizontally
                : SpriteEffects.None;

            spriteBatch.Draw(
                _walkSheet,
                Position,
                sourceRect,
                Color.White,
                0f,
                Vector2.Zero,
                Scale,
                effect,
                0f
            );
        }
    }
}
