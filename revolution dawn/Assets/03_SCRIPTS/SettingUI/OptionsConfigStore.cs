using System;
using System.IO;
using UnityEngine;
using Newtonsoft.Json;

[Serializable]
public class OptionsConfig
{
    public bool soundEnabled = true;
    public float masterVolume = 1f;
    public float musicVolume = 1f;
    public float sfxVolume = 1f;
    public int skinIndex = 0;
    public int backgroundIndex = 0;
}

public static class OptionsConfigStore
{
    public static OptionsConfig Current { get; private set; } = new OptionsConfig();
    public static bool HasLoaded { get; private set; } = false;

#if UNITY_EDITOR
    public static string ConfigPath => Path.Combine(Application.dataPath, "Configs/options_config.json");
#else
    public static string ConfigPath => Path.Combine(Application.persistentDataPath, "options_config.json");
#endif

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init() { Load(); }

    public static void Load()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath)!);

            if (!File.Exists(ConfigPath))
            {
                Save(Current);
                HasLoaded = true;
                ApplyToPlayerPrefsAndAudio(Current);
                return;
            }

            string json = File.ReadAllText(ConfigPath);
            var cfg = JsonConvert.DeserializeObject<OptionsConfig>(json);
            if (cfg != null)
                Current = cfg;

            HasLoaded = true;
            ApplyToPlayerPrefsAndAudio(Current);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[OptionsConfigStore] Erreur lors du chargement : {ex.Message}");
            HasLoaded = true;
            ApplyToPlayerPrefsAndAudio(Current);
        }
    }

    public static void Save(OptionsConfig cfg)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath)!);
            string json = JsonConvert.SerializeObject(cfg, Formatting.Indented);
            File.WriteAllText(ConfigPath, json);
            Current = cfg;
            ApplyToPlayerPrefsAndAudio(Current);
#if UNITY_EDITOR
            UnityEditor.AssetDatabase.Refresh();
#endif
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[OptionsConfigStore] Erreur lors de la sauvegarde : {ex.Message}");
        }
    }

    static void ApplyToPlayerPrefsAndAudio(OptionsConfig cfg)
    {
        PlayerPrefs.SetFloat("MasterVolume", Mathf.Clamp01(cfg.masterVolume));
        PlayerPrefs.SetFloat("MusicVolume", Mathf.Clamp01(cfg.musicVolume));
        PlayerPrefs.SetFloat("SFXVolume", Mathf.Clamp01(cfg.sfxVolume));
        PlayerPrefs.SetInt("SoundEnabled", cfg.soundEnabled ? 1 : 0);
        PlayerPrefs.Save();

        AudioListener.volume = Mathf.Clamp01(cfg.masterVolume);
        AudioListener.pause = !cfg.soundEnabled;
    }
}
