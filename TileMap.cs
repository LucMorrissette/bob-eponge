using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace bob_eponge;

/// <summary>
/// A simple tile-based map system.
/// 
/// KEY CONCEPT: A tilemap represents the game world as a 2D grid.
/// Each cell in the grid holds a tile ID that maps to a texture.
/// This is how most 2D games (Stardew Valley, Zelda, Pokemon) build their worlds.
/// 
/// Instead of placing thousands of individual objects, you paint the world
/// with a small set of reusable tiles — just like laying real tiles on a floor.
/// </summary>
public class TileMap
{
    // The tile IDs used in our map data
    public const int GRASS = 0;
    public const int PATH = 1;
    public const int WALL = 2;
    public const int ROOF = 3;
    public const int TRASHBIN = 4;
    public const int DOOR = 5;

    // Each tile is 16x16 pixels in the source art
    public const int TileSize = 16;

    // We scale tiles up (same as the player) so they're visible
    public const float Scale = 4f;

    // The actual rendered size of each tile on screen
    public static int ScaledTileSize => (int)(TileSize * Scale);

    // The textures for each tile type, indexed by tile ID
    private Texture2D[] _tileTextures;

    // The 2D grid of tile IDs that defines our world
    // This is the "map data" — think of it like a spreadsheet where
    // each cell number tells us which tile to draw there.
    private int[,] _mapData;

    public int MapWidth => _mapData.GetLength(1);   // columns
    public int MapHeight => _mapData.GetLength(0);   // rows

    public TileMap(int[,] mapData)
    {
        _mapData = mapData;
    }

    /// <summary>
    /// Load all tile textures from the content pipeline.
    /// </summary>
    public void LoadContent(ContentManager content)
    {
        _tileTextures = new Texture2D[6];
        _tileTextures[GRASS] = content.Load<Texture2D>("tile_grass");
        _tileTextures[PATH] = content.Load<Texture2D>("tile_path");
        _tileTextures[WALL] = content.Load<Texture2D>("tile_wall");
        _tileTextures[ROOF] = content.Load<Texture2D>("tile_roof");
        _tileTextures[TRASHBIN] = content.Load<Texture2D>("tile_trashbin");
        _tileTextures[DOOR] = content.Load<Texture2D>("tile_door");
    }

    /// <summary>
    /// Check if a tile at the given grid position is solid (blocks movement).
    /// Walls, roofs, and doors are solid — the raccoon can't walk through houses!
    /// </summary>
    public bool IsSolid(int gridX, int gridY)
    {
        // Out of bounds = solid (prevents walking off the map)
        if (gridX < 0 || gridX >= MapWidth || gridY < 0 || gridY >= MapHeight)
            return true;

        int tile = _mapData[gridY, gridX];
        return tile == WALL || tile == ROOF || tile == DOOR;
    }

    /// <summary>
    /// Check if a rectangle (in pixel coordinates) collides with any solid tile.
    /// We check all four corners of the rectangle against the tile grid.
    /// </summary>
    public bool CollidesWithSolid(Rectangle rect)
    {
        // Convert pixel coordinates to grid coordinates
        int leftTile = rect.Left / ScaledTileSize;
        int rightTile = (rect.Right - 1) / ScaledTileSize;
        int topTile = rect.Top / ScaledTileSize;
        int bottomTile = (rect.Bottom - 1) / ScaledTileSize;

        // Check every tile the rectangle overlaps
        for (int y = topTile; y <= bottomTile; y++)
        {
            for (int x = leftTile; x <= rightTile; x++)
            {
                if (IsSolid(x, y))
                    return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Get the tile ID at a specific grid position.
    /// Returns -1 if out of bounds.
    /// </summary>
    public int GetTileAt(int gridX, int gridY)
    {
        if (gridX < 0 || gridX >= MapWidth || gridY < 0 || gridY >= MapHeight)
            return -1;
        return _mapData[gridY, gridX];
    }

    /// <summary>
    /// Scan the map data and return a list of TrashBin objects for every
    /// TRASHBIN tile found. This way we don't hardcode bin positions —
    /// they're automatically derived from the map layout.
    /// </summary>
    public List<TrashBin> FindTrashBins()
    {
        var bins = new List<TrashBin>();
        for (int y = 0; y < MapHeight; y++)
        {
            for (int x = 0; x < MapWidth; x++)
            {
                if (_mapData[y, x] == TRASHBIN)
                {
                    bins.Add(new TrashBin(x, y));
                }
            }
        }
        return bins;
    }

    /// <summary>
    /// Draw all visible tiles.
    /// Each tile is drawn at its grid position, scaled up.
    /// </summary>
    public void Draw(SpriteBatch spriteBatch)
    {
        for (int y = 0; y < MapHeight; y++)
        {
            for (int x = 0; x < MapWidth; x++)
            {
                int tileId = _mapData[y, x];
                var texture = _tileTextures[tileId];
                var position = new Vector2(x * ScaledTileSize, y * ScaledTileSize);

                spriteBatch.Draw(
                    texture,
                    position,
                    null,
                    Color.White,
                    0f,
                    Vector2.Zero,
                    Scale,
                    SpriteEffects.None,
                    0f
                );
            }
        }
    }
}
