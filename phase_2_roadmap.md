# Phase 2: A Living World - Sasquatch Trash Quest

Welcome to Phase 2 of your MonoGame journey! We've built a complete, single-screen game. Now, we'll expand it into a larger, more dynamic world. This phase focuses on three key features: a scrolling camera, a larger map, and simple Non-Player Characters (NPCs).

### Key Concepts Covered in Phase 2:

*   **2D Camera:** Using a transformation matrix to create a scrolling view that follows the player.
*   **Virtual Resolution:** Decoupling the game's resolution from the window size for consistent scaling.
*   **Map Expansion:** Designing and implementing a world that is larger than a single screen.
*   **NPCs:** Creating simple characters with basic behaviors and interaction.
*   **Dialogue System:** A simple system for displaying text when interacting with NPCs.
*   **Refactoring:** Improving existing code (like the `Player` class) to handle new systems.

---

## Part 1: The Camera - Seeing a Bigger World

**Goal:** Implement a 2D camera that follows the player, allowing the world to be larger than the screen.

### Topics to Learn:

1.  **Transformation Matrix:**
    *   The core of a 2D camera is a `Matrix`. This matrix tells the `SpriteBatch` how to translate (move), rotate, and scale the entire world before drawing it. To make the camera follow the player, we'll translate the world in the *opposite* direction of the player's movement.
    *   **Concept Diagram:**
        ```mermaid
        graph TD
            A[Player moves right] --> B[Camera's target position moves right];
            B --> C[Calculate a translation matrix that moves the world left];
            C --> D[Pass this matrix to SpriteBatch.Begin()];
        ```

2.  **Camera Class:**
    *   We'll create a `Camera2D` class to encapsulate the logic for managing the matrix, following a target (`Vector2`), and handling screen shake or other effects later.

3.  **Applying the Camera:**
    *   The magic happens in `SpriteBatch.Begin(transformMatrix: _camera.GetViewMatrix())`. By passing our camera's matrix here, every subsequent `Draw` call within that `Begin`/`End` block will be transformed, effectively moving the world under the "camera."

### Action Items:

*   [ ] Create a `Camera2D` class.
*   [ ] The camera should have a `Position` and a `GetViewMatrix()` method.
*   [ ] In `Game1.cs`, create an instance of the `Camera2D`.
*   [ ] In `Game1.Update`, tell the camera to follow the player's position.
*   [ ] In `Game1.Draw`, pass the camera's matrix to `SpriteBatch.Begin`.
*   [ ] **Important:** The UI/HUD should *not* move with the camera. We'll achieve this by having two `SpriteBatch` blocks: one for the world (with the camera matrix) and one for the UI (with no matrix).

---

## Part 2: An Expanded World

**Goal:** Create a larger neighborhood map that takes advantage of the new camera.

### Topics to Learn:

1.  **Map Design:**
    *   Think about how to expand the neighborhood. We can add more streets, different types of houses, a park, or other interesting areas.

2.  **Culling (Optimization):**
    *   With a larger map, it's inefficient to draw every single tile every frame, especially if most are off-screen. Culling is the process of only drawing what's currently visible to the camera.
    *   We'll update `TileMap.Draw` to calculate which tiles are within the camera's view and only loop through those, instead of the entire map.

### Action Items:

*   [ ] In `Game1.cs`, expand the `mapData` array to be much larger (e.g., 40x30 tiles).
*   [ ] Design a new, larger neighborhood layout with more streets and houses.
*   [ ] Update `TileMap.Draw` to only draw tiles that are visible within the camera's viewport.
*   [ ] Adjust the window size if desired, or let the camera handle the view into the larger world.

---

## Part 3: A Living World - NPCs

**Goal:** Add simple characters to the neighborhood that the player can interact with.

### Topics to Learn:

1.  **NPC Class:**
    *   Similar to the `Player` and `TrashBin` classes, we'll create an `NPC` class to hold its texture, position, and dialogue.

2.  **Simple AI/Behavior:**
    *   For this phase, our NPCs will be static (they won't walk around). Their "behavior" will simply be to display a message when the player interacts with them.

3.  **Dialogue System:**
    *   We'll implement a simple dialogue system. When the player interacts with an NPC, we'll display their message in a box at the bottom of the screen, similar to the feedback messages we already have.
    *   This will involve managing a new game state, `GameState.Dialogue`, to pause player movement while text is on screen.

### Action Items:

*   [ ] Create an `NPC` class.
*   [ ] Generate a new sprite for a simple character (e.g., a friendly neighbor, another animal).
*   [ ] Add the NPC sprite to the content pipeline.
*   [ ] In `Game1.cs`, create a list of `NPC` objects and place them on the map.
*   [ ] Update the `Update` loop to check for interaction with NPCs (similar to trash bins).
*   [ ] Add a `GameState.Dialogue` state. When interaction occurs, switch to this state.
*   [ ] In the `Draw` loop, if the state is `Dialogue`, draw a text box with the NPC's message.
*   [ ] Allow the player to press a key to dismiss the dialogue and return to the `Playing` state.
*   **Concept Diagram:**
    ```mermaid
    stateDiagram-v2
        Playing --> Dialogue: Interact with NPC
        Dialogue --> Playing: Press key to dismiss
    ```

This roadmap for Phase 2 will add significant depth to your game. By the end, you'll have a solid framework for creating expansive, interactive 2D worlds. Good luck!
