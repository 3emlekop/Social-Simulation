using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TMP_Dropdown languageDropdown;
    [SerializeField] private Toggle darkModeToggle;
    [SerializeField] private Toggle autosavingToggle;
    [SerializeField] private AudioMixer masterMixer;

    private Dictionary<int, string> languageIndices = new()
    {
        {0, "EN"},
        {1, "UK"}
    };

    private void Awake()
    {
        volumeSlider.onValueChanged.AddListener(SetVolume);
        languageDropdown.onValueChanged.AddListener(SetLanguage);
        darkModeToggle.onValueChanged.AddListener(SetDarkMode);
        autosavingToggle.onValueChanged.AddListener(SetAutosaving);
    }

    private void Start()
    {
        volumeSlider.value = SceneLoader.Instance.GlobalData.volume;
        for (byte i = 0; i < languageIndices.Count; i++)
        {
            if (languageIndices[i] == SceneLoader.Instance.GlobalData.language)
            {
                languageDropdown.value = i;
            }
        }
        darkModeToggle.isOn = SceneLoader.Instance.GlobalData.darkMode;
        autosavingToggle.isOn = SceneLoader.Instance.GlobalData.autosaving;
    }

    private void OnDestroy()
    {
        volumeSlider.onValueChanged.RemoveListener(SetVolume);
        languageDropdown.onValueChanged.RemoveListener(SetLanguage);
        darkModeToggle.onValueChanged.RemoveListener(SetDarkMode);
        autosavingToggle.onValueChanged.RemoveListener(SetAutosaving);
    }

    private void SetVolume(float value)
    {
        SceneLoader.Instance.GlobalData.volume = value;
        masterMixer.SetFloat("MasterVol", Mathf.Log10(value) * 20);
    }

    private void SetLanguage(int value)
    {
        SceneLoader.Instance.GlobalData.language = languageIndices[value];
        ApplySettings();
    }

    private void SetDarkMode(bool state)
    {
        SceneLoader.Instance.GlobalData.darkMode = state;
        ApplySettings();
    }

    private void SetAutosaving(bool state)
    {
        SceneLoader.Instance.GlobalData.autosaving = state;
    }

    public void ApplySettings()
    {
        SaveParser.WriteGlobalData(SceneLoader.Instance.GlobalData);
    }
}
