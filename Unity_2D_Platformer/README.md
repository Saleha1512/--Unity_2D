# 2D Platformer — Unity + C#

A beginner-friendly 2D platform game starter project. It demonstrates player movement, jumping, ground detection, coin collection, collision hazards, score UI, camera following and restarting after game over.

## Requirements
- Unity 2022.3 LTS or newer
- Visual Studio or Visual Studio Code with Unity/C# support

## Open the project
1. Extract this ZIP file.
2. Open Unity Hub.
3. Select **Add > Add project from disk** and choose the extracted `Unity_2D_Platformer` folder.
4. Open the project and create a scene named `Main`.
5. Save the scene in `Assets/Scenes/Main.unity`.

## Build the scene
Create these objects and components:

### Player
1. Create a 2D Sprite (Square), name it `Player`, position it at `(0, 1, 0)`.
2. Set its Tag to `Player` (create the tag if needed).
3. Add `Rigidbody2D` (Gravity Scale = 3) and `BoxCollider2D`.
4. Add `PlatformerPlayer`.
5. Create an empty child named `GroundCheck`, set its local position to `(0, -0.55, 0)`, and drag it into the script's **Ground Check** field.
6. Create a layer named `Ground`, assign every platform to it, and select only `Ground` in the player's Ground Layer field. This is important so the ground check does not detect the player itself.

### Platforms
1. Create several 2D Square sprites named `Platform`.
2. Scale the main floor to `(18, 1, 1)` and place it at `(0, -1, 0)`.
3. Add `BoxCollider2D` to every platform.
4. Add a few smaller platforms at different heights.
5. Put all platforms on the `Ground` layer if you created one.

### Coins and hazards
1. Create a 2D Circle sprite named `Coin`, scale it to `(0.45, 0.45, 1)`.
2. Add `CircleCollider2D`, enable **Is Trigger**, and add `Coin2D`.
3. Duplicate coins around the level.
4. Create a red Square sprite named `Hazard`, add `BoxCollider2D` and `Hazard2D`. Place it on the floor. Do not make its collider a trigger.

### Camera
1. Select Main Camera, set Projection to Orthographic and Size to 5.
2. Add `CameraFollow2D` and drag Player into its Target field.
3. Set Offset to `(0, 2, -10)`.

### UI and Game Manager
1. Create a Canvas (Screen Space - Overlay).
2. Add a UI Text named `ScoreText`, anchor it to the top-left, and set its text to `Coins: 0`.
3. Create an empty object named `GameManager`, add `GameManager2D`.
4. Drag `ScoreText` into the script's Score Text field.
5. Create a UI Panel named `GameOverPanel`, add a child UI Text that says `GAME OVER`, and a Button that says `Restart`.
6. Disable `GameOverPanel` in the Inspector.
7. Drag the panel into GameManager's Game Over Panel field.
8. Select the Restart button, find **Button > On Click()**, press `+`, drag GameManager into the object slot, and choose `GameManager2D > RestartGame()`.

## Controls
- Move: A/D or Left/Right arrow keys
- Jump: Space

## Build
1. Open **File > Build Settings** (or **Build Profiles** in newer Unity versions).
2. Add `Main` to the scene list.
3. Press Play to test. Build for your target platform when ready.

## GitHub
Commit the complete Unity project folder, not just the C# scripts. Exclude `Library`, `Temp`, `Obj`, and `Build` folders. See `.gitignore`.

## Resume note
Only list this project as completed after you have built the scene, tested the controls and gameplay, and can explain the scripts in an interview.
