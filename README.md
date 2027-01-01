# Lotus Temple: A Virtual Tour

- **Space:** the Bahá'í House of Worship (Lotus Temple), New Delhi. It covers the temple, its podium, pools and gardens, and the prayer hall.
- **Authors:** Devendra Natekar, Andreea Gherman, Livia Scoppola
- **Unity version:** 6000.0.61f1 (Unity 6, URP, ProBuilder)
- **Scene:** `Assets/Scenes/TempleScene.unity` (1 Unity unit = 1 metre)
- **Play it:** https://play.unity.com/en/games/975862f6-341c-44ae-ac91-b20ddf67f673/lotusweb

## Locomotion

First-person walking: WASD to move and the mouse to look, using Unity's `CharacterController`.
We chose it because the temple is a large open space with stairs and a hall that you explore at eye level, and walking is how people already move in a browser.
Gravity keeps the player on the stairs, and walk speed and mouse sensitivity can be changed in the settings.

## Interaction

The verb is **open**. Look at a door or the prayer book from within 3 metres: it glows and the hint line says "E: open the door". Press **E** to open it, and **E** or **Esc** to close it.
The nine hall doors swing open and shut. The prayer book opens a reading panel with two short prayers and pauses the player.

## Interface

- **Crosshair** in the centre of the screen shows what you are aiming at. Its size and colour can be changed in the settings.
- **Hint line** at the bottom of the screen says what you can do with the object you look at ("E: open the door").
- **"Click the screen to look around"** appears at the bottom when the mouse is free.
- **"Press Q for settings, M for the map"** at the top-left. The settings panel has walk speed, mouse sensitivity, and crosshair size and colour, with a preview.
- **Tour map** (**M**): the 8 tour stops and a map with a "you are here" dot. The selected stop turns red on the map. Teleport to a stop, or follow arrows on the ground to it.
- **Reading panel** for the prayer book (see Interaction).
- **Information plaques** at the 8 tour stops and a **tour map board** near the start tell you about the temple.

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
- writing the scripts in `Assets/Scripts` (`AmbienceMixer`, `WaterScroll`);
- generating the sound files and the textures that are not from Poly Haven, using Python scripts it wrote, and the picture on each information plaque (a screenshot of the scene).

The team chose what to build, gave the instructions, tested every change and decided what to keep.

## Credits (third-party assets)

| Asset | Source | Licence |
|---|---|---|
| Sky texture `Sky_GoldenHour.png`, a recoloured version of the HDRI *Kloofendal 38d Partly Cloudy (Pure Sky)* | Greg Zaal, [Poly Haven](https://polyhaven.com/a/kloofendal_38d_partly_cloudy_puresky) | CC0 |
| PBR textures (normal maps and colour-corrected `*_pt.png` copies of the diffuse maps): marble_01, red_sandstone_pavement, red_sandstone_wall, floor_tiles_02, grass_ground (`Assets/LotusTemple/Textures/PBR`) | [Poly Haven](https://polyhaven.com) | CC0 |
| Prayer texts in the reading panel: the Short Obligatory Prayer (Bahá'u'lláh) and a short prayer by 'Abdu'l-Bahá | *Bahá'í Prayers*, [Bahá'í Reference Library](https://reference.bahai.org/en/t/c/BP/bp-4.html) | Religious text, quoted with attribution; terms on [bahai.org](https://www.bahai.org) |
| Reference photos (editor only, not in the build): 2 Wikimedia Commons photos | see [Docs/Credits.md](Docs/Credits.md) | CC BY-SA 4.0 / CC BY 4.0 |
| Font Liberation Sans (the TextMesh Pro default font, used for the text in the game) | Red Hat, Inc., included with Unity's TextMesh Pro | SIL Open Font License 1.1 (`Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt`) |
| MCP for Unity (editor-only package that connects the AI assistant to the Unity Editor; not in the build) | [CoplayDev/unity-mcp](https://github.com/CoplayDev/unity-mcp) | MIT |

The structural prefabs (petals, podium, steps, walls, doors, benches, lamp posts) were modelled for this project.