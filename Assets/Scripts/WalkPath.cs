using UnityEngine;
using System.Collections.Generic;

public class WalkPath : MonoBehaviour
{
    public Transform target;
    public Transform player;
    public Transform stairs;
    LineRenderer line;

    private void Start()
    {
        line = GetComponent<LineRenderer>();
    }

    private void Update()
    {
        if(target != null && Vector3.Distance(player.position, target.position) < 2f)
        {
            target = null; // arrived
        }

        line.enabled = target != null;
        if (target == null) return;

        List<Vector3> points = new List<Vector3>();
        points.Add(player.position);
        AddStairs(points);
        points.Add(target.position);
        line.positionCount = points.Count;

        for (int i=0; i < points.Count; i++)
        {
            line.SetPosition(i, points[i] + Vector3.up * 0.1f);
        }
        line.material.mainTextureOffset = new Vector2(-Time.time * 1.5f, 0f);
    }

    private void AddStairs(List<Vector3> points)
    {
        float floor = player.position.y;
        if (target.position.y > floor + 1f)
        {
            for (int i = 0; i < stairs.childCount; i++)
            {
                Vector3 step = stairs.GetChild(i).position;
                if (step.y > floor - 0.3f) points.Add(step);
            }
        }
        else if(target.position.y < floor - 1f)
        {
            for (int i = stairs.childCount - 1; i >= 0; i--)
            {
                Vector3 step = stairs.GetChild(i).position;
                if (step.y < floor + 0.3f) points.Add(step);
            }
        }
    }

}
