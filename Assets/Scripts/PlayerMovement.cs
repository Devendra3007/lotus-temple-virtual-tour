using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 3f;
    CharacterController controller;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = (transform.right * x + transform.forward * z) * speed;
        move.y = -5f; // always pull down a little, so the player follows stairs downhill
        controller.Move(move * Time.deltaTime);
    }
}
