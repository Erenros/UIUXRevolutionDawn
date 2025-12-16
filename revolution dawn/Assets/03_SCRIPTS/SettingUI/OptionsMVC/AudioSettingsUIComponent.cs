using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class AudioSettingsUIComponent : MonoBehaviour
{
    public Toggle soundToggle;
    public bool invertSoundToggle = false;
    public Slider masterSlider;
    public Slider musicSlider;
    public Slider sfxSlider;

    public AudioSource musicSource;
    public AudioSource[] sfxSources;

    void Start()
    {
        InitializeReferences();

        if (musicSource != null)
            musicSource.loop = true;
    }

    private void InitializeReferences()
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

        if (musicSource == null)
        {
            musicSource = allAudio.FirstOrDefault(a => a.gameObject.name.ToLower().Contains("music") || (a.loop && a.clip != null));
        }

        if (sfxSources == null || sfxSources.Length == 0)
        {
            sfxSources = allAudio.Where(a => a != musicSource).ToArray();
            if (sfxSources.Length == 0)
            {
                var sfx = gameObject.AddComponent<AudioSource>();
                sfx.playOnAwake = false;
                sfx.loop = false;
                sfxSources = new[] { sfx };
            }
        }
    }

    public void SetUIValues(bool soundEnabled, float masterVolume, float musicVolume, float sfxVolume)
    {
        if (soundToggle != null)
            soundToggle.isOn = invertSoundToggle ? !soundEnabled : soundEnabled;

        if (masterSlider != null)
            masterSlider.value = Mathf.Clamp01(masterVolume);

        if (musicSlider != null)
            musicSlider.value = Mathf.Clamp01(musicVolume);

        if (sfxSlider != null)
            sfxSlider.value = Mathf.Clamp01(sfxVolume);
    }

    public void ApplyAudioSources(bool soundEnabled, float masterVolume, float musicVolume, float sfxVolume)
    {
        float actualMaster = Mathf.Clamp01(masterVolume);
        float actualMusic = Mathf.Clamp01(musicVolume);
        float actualSFX = Mathf.Clamp01(sfxVolume);

        if (musicSource != null)
        {
            musicSource.volume = actualMusic * actualMaster;
            if (soundEnabled && !musicSource.isPlaying && musicSource.clip != null) musicSource.Play();
            else if (!soundEnabled && musicSource.isPlaying) musicSource.Pause();
        }

        if (sfxSources != null)
        {
            foreach (var sfx in sfxSources)
            {
                if (sfx != null)
                    sfx.volume = actualSFX * actualMaster;
            }
        }
    }
}