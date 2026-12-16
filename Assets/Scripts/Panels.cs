using UnityEngine;

public static class Panels 
{
    public static GameObject open; // null when nothing is open

    public static bool CanUse(GameObject panel)
    {
        return open == null || open == panel;
    }
}
