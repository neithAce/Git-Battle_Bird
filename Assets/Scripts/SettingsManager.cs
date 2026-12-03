using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [Header("Volume")]
    public Slider masterVolumeSlider;

    [Header("Control Mode")]
    public Toggle keyboardToggle;
    public Toggle mouseToggle;

    [Header("Mouse Sensitivity")]
    public Slider mouseSensitivitySlider;

    private void Start()
    {
        LoadSettings();
        masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
        mouseSensitivitySlider.onValueChanged.AddListener(SetMouseSensitivity);
        keyboardToggle.onValueChanged.AddListener(SetKeyboardMode);
        mouseToggle.onValueChanged.AddListener(SetMouseMode);
    }

    private void LoadSettings()
    {
        float volume = PlayerPrefs.GetFloat("MasterVolume", 0.75f);
        float sensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 5f);
        int controlMode = PlayerPrefs.GetInt("ControlMode", 0);
        masterVolumeSlider.SetValueWithoutNotify(volume);
        mouseSensitivitySlider.SetValueWithoutNotify(sensitivity);
        AudioListener.volume = volume;
        keyboardToggle.SetIsOnWithoutNotify(controlMode == 0);
        mouseToggle.SetIsOnWithoutNotify(controlMode == 1);
        mouseSensitivitySlider.interactable = (controlMode == 1);
    }

    public void SetMasterVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat("MasterVolume", volume);
    }

    public void SetMouseSensitivity(float sensitivity)
    {
        PlayerPrefs.SetFloat("MouseSensitivity", sensitivity);
        PlayerPrefs.Save();
    }

    public void SetKeyboardMode(bool isOn)
    {
        if (!isOn)
        {
            return;
        }

        PlayerPrefs.SetInt("ControlMode", 0);
        mouseSensitivitySlider.interactable = false;
    }

    public void SetMouseMode(bool isOn)
    {
        if (!isOn)
        {
            return;
        }

        PlayerPrefs.SetInt("ControlMode", 1);
        mouseSensitivitySlider.interactable = true;
    }
}
