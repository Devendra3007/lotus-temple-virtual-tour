using System.Collections.Generic;
using UnityEngine;

namespace LotusTemple
{
    // Draws a line of moving arrows on the ground from the player to a stop.
    // Put this on an object that has a Line Renderer. The menu sets "target" when you press Walk.
    [RequireComponent(typeof(LineRenderer))]
    public class WalkPath : MonoBehaviour
    {
        public Transform target;                                 // where the arrows point to (empty = no arrows)

        [SerializeField] private Transform player;               // the XR Origin. Its height is the floor under your feet
        [SerializeField] private Transform stairs;               // empty points going up the stairs, from the bottom to the top
        [SerializeField] private float arrivedDistance = 2f;     // closer than this to the stop = hide the arrows
        [SerializeField] private float arrowSpeed = 1.5f;        // how fast the arrows slide along the line

        private LineRenderer line;

        private void Awake()
        {
            line = GetComponent<LineRenderer>();
        }

        private void Update()
        {
            // Show the line only while we have a target that is not reached yet.
            Vector3 head = Camera.main.transform.position;
            line.enabled = target != null && Vector3.Distance(head, target.position) > arrivedDistance;
            if (!line.enabled) return;

            // The points of the line: the player's feet, then the stairs (if the stop is on another floor), then the stop.
            Vector3 feet = new Vector3(head.x, player.position.y, head.z);
            List<Vector3> points = new List<Vector3>();
            points.Add(feet);
            AddStairs(points, feet.y, target.position.y);
            points.Add(target.position);

            // Draw it a little above the ground.
            line.positionCount = points.Count;
            for (int i = 0; i < points.Count; i++)
            {
                line.SetPosition(i, points[i] + Vector3.up * 0.1f);
            }

            // Slide the arrows along the line.
            line.material.mainTextureOffset = new Vector2(-Time.time * arrowSpeed, 0f);
        }

        // If the stop is more than 1 metre higher or lower than the player, go via the stairs.
        private void AddStairs(List<Vector3> points, float floorHeight, float stopHeight)
        {
            if (stopHeight > floorHeight + 1f)   // going up: bottom to top, skipping points we are already above
            {
                for (int i = 0; i < stairs.childCount; i++)
                {
                    if (stairs.GetChild(i).position.y > floorHeight - 0.3f) points.Add(stairs.GetChild(i).position);
                }
            }
            else if (stopHeight < floorHeight - 1f)   // going down: top to bottom, skipping points we are already below
            {
                for (int i = stairs.childCount - 1; i >= 0; i--)
                {
                    if (stairs.GetChild(i).position.y < floorHeight + 0.3f) points.Add(stairs.GetChild(i).position);
                }
            }
        }
    }
}
