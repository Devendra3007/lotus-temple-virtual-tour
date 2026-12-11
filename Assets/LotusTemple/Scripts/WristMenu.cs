using UnityEngine;

namespace LotusTemple
{
    // A menu that floats above your left wrist, like a watch.
    // It only appears when you turn your palm towards the ground AND look at your hand.
    // Put this on the "Wrist Menu" object (a child of the Left Controller).
    public class WristMenu : MonoBehaviour
    {
        [SerializeField] private GameObject menuCanvas;      // the menu to show and hide
        [SerializeField] private float lookAngle = 35f;      // how close to the middle of your view the menu must be
        [SerializeField] private float turnAmount = 0.85f;   // how far the palm must turn to the ground: 0 = hand held normally, 1 = palm exactly facing down (0.85 = within about 30 degrees)
        [SerializeField] private float heightAboveHand = 0.17f;  // how high the menu floats above your hand (metres)

        // Which side of the controller your palm is on. If the menu opens when your palm faces the SKY
        // instead of the ground, change this to (-1, 0, 0).
        [SerializeField] private Vector3 palmSide = new Vector3(1f, 0f, 0f);

        private Transform head;   // the player's head (the VR camera)
        private Transform hand;   // the left controller
        private bool palmIsDown;  // remembers if the palm is turned down, so the menu does not flicker

        private void Start()
        {
            head = Camera.main.transform;
            hand = transform.parent;
        }

        private void LateUpdate()
        {
            // float straight above the hand, even when the wrist is turned
            transform.position = hand.position + Vector3.up * heightAboveHand;

            // always turn the menu so it faces the player
            Vector3 toMenu = transform.position - head.position;
            transform.rotation = Quaternion.LookRotation(toMenu);

            // 1. is the player looking at the menu?
            bool lookingAtIt = Vector3.Angle(head.forward, toMenu) < lookAngle;

            // 2. is the palm turned towards the ground, like when you check a watch?
            //    (1 = palm exactly facing the ground, 0 = palm facing sideways, -1 = palm facing the sky)
            float palmFacingGround = Vector3.Dot(hand.TransformDirection(palmSide), Vector3.down);
            if (palmFacingGround > turnAmount) palmIsDown = true;                  // turned far enough: yes
            else if (palmFacingGround < turnAmount - 0.15f) palmIsDown = false;    // turned clearly back: no

            menuCanvas.SetActive(lookingAtIt && palmIsDown);
        }
    }
}
