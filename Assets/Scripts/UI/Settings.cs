using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class Settings : MonoBehaviour
{
    public static readonly string[] VolumeNames = { "MasterVolume", "MusicVolume", "AmbienceVolume", "EffectsVolume" };

    private List <Resolution> resolutions = new List<Resolution>();
    public TMP_Dropdown resolutionDropdown;

    public Toggle fullscreenToggle;
    bool isFullscreen;

    [SerializeField] private Slider MasterSlider;
    [SerializeField] private Slider MusicSlider;
    [SerializeField] private Slider AmbienceSlider;
    [SerializeField] private Slider EffectsSlider;
    public AudioMixer audioMixer;
    private void Start()
    {
        InitializeResolutionDropdown();
        resolutionDropdown.onValueChanged.AddListener(SetResolution);

        isFullscreen = true;

        SetVolumeSliders();
    }

    void LoadSettings()
    {
        int Index = PlayerPrefs.GetInt("resolution");
        PlayerPrefs.GetInt("resolution"); 
        SetResolution(Index);
    }
    private void InitializeResolutionDropdown()
    {
        resolutions.Clear();
        List<string> options = new List<string>();

        foreach(Resolution res in Screen.resolutions)
        {
            if(resolutions.Exists(r => r.width == res.width && r.height == res.height))
                continue;

            resolutions.Add(res);
            options.Add(res.width + " x " + res.height);
        }

        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(options);
    }

    public void SetResolution(int resolutionIndex)
    {
        Resolution res = resolutions[resolutionIndex];
        Screen.SetResolution(res.width, res.height, Screen.fullScreen);
        resolutionDropdown.value = resolutionIndex;
        Screen.fullScreen = true;
        PlayerPrefs.SetInt("resolution", resolutionIndex);
    }

    public void ChangeFullscreen()
    {
        isFullscreen = !isFullscreen;
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt("fullscreen", isFullscreen ? 1 : 0);
    }

    private void SetVolumeSliders()
    {
        if (!PlayerPrefs.HasKey("MasterVolume"))
            PlayerPrefs.SetFloat("MasterVolume", 1f);

        if (!PlayerPrefs.HasKey("MusicVolume"))
            PlayerPrefs.SetFloat("MusicVolume", 1f);

        if (!PlayerPrefs.HasKey("AmbienceVolume"))
            PlayerPrefs.SetFloat("AmbienceVolume", 1f);

        if (!PlayerPrefs.HasKey("EffectsVolume"))
            PlayerPrefs.SetFloat("EffectsVolume", 1f);

        PlayerPrefs.Save();

        LoadVolume();
    }
    public void ChangeMasterVolume()
    {
        ChangeVolume("MasterVolume", MasterSlider.value);
    }

    public void ChangeMusicVolume()
    {
        ChangeVolume("MusicVolume", MusicSlider.value);
    }

    public void ChangeAmbienceVolume()
    {
        ChangeVolume("AmbienceVolume", AmbienceSlider.value);
    }

    public void ChangeEffectsVolume()
    {
        ChangeVolume("EffectsVolume", EffectsSlider.value);
    }

    private void LoadVolume()
    {
        MasterSlider.value = PlayerPrefs.GetFloat("MasterVolume");
        MusicSlider.value = PlayerPrefs.GetFloat("MusicVolume");
        AmbienceSlider.value = PlayerPrefs.GetFloat("AmbienceVolume");
        EffectsSlider.value = PlayerPrefs.GetFloat("EffectsVolume");
    }

    private void ChangeVolume(string volumeName, float value)
    {
        audioMixer.SetFloat(volumeName, value);
        PlayerPrefs.SetFloat(volumeName, value);
    }

    private void OnDisable()
    {
        PlayerPrefs.Save();
    }
}
