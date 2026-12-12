# Lotus Temple

**Space:** the Bahá'í House of Worship (Lotus Temple), New Delhi: the temple, its podium, pools and gardens, and the prayer hall.
**Authors:** Devendra Natekar, Andreea Gherman, Livia
**Unity version:** 6000.0.61f1 (Unity 6, URP, ProBuilder)
**Scene:** `Assets/Scenes/TempleScene.unity`. 1 Unity unit = 1 metre.
**Play it:** https://play.unity.com/en/games/975862f6-341c-44ae-ac91-b20ddf67f673/lotusweb

> The environment, the walking player, the settings and the tour map are built. The doors and the prayer book are being written by the group. Sections marked **TODO** are filled in as they are built.

## Locomotion

First-person walking: WASD to move and the mouse to look, using Unity's `CharacterController`. The temple is a large open space with stairs and a hall to explore at eye level, and walking is the way people already move in a browser. The player is pulled down a little every frame, so it follows the stairs down.
Walk speed and mouse sensitivity can be changed in the settings panel.

## Interaction

The verb is **open**. Look at a door or the prayer book within 3 metres: it glows and a hint appears ("E: open door"). Press **E** to open it, and **E** again or **Esc** to close it.
**TODO (group):** what the door and the prayer book do when opened.

## Interface

- **Crosshair** in the centre of the screen shows what you are aiming at. Its size and colour can be changed in the settings.
- **Hint line** at the bottom of the screen says what you can do with the object you look at ("E: open door").
- **"Press Q for settings, M for the map"** at the top-left. The settings panel has walk speed, mouse sensitivity, and crosshair size and colour, with a preview.
- **Tour map** (**M**): the 8 tour stops and a map with a "you are here" dot. Teleport to a stop, or follow arrows on the ground to it.
- **Information plaques** at 8 tour stops and a **tour map board** near the start say where you are.
**TODO (group):** the area name that appears when entering a hall.

## Controls

| Key | What it does |
|---|---|
| W A S D | Walk |
| Mouse | Look around (click the screen first if the mouse is free) |
| E | Open or close the object you look at |
| Esc | Close the last thing you opened |
| Q | Open or close the settings |
| M | Open or close the tour map |

## Use of generative AI

We used **Claude Code** (Anthropic's AI coding assistant, running Claude models), connected to the Unity Editor. It was used for:

- building and editing the scene through the editor: placing objects, materials, colliders, lighting and post-processing, the information boards;
- writing the scripts in `Assets/LotusTemple/Scripts` (`AmbienceMixer`, `WaterScroll`);
- generating the sound files and the textures that are not from Poly Haven, using Python scripts it wrote, and the picture on each information plaque (a screenshot of the scene).

The team chose what to build, gave the instructions, tested every change and decided what to keep.

## Credits (third-party assets)

| Asset | Source | Licence |
|---|---|---|
| Sky HDRI `Sky_Kloofendal_38d_4k.hdr` | Greg Zaal, [Poly Haven](https://polyhaven.com/a/kloofendal_38d_partly_cloudy_puresky) | CC0 |
| PBR textures: marble_01, red_sandstone_pavement, red_sandstone_wall, floor_tiles_02, grass_ground (`Assets/LotusTemple/Textures/PBR`) | [Poly Haven](https://polyhaven.com) | CC0 |
| Reference photos (editor only, not in the build): 4 Wikimedia Commons photos | see [Docs/Credits.md](Docs/Credits.md) | CC BY-SA 4.0 / CC BY 4.0 |

The structural prefabs (petals, podium, steps, walls, doors, benches, lamp posts) were modelled for this project.