# ProBuilder guide

ProBuilder is a modelling tool inside Unity (version 6.0.7 in this project). Read the first two sections, then your own.

## 1. Unity basics

| Action | How |
|---|---|
| Look around | Hold right mouse button, move the mouse |
| Fly | Hold right mouse button + `W A S D` |
| Focus on the selected object | `F` |
| Move / Rotate / Scale | `W` / `E` / `R` |
| Duplicate | `Ctrl+D` |
| Undo | `Ctrl+Z` |
| Snap a corner onto another corner | Hold `V` while moving |

The **Hierarchy** lists objects in the scene, the **Project** window lists files, and the **Inspector** shows settings for what you selected.

## 2. ProBuilder basics

**Make a shape:** `Tools > ProBuilder > Editors > New Shape`, pick a shape, then click and drag in the Scene view. Set exact sizes in the shape settings panel.

**Edit a shape:** select it, then choose the **ProBuilder** tool context at the top of the Tools overlay in the Scene view. Now you can edit parts of it:

- **Vertex** (corner points), **Edge** (lines), **Face** (surfaces). Press `G` to switch between them.
- Press `Esc` to go back to selecting whole objects.
- Right-click the object to see the actions for your selection.

| Action | Shortcut or menu |
|---|---|
| Extrude (pull out new geometry) | `Ctrl+E`, or hold `Shift` while moving a face |
| Add a line of edges around a shape | `Alt+U` (Insert Edge Loop) |
| Merge selected vertices into one point | `Alt+C` (Collapse) |
| Join vertices that are very close | `Alt+V` (Weld) |
| Turn a face inside out | `Alt+N` (Flip Face Normals) |
| Set the pivot to the selection | `Ctrl+J` |
| Mirror an object | `Tools > ProBuilder > Object > Mirror Objects` |
| Combine objects | `Tools > ProBuilder > Object > Merge Objects` |

**Colour:** right-click in your `Materials` folder, **Create > Material**, set **Base Map** colour, then drag it onto an object or a selected face.

### The ring trick (used by everyone)

Anything that repeats nine times around the temple:

1. Create an empty object (`GameObject > Create Empty`) at `(0, 0, 0)` and name it, for example `Pool_01`.
2. Put your model **inside** it, and move the model out along `+Z` to its distance from the centre.
3. Make the empty object a prefab.
4. Duplicate it 8 times and set the **Y rotation** of the copies to 40, 80, 120, 160, 200, 240, 280, 320.

Edit the prefab once and all nine update.

**Offset rings:** pools, outer petals and inner petals sit between the entrances. If you built one at the centre and moved it out along `+Z`, use Y rotations 20, 60, 100, 140, 180, 220, 260, 300, 340.

**Traced from the photo?** It is already in the right place, so don't move it. Drag it onto the empty object, then give the 8 copies Y rotations 40, 80 ... 320.

### Modelling over the photos

The **ReferenceImages** object in `BasicScene` holds the two outside photos. First click the hand icon beside it in the Hierarchy, so you can't select it by accident.

**Tracing a shape on the ground** (podium, pools, paths):

1. Click the green `Y` on the gizmo in the corner of the Scene view to look straight down. Click the cube in the middle of the gizmo until the label says **Iso**, which removes perspective.
2. Choose `Tools > ProBuilder > Editors > New PolyShape`.
3. Click around the outline in the photo, one point at each corner. Use more points on curves.
4. Click the first point again to close the outline, then set the height.
5. Press `Esc` to leave the tool, then set the object's **Position Y** to where it belongs (usually `0`).

**Matching a shape from the front** (petals):

1. Click the blue `Z` on the gizmo, and make sure the label says **Iso**.
2. Your model hides the photo behind it. Switch the Scene view draw mode to **Wireframe** to see through it.
3. Place the full ring of nine first, then compare it with the photo. Edit the prefab and all nine change together.

The inside photos can't be traced. Keep them open beside Unity and copy by eye.

## 3. Grounds (Teammate 2)

**Status:** Teammate 2's grounds (commit "Teammate 2 work: grounds", scene `Teammate2Work`) are now in `TempleScene` under `Grounds`: `Podium` (a ring from radius 32.3 to 40, top at Y = 3), `Stairs` (9 sets), `Pools` (9), `Paths`, `Garden` (`Grass`, `Trees`, `Bushes`), `LampPosts`, `SignBoards` and `Balustrades`. Teammate 1 added a **Teleportation Area** to the podium, grass, stairs and paths, marked them static for baking, and generated their lightmap UVs. `Podium_Placeholder` now fills only the middle (radius 32.4, top 1 cm below the ring) and `MainSteps_Placeholder` and the old white ground `Plane` are switched off. Keep working in `Teammate2Work` and tell Teammate 1 when something changes, so it can be copied over again.

The original brief for this part, kept for reference: a plain placeholder podium (a round disc) and one flight of steps at the main entrance. The podium top stays at `Y = 3`. Anything the player should be able to teleport onto needs a collider and a **Teleportation Area**.

1. **Podium:** use **New PolyShape** to trace the red platform around the petals on the top-view photo, following the rounded edges of the pools. Give it a height of 3 with its base on `Y = 0`.
2. **Steps:** New Shape > **Stairs**, 3 m high, step count 15 to 20 (the placeholder uses 17). Use the ring trick for all nine sides.
3. **Pools:** `Tools > ProBuilder > Editors > New PolyShape`. Click points to draw the pool outline, then drag to give it height. Make a rim, with a flat blue surface slightly below it for water. Trace one pool from the photo, then follow **Traced from the photo** in the ring trick.
4. **Paths:** thin cubes or PolyShapes, just above the ground.
5. **Lamp posts and signboards:** cylinders and cubes. Combine each into one object, then make it a prefab.
6. **Garden:** build one or two simple trees or bushes and reuse them.

## 4. Prayer hall (Teammate 3)

Look at the two photos first: [the hall](../Assets/LotusTemple/Reference/Interior_Hall.jpg) and [the skylight](../Assets/LotusTemple/Reference/Interior_Skylight.jpg). They are also in `Assets/LotusTemple/Reference`.

**Already built (don't redo these).** Teammate 1 made the hall shell as one object group, `Temple > TempleInterior` (its shell parts are in `Shell`, its lights in `Lights`):

| Object | What it is |
|---|---|
| `Hall_DomeShell` | The plaster dome that closes the hall, with nine pointed arch openings (15 m tall, about 7 m wide at the base) facing the entrances at 0, 40, 80 ... 320. It follows the inside of the inner petals, so it is about 14 m in radius at the bottom, 4 m at the top, and 28.5 m tall |
| `Hall_Ribs` | The rib pattern: a vertical rib on each pier, diagonal ribs from each arch top, and borders around the arches |
| `Skylight_Panes`, `Skylight_Cap`, `Skylight_GoldMedallion` | The glowing nine-pointed star, the plaster disc around it, and the plain gold centre (8.4 m across) |
| `Hall_Light_*`, `Skylight_Glow` | Warm lights. They are baked into the lightmap (see section 7), so they only matter while baking |
| `Aisle_Runners` | Nine darker floor strips, 1.6 m wide, from the middle out to each door (0, 40, 80 ... 320). They mark the 2 m aisles. They are baked, so they are marked static |
| `Seating` | 81 benches in nine blocks (`Block_1` to `Block_9`) between the aisles, in six curved rows (radius 7 to 12.5 m) facing the centre, with open floor in the middle and a walkway round the wall. Every bench is the `Bench` prefab (`Assets/LotusTemple/Prefabs`): 2.4 m long, with an open slatted back, legs and rails, and the `Bench_Wood` material. The benches are not static, so the light probes light them, and they have no colliders. Each bench uses one of four wood materials (`Bench_Wood`, `Bench_Wood_Dark`, `Bench_Wood_Honey`, `Bench_Wood_Worn`), and 12 benches carry a `PrayerBook_n` (the `Book` prefab with a coloured cover) |
| `Hall_Glass`, `Hall_GlassFrames` | Transparent glass and dark bronze frames filling the nine arches (vertical bars every metre, crossbars at 5.5, 8.5 and 11.5 m). No colliders |
| `Hall_Doors` | `Door_1` to `Door_9`: a double door (two 1 m leaves, `Leaf_Left` and `Leaf_Right`) in each arch, closed. The pivot of each leaf is at its hinge, ready for a grab or push interaction |
| `Hall_Ledges` | Low marble ledges (static, baked) either side of each door |
| `Props_Vases`, `Props_Plants` | 25 vases and 10 potted plants on the ledges, placed with random spacing, rotation and size. Five vase prefabs (`Vase`, `Vase_Tall`, `Vase_Bowl`, `Vase_Urn`, `Vase_Orange`) and four plant prefabs (`Plant`, `Plant_Palm`, `Plant_Fern`, `Plant_Snake`) in `Assets/LotusTemple/Prefabs`. The benches are also nudged by a few centimetres and under a degree so the rows aren't perfect |
| `ReadingStand_Group` | The wooden `ReadingStand` prefab with a plain blank `Book` on it, by the wall between two arches. No pulpit, no text |
| `Hall_RibLamps` | 18 warm `RibLamp` prefabs where the ribs meet. Each has a weak baked point light, so they only matter while baking |

To change the look of all the benches, double-click `Bench.prefab` and edit it in Prefab Mode. To add or move a bench, drag the prefab into a `Block_n` object. Keep it more than 1 m from an aisle centre line (so the aisles stay 2 m wide) and inside 13 m of the centre.

The shell has **no collider on purpose**, so it never blocks teleporting. Keep it that way for anything the player might walk into or past. Don't move or scale the dome: it was fitted to the petals. If you must change it, tell Teammate 1.

**Still to build** (all inside the hall, floor top at `Y = 3.2`, keep everything within radius 13 m of the centre so it clears the dome):

1. **Floor:** replace `HallFloor_Placeholder` (a round disc, radius 17, 0.2 m tall) with your own. A pale marble with a darker pattern is fine. Keep its top at `Y = 3.2` and keep the collider and **Teleportation Area** components.
2. **Better marble:** the floor material could use a larger, veined marble texture.

The glass walls, doors, ledges, vases, plants, reading stand and lamps are already built (table above).

The real skylight centre carries sacred Bahá'í calligraphy, so we use a **plain gold disc** and don't copy it.

## 5. Petals (Teammate 1)

The temple has three petal types, each a prefab in `Assets/LotusTemple/Prefabs`. Each prefab is an empty root (`...PetalRoot`) with the petal inside it. Don't rebuild them. To change one, double-click the prefab to open **Prefab Mode**, edit the vertices, and all nine copies follow.

| Prefab | Size | What it looks like |
|---|---|---|
| `EntrancePetalRoot` | about 17.6 m wide, 14 m long, ridge 8 m high at the building end sloping down to 4.6 m at the tip | A low, broad hood over each door. Its sides come down to the podium and the doorway runs underneath |
| `OuterPetalRoot` | about 19 m wide, 25 m tall, leaning 15.6 m toward the centre | The middle layer. It sits between two entrance hoods |
| `InnerPetalRoot` | about 13 m wide, 34 m tall, leaning 13 m toward the centre | The tallest layer. The bottom four rows are narrow, so a pointed arch opens between neighbours at every door |

**How the rings are placed.** Each ring (`Temple > Petals > OuterRing`, `InnerRing`, `EntranceRing`) is an empty object at `(0, 3, 0)` that holds nine empty `Slot_n` objects. Each slot holds one petal prefab.

| Ring | Slot Y rotations | Petal local position | Petal local Y rotation |
|---|---|---|---|
| Outer | 0, 40, 80 ... 320 | `(0, 0, -30)` | 0 |
| Inner | 0, 40, 80 ... 320 | `(0, 0, -17)` | 0 |
| Entrance | 20, 60, 100 ... 340 | `(0, 0, -21.5)` | 180 (so the tip points outward) |

This puts the entrance hoods and doors at 0, 40, 80 ... 320, and the outer and inner petals at 20, 60, 100 ... 340, as in the table in the README.

**How the outer petal was modelled** (use the same steps to make a new petal type):

1. New Shape > **Plane**, 7.7 wide and 22 long, **Width Cuts** 7, **Height Cuts** 0. (In ProBuilder the names are reversed: Width Cuts divides the long side. You end up with 8 rows in one column.) This is half of the petal.
2. In the Vertex editor, set the outer point of each row, from the bottom, to a distance from the centre line of 6.0, 7.0, 7.7, 7.3, 6.6, 5.4, 3.8, 2.1 and 0 (the tip). The centre-line points stay on `X = 0`.
3. **Bend:** move each row's points in `Z` by 0, 0, 0.5, 1, 2, 3.5, 5, 7 and 9, so the tip leans over.
4. **Cup:** move the two outer edge points of each row about 1 m toward the side the tip leans, so the petal curves like a shell.
5. Press `Ctrl+J` with a bottom centre point selected, so the pivot is at the foot. **Mirror Objects** on `X` with **Duplicate**, then **Merge Objects**, select all vertices and press `Alt+V`. Check the tip is one point.
6. Select all faces and extrude by 0.5. Give all faces smoothing group 1 in `Tools > ProBuilder > Editors > Open Smoothing Editor`.
7. Use the `Petal_White` material. Put the petal inside an empty root object and make that a prefab. To stand it upright, give the petal inside the root a rotation of `X = 90`.
8. Scale the finished petal (all vertices, Scale tool) to the sizes in the table above. The inner petal was made by copying the outer one and scaling it taller and narrower.

**Check the outside faces the right way.** The outside of every petal must be its **front** face. If it is not, the baked lighting (section 7) makes the outside look dark grey. Select the petal in ProBuilder, switch to Face mode, select all faces and press `Alt+N` (Flip Face Normals).

## 6. Making things work in VR (Teammate 1)

- **Walkable floor:** the object needs a collider. Add a **Teleportation Area** component and set its **Interaction Layer Mask** to `Teleport`. The ground plane, `Podium_Placeholder` and `HallFloor_Placeholder` already have both. To copy the settings, add the component, then use the three dots menu on a working one and **Copy Component**, then **Paste Component Values** on the new one.
- **No colliders on the temple itself:** the petals and `Hall_DomeShell` have no colliders on purpose, so a teleport ray passes through them and a player can't get stuck. Only floors and steps get colliders.
- **Doors:** the nine doorways are clear. A person-sized capsule walked in along each door line from outside to the centre in a test, and only stopped at the 0.2 m rim of the hall floor. Don't add anything solid in a doorway, and keep the aisle from each door to the middle open.
- **Grabbable object:** add a **Box Collider**, then **XR Grab Interactable**.
- **Testing without a headset:** import **XR Interaction Simulator** from the Package Manager (XR Interaction Toolkit > Samples), then enable it in Project Settings under XR Interaction Toolkit.

## 7. Baked lighting (Teammate 1 only)

The temple's light and shadows are baked into a lightmap, so they cost almost nothing on the headset. **Only Teammate 1 bakes.** Everyone else builds their part and leaves lighting alone.

**What is set up**

- Settings are in `Assets/LotusTemple/Lighting/TempleLighting.lighting`: the CPU lightmapper, 4 texels per metre, lightmaps up to 1024. A bake takes under a minute at these settings.
- The sun and the hall lights are set to **Baked**. The glowing skylight (`Skylight_Glass`, `Medallion_Gold`) lights the hall because its material emission is baked.
- The petals, podium, steps, hall floor, dome, ribs, skylight and ground plane are marked **Contribute GI**. The ground is baked at low detail so it doesn't use up the lightmap.
- `TempleLightProbes` holds 94 light probes in the hall and on the podium. They light things that move, such as hands and controllers. `OuterLightProbes` holds 240 more in rings out to 340 m, which light the trees.
- `Hall_ReflectionProbe` is a baked reflection probe inside the hall, so the brass and bronze don't look black. Outside, reflections come from the sky (`Temple_Sky`).
- To make the hall and the bounced light brighter, the bake uses Indirect Scale 1.5, Albedo Boost 1.3 and a short ambient-occlusion distance (0.8 m).
- The old white ground plane is switched off. Teammate 2's `Grass` is the ground now, baked at low detail (Scale in Lightmap 0.15).

**To bake:** open `TempleScene`, then `Window > Rendering > Lighting > Generate Lighting`. The results go into `Assets/Scenes/TempleScene/`.

**When you add or change something**

- Select it, open the **Static** drop-down at the top right of the Inspector, and tick **Contribute GI**. Anything that moves in the game must **not** be static.
- ProBuilder objects also need lightmap UVs: run `Tools > ProBuilder > Object > Lightmap UVs`, or turn on **Auto Lightmap UVs** in the Lightmap UV Editor (`Tools > ProBuilder > Editors > Open Lightmap UV Editor`). On the big dome meshes this can freeze Unity for a few minutes, so don't leave it on while editing them.
- After you move or edit static objects, bake again. Until you do, old shadows stay where the object used to be.
- Thin one-sided shells need **Double Sided GI** ticked on their material, or light leaks through them. It is already on for `Petal_White`, `Interior_Plaster` and `Interior_Rib`.
- Faces must point the right way, or the baked lighting looks dark. The outside of every petal and the inside of the hall dome must be the front face (see section 5).

## 8. Surroundings and sound (Teammate 1)

All of this sits outside the temple's own objects, so it won't get in the way of the grounds.

| Object | What it is |
|---|---|
| `Temple_Sky` (material) | A procedural sky, set as the scene's skybox. The sun in the sky is the scene's Directional Light |
| Fog | Soft exponential haze (density 0.0021, pale blue-grey). It fades the far trees into the distance. Change it in `Window > Rendering > Lighting > Environment` |
| `Grounds > Surroundings > Surroundings_Far` | `FarGround`, a huge green-brown ground sitting 0.25 m under the white plane, so the horizon isn't empty, and `TreeLine_Far`, a ragged tree-line ring at 520 m |
| `Grounds > Surroundings > Trees_Near` | 85 trees. Since the boundary wall was added, 55 stand in a belt just outside the wall and 30 just inside it. Keep clear of the paths |
| `Grounds > Surroundings > Trees_Mid` | 110 larger trees: 70 in a second belt 12 to 22 m outside the wall and 40 in clusters on the lawn |
| `Grounds > Surroundings > Boundary` | The wall (about 164 m by 200 m, with gate openings at the front and on the east side), its gate pillars, and `Barriers`: invisible 40 m-high colliders on the wall line so the player and the teleport ray cannot leave the grounds |
| `Ambience` | Two looping sounds (`Assets/LotusTemple/Audio`): wind, leaves and birds outside, and a very quiet hall tone. The `AmbienceMixer` script (`Assets/LotusTemple/Scripts`) fades between them depending on how far the player is from the temple centre (hall inside 15 m, outdoors beyond 26 m) |

Tree prefabs are `Tree_Neem`, `Tree_Spread` and `Tree_Tall` in `Assets/LotusTemple/Prefabs`. The sounds were generated for this project, so there is nothing to credit. The sound files use Git LFS like the other large files.

**Git:** the bake writes `Lightmap-*_comp_light.exr` (stored with Git LFS) and `LightingData.asset`. Each bake changes them, and two people's bakes can't be merged. If one of these files shows as changed after you pull, don't bake over it.

## 9. Realism pass on the grounds (Teammate 1)

Done in `TempleScene` and in the shared material/prefab files, so Teammate 2 gets it on pulling. Edits made only inside `TempleScene` are lost if the grounds are copied over again from `Teammate2Work.unity`, which is why the colour and tree changes live in the files.

| What | Where |
|------|-------|
| Softer colours and macro (large-scale) texture variation on grass, paths, podium, water | `Grounds/Materials/*` plus `Textures/Grass_Macro.png`, `Stone_Macro.png` |
| Leaf-card trees and bushes (alpha-clipped cards on a trunk and a dark core) | `Grounds/Prefabs/Tree`, `Tree_Ashoka`, `Bush`; `Prefabs/Tree_Neem`, `Tree_Spread`, `Tree_Tall`; meshes in `Meshes/`; `Leaf_Cards*.mat`, `Tree_Core.mat` |
| Path kerbs (generated from the path outlines where a path meets grass) | `Grounds/Paths/Path_Kerbs`, mesh `Meshes/Path_Kerbs.asset` |
| Clipped hedges and 4 flower beds along the main walkway | `Grounds/Garden/Hedges_And_Beds/Hedge_*`, `Bed_*`; textures `Blossom_Cards.png` |
| Park benches, litter bins, drinking fountains | prefabs `ParkBench`, `LitterBin`, `DrinkingFountain`; placed in `Grounds/Furniture` |
| Lamp globe glow | `Grounds/Materials/Lamp_Glow.mat` (emissive, not baked) |
| Slow water shimmer | script `Scripts/WaterScroll.cs` on `Pool_Water` in `Pool_01.prefab` |

Notes: the podium wall is made of flat facets, so a round coping band cuts through it (tried and removed). The stairs sit about 2.5 degrees (about 1.8 m) off the hall door lines. The new props have no colliders yet.

## 10. PC VR target (Teammate 1)

The project is built for PC VR (Windows, OpenXR), not standalone Quest. A Quest connected with Link, Air Link or Virtual Desktop works.

- Build target: Windows. `TempleScene` is the first (and only enabled) scene in Build Settings.
- Quality level: use **Ultra** (the editor is set to it; Windows builds already default to it). Ultra uses `Settings/Project Configuration/Quality URP Config` with the Standalone renderer: HDR, 4-cascade real-time shadows to 70 m (4096 map), and screen-space ambient occlusion.
- Post-processing: `PostProcessVolume` in the scene uses `Lighting/Temple_PostProcess.asset` (ACES tonemapping, colour grading, bloom). The Low/Very Low levels and the Android renderer have post-processing off, so it will not show there.
- Lighting: the sun is **Mixed** with the **Shadowmask** bake mode. Static objects keep their baked shadows. Trees, props, hedges and other non-static objects now cast real-time shadows. The hall lights stay Baked. Re-bake after moving static objects.

## 11. HDRI sky and water reflections (Teammate 1)

- **Sky:** `Materials/Temple_Sky_HDRI.mat` (Skybox/Panoramic) uses `Assets/LotusTemple/Sky/Sky_Kloofendal_38d_4k.hdr`, a CC0 sky from Poly Haven (see `LICENSE.txt` in that folder). Its sun is at 38 degrees elevation, the same as our baked sun, and the material's Rotation (99.2) lines the HDRI sun up with our light. Mipmaps are off on purpose: with mipmaps a thin line shows where the panorama wraps around. The old procedural sky `Temple_Sky.mat` is kept in case you want to go back (Window > Rendering > Lighting > Skybox Material).
- **Water:** `Grounds/Materials/Pool_Water.mat` is now darker turquoise, very glossy (smoothness 0.94) and uses its ripple normal map. `Scripts/WaterScroll.cs` slides the ripples. There are 9 baked reflection probes under `Lighting/Probes/WaterReflections` (one per pool, box projected) so the water mirrors the sky and surroundings. All scenery has the "Reflection Probe Static" flag so it shows up in them. Re-bake (Lighting window) after moving pools or big scenery.

## 12. Photographic surface textures (Teammate 1)

CC0 PBR texture sets from Poly Haven are in `Assets/LotusTemple/Textures/PBR` (sources listed in `LICENSE.txt` there). The `*_pt.png` files are colour-corrected copies of the diffuse maps (brightness, tint), and `*_mask.png` files hold smoothness in the alpha channel (Unity's smoothness map format). Each material uses albedo + normal + smoothness mask.

| Surface | Material | Texture set |
|---------|----------|-------------|
| Petals, pool rims, ledges (white marble) | `Petal_White`, `Pool_Rim`, `Ledge_Marble` | `floor_tiles_02`, brightened to near white |
| Hall floor | `Hall_Floor` | `marble_01` |
| Podium wall and stairs | `Podium` | `red_sandstone_pavement`, shifted red |
| Walkways | `Path` | `red_sandstone_wall`, pink tint |
| Lawn | `Grass` | `grass_ground`, made greener |

These are shared material files, so Teammate 2 and 3 get them on pulling. To change a look, change the material's Base Map tint colour first. Tiling is set per material (Tiling X/Y), keep X and Y equal.

## 13. Why the scene file is small now (Teammate 1)

`TempleScene.unity` had grown to 105 MB (GitHub's limit is 100 MB per file) because every ProBuilder prop instance stored its own copy of its mesh plus ProBuilder's editing data inside the scene. Now it is about 4 MB and a normal text file again (no LFS), so small edits cost almost nothing to push.

What was done:
- Leftover overrides on the trees from before they were rebuilt were removed.
- Props (benches, vases, plants, books, lamps, lamp posts, pools, stairs, paths, balustrades, signs, hall doors and glass, far ground and so on) were unpacked from their prefabs, their ProBuilder component was removed, and each distinct mesh was saved once under `Assets/LotusTemple/Meshes/Baked` (identical meshes such as the 81 benches share one asset).
- The three petal prefabs (`EntrancePetalRoot`, `InnerPetalRoot`, `OuterPetalRoot`) were left alone so petals can still be edited with ProBuilder.

Consequences: in `TempleScene` those props are now plain objects. To change one of them in ProBuilder, edit the prefab or the teammate's own scene, not `TempleScene`. Editing a prefab such as `Bench.prefab` no longer updates the placed copies in `TempleScene`. Do not add or edit ProBuilder objects directly in `TempleScene` without first checking the file size: new ProBuilder objects store their data in the scene again, so strip them (or save their mesh as an asset) when finished.
