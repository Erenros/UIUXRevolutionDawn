//using System;
//using UnityEngine;
//using UnityEngine.UI;

//[DisallowMultipleComponent]
//public class MenuOptionsController : MonoBehaviour
//{
//    [Header("Audio Settings")]
//    public AudioSettingsUI audioSettings;

//    [Header("Save")]
//    public Button SaveConfigButton;

//    private void Start()
//    {
//        if (SaveConfigButton != null)
//            SaveConfigButton.onClick.AddListener(SaveCurrentConfig);

//#if UNITY_2023_2_OR_NEWER
//        if (audioSettings == null)
//            audioSettings = UnityEngine.Object.FindFirstObjectByType<AudioSettingsUI>();
//#else
//        if (audioSettings == null)
//            audioSettings = FindObjectOfType<AudioSettingsUI>();
//#endif

//        ApplyFromStore();
//    }

//    private void OnEnable()
//    {
//        ApplyFromStore();
//    }

//    private void ApplyFromStore()
//    {
//        var cfg = OptionsConfigStore.Current;

//        if (audioSettings != null)
//        {
//            if (audioSettings.masterSlider != null) audioSettings.masterSlider.value = Mathf.Clamp01(cfg.masterVolume);
//            if (audioSettings.musicSlider != null) audioSettings.musicSlider.value = Mathf.Clamp01(cfg.musicVolume);
//            if (audioSettings.sfxSlider != null) audioSettings.sfxSlider.value = Mathf.Clamp01(cfg.sfxVolume);

//            if (audioSettings.soundToggle != null)
//            {
//                bool toggleState = audioSettings.invertSoundToggle ? !cfg.soundEnabled : cfg.soundEnabled;
//                audioSettings.soundToggle.isOn = toggleState;
//            }

//            if (audioSettings.musicSource != null)
//            {
//                audioSettings.musicSource.volume = Mathf.Clamp01(cfg.musicVolume) * Mathf.Clamp01(cfg.masterVolume);
//                if (cfg.soundEnabled && !audioSettings.musicSource.isPlaying && audioSettings.musicSource.clip != null)
//                    audioSettings.musicSource.Play();
//                if (!cfg.soundEnabled && audioSettings.musicSource.isPlaying)
//                    audioSettings.musicSource.Pause();
//            }
//        }
//    }

//    public void SaveCurrentConfig()
//    {
//        var cfg = OptionsConfigStore.Current;

//        if (audioSettings != null)
//        {
//            cfg.masterVolume = audioSettings.masterSlider != null ? audioSettings.masterSlider.value : AudioListener.volume;
//            cfg.musicVolume = audioSettings.musicSlider != null ? audioSettings.musicSlider.value : 1f;
//            cfg.sfxVolume = audioSettings.sfxSlider != null ? audioSettings.sfxSlider.value : 1f;

//            if (audioSettings.soundToggle != null)
//                cfg.soundEnabled = audioSettings.invertSoundToggle ? !audioSettings.soundToggle.isOn : audioSettings.soundToggle.isOn;
//        }

//        OptionsConfigStore.Save(cfg);
//    }
//}
