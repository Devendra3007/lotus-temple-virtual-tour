using UnityEngine;
using System.Collections.Generic;

public abstract class Interactable : MonoBehaviour
{
    public string label = "door"; // used in the hint "E: open door"
    public Color glowColor = new Color(0.5f, 0.38f, 0.12f); // a warm gold
    protected bool isOpen;

    List<Material> materials = new List<Material>();
    List<Color> originalGlow = new List<Color>();
    List<bool> wasEmissive = new List<bool>();

    protected abstract void OnOpen();
    protected abstract void OnClose();

    public virtual string Hint()
    {
        if (isOpen)
        {
            return $"E: close {label}";  
        }
        return $"E: open {label}";
    }

    public void HoverOn()
    {
        FindMaterials();
        for(int i=0; i< materials.Count; i++)
        {
            materials[i].EnableKeyword("_EMISSION");
            materials[i].SetColor("_EmissionColor", originalGlow[i] + glowColor);
        }
    }

    public void HoverOff()
    {
        for (int i = 0; i < materials.Count; i++)
        {
            materials[i].SetColor("_EmissionColor", originalGlow[i]);

            if (!wasEmissive[i])
            {
                materials[i].DisableKeyword("_EMISSION");
            }
        }
    }

    public void Toggle()
    {
        isOpen = !isOpen;

        if (isOpen) 
            OnOpen();
        else 
            OnClose();
    }

    public void CloseIfOpen()
    {
        if (isOpen)
        {
            isOpen = false;
            OnClose();
        }
    }

    void FindMaterials()
    {
        if (materials.Count > 0) return;

        foreach(Renderer r in GetComponentsInChildren<Renderer>())
        {
            foreach(Material m in r.materials)
            {
                materials.Add(m);
                originalGlow.Add(m.GetColor("_EmissionColor"));
                wasEmissive.Add(m.IsKeywordEnabled("_EMISSION"));
            }
        }
    }
}
