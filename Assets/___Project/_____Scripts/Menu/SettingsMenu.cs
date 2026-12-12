using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [Header("UI —сылки")]
    [SerializeField] private Slider _sensitivitySlider;
    [SerializeField] private GameObject _settingsPanel;

    [SerializeField] private GameObject _menu;

    [SerializeField] private PlayerController _player;

    void Start()
    {
        float savedSens = PlayerPrefs.GetFloat("MouseSens", 0.15f);
        _sensitivitySlider.value = savedSens;

        if (_player != null)
        {
            _player.SetSensitivity(savedSens);
        }

        _sensitivitySlider.onValueChanged.AddListener(UpdateSensitivity);
    }

    private void UpdateSensitivity(float value)
    {
        PlayerPrefs.SetFloat("MouseSens", value);
        if (_player != null) _player.SetSensitivity(value);
    }

    public void OpenMenu()
    {
        _settingsPanel.SetActive(true);

        if (_menu != null) _menu.SetActive(false);

        if (_player != null)
        {
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void CloseMenu()
    {
        _settingsPanel.SetActive(false);

        if (_menu != null) _menu.SetActive(true);
    }
}