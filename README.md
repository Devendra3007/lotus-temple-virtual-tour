# Lotus Temple VR

A VR model of the Bahá'í Lotus Temple (New Delhi), built in Unity by a team of three for a Meta Quest headset.

**How to model your part:** see [Docs/ProBuilderGuide.md](Docs/ProBuilderGuide.md).

## 1. Set up (do this once)

1. Install **Unity Hub**, then Unity **6000.0.61f1**. It must be this exact version. Tick **Android Build Support** if you will build to the headset.
2. Install **Git for Windows** from <https://git-scm.com> with the default options. Unity needs it to download one of the project's packages.
3. In Unity Hub: **Add > Add project from disk**, pick the project folder, and open it. The first time takes several minutes.
4. Open `Assets/Scenes/BasicScene.unity`.

## 2. Who builds what

| Person | Area | Parts | Folder |
|---|---|---|---|
| Teammate 1 | Temple and VR | 3 petal types, rings, interactions, final scene | `Assets/LotusTemple/Temple` |
| Teammate 2 | Grounds | Podium, steps, 9 pools, paths, lamp posts, signboards, garden | `Assets/LotusTemple/Grounds` |
| Teammate 3 | Prayer hall | Floor, benches, 9 arches and glass doors, inner ribs, skylight, lights, simple reading stand | `Assets/LotusTemple/Interior` |

The real hall is a place of silent prayer with **no statues, pictures, altar or pulpit**. Keep it that way.

## 3. Shared measurements

Everyone must use these so the parts fit together. **1 Unity unit = 1 metre.**

These are working estimates for our model, not survey data. Change them only after telling the team.

| Thing | Value |
|---|---|
| Centre of the temple | position `(0, 0, 0)` |
| "Side 1" (main entrance) | faces `+Z` |
| Angle between the 9 sides | 40° |
| Ground level | `Y = 0` (the floor is 250 × 250 m, grid squares are 1 m) |
| Player start | `(0, 0, 100)` on the main walkway, facing the temple |
| Top of podium (temple floor) | `Y = 3` |
| Temple width | about 70 m (radius 35). The entrance petal tips reach radius 35.5 |
| Podium | Teammate 2's ring, radius 32.3 to 40, 3 m tall. The placeholder disc (radius 32.4) fills the middle |
| Prayer hall floor radius | about 17 m (placeholder floor top at `Y = 3.2`) |
| Inside of the hall dome | radius about 14 m at the bottom, narrowing to about 4 m at the skylight |
| Hall dome height | skylight 28.5 m above the floor, nine arches 15 m tall and about 7 m wide at the base |
| Pools | between radius 31 and 55 (check against the top photo, the podium edge is at 34.5) |
| Outer path around the pools | about radius 64 |
| Petal heights above the podium | entrance 8 m (4.6 m at the tip), outer 25 m, inner 34 m |
| Where each petal stands (distance from the centre to its foot) | entrance 21.5 m (it points outward, tip at 35.5), outer 30 m, inner 17 m |
| Y rotation of the 9 entrance petals and doors | 0, 40, 80 ... 320 |
| Y rotation of the outer petals, inner petals and pools | 20, 60, 100 ... 340 |

### Scene hierarchy (TempleScene)

The scene has six top-level groups. Everything sits inside one of them, and every group is at position (0, 0, 0) with no rotation or scale, so moving an object from one group to another does not change where it is.

| Group | What is inside |
|---|---|
| `Systems` | `XR Origin (XR Rig)` (player, controllers), `XR Interaction Manager`, `EventSystem`, `XR Interaction Simulator` (off) |
| `Lighting` | `Directional Light`, `PostProcessVolume`, `OuterFillLights`, `Ambience` (sounds), `Probes` (light probes and reflection probes) |
| `Temple` | `Petals` (`OuterRing`, `InnerRing`, `EntranceRing`), `TempleBase`, `TempleInterior` (`Shell`, `Lights`, `Props`, `Hall_Doors`, `Seating`, `ReadingStand_Group`, `Aisle_Runners`) |
| `Grounds` | `Pools`, `Podium`, `Stairs`, `Balustrades`, `Paths` (with `Path_Kerbs`), `Garden` (lawn, trees, bushes, `Hedges_And_Beds`), `Furniture` (lamps, signs, benches, bins, fountains), `Surroundings` (boundary wall, tree belt, far scenery) |
| `Tour` | `TourStops` (8 stops with plaques), `TourBoard` (map board) |
| `EditorOnly` | `ReferenceImages` (the model-against photos) and the switched-off `Plane` |

### Where things are

| What | Where |
|---|---|
| Final scene (temple, rig, lighting) | `Assets/Scenes/TempleScene.unity`. Teammate 1 owns it. Don't edit it without asking |
| Petal prefabs | `Assets/LotusTemple/Prefabs`: `OuterPetalRoot`, `InnerPetalRoot`, `EntrancePetalRoot` |
| Grounds (podium ring, stairs, pools, paths, garden, lamp posts, signs, balustrades) | `Grounds` in the scene, copied from `Assets/Scenes/Teammate2Work.unity`. Prefabs in `Assets/LotusTemple/Grounds` |
| Grounds realism pass (leaf-card trees, hedges, flower beds, kerbs, benches, bins, fountains, water shimmer) | `Grounds/Garden/Hedges_And_Beds`, `Grounds/Paths/Path_Kerbs`, `Grounds/Furniture`; details in `Docs/ProBuilderGuide.md` section 9 |
| HDRI sky and pool reflections | `Assets/LotusTemple/Sky`, `Materials/Temple_Sky_HDRI.mat`, `Lighting/Probes/WaterReflections` in the scene; details in `Docs/ProBuilderGuide.md` section 11 |
| Photographic surface textures (marble, sandstone, lawn) | `Assets/LotusTemple/Textures/PBR`; details in `Docs/ProBuilderGuide.md` section 12 |
| Placeholder middle of the podium and the hall floor | `Temple/TempleBase` in the scene. Names end in `_Placeholder` |
| Hall dome, ribs, skylight and hall lights | `Temple/TempleInterior` (`Shell`, `Lights`) in the scene |
| Boundary wall, tree belt, far scenery and ambient sound | `Grounds/Surroundings` (`Boundary`, `Trees_Near`, `Trees_Mid`, `Surroundings_Far`) and `Lighting/Ambience` in the scene. See [section 8 of the ProBuilder guide](Docs/ProBuilderGuide.md#8-surroundings-and-sound-teammate-1) |
| Materials and textures | `Assets/LotusTemple/Materials`, `Assets/LotusTemple/Textures` |
| Baked lighting | `Assets/LotusTemple/Lighting` and `Assets/Scenes/TempleScene/`. See [section 7 of the ProBuilder guide](Docs/ProBuilderGuide.md#7-baked-lighting-teammate-1-only) |

## 4. VR interactions

Everything below is already in `TempleScene`. Most of it uses Unity's built-in XR components, with no code. Our scripts are small on purpose (`Assets/LotusTemple/Scripts`, 20 to 50 lines each). Keep them that way.

| What | How it works | Where |
|---|---|---|
| Doors | Point at a door and squeeze the **grip**, then move your hand to swing it. It opens both ways (in or out, up to 100 degrees), keeps swinging a little if you flick it, and makes a soft thud when it shuts. Each leaf has two gold handles. Components on each leaf: Box Collider, XR Simple Interactable, Audio Source, our `HingedDoor` script | `Temple/TempleInterior/Hall_Doors` |
| Sitting | Aim the teleport ray at a bench seat and you land on it, facing the middle of the hall. Each bench has a `SitAnchor` child with a Teleportation Anchor | `Temple/TempleInterior/Seating` |
| Prayer book | An open book with two verses by Bahá’u’lláh, on the reading stand just inside the main door (the stand faces the door). Squeeze the **grip** to pick it up and hold it up to read. Let go near the stand and the XR Socket Interactor (`BookSocket`) takes it back. The book's `HoldPoint` child sets how it sits in your hand (page tilted towards your eyes), and the `BookSocket` is turned to match so the book lies right on the stand. It rustles when lifted or released, and our small `ReturnToStand` script puts it back after 8 seconds if it is dropped elsewhere. A `BookHint` card above the stand explains this and always turns to face you, using Unity's built-in Look At Constraint (no script) | `Temple/TempleInterior/ReadingStand_Group` |
| Tour board | A map board beside the walkway near the player start. It shows the eight stops on a top-down picture of the site, with a route line. No script, just a quad with the map picture, discs and TextMeshPro text | `Tour/TourBoard` in the scene |
| Tour stops | A gold disc on the floor. Teleport onto it and you face an information board | `Tour/TourStops` in the scene |
| Wrist menu | Check your **left wrist like a watch**: turn your palm right round to face the ground (about 60 degrees or more, so a small twist does nothing) and look at your hand, and the menu floats above it. It hides again when you turn your hand back or look away. (If it opens with your palm facing the sky instead, select `Wrist Menu` and change **Palm Side** from `1, 0, 0` to `-1, 0, 0`. **Turn Amount** sets how far you must turn: higher = stricter.) The small map shows where you are (blue dot) and where the 8 stops are. Open the **Go to** drop-down and pick a stop, then press **Teleport** (you land on it at once) or **Walk** (a line of cyan arrows on the ground points straight to the stop, and goes up or down the central stairs when the stop is on another floor; it switches off when you get close; press Teleport or pick Walk again to clear or change it). Tap a button with your right controller tip, or point the right-hand ray at it and press the **trigger**. Three small scripts in `Assets/LotusTemple/Scripts`: `WristMenu` (shows the menu when you look at it), `TourMenu` (the Teleport and Walk buttons, and the blue map dot) and `WalkPath` (draws the arrows). The menu is a normal Unity UI canvas, so you can restyle it like any other UI | `XR Origin/Camera Offset/Left Controller/Wrist Menu` and `Tour/WalkPath` |
| Solid objects | Box and Mesh Colliders on the hall walls, backrests, props and garden furniture, so you cannot walk through them. Each pool also has a `PoolBarrier` (layer 30) that stops you walking into the water but lets the teleport ray pass | everywhere, `Grounds/Pools/Pool_0x/PoolBarrier` |

**Controls (right or left controller):** **Grip** = grab (doors, book). **Trigger** = press buttons. **Thumbstick** = move, turn and teleport (the default XR Interaction Toolkit bindings, in `XRI Default Input Actions`).

**Add a tour stop:** drag `Assets/LotusTemple/Prefabs/TourStop.prefab` into the scene. Put it where the visitor should stand (the disc is the standing spot, the board is 1.1 m in front of it). Turn it with the **Y rotation** to face what you want to describe. Open the **Plaque > Panel** children **Title**, **Body**, **Badge** (the "Stop 3 of 8" label, top right) and **Footer** (an optional one-line hint at the bottom, like "Squeeze the grip…"; leave it empty if there is no hint) and type your text in the **Text** box. Check the facts first. Keep the body under about 40 words, because the text shrinks to fit the space beside the picture. For the picture, take a screenshot of the scene (Game or Scene view) and save it as a 4:3 PNG in `Assets/LotusTemple/Textures/Plaques`. Then copy `Materials/Plaque_Image_Placeholder.mat`, drop your picture into its **Base Map** slot, and drag that material onto the **Image** child of the stop.

**Add a stop to the wrist menu:** (1) select `Stop_Dropdown` under `Menu Canvas` and add an entry to its **Options** list; (2) select `Menu Canvas` and add the new stop's `StopAnchor` to the **Stops** list, in the same order as the drop-down; (3) duplicate a numbered dot under `Map` and place it on the map. The Walk arrows and Teleport both use the `StopAnchor`, so there is no route to edit. If you ever move the stairs, move the points under `Tour/WalkStairs` (bottom to top) to match.

**Test without a headset:** the object `XR Interaction Simulator` in the scene is switched off. Tick it to control the VR rig with the keyboard and mouse, press Play, and switch it off again before using a real headset.

## 5. Reference photos

`BasicScene` contains a **ReferenceImages** object with two photos to model against. If your scene doesn't have it, drag `Assets/LotusTemple/Reference/ReferenceImages.prefab` into the Hierarchy and leave it where it lands.

- **TopView** lies on the ground. Trace the layout from it. Look straight down (click the green `Y` on the Scene view gizmo). Tall parts of the temple appear a few metres off, so trust it most for things on the ground.
- **FrontView** stands behind the temple. Use it for petal curves (click the blue `Z` on the gizmo to look from the front). It was taken from the ground, so heights near the base are not reliable.

The top photo's edges are slightly tilted on purpose, so that the temple in it is straight. Don't move or rotate the photos. To avoid selecting them by accident, click the hand icon beside **ReferenceImages** in the Hierarchy.

For the prayer hall, there are also two inside photos in the same folder, `Interior_Hall.jpg` and `Interior_Skylight.jpg`. For step-by-step tracing, see **Modelling over the photos** in the [ProBuilder guide](Docs/ProBuilderGuide.md).

Hide either outside photo with the eye icon in the Hierarchy. They show in Play mode in the editor, but are left out of the headset build. Photo credits are in [Docs/Credits.md](Docs/Credits.md).
