using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TourMenu : MonoBehaviour
{
    public GameObject panel;
    public Button[] stopButtons; // the 8 rows in the list
    public Button[] stopDots;    // the 8 numbered dots on the map
    public Button teleportButton;
    public Button walkButton;
    public Transform[] stops;
    public CharacterController player;
    public PlayerMovement movement;
    public MouseLook look;
    public WalkPath walkPath;
    public RectTransform currentPosition;
    int selected;

    private void Start()
    {
        for (int i = 0; i < stopButtons.Length; i++)
        {
            int number = i; // each button needs its own copy of i
            stopButtons[i].onClick.AddListener(() => Select(number));
            stopDots[i].onClick.AddListener(() => Select(number));
        }
        Select(0);
        teleportButton.onClick.AddListener(Teleport);
        walkButton.onClick.AddListener(Walk);
        panel.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.M) && Panels.CanUse(panel))
        {
            Show(!panel.activeSelf);
        }
        if (panel.activeSelf)
        {
            MoveDot();
        }
    }

    private void Select(int number)
    {
        selected = number;
        Color gold = new Color32(199, 158, 76, 255);
        Color grey = new Color32(49, 64, 74, 255);
        Color paleGold = new Color32(245, 214, 140, 255);
        Color red = new Color32(226, 58, 50, 255);

        for (int i = 0; i < stopButtons.Length; i++)
        {
            bool on = i == selected;
            stopButtons[i].image.color = on ? gold : grey;
            stopButtons[i].GetComponentInChildren<TMP_Text>().color = on ? Color.black : Color.white;
            stopDots[i].transform.localScale = Vector3.one * (on ? 1.4f : 1f);
            stopDots[i].image.color = on ? red : paleGold;
            stopDots[i].GetComponentInChildren<TMP_Text>().color = on ? Color.white : new Color32(20, 26, 31, 255);
        }
    }

    private void Show(bool open)
    {
        Panels.open = open ? panel : null;
        panel.SetActive(open);
        look.enabled = !open;
        movement.enabled = !open;
        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
    }

    private void Teleport()
    {
        Transform stop = stops[selected];
        walkPath.target = null;
        player.enabled = false; // Character controller block the jump, so disable it
        player.transform.SetPositionAndRotation(stop.position, stop.rotation);
        player.enabled = true;
        Show(false);
    }
    private void Walk()
    {
        walkPath.target = stops[selected];
        Show(false);
    }

    private void MoveDot()
    {
        Vector3 position = player.transform.position;
        float accross = Mathf.InverseLerp(46f, -46f, position.x);
        float up = 1 - Mathf.InverseLerp(-42f, 100f, position.z);
        currentPosition.anchorMin = currentPosition.anchorMax = new Vector2(accross, up);
    }
}
