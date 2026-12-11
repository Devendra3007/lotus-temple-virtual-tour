using TMPro;
using UnityEngine;

public class HintDisplay : MonoBehaviour
{
    public Interactor interactor;
    public TMP_Text text;
    public GameObject box;

    private void Start()
    {
        interactor.OnHintChanged += ShowHint;
        ShowHint("");
    }

    void ShowHint(string hint)
    {
        text.text = hint;
        box.SetActive(hint != "");
    }
}
