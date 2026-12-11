# How our interaction scripts fit together

Our verb is **open**: doors, the prayer book, and the tour map. Each of us builds one, and they all work the same way.

## What the player sees

1. **Normal.** Nobody is looking at it.
2. **Hovered.** The crosshair is on it. It lights up and the screen shows a hint, like "E: open door".
3. **Open.** The player pressed E. The door swings, or the book panel appears.

To close it, press **E again** or **Esc**.

## The scripts

**`Interactor`** (on the player's camera)
Every frame it looks at what the crosshair points at. If that object has an `Interactable`, it lights it up. When the player presses E, it opens or closes the object. When the player presses Esc, it closes whatever is open.

**`Interactable`** (on every object that can be opened)
It swaps between two materials: the normal one and the lit-up one. You only fill in two boxes in the Inspector: **Normal Material** and **Hover Material**. When the object opens or closes, it calls the methods below.

**Your own script** (`DoorSwing`, `BookPanel`, `TourMap`)
This is the one you write. It needs exactly two methods, with exactly these names:

- `Open()`: make it happen.
- `Close()`: undo it.

The names must match, or nothing will happen.

## Who writes what

| Who | Object | Script |
|---|---|---|
| Andreea | the 9 hall doors | `DoorSwing` |
| Teammate 3 | the prayer book | `BookPanel` |
| Devendra | the tour map | `TourMap` |

Devendra also writes `Interactor`. We decide in the group chat who writes `Interactable`.

## Setting up an object

1. Check it has a **Collider**. Without one the crosshair cannot hit it.
2. Add `Interactable` and fill in the two materials.
3. Add your own script to the same object.
4. Press Play, look at it, press E.

## Rules

- Only one thing is open at a time.
- Commit often, with a message that says what you did.
- Tell the group if you used an AI tool, so it goes in the README.

## Test early

In a web browser, Esc may not reach the game. That is why E is the main way to close.
