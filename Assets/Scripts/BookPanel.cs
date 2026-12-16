using UnityEngine;

public class BookPanel : Interactable
{
    [SerializeField] private GameObject panel;
    private PlayerMovement movement;
    private MouseLook look;

    protected override void OnOpen()
    {
        if (panel != null) panel.SetActive(true);
        SetPlayerControl(false);
        Panels.open = panel;
    }

    protected override void OnClose()
    {
        if (panel != null) panel.SetActive(false);
        SetPlayerControl(true);
        Panels.open = null;
    }

    private void SetPlayerControl(bool on)
    {
        if (movement == null) movement = FindFirstObjectByType<PlayerMovement>();
        if (look == null) look = FindFirstObjectByType<MouseLook>();
        if (movement != null) movement.enabled = on;
        if (look != null) look.enabled = on;
    }

    public override string Hint()
    {
        if (isOpen)
        {
            return $"E: close the {label}";
        }
        return $"E: open the {label}";
    }
}