# How our interaction scripts fit together

Our verb is **open**: the nine hall doors and the prayer book. They all work the same way.

## Who built what

- **Devendra:** the player, the settings, the tour map, `Interactor`, `Interactable`, and the information plaques.
- **Andreea:** the 9 hall doors (`Door`).
- **Livia:** the prayer book reading panel (`BookPanel`).

## What the player sees

1. **Normal.** Nobody is looking at it.
2. **Hovered.** The crosshair is on it. It glows and the screen shows a hint, like "E: open the door".
3. **Open.** The player pressed E. The door swings, or the book panel appears.

To close it, press **E again** or **Esc**.

## The scripts

**`Interactor`** (on the player's camera)
Every frame it looks at what the crosshair points at (up to 3 metres away). If that object has an `Interactable`, it makes it glow. E opens or closes it. Esc closes the last thing that was opened. Whenever the hint text changes, it announces it, and `HintDisplay` puts it on the screen.

**`Interactable`** (the template)
It handles the glow and the hint, and it remembers if the object is open. It is never added to an object directly. Each interactable object has its own script that **inherits** from it.

**`Door`** (on each `Door_1` to `Door_9` under `Temple/TempleInterior/Hall_Doors`)
Swings the two leaves open and shut, and plays a sound when the door closes.

**`BookPanel`** (on `Temple/TempleInterior/ReadingStand_Group/PrayerBook`)
Shows a large reading panel with the book's text, and pauses the player while it is open.

**`Panels`**
Remembers which menu is open (settings, tour map or book), so only one can be open at a time.

**`HUDCanvas`** (in the scene)
The crosshair, the hint box, the "Click the screen to look around" prompt and the "Press Q for settings, M for the map" label.

## Adding a new interactable object

Write a script that inherits from `Interactable` and has exactly two methods:

```csharp
public class Door : Interactable
{
    protected override void OnOpen()
    {
        // what happens when the player opens it
    }

    protected override void OnClose()
    {
        // what happens when it closes
    }
}
```

If one of them is missing, Unity shows a red error. The script gets two boxes in the Inspector: **Label** (the name in the hint, for example `door`) and **Glow Color**.

`Assets/Scripts/ExampleInteractable.cs` is the smallest working example. Copy it and rename the class.

To change the hint text, add this to your script and change the words. Keep the verb "open":

```csharp
public override string Hint()
{
    return "E: open the " + label;
}
```

**One rule:** do not write your own `Start` or `Awake` in an interactable script. If you do, the glow can stop working. If you really need one, tell the group first.

**Setting it up:**

1. Check the object has a **Collider**. Without one the crosshair cannot hit it.
2. Create the script in `Assets/Scripts` (right-click, **Create > C# Script**) and name it exactly like the class.
3. Drag it onto the object and fill in the label.
4. Press Play, look at it, press E.

An object can only have one of these scripts.

## Good to know

- In a web browser, Esc may not reach the game. That is why E is the main way to close.
- Prefabs go in `Assets/Prefabs`, scenes in `Assets/Scenes` and scripts in `Assets/Scripts`.
