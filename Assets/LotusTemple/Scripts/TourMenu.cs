using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

namespace LotusTemple
{
    // The brain of the wrist menu. Put this on the menu's Canvas.
    // Pick a stop in the drop-down, then press Teleport or Walk.
    public class TourMenu : MonoBehaviour
    {
        [SerializeField] private Transform[] stops;                // the 8 StopAnchor objects, in the same order as the drop-down list
        [SerializeField] private TMP_Dropdown stopDropdown;        // the list of stops (its entries are typed in the Inspector)
        [SerializeField] private TeleportationProvider teleporter; // moves the player when we teleport
        [SerializeField] private WalkPath walkPath;                // draws the arrows on the ground

        [Header("The small map")]
        [SerializeField] private RectTransform mapDot;             // the blue dot that shows where you are
        [SerializeField] private Vector2 mapTopLeft = new Vector2(46f, -42f);       // world position (x, z) of the map's top-left corner
        [SerializeField] private Vector2 mapBottomRight = new Vector2(-46f, 100f);  // world position (x, z) of the map's bottom-right corner

        // The "Teleport" button.
        public void Teleport()
        {
            walkPath.target = null;   // no arrows needed any more

            Transform stop = stops[stopDropdown.value];
            TeleportRequest request = new TeleportRequest();
            request.destinationPosition = stop.position;
            request.destinationRotation = stop.rotation;
            request.matchOrientation = MatchOrientation.TargetUpAndForward;
            teleporter.QueueTeleportRequest(request);
        }

        // The "Walk" button: show arrows on the ground that point to the stop.
        public void Walk()
        {
            walkPath.target = stops[stopDropdown.value];
        }

        // Every frame (only while the menu is visible): move the blue dot to where the player is on the map.
        private void Update()
        {
            Vector3 player = Camera.main.transform.position;
            float across = Mathf.InverseLerp(mapTopLeft.x, mapBottomRight.x, player.x);   // 0 = left edge of the map, 1 = right edge
            float down = Mathf.InverseLerp(mapTopLeft.y, mapBottomRight.y, player.z);     // 0 = top edge, 1 = bottom edge
            mapDot.anchorMin = mapDot.anchorMax = new Vector2(across, 1f - down);
            mapDot.anchoredPosition = Vector2.zero;
        }
    }
}
