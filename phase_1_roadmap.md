# Phase 1: MonoGame Basics - Sasquatch Trash Quest

Welcome to your game development journey with MonoGame! This roadmap documents Phase 1 of building a 2D top-down game where you control a Sasquatch searching through a neighborhood's trash bins.

Your background in SaaS development was a great starting point. Many concepts like managing state, handling events (input), and structuring code carried over directly. The main new concept was the "game loop" — the core `Update`/`Draw` cycle that drives everything.

### Key Concepts Covered in Phase 1:

*   **Game Loop:** The core `Update`/`Draw` cycle that runs every frame.
*   **Input Handling:** Reading keyboard state, detecting "just pressed" vs "held" keys.
*   **2D Movement:** Using `Vector2` for position, frame-rate independent movement with `deltaTime`.
*   **Content Pipeline:** Loading textures, fonts, and sounds via MonoGame's `.mgcb` pipeline.
*   **Tilemap System:** Building a custom tile-based world from a 2D array of tile IDs.
*   **Collision Detection:** Rectangle-based collision with separate X/Y axis checks for wall sliding.
*   **Sprite Sheet Animation:** Cycling through frames of a sprite sheet to animate walking.
*   **Directional Sprites:** 4-direction sprite sheet (down/right/left/up) with horizontal flip optimization.
*   **Sound Effects:** Programmatically generated WAV files, played in sync with animation.
*   **Game State Machine:** Title screen → Playing → Game Over transitions using an enum.
*   **HUD/UI:** Drawing text with `SpriteFont`, shadow effects for readability, fade-out messages.

### The Game Concept

*   **Title:** Sasquatch Trash Quest
*   **Genre:** 2D Top-Down Exploration/Collection
*   **Player:** A Sasquatch (Bigfoot) — 32×48 pixel SNES-style sprite.
*   **Goal:** Search trash bins in a neighborhood of four houses to collect garbage and earn points.
*   **Controls:** WASD/Arrows to move, Space to search bins, Enter for menus, Escape to quit.

---

## Part 1: Player Movement ✅

**Goal:** Get the player sprite moving on screen with keyboard input.

### What We Learned:

1.  **The Game Loop (`Update` and `Draw`):**
    *   `Update()` runs every frame to process input and update game state.
    *   `Draw()` runs every frame to render everything to the screen.
    *   ```mermaid
        graph TD
            A[Start] --> B{Game Loop};
            B --> C[Process Input];
            C --> D[Update Game State];
            D --> E[Draw Graphics];
            E --> B;
        ```

2.  **Input Handling:**
    *   `Keyboard.GetState()` returns which keys are currently pressed.
    *   Build a direction `Vector2` from WASD/Arrow keys.

3.  **Frame-Rate Independent Movement:**
    *   Multiply movement by `gameTime.ElapsedGameTime.TotalSeconds` so the character moves at the same real-world speed regardless of FPS.

4.  **Diagonal Normalization:**
    *   Without `Vector2.Normalize()`, diagonal movement would be ~1.41x faster (Pythagorean theorem).

5.  **Separation of Concerns:**
    *   Created a dedicated `Player` class to own texture, position, speed, and drawing logic — keeping `Game1` clean.

### Files Created/Modified:

*   [x] [`Player.cs`](Player.cs) — Player class with movement, collision, and animation.
*   [x] [`Game1.cs`](Game1.cs) — Main game class, delegates to Player.
*   [x] [`Content/player.png`](Content/player.png) — 32×48 SNES-style Sasquatch sprite (generated programmatically with Python).

---

## Part 2: Building the World ✅

**Goal:** Create a tile-based neighborhood for the Sasquatch to explore.

### What We Learned:

1.  **Tilemaps:**
    *   The game world is a 2D array of tile IDs (e.g., `GRASS=0`, `WALL=2`, `TRASHBIN=4`).
    *   Each cell maps to a 16×16 pixel texture, scaled 4x to 64×64 on screen.
    *   This is how most 2D games (Stardew Valley, Zelda, Pokemon) build their worlds.

2.  **Custom TileMap Class (instead of Tiled/MonoGame.Extended):**
    *   We built our own lightweight `TileMap` class to learn the fundamentals without external dependencies.
    *   The map is defined as a `int[,]` array directly in code, using letter aliases (`G`, `P`, `W`, `R`, `T`, `D`) for readability.

3.  **Collision Detection:**
    *   Tiles are marked as "solid" (walls, roofs, doors) in `IsSolid()`.
    *   `CollidesWithSolid()` converts pixel coordinates → grid coordinates and checks overlapping tiles.
    *   X and Y axes are checked separately so the player can **slide along walls** instead of getting stuck.

4.  **Programmatic Asset Generation:**
    *   All tile sprites were generated with pure Python using `struct` and `zlib` to write raw PNG files — no image editor needed.

### Files Created/Modified:

*   [x] [`TileMap.cs`](TileMap.cs) — Tile-based world system with rendering and collision.
*   [x] [`Content/tile_grass.png`](Content/tile_grass.png), [`tile_path.png`](Content/tile_path.png), [`tile_wall.png`](Content/tile_wall.png), [`tile_roof.png`](Content/tile_roof.png), [`tile_trashbin.png`](Content/tile_trashbin.png), [`tile_door.png`](Content/tile_door.png) — 16×16 tile sprites.
*   [x] [`Content/Content.mgcb`](Content/Content.mgcb) — Content pipeline configuration with all assets registered.

---

## Part 3: Gameplay - Searching for Trash ✅

**Goal:** Implement the core gameplay loop of finding and collecting trash.

### What We Learned:

1.  **Interactive Game Objects:**
    *   `TrashBin` class tracks state (`IsSearched`, `PointValue`) and provides an `IsPlayerNearby()` method with an expanded interaction zone.
    *   Bin positions are auto-detected from the map data via `TileMap.FindTrashBins()` — no hardcoding.

2.  **"Just Pressed" Input Detection:**
    *   Compare current vs previous `KeyboardState` to detect the *moment* a key is pressed, not every frame it's held.
    *   Without this, pressing spacebar once would trigger the action 60+ times.

3.  **HUD (Heads-Up Display):**
    *   Score counter and bins-remaining counter drawn with `SpriteFont`.
    *   Feedback messages with fade-out effect using alpha blending (`Color.White * alpha`).
    *   Text shadow trick: draw the same text twice — black offset underneath, colored on top.

4.  **SpriteFont:**
    *   An XML file (`GameFont.spritefont`) tells the content pipeline to bake a system font (Arial Bold 24pt) into a drawable texture.

### Files Created/Modified:

*   [x] [`TrashBin.cs`](TrashBin.cs) — Interactive trash bin with state management and proximity detection.
*   [x] [`Content/GameFont.spritefont`](Content/GameFont.spritefont) — Font definition for the HUD.

---

## Part 4: Polish ✅

**Goal:** Add sound, animation, directional sprites, and game state management.

### What We Learned:

1.  **Sound Effects:**
    *   Pickup chime: two-tone sine wave (C5→E5, 0.3s) generated with Python.
    *   Footstep shuffle: low-pass filtered noise with quick attack/decay envelope (0.2s).
    *   `SoundEffect.Play(volume, pitch, pan)` for playback with volume control.
    *   Footsteps synced to animation frames (play on "step" frames 1 and 3).

2.  **Sprite Sheet Animation:**
    *   Walk cycle: 4 frames packed side-by-side in a single image.
    *   `sourceRectangle` slides across the sheet to select the current frame.
    *   Frame timer accumulates `deltaTime` and advances frames every 0.15 seconds.
    *   Animation only plays while moving; resets to frame 0 when standing still.

3.  **Directional Sprites (4-Direction):**
    *   Sprite sheet organized as 4 rows × 4 columns (128×192 pixels):
        - Row 0: Front (walking down)
        - Row 1: Right (side profile)
        - Row 2: Left (same art as right, flipped with `SpriteEffects.FlipHorizontally`)
        - Row 3: Back (walking up)
    *   `Direction` enum maps to sprite sheet rows.
    *   Horizontal flip optimization saves sprite sheet space — a classic JRPG technique.

4.  **Game State Machine:**
    *   `GameState` enum: `Title`, `Playing`, `GameOver`.
    *   `switch` statement in both `Update()` and `Draw()` routes to different logic per state.
    *   Title screen with centered text, gameplay with HUD, game over with final score.
    *   Restart support: resets score, re-creates trash bins, repositions player.
    *   ```mermaid
        stateDiagram-v2
            [*] --> Title
            Title --> Playing: Press ENTER
            Playing --> GameOver: All bins searched
            GameOver --> Playing: Press ENTER
        ```

### Files Created/Modified:

*   [x] [`Content/pickup.wav`](Content/pickup.wav) — Pickup chime sound effect.
*   [x] [`Content/footstep.wav`](Content/footstep.wav) — Walking shuffle sound effect.
*   [x] [`Content/player_walk.png`](Content/player_walk.png) — 128×192 directional walk sprite sheet (4 dirs × 4 frames).

---

## Project File Summary

| File | Purpose |
|------|---------|
| [`Game1.cs`](Game1.cs) | Main game class: game loop, state machine, map data, HUD rendering |
| [`Player.cs`](Player.cs) | Player character: movement, directional animation, collision, sound |
| [`TileMap.cs`](TileMap.cs) | Tile-based world: rendering, collision checks, trash bin detection |
| [`TrashBin.cs`](TrashBin.cs) | Interactive game object: state tracking, proximity detection |
| [`Content/Content.mgcb`](Content/Content.mgcb) | Content pipeline: registers all assets for processing |
| [`Content/player.png`](Content/player.png) | 32×48 Sasquatch standing sprite |
| [`Content/player_walk.png`](Content/player_walk.png) | 128×192 directional walk sprite sheet |
| [`Content/tile_*.png`](Content/) | 16×16 tile sprites (grass, path, wall, roof, trashbin, door) |
| [`Content/GameFont.spritefont`](Content/GameFont.spritefont) | Arial Bold 24pt font for HUD text |
| [`Content/pickup.wav`](Content/pickup.wav) | Trash collection chime |
| [`Content/footstep.wav`](Content/footstep.wav) | Walking shuffle sound |

---

## What's Next: Phase 2 Ideas

*   **Camera System:** Scrolling camera that follows the player through a larger world.
*   **Larger Map:** Expand beyond a single screen with more houses and areas.
*   **NPC Characters:** Add neighborhood residents that react to the Sasquatch.
*   **Inventory System:** Collect different types of trash with varying point values.
*   **Day/Night Cycle:** Sasquatch should be sneaking around at night!
*   **Isometric View:** Upgrade from top-down to isometric perspective (Stardew Valley style).
