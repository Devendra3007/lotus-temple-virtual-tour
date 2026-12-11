# Lotus Temple

**Space:** the Bahá'í House of Worship (Lotus Temple), New Delhi: the temple, its podium, pools and gardens, and the prayer hall.
**Authors:** Devendra Natekar, Andreea Gherman, [third member's name]
**Unity version:** 6000.0.61f1 (Unity 6, URP, ProBuilder)
**Scene:** `Assets/Scenes/TempleScene.unity`. 1 Unity unit = 1 metre.

> The environment is built. Locomotion, interaction and interface are being written by the group. Sections marked **TODO** are filled in as they are built.

## Locomotion

**TODO (group):** the chosen technique and why, in 2-3 lines.
Today the scene has a placeholder player rig from the XR Interaction Toolkit samples, which the group is replacing with a WASD and mouse player.

## Interaction

**TODO (group):** the chosen verb and how it is performed, in 2-3 lines.

## Interface

**TODO (group):** the interface elements and what information each gives (where am I, what can I do).
Today the scene has static information boards at 8 tour stops and a tour map board near the start.

## Controls

**TODO (group):** WASD to move, mouse to look, and the interaction keys, once they are built.

## Use of generative AI

We used **Claude Code** (Anthropic's AI coding assistant, running Claude models), connected to the Unity Editor. It was used for:

- building and editing the scene through the editor: placing objects, materials, colliders, lighting and post-processing, the information boards;
- writing the scripts in `Assets/LotusTemple/Scripts` (`AmbienceMixer`, `WaterScroll`), and early prototype scripts that were later removed from this branch;
- writing the guides in `Docs/` and this README, and checking facts shown to visitors against web sources.

The team chose what to build, gave the instructions, tested every change and decided what to keep.

## Credits (third-party assets)

| Asset | Source | Licence |
|---|---|---|
| Sky HDRI `Sky_Kloofendal_38d_4k.hdr` | Greg Zaal, [Poly Haven](https://polyhaven.com/a/kloofendal_38d_partly_cloudy_puresky) | CC0 |
| PBR textures: marble_01, red_sandstone_pavement, red_sandstone_wall, floor_tiles_02, grass_ground (`Assets/LotusTemple/Textures/PBR`) | [Poly Haven](https://polyhaven.com) | CC0 |
| Reference photos (editor only, not in the build): 4 Wikimedia Commons photos | see [Docs/Credits.md](Docs/Credits.md) | CC BY-SA 4.0 / CC BY 4.0 |
| XR Interaction Toolkit starter rig (`Assets/Samples`) | Unity Technologies, package samples | Unity package licence |

The structural prefabs (petals, podium, steps, walls, doors, benches, lamp posts) were modelled for this project. The sound files and the remaining textures were generated for this project.
