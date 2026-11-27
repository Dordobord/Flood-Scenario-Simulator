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
    private const float MinVolumeDb = -80f;
    private const float MaxVolumeDb = 0f;

    private List <Resolution> resolutions = new List<Resolution>();
    public TMP_Dropdown resolutionDropdown;

    public Toggle fullscreenToggle;

    [SerializeField] private Slider MasterSlider;
    [SerializeField] private Slider MusicSlider;
    [SerializeField] private Slider AmbienceSlider;
    [SerializeField] private Slider EffectsSlider;
    public AudioMixer audioMixer;

    // Settings must start hidden even if its box is ticked in the scene.
    // At load the scene is not marked loaded yet (or, when pressing Play inside
    // the scene in the Editor, it is the very first frame), so this only hides it
    // at load. When the Settings button opens it later, it stays open.
    private void Awake()
    {
        bool sceneStarting = !gameObject.scene.isLoaded || Time.frameCount <= 1;
        if (sceneStarting) gameObject.SetActive(false);
    }

    private void Start()
    {
        InitializeResolutionDropdown();
        resolutionDropdown.onValueChanged.AddListener(SetResolution);

        fullscreenToggle.SetIsOnWithoutNotify(Screen.fullScreen);
        fullscreenToggle.onValueChanged.AddListener(SetFullscreen);

        SetVolumeSliders();
    }

    // The pause menu copies of this prefab have no slider events and a 0 to 1 range,
    // so set the decibel range and connect each slider here for every scene.
    private void SetupVolumeSlider(Slider slider, UnityEngine.Events.UnityAction onChange)
    {
        slider.minValue = MinVolumeDb;
        slider.maxValue = MaxVolumeDb;
        slider.onValueChanged.AddListener(value => onChange());
    }

    private void InitializeResolutionDropdown()
    {
        resolutions.Clear();
        List<string> options = new List<string>();
        int currentIndex = 0;

        foreach (Resolution res in Screen.resolutions)
        {
            if (resolutions.Exists(r => r.width == res.width && r.height == res.height))
                continue;

            if (res.width == Screen.width && res.height == Screen.height)
                currentIndex = resolutions.Count;

            resolutions.Add(res);
            options.Add(res.width + " x " + res.height);
        }

        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(options);
        resolutionDropdown.SetValueWithoutNotify(currentIndex);
        resolutionDropdown.RefreshShownValue();
    }

    public void SetResolution(int resolutionIndex)
    {
        if (resolutionIndex < 0 || resolutionIndex >= resolutions.Count) return;

        Resolution res = resolutions[resolutionIndex];
        Screen.SetResolution(res.width, res.height, Screen.fullScreen);
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }

    private void SetVolumeSliders()
    {
        if (!PlayerPrefs.HasKey("MasterVolume"))
            PlayerPrefs.SetFloat("MasterVolume", MaxVolumeDb);

        if (!PlayerPrefs.HasKey("MusicVolume"))
            PlayerPrefs.SetFloat("MusicVolume", MaxVolumeDb);

        if (!PlayerPrefs.HasKey("AmbienceVolume"))
            PlayerPrefs.SetFloat("AmbienceVolume", MaxVolumeDb);

        if (!PlayerPrefs.HasKey("EffectsVolume"))
            PlayerPrefs.SetFloat("EffectsVolume", MaxVolumeDb);

        PlayerPrefs.Save();

        // Read the saved volumes first: changing a slider's range can fire its events
        // and overwrite the saved value before it is loaded.
        float master = PlayerPrefs.GetFloat("MasterVolume");
        float music = PlayerPrefs.GetFloat("MusicVolume");
        float ambience = PlayerPrefs.GetFloat("AmbienceVolume");
        float effects = PlayerPrefs.GetFloat("EffectsVolume");

        SetupVolumeSlider(MasterSlider, ChangeMasterVolume);
        SetupVolumeSlider(MusicSlider, ChangeMusicVolume);
        SetupVolumeSlider(AmbienceSlider, ChangeAmbienceVolume);
        SetupVolumeSlider(EffectsSlider, ChangeEffectsVolume);

        LoadVolume(master, music, ambience, effects);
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

    private void LoadVolume(float master, float music, float ambience, float effects)
    {
        MasterSlider.SetValueWithoutNotify(master);
        MusicSlider.SetValueWithoutNotify(music);
        AmbienceSlider.SetValueWithoutNotify(ambience);
        EffectsSlider.SetValueWithoutNotify(effects);

        ChangeMasterVolume();
        ChangeMusicVolume();
        ChangeAmbienceVolume();
        ChangeEffectsVolume();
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
