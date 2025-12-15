using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class AudioSettingsUI : MonoBehaviour
{
    public Toggle soundToggle;
    public bool invertSoundToggle = true;
    public Slider masterSlider;
    public Slider musicSlider;
    public Slider sfxSlider;

    public AudioSource musicSource;
    public AudioSource[] sfxSources;

    private float musicVolume;
    private float sfxVolume;
    private float masterVolume;

    void Start()
    {
        if (soundToggle == null)
            soundToggle = Object.FindFirstObjectByType<Toggle>();

        if (musicSlider == null)
        {
            var sliders = Object.FindObjectsByType<Slider>(FindObjectsSortMode.None);
            musicSlider = sliders.FirstOrDefault(s => s != null && s.name.ToLower().Contains("music")) ?? Object.FindFirstObjectByType<Slider>();
        }

        if (sfxSlider == null)
        {
            var sliders = Object.FindObjectsByType<Slider>(FindObjectsSortMode.None);
            sfxSlider = sliders.FirstOrDefault(s => s != null && s.name.ToLower().Contains("sfx")) ?? Object.FindFirstObjectByType<Slider>();
        }

        if (masterSlider == null)
        {
            var sliders = Object.FindObjectsByType<Slider>(FindObjectsSortMode.None);
            masterSlider = sliders.FirstOrDefault(s => s != null && (s.name.ToLower().Contains("master") || s.name.ToLower().Contains("volume"))) ?? Object.FindFirstObjectByType<Slider>();
        }

        var allAudio = Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None)
            .Where(a => a != null).ToArray();


        var nonPlayerAudio = allAudio.Where(a => !(a.gameObject.CompareTag("Player"))).ToArray();
        var playerAudio = allAudio.Where(a => a.gameObject.CompareTag("Player")).ToArray();

        if (musicSource == null)
        {
            if (nonPlayerAudio.Length > 0)
            {
                foreach (var a in nonPlayerAudio)
                {
                    if (a == null) continue;
                    if (!string.IsNullOrEmpty(a.gameObject.name) && a.gameObject.name.ToLower().Contains("music"))
                    {
                        musicSource = a;
                        break;
                    }
                }

                if (musicSource == null)
                {
                    foreach (var a in nonPlayerAudio)
                    {
                        if (a == null) continue;
                        if (a.isPlaying && a.clip != null)
                        {
                            musicSource = a;
                            break;
                        }
                    }
                }

                if (musicSource == null)
                {
                    foreach (var a in nonPlayerAudio)
                    {
                        if (a == null) continue;
                        if (a.loop || a.clip != null)
                        {
                            musicSource = a;
                            break;
                        }
                    }
                }

            }
        }

        if (sfxSources == null || sfxSources.Length == 0)
        {
            var list = new System.Collections.Generic.List<AudioSource>();
            foreach (var a in allAudio)
            {
                if (a == null) continue;
                if (musicSource != null && a == musicSource) continue;
                list.Add(a);
            }

            if (list.Count > 0)
            {
                sfxSources = list.ToArray();
            }
            else
            {
                var sfx = gameObject.AddComponent<AudioSource>();
                sfx.playOnAwake = false;
                sfx.loop = false;
                sfxSources = new[] { sfx };
            }
        }

        musicVolume = PlayerPrefs.HasKey("MusicVolume") ? PlayerPrefs.GetFloat("MusicVolume") : (musicSource != null ? musicSource.volume : 0.8f);
        sfxVolume = PlayerPrefs.HasKey("SFXVolume") ? PlayerPrefs.GetFloat("SFXVolume") : (sfxSources != null && sfxSources.Length > 0 ? sfxSources[0].volume : 0.8f);
        masterVolume = PlayerPrefs.HasKey("MasterVolume") ? PlayerPrefs.GetFloat("MasterVolume") : AudioListener.volume;

        if (musicSource != null)
        {
            musicSource.loop = true;
            if (!musicSource.isPlaying && musicSource.clip != null) musicSource.Play();
        }

        bool soundEnabled = PlayerPrefs.HasKey("SoundEnabled") ? (PlayerPrefs.GetInt("SoundEnabled", 1) == 1) : true;

        if (soundToggle != null)
        {
            soundToggle.isOn = invertSoundToggle ? !soundEnabled : soundEnabled;
            soundToggle.onValueChanged.AddListener(OnToggleSound);
        }

        if (musicSlider != null)
        {
            musicSlider.value = musicVolume;
            musicSlider.onValueChanged.AddListener(OnMusicSliderChanged);
        }

        if (sfxSlider != null)
        {
            sfxSlider.value = sfxVolume;
            sfxSlider.onValueChanged.AddListener(OnSFXSliderChanged);
        }

        if (masterSlider != null)
        {
            masterSlider.value = masterVolume;
            masterSlider.onValueChanged.AddListener(OnMasterSliderChanged);
        }

        ApplyAudioEnabled(soundEnabled);
        ApplyVolumes();
    }

    void OnToggleSound(bool isOn)
    {
        bool actualValue = invertSoundToggle ? !isOn : isOn;
        ApplyAudioEnabled(actualValue);
        PlayerPrefs.SetInt("SoundEnabled", actualValue ? 1 : 0);
        PlayerPrefs.Save();
    }

    void ApplyAudioEnabled(bool enabled)
    {
        AudioListener.pause = !enabled;
        if (musicSource != null)
        {
            if (enabled && !musicSource.isPlaying) musicSource.Play();
            else if (!enabled && musicSource.isPlaying) musicSource.Pause();
        }
    }

    void OnMusicSliderChanged(float value)
    {
        musicVolume = value;
        PlayerPrefs.SetFloat("MusicVolume", value);
        PlayerPrefs.Save();
        ApplyVolumes();
    }

    void OnSFXSliderChanged(float value)
    {
        sfxVolume = value;
        PlayerPrefs.SetFloat("SFXVolume", value);
        PlayerPrefs.Save();
        ApplyVolumes();
    }

    void OnMasterSliderChanged(float value)
    {
        masterVolume = value;
        PlayerPrefs.SetFloat("MasterVolume", value);
        PlayerPrefs.Save();
        ApplyVolumes();
    }

    void ApplyVolumes()
    {
        if (musicSource != null)
            musicSource.volume = Mathf.Clamp01(musicVolume) * Mathf.Clamp01(masterVolume);

        if (sfxSources != null && sfxSources.Length > 0)
        {
            foreach (var sfx in sfxSources)
            {
                if (sfx != null)
                    sfx.volume = Mathf.Clamp01(sfxVolume) * Mathf.Clamp01(masterVolume);
            }
        }

        AudioListener.volume = Mathf.Clamp01(masterVolume);
    }

    [ContextMenu("Reset PlayerPrefs Audio")]
    void ResetPrefs()
    {
        PlayerPrefs.DeleteKey("SoundEnabled");
        PlayerPrefs.DeleteKey("MusicVolume");
        PlayerPrefs.DeleteKey("SFXVolume");
        PlayerPrefs.DeleteKey("MasterVolume");
        PlayerPrefs.Save();
    }
}
