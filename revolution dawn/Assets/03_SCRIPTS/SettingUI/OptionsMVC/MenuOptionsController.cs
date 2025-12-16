using UnityEngine;
using UnityEngine.UI;
using System;

[DisallowMultipleComponent]
public class MenuOptionsController : MonoBehaviour
{
    [Header("UI References")]
    public AudioSettingsUIComponent audioSettingsUIComponent;
    public Button SaveConfigButton;

    private void Start()
    {
        if (SaveConfigButton != null)
            SaveConfigButton.onClick.AddListener(SaveCurrentConfig);

        InitializeUIReferences();

        if (audioSettingsUIComponent != null)
        {
            audioSettingsUIComponent.soundToggle.onValueChanged.AddListener(OnToggleSoundChanged);
            audioSettingsUIComponent.masterSlider.onValueChanged.AddListener(OnMasterSliderChanged);
            audioSettingsUIComponent.musicSlider.onValueChanged.AddListener(OnMusicSliderChanged);
            audioSettingsUIComponent.sfxSlider.onValueChanged.AddListener(OnSFXSliderChanged);
        }

        OptionsConfigStoreModel.OnConfigLoaded += ApplyConfigToGame;
        OptionsConfigStoreModel.OnConfigSaved += ApplyConfigToGame;

        ApplyConfigToUI(OptionsConfigStoreModel.Current);
        ApplyConfigToGame(OptionsConfigStoreModel.Current);
    }

    private void OnDestroy()
    {
        OptionsConfigStoreModel.OnConfigLoaded -= ApplyConfigToGame;
        OptionsConfigStoreModel.OnConfigSaved -= ApplyConfigToGame;
    }

    private void InitializeUIReferences()
    {
#if UNITY_2023_2_OR_NEWER
        if (audioSettingsUIComponent == null)
            audioSettingsUIComponent = UnityEngine.Object.FindFirstObjectByType<AudioSettingsUIComponent>();
#else
        if (audioSettingsUIComponent == null)
            audioSettingsUIComponent = FindObjectOfType<AudioSettingsUIComponent>();
#endif
    }

    private void ApplyConfigToUI(OptionsConfigModel cfg)
    {
        if (audioSettingsUIComponent != null)
        {
            audioSettingsUIComponent.SetUIValues(
                cfg.soundEnabled,
                cfg.masterVolume,
                cfg.musicVolume,
                cfg.sfxVolume);
        }
    }

    private void ApplyConfigToGame(OptionsConfigModel cfg)
    {
        AudioListener.volume = Mathf.Clamp01(cfg.masterVolume);
        AudioListener.pause = !cfg.soundEnabled;

        if (audioSettingsUIComponent != null)
            audioSettingsUIComponent.ApplyAudioSources(cfg.soundEnabled, cfg.masterVolume, cfg.musicVolume, cfg.sfxVolume);
    }

    private void OnToggleSoundChanged(bool isOn)
    {
        var cfg = OptionsConfigStoreModel.Current;
        cfg.soundEnabled = audioSettingsUIComponent.invertSoundToggle ? !isOn : isOn;
        ApplyConfigToGame(cfg);
    }

    private void OnMasterSliderChanged(float value)
    {
        var cfg = OptionsConfigStoreModel.Current;
        cfg.masterVolume = Mathf.Clamp01(value);
        ApplyConfigToGame(cfg);
    }

    private void OnMusicSliderChanged(float value)
    {
        var cfg = OptionsConfigStoreModel.Current;
        cfg.musicVolume = Mathf.Clamp01(value);
        ApplyConfigToGame(cfg);
    }

    private void OnSFXSliderChanged(float value)
    {
        var cfg = OptionsConfigStoreModel.Current;
        cfg.sfxVolume = Mathf.Clamp01(value);
        ApplyConfigToGame(cfg);
    }

    public void SaveCurrentConfig()
    {
        OptionsConfigStoreModel.Save(OptionsConfigStoreModel.Current);
    }
}