# Pebble's Maze

A 3D tilt-maze game made in Unity 6 for CSCE 552 (Fall 2026).
**Team:** Solo Rolo — Luke Williams

Pebble the hamster has rolled far from home in her hamster ball. Tilt the maze to roll her past holes, bumpers, and moving walls, collect sunflower seeds, and reach her nest before time runs out.

## How to Play

| Input | Action |
|---|---|
| W / S or Up / Down | Tilt the board forward / back |
| A / D or Left / Right | Tilt the board left / right |
| Esc | Pause (Resume, Main Menu, Quit) |

- You have **3 lives**. Falling into a hole or off the board costs a life and returns you to the last checkpoint flag.
- Collect **seeds** for 100 points each.
- Reach the **nest** before the timer runs out.
- Earn up to **3 stars** per level: finish, collect every seed, and beat the target time.
- Finish Level 1 and Level 2 to win.

## Running the Game

Unzip the build folder and run `PebblesMaze.exe` (Windows 10+). Keep the `.exe`, the `_Data` folder, and `UnityPlayer.dll` together.

## Asset Credits

| Asset | Source | License |
|---|---|---|
| Pebble model, textures, and animations | Created by Luke Williams using Blockbench | Original work |
| Menu and level music | Composed by Luke Williams in [BeepBox](https://www.beepbox.co) | Original work |
| Sound effects (wall hit, seed, checkpoint, and others) | Created by Luke Williams in Bfxr | Original work |
| Bumper sound: "Boing Spring Mouth harp 04-20-13 4" | [freesound_community](https://pixabay.com/users/freesound_community-46691455/) via [Pixabay](https://pixabay.com/sound-effects/film-special-effects-boing-spring-mouth-harp-04-20-13-4-103346/) | Pixabay Content License |
| Star image (Results screen) | Created by Luke Williams using msPaint | Original work |
| UI font (LiberationSans) | Included with Unity TextMeshPro | SIL Open Font License |

## AI Assistance Disclosure

Claude (Anthropic) assisted with this project. It helped refine the game concept, draft the design document and progress reports, suggest script structures (outlines that I completed), and debug errors. Scripts written fully or mostly by Claude: MusicManager and the bumper push logic. All other scripts, the Pebble model and animations, level design, music, and sound effects were created by me.
