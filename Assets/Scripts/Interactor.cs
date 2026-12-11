using System;
using UnityEngine;

public class Interactor : MonoBehaviour
{

    public event Action<string> OnHintChanged;

    public float range = 3f;
    public string hint;

    Interactable hovered; // what is currently hovered
    Interactable lastUsed; // what is currently open

    private void Update()
    {
        // If panel is open that means cursor is not locked, so don't do anything
        if(Cursor.lockState != CursorLockMode.Locked)
        {
            if(hovered != null)
            {
                hovered.HoverOff();
                hovered = null;
                SetHint("");
            }
            return;
        }

        Interactable target = null;
        RaycastHit hit;
        if(Physics.Raycast(transform.position, transform.forward, out hit, range, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            target = hit.collider.GetComponentInParent<Interactable>();
        }

        // glow on the new object, glow off the old one
        if (target != hovered)
        {
            if (hovered != null) hovered.HoverOff();
            hovered = target;
            if (hovered != null) hovered.HoverOn();
            SetHint(hovered != null ? hovered.Hint() : "");
        }

        // E opens or closes it
        if (hovered != null && Input.GetKeyDown(KeyCode.E))
        {
            hovered.Toggle();
            lastUsed = hovered;
            SetHint(hovered.Hint()); // "open" becomes "close"
        }

        // Esc closes the last one we opened
        if(lastUsed != null && Input.GetKeyDown(KeyCode.Escape))
        {
            lastUsed.CloseIfOpen();
            if (hovered != null) SetHint(hovered.Hint());
        }
    }

    void SetHint(string newHint)
    {
        if (string.Equals(newHint, hint)) return;
        hint = newHint;
        OnHintChanged?.Invoke(hint);
    }
}
