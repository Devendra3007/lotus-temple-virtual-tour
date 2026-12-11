using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class Crosshair : MonoBehaviour
{
    private const string SIZE_KEY = "crosshairSize";
    private const string COLOR_KEY = "crosshairColor";
    private Image image;
   
    public Slider sizeSlider;
    public Image preview;
    public Color[] colors;

    private void Start()
    {
        image = GetComponent<Image>();
        float size = PlayerPrefs.GetFloat(SIZE_KEY, 1f);
        sizeSlider.value = size;
        SetSize(size);
        sizeSlider.onValueChanged.AddListener(SetSize);
        SetColor(PlayerPrefs.GetInt(COLOR_KEY, 0));
    }
    public void SetSize(float size)
    {
        transform.localScale = Vector3.one * size;
        preview.transform.localScale = Vector3.one * size;
        PlayerPrefs.SetFloat(SIZE_KEY, size);
    }
    public void SetColor(int index)
    {
        image.color = colors[index];
        preview.color = colors[index];
        PlayerPrefs.SetInt(COLOR_KEY, index);
    }
}
