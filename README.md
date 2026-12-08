# Lotus Temple VR

A VR model of the Bahá'í Lotus Temple (New Delhi), built in Unity by a team of three for a Meta Quest headset.

**How to model your part:** see [Docs/ProBuilderGuide.md](Docs/ProBuilderGuide.md).

## 1. Set up (do this once)

1. Install **Unity Hub**, then Unity **6000.0.61f1**. It must be this exact version. Tick **Android Build Support** if you will build to the headset.
2. Install **Git for Windows** from <https://git-scm.com> with the default options. Unity needs it to download one of the project's packages.
3. Get the project folder from Teammate 1.
4. In Unity Hub: **Add > Add project from disk**, pick the project folder, and open it. The first time takes several minutes.
5. Open `Assets/Scenes/BasicScene.unity`.

## 2. Who builds what

| Person | Area | Parts | Folder |
|---|---|---|---|
| Teammate 1 | Temple and VR | 3 petal types, rings, interactions, final scene | `Assets/LotusTemple/Temple` |
| Teammate 2 | Grounds | Podium, steps, 9 pools, paths, lamp posts, signboards, garden | `Assets/LotusTemple/Grounds` |
| Teammate 3 | Prayer hall | Floor, benches, 9 doors, inner ribs, lights, simple reading stand | `Assets/LotusTemple/Interior` |

The real hall is a place of silent prayer with **no statues, pictures, altar or pulpit**. Keep it that way.

## 3. Shared measurements

Everyone must use these so the parts fit together. **1 Unity unit = 1 metre.**

These are working estimates for our model, not survey data. Change them only after telling the team.

| Thing | Value |
|---|---|
| Centre of the temple | position `(0, 0, 0)` |
| "Side 1" (main entrance) | faces `+Z` |
| Angle between the 9 sides | 40° |
| Ground level | `Y = 0` |
| Top of podium (temple floor) | `Y = 3` |
| Temple width | about 70 m (radius 35) |
| Prayer hall floor radius | about 17 m |
| Pools | between radius 40 and 55 |
| Petal heights above the podium | entrance 8 m, outer 22 m, inner 34 m |

Look at an aerial photo of the real temple before placing anything, to see how the rings and pools line up.
