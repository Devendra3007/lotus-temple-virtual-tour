using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace LotusTemple
{
    // If a visitor drops the book somewhere and walks away, put it back on its stand after a few seconds.
    // Put this on the book, next to the XR Grab Interactable.
    [RequireComponent(typeof(XRGrabInteractable))]
    public class ReturnToStand : MonoBehaviour
    {
        [SerializeField] private float secondsAway = 8f; // how long the book may lie around before it goes home

        private XRGrabInteractable interactable;
        private Rigidbody body;
        private Vector3 homePosition;
        private Quaternion homeRotation;
        private float timeAway;

        private void Awake()
        {
            interactable = GetComponent<XRGrabInteractable>();
            body = GetComponent<Rigidbody>();
            homePosition = transform.position;   // the spot on the stand where the book starts
            homeRotation = transform.rotation;
        }

        private void Update()
        {
            bool isHome = Vector3.Distance(transform.position, homePosition) < 0.2f;

            if (interactable.isSelected || isHome) { timeAway = 0f; return; } // in a hand, or already on the stand

            timeAway += Time.deltaTime;
            if (timeAway < secondsAway) return;

            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            transform.SetPositionAndRotation(homePosition, homeRotation);
            timeAway = 0f;
        }
    }
}
