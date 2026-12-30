using System.Collections;
using UnityEngine;

// A hall door with two leaves. Put it on Door_n (the parent), not on the leaves.
// Pressing E swings both leaves open; pressing E or Esc swings them shut.
// No Start or Awake here, see Docs/ScriptingStructure.md.
public class Door : Interactable
{
    [SerializeField] private Transform leftLeaf;
    [SerializeField] private Transform rightLeaf;
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float swingTime = 1f;

    private Quaternion leftClosed;
    private Quaternion rightClosed;
    private bool closedSaved;
    private Coroutine swing;

    protected override void OnOpen()
    {
        StartSwing(true);
    }

    protected override void OnClose()
    {
        StartSwing(false);
    }

    private void StartSwing(bool open)
    {
        SaveClosedRotations();
        if (swing != null) StopCoroutine(swing);
        swing = StartCoroutine(Swing(open));
    }

    // Remember how the leaves sit when closed, the first time the door is used.
    private void SaveClosedRotations()
    {
        if (closedSaved) return;
        if (leftLeaf == null) leftLeaf = transform.Find("Leaf_Left");
        if (rightLeaf == null) rightLeaf = transform.Find("Leaf_Right");
        if (leftLeaf != null) leftClosed = leftLeaf.localRotation;
        if (rightLeaf != null) rightClosed = rightLeaf.localRotation;
        closedSaved = true;
    }

    private IEnumerator Swing(bool open)
    {
        Quaternion leftTarget = open ? leftClosed * Quaternion.Euler(0f, openAngle, 0f) : leftClosed;
        Quaternion rightTarget = open ? rightClosed * Quaternion.Euler(0f, -openAngle, 0f) : rightClosed;
        Quaternion leftStart = leftLeaf != null ? leftLeaf.localRotation : Quaternion.identity;
        Quaternion rightStart = rightLeaf != null ? rightLeaf.localRotation : Quaternion.identity;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(swingTime, 0.01f);
            float eased = Mathf.SmoothStep(0f, 1f, t);
            if (leftLeaf != null) leftLeaf.localRotation = Quaternion.Slerp(leftStart, leftTarget, eased);
            if (rightLeaf != null) rightLeaf.localRotation = Quaternion.Slerp(rightStart, rightTarget, eased);
            yield return null;
        }

        if (!open) PlaySound();
        swing = null;
    }

    private void PlaySound()
    {
        AudioSource source = leftLeaf != null ? leftLeaf.GetComponent<AudioSource>() : null;
        if (source != null && source.clip != null) source.Play();
    }

    public override string Hint()
    {
        if (isOpen)
        {
            return $"E: close the {label}";
        }
        return $"E: open the {label}";
    }
}
