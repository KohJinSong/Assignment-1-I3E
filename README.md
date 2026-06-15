# Assignment-1-I3E

## Game Description
This is a 3D puzzle and obstacle game made in Unity. The player must explore the area, collect 2 normal keys to unlock the first door, avoid the moving log hazard, collect a special key, and then unlock the inner door to continue.

## How to Run the Game
1. Open the project build folder.
2. Run the game executable file.
3. Wait for the game scene to load.
4. Use the keyboard to control the player and interact with objects.

## Controls
- W, A, S, D: Move player
- Mouse: Look around
- E: Interact with keys and doors

## Game Objective
The goal of the game is to progress through the environment by solving simple key-and-door puzzles while avoiding hazards.

### Puzzle Solution / Answer Key
1. Explore the map and find 2 normal keys.
2. Move near each key and press E to collect them.
3. Go to the first locked door.
4. After collecting 2 keys, press E to unlock and open the first door.
5. Continue exploring until you find the special key.
6. Press E to collect the special key.
7. Go to the inner door.
8. Press E to unlock and open the inner door.

## Hazard / Gameplay Notes
- The moving log acts as an obstacle.
- If the player touches the log, the player is teleported back to the spawn point as like they are killed.

## Platforms / Hardware / Settings
- Platform: Windows PC
- Engine: Unity
- Input: Keyboard and mouse
- Recommended settings:
  - 1920 x 1080 resolution
  - Windowed or fullscreen mode
- Minimum hardware:
  - Intel i5 or equivalent
  - 8 GB RAM
  - Basic graphics card that supports Unity 3D builds

## Known Limitations / Bugs
- The player teleport when touching the log might not teleport.
- Door interaction requires the player to full contact.
- Door animation error.
- The game currently has simple puzzle progression and limited UI feedback.

## References and Credits
- Unity Engine
- TextMeshPro for UI text
- https://assetstore.unity.com/packages/vfx/particles/fire-explosions/free-fire-vfx-266227 - flames in it but not used
- https://assetstore.unity.com/packages/3d/props/exterior/awesome-free-scans-wood-logs-216756 - Log
- https://assetstore.unity.com/packages/3d/props/rust-key-167590 - Rust Key
- https://assetstore.unity.com/packages/3d/vegetation/trees/conifers-botd-142076 - Plants
- https://assetstore.unity.com/packages/2d/textures-materials/floors/outdoor-ground-textures-12555 - Ground texture

## Developer Notes
This project uses Unity systems such as:
- Trigger and collision detection
- Animator for door opening and closing
- TextMeshPro UI for score display
- Transform movement for the moving log hazard
