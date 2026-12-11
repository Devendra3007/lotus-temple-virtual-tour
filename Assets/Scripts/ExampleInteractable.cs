using UnityEngine;

// A minimal example of an interactable. Copy this file, rename the class, and
// replace the two Debug.Log lines with what should happen on open and close.
// Do not add your own Start or Awake. See Docs/ScriptingStructure.md.
public class ExampleInteractable : Interactable
{
    protected override void OnOpen()
    {
        Debug.Log("Opened " + label);
    }

    protected override void OnClose()
    {
        Debug.Log("Closed " + label);
    }
}