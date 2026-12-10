# Maze Game: Member 1 (gameplay and UI)

## What's here

| File | What it does |
|---|---|
| `Assets/Scripts/GameManager.cs` | Game flow: start menu → playing → win/lose. 60 s countdown, score, level, best score, R to restart. |
| `Assets/Scripts/PlayerController.cs` | Arrow-key movement with a Rigidbody (walls block it). The character turns to face where it moves. |
| `Assets/Scripts/GoalTrigger.cs` | Put on the target. Touching it wins the game. |
| `Assets/Scripts/UIManager.cs` | Switches between start menu, HUD (timer, score, level) and win/lose screen. |
| `Assets/Scripts/GameInput.cs` | Keyboard input that works with both the new Input System and the old Input Manager. |
| `Assets/Scripts/Editor/MazeGameSetup.cs` | Adds a **Maze Game** menu that builds the UI and a test maze for you. |

## Setup (about 10 minutes)

1. **Unity Hub → New project → Universal 3D** (Unity 6 recommended). Name it after your game.
2. Copy this `Assets/Scripts` folder into the project's `Assets` folder.
3. Copy `.gitignore` into the project's root folder (next to `Assets`), then make the team repo.
4. In Unity, open your scene and save it (Ctrl+S).
5. Menu **Maze Game → 1. Build Game UI**. If Unity asks to import **TMP Essentials**, click Import. If the text is invisible afterwards, delete `GameUI` and run the menu again.
6. Menu **Maze Game → 2. Build Test Maze (placeholder)**.
7. Menu **Maze Game → 3. Add Current Scene To Build Settings** (Restart needs this).
8. Press **Play**. Enter starts, the arrow keys move, and the red ball wins. Let the timer run out to see the lose screen. R restarts.

Rename the title: **GameUI → StartPanel → Title**.

## Tuning (Inspector)

- **GameManager**: `Time Limit` (60), `Points Per Second Left` (10), `Level Number`.
- **PlayerController**: `Move Speed`, `Turn Speed`, `Camera Relative`.
  - Camera Relative on: Up moves away from the camera. This feels right once Member 3's orbit camera is in.
  - Camera Relative off: Up always moves north.

## Scoring

- **Win**: score = whole seconds left × 10 + any pickup points.
- **Lose**: score = pickup points only.
- **Best score**: saved per scene and shown on the end screen.

## For the team (integration contract)

**Member 2: character and maze**
- The character prefab's **root** object needs:
  - tag `Player`
  - a `Rigidbody`
  - one `CapsuleCollider`
  - `PlayerController`
- Remove the colliders from the child primitive parts so they don't snag on walls.
- The target object needs a collider with **Is Trigger** ticked, plus `GoalTrigger`.
- Walls just need normal colliders. Cubes have them by default.

**Member 3: camera, moving objects, pickups**
- Only animate or move things while `GameManager.Instance.IsPlaying` is true. Time is also frozen (`Time.timeScale = 0`) outside of play.
- Pickup: `GameManager.Instance.AddScore(50);` and/or `GameManager.Instance.AddTime(5f);`
- Hazard: `GameManager.Instance.Lose();`
- Your camera must be tagged `MainCamera`. PlayerController uses it for camera-relative movement.
- The test maze only moves the scene's Main Camera overhead. Your camera script replaces that.

**Merging:** Members 2 and 3 send **prefabs**. Only Member 1 edits the main scene. When the real maze and character arrive, delete the `TestMaze (placeholder)` object and the `Assets/TestMaterials` folder.

## Report material (your section)

- **Game strategy (section 1):** objective, arrow-key movement, collider walls, trigger-based win, 60 s timer with time-based score, lose on timeout, R restart.
- **Screenshots to take:** start menu, HUD during play (timer turns red under 10 s), win screen, time's-up screen.
