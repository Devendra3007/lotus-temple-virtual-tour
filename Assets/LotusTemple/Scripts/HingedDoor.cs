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
        [SerializeField] private float outwardSign = 1f; // 1 or -1: which side of the hinge the door hangs on
        [SerializeField] private float maxAngle = 100f;  // the door can swing this many degrees, in or out

        private XRBaseInteractable interactable;
        private Quaternion closedRotation;
        private float currentAngle;
        private float grabOffset;
        private float speed;        // degrees per second
        private AudioSource sound;  // optional: an Audio Source on the same leaf

        private void Awake()
        {
            interactable = GetComponent<XRBaseInteractable>();
            sound = GetComponent<AudioSource>();
            closedRotation = transform.localRotation; // remember the closed position
        }

        private void OnEnable()  { interactable.selectEntered.AddListener(OnGrab); }
        private void OnDisable() { interactable.selectEntered.RemoveListener(OnGrab); }

        // When the player grabs the door, remember how far it was from the hand so it does not jump.
        private void OnGrab(SelectEnterEventArgs args)
        {
            grabOffset = currentAngle - HandAngle();
            speed = 0f;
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
            float before = currentAngle;

            if (interactable.isSelected) // while held, follow the hand (positive = out, negative = in)
            {
                float target = Mathf.Clamp(HandAngle() + grabOffset, -maxAngle, maxAngle);
                float handSpeed = (target - currentAngle) / Mathf.Max(Time.deltaTime, 0.001f);
                speed = Mathf.Lerp(speed, handSpeed, 0.3f); // smoothed, so a quick flick is remembered
                currentAngle = target;
            }
            else // let go: keep swinging for a moment, then slow down and stop, like a real door
            {
                currentAngle = Mathf.Clamp(currentAngle + speed * Time.deltaTime, -maxAngle, maxAngle);
                speed *= Mathf.Exp(-5f * Time.deltaTime);
                if (Mathf.Abs(currentAngle) >= maxAngle) speed = 0f;
            }

            // A soft "thud" when the door arrives back at the closed position
            if (Mathf.Abs(before) > 2f && Mathf.Abs(currentAngle) <= 2f && sound != null && !sound.isPlaying)
                sound.Play();

            transform.localRotation = closedRotation * Quaternion.Euler(0f, currentAngle * outwardSign, 0f);
        }
    }
}

