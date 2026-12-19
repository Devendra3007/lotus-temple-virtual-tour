using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Runs a button's click as soon as the mouse is pressed, not released.
// The browser only locks the mouse during a click, so this makes teleport and walk
// ask for the lock while the click is still happening.
public class ClickOnPress : MonoBehaviour, IPointerDownHandler
{
    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            GetComponent<Button>().onClick.Invoke();
        }
    }
}
