using UnityEngine;

public class BookPanel : Interactable
{
    [SerializeField] private GameObject panel;

    protected override void OnOpen()
    {
        if (panel != null) panel.SetActive(true);
    }

    protected override void OnClose()
    {
        if (panel != null) panel.SetActive(false);
    }

    public override string Hint()
    {
        return "E: open the " + label;
    }
}