# How our interaction scripts fit together

Our verb is **open**: doors, the prayer book, and the tour map. Each of us builds one, and they all work the same way.

## Your part

- **Andreea:** the 9 hall doors. In the scene they are under `Temple/TempleInterior/Hall_Doors`, named `Door_1` to `Door_9`. Write `Door`, so each door opens when the player presses E and closes again. Put it on each `Door_n`, not on the leaves. `Door_1` is left open for now, so visitors can walk into the hall. Before you start, set `Leaf_Left` and `Leaf_Right` of `Door_1` back to Rotation Y = 0 (closed).
- **Livia:** the prayer book. In the scene it is `Temple/TempleInterior/ReadingStand_Group/PrayerBook`. The book is already open on its stand, but its text is too small to read. Write `BookPanel`, so pressing E shows a large reading panel with the book's text, and closing hides it.
- **Devendra:** the player, the settings, `Interactor` and `Interactable` (done), and the tour map (optional).

## Getting started

1. Install Git LFS, then pull the `submission` branch (not `main`).
2. Open the project in Unity 6000.0.61f1. The first open takes a few minutes.
3. Make your own branch for your part.
4. Open `Assets/Scenes/TempleScene` and press Play. Click the Game window, walk up the stairs and look at the main door (`Door_1`). It glows and a hint appears. Every interactable works like that.
5. When your part works, tell Devendra and merge your branch into `submission`.

## What the player sees

1. **Normal.** Nobody is looking at it.
2. **Hovered.** The crosshair is on it. It glows and the screen shows a hint, like "E: open door".
3. **Open.** The player pressed E. The door swings, or the book panel appears.

To close it, press **E again** or **Esc**.

## The scripts

**`Interactor`** (on the player's camera, already written)
Every frame it looks at what the crosshair points at (up to 3 metres away). If that object has an `Interactable`, it makes it glow. E opens or closes it. Esc closes the last thing that was opened. Whenever the hint text ("E: open door") changes, it announces it, and `HintDisplay` puts it on the screen.

**`Interactable`** (already written)
This is a template. It handles the glow and the hint, and it remembers if the object is open. You never add it to an object directly. You write your own script that **inherits** from it.

**`HUDCanvas`** (in the scene, already built)
The crosshair, the hint box and the "Press Q to open settings" label. You don't need to touch it to make an object interactable. The hint appears by itself.

**Your own script** (`Door`, `BookPanel`, `TourMap`)
Start it like this:

```csharp
public class Door : Interactable
```

Then write exactly two methods, with exactly these lines:

```csharp
protected override void OnOpen()
{
    // what happens when the player opens it
}

protected override void OnClose()
{
    // what happens when it closes
}
```

If one of them is missing, Unity shows a red error. Your script also gets two boxes in the Inspector: **Label** (the name in the hint, for example `door`) and **Glow Color**.

`Assets/Scripts/ExampleInteractable.cs` is the smallest working example. Copy it and rename the class. To see it working, press Play and look at the main door, `Door_1`, which has it on.

An object can only have one of these scripts. **Andreea:** remove `ExampleInteractable` from `Door_1` before you add your own door script, or the door will use the example instead of yours.

Want different hint text? Add this to your script and change the words. Keep the verb "open":

```csharp
public override string Hint()
{
    return "E: open the " + label;
}
```

## One rule

**Do not write your own `Start` or `Awake` in your script.** If you do, the glow can stop working. If you really need one, tell the group first.

## Setting up an object

1. Check it has a **Collider**. Without one the crosshair cannot hit it.
2. Create your script: right-click in `Assets/Scripts`, choose **Create > C# Script**, and name it exactly like the class (for example `Door`).
3. Drag it onto the object and fill in the label.
4. Press Play, look at it, press E.

## Rules

- Work on your own branch, and build your object as a prefab in `Assets/Prefabs` (create the folder if it is not there). Avoid editing `TempleScene` at the same time as someone else.
- Commit often, with a message that says what you did.
- Tell the group if you used an AI tool, so it goes in the README.

## Test early

In a web browser, Esc may not reach the game. That is why E is the main way to close.
