using System;
using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    private const string SPEED_KEY = "speed";
    private const string SENSITIVITY_KEY = "sensitivity";
    public GameObject panel;
    public Slider speedSlider;
    public Slider sensitivitySlider;
    public PlayerMovement movement;
    public MouseLook look;

    private void Start()
    {
        speedSlider.onValueChanged.AddListener(SpeedChanged);
        sensitivitySlider.onValueChanged.AddListener(SensitivityChanged);
        speedSlider.value = PlayerPrefs.GetFloat(SPEED_KEY, 3f);
        sensitivitySlider.value = PlayerPrefs.GetFloat(SENSITIVITY_KEY, 2f);
        panel.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            bool open = !panel.activeSelf;
            panel.SetActive(open);

            // pause walking and looking
            movement.enabled = !open; 
            look.enabled = !open;

            if (open)
            {
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
            }
        }
    }

    void SpeedChanged(float value)
    {
        PlayerPrefs.SetFloat(SPEED_KEY, value);
        movement.speed = value;
    }

    void SensitivityChanged(float value)
    {
        PlayerPrefs.SetFloat(SENSITIVITY_KEY, value);
        look.sensitivity = value;
    }
}
