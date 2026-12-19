using UnityEngine;

public class MouseLook : MonoBehaviour
{
    public float sensitivity = 2f;
    public Transform player;
    public GameObject clickPrompt; // "Click the screen to look around"
    float xRotation;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;;
    }

    private void Update()
    {
        // the browser only gives the mouse back on a click, so ask the player to click
        clickPrompt.SetActive(Cursor.lockState != CursorLockMode.Locked && Panels.open == null);

        // Click the game screen to grab mouse again
        if (Input.GetMouseButtonDown(0))
        {
            Cursor.lockState = CursorLockMode.Locked;
        }

        float mouseX = Input.GetAxis("Mouse X") * sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        player.Rotate(Vector3.up * mouseX);
    }
}
