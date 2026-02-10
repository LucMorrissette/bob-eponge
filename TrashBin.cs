using Microsoft.Xna.Framework;

namespace bob_eponge;

/// <summary>
/// Represents a searchable trash bin in the game world.
/// 
/// KEY CONCEPT: Game objects often have "state" that changes during gameplay.
/// A trash bin starts unsearched, and once the player interacts with it,
/// it becomes searched and awards points. This is the same pattern you'd
/// use for chests, doors, NPCs, or any interactive object.
/// </summary>
public class TrashBin
{
    // Grid position (which tile column/row this bin is at)
    public int GridX { get; }
    public int GridY { get; }

    // Has the player already searched this bin?
    public bool IsSearched { get; private set; }

    // How many points this bin is worth
    public int PointValue { get; }

    /// <summary>
    /// The bounding rectangle of this trash bin in pixel coordinates.
    /// Used to check if the player is close enough to interact.
    /// </summary>
    public Rectangle Bounds => new Rectangle(
        GridX * TileMap.ScaledTileSize,
        GridY * TileMap.ScaledTileSize,
        TileMap.ScaledTileSize,
        TileMap.ScaledTileSize
    );

    public TrashBin(int gridX, int gridY, int pointValue = 10)
    {
        GridX = gridX;
        GridY = gridY;
        PointValue = pointValue;
        IsSearched = false;
    }

    /// <summary>
    /// Check if the player is close enough to interact with this bin.
    /// We expand the bin's bounds by a margin to create an "interaction zone"
    /// so the player doesn't need pixel-perfect positioning.
    /// </summary>
    public bool IsPlayerNearby(Rectangle playerBounds)
    {
        // Create an expanded rectangle around the bin (16px margin on each side)
        var interactionZone = new Rectangle(
            Bounds.X - 16,
            Bounds.Y - 16,
            Bounds.Width + 32,
            Bounds.Height + 32
        );

        return interactionZone.Intersects(playerBounds);
    }

    /// <summary>
    /// Search this trash bin. Returns the points earned, or 0 if already searched.
    /// </summary>
    public int Search()
    {
        if (IsSearched)
            return 0;

        IsSearched = true;
        return PointValue;
    }
}
