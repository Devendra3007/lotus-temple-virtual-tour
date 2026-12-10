using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace LotusTemple
{
    // Lets the player swing a door by grabbing it and moving their hand.
    // Put this on a door leaf, together with a Collider and an XR Simple Interactable.
    // The leaf's pivot point is the hinge, so we only have to rotate the leaf.
    [RequireComponent(typeof(XRBaseInteractable))]
    public class HingedDoor : MonoBehaviour
    {
        [SerializeField] private float outwardSign = 1f; // 1 or -1: which way the door swings open
        [SerializeField] private float maxAngle = 100f;  // the door can open this many degrees

        private XRBaseInteractable interactable;
        private Quaternion closedRotation;
        private float currentAngle;
        private float grabOffset;

        private void Awake()
        {
            interactable = GetComponent<XRBaseInteractable>();
            closedRotation = transform.localRotation; // remember the closed position
        }

        private void OnEnable()  { interactable.selectEntered.AddListener(OnGrab); }
        private void OnDisable() { interactable.selectEntered.RemoveListener(OnGrab); }

        // When the player grabs the door, remember how far it was from the hand so it does not jump.
        private void OnGrab(SelectEnterEventArgs args)
        {
            grabOffset = currentAngle - HandAngle();
        }

        // The angle of the hand around the hinge, seen from above. 0 = along the closed door.
        private float HandAngle()
        {
            Transform hand = interactable.firstInteractorSelecting.GetAttachTransform(interactable);
            Vector3 fromHinge = transform.parent.InverseTransformPoint(hand.position) - transform.localPosition;
            fromHinge.y = 0f;
            Vector3 closedEdge = closedRotation * (Vector3.left * outwardSign); // hinge towards the free edge
            return Vector3.SignedAngle(closedEdge, fromHinge, Vector3.up) * outwardSign;
        }

        private void Update()
        {
            if (interactable.isSelected) // while held, follow the hand
                currentAngle = Mathf.Clamp(HandAngle() + grabOffset, 0f, maxAngle);

            transform.localRotation = closedRotation * Quaternion.Euler(0f, currentAngle * outwardSign, 0f);
        }
    }
}
