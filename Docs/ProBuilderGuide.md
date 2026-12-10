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

1. **Podium:** use **New PolyShape** to trace the red platform around the petals on the top-view photo, following the rounded edges of the pools. Give it a height of 3 with its base on `Y = 0`.
2. **Steps:** New Shape > **Stairs**, 3 m high, step count 15 to 20. Use the ring trick for all nine sides.
3. **Pools:** `Tools > ProBuilder > Editors > New PolyShape`. Click points to draw the pool outline, then drag to give it height. Make a rim, with a flat blue surface slightly below it for water. Trace one pool from the photo, then follow **Traced from the photo** in the ring trick.
4. **Paths:** thin cubes or PolyShapes, just above the ground.
5. **Lamp posts and signboards:** cylinders and cubes. Combine each into one object, then make it a prefab.
6. **Garden:** build one or two simple trees or bushes and reuse them.

## 4. Prayer hall (Teammate 3)

Look at the two photos first: [the hall](../Assets/LotusTemple/Reference/Interior_Hall.jpg) and [the skylight](../Assets/LotusTemple/Reference/Interior_Skylight.jpg). They are also in `Assets/LotusTemple/Reference`.

1. **Floor:** New Shape > **Cylinder**, **Sides Count** 9, radius 17, height 0.2, with its top on `Y = 3`. Pale marble.
2. **Bench:** wooden, with an open back. A cube for the seat (about 1.8 × 0.08 × 0.45 m, top 0.45 m above the floor), thin cubes for the back and legs. Merge, make a prefab, and place in straight rows facing the same way.
3. **Arches:** nine tall pointed arches surround the hall, one facing each entrance. Start with New Shape > **Arch**, raise **Sides Count** until smooth, then pull the top upward to make it pointed. Ring trick (0, 40, 80...).
4. **Glass walls and doors:** behind each arch is a wall of glass divided by a grid of thin frames, with the door at the bottom. Build the frames from thin cubes. Ring trick (0, 40, 80...).
5. **Ribs:** thin ribs rise from the top of each arch and cross each other to make a diamond pattern on the ceiling. Build the ribs for one side only, then ring trick.
6. **Skylight:** a nine-pointed star of glass with a round gold centre, at the top of the ceiling (roughly 28 m above the floor). The real centre carries sacred Bahá'í calligraphy, so use a **plain gold disc** instead of copying it.
7. **Reading stand:** a simple, movable stand, not a pulpit.
8. **Lamps:** warm glows where the ribs meet the arches. Use an emissive material rather than real lights.

## 5. Petals (Teammate 1)

Build **one** petal of each type. These numbers are starting guesses for the **outer** petal, so adjust them against the **FrontView** reference photo.

**Make half a petal**

1. New Shape > **Plane**, 7.7 wide and 22 long, **Width Cuts** 7, **Height Cuts** 3. (In ProBuilder the names are reversed: Width Cuts divides the long side and Height Cuts the short side. You should end up with 4 columns across and 8 rows up.)
2. Set its rotation to `X = 90`, so it stands upright facing `+Z`. Its bottom should be on `Y = 0`, and one long side on `X = 0` (this is the centre line).
3. **Outline:** in Vertex mode, work row by row from the bottom. Keep centre-line vertices on `X = 0` and squeeze the others so the row's width is about 70, 90, 100, 95, 85, 70, 50, 28, 0 percent of full width. Collapse the top row to make the tip.
4. **Bend:** move whole rows in `Z` by about 0, 0.5, 0.8, 0.5, -0.3, -1.5, -3, -5, -7 so the tip curls toward the centre.
5. **Cup:** pull the outer-edge vertices about 1.5 m toward `-Z`, and the columns next to them a bit less.

**Make it whole**

6. Select a vertex at the bottom of the centre line and press `Ctrl+J` to put the pivot there.
7. **Mirror Objects** on `X`, with **Duplicate** ticked. If the halves don't meet, drag one with `V` snapping.
8. **Merge Objects**, then select all vertices and press `Alt+V`.

**Give it thickness**

9. Duplicate the object (`Ctrl+D`) and set the copy aside without moving it.
10. On the original, select all faces and extrude by `0.25`.
11. On the copy, use `Tools > ProBuilder > Object > Flip Object Normals`. This is the inner side.
12. Merge the two objects and weld again.

**Smooth and repeat**

13. Open `Tools > ProBuilder > Editors > Open Smoothing Editor`, select the front faces and give them group 1, then the back faces group 2.
14. Apply a white material and use the ring trick: entrance petals at 0, 40, 80..., outer and inner petals at 20, 60, 100.... Starting distances from the centre are entrance 33, outer 26, inner 17; adjust them to match the photos.

## 6. Making things work in VR (Teammate 1)

- **Walkable floor:** the object needs a collider. Add a **Teleportation Area** component and set its **Interaction Layer Mask** to `Teleport`.
- **Grabbable object:** add a **Box Collider**, then **XR Grab Interactable**.
- **Testing without a headset:** import **XR Interaction Simulator** from the Package Manager (XR Interaction Toolkit > Samples), then enable it in Project Settings under XR Interaction Toolkit.
