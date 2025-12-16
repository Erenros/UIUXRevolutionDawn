using System;
using System.IO;
using UnityEngine;
using Newtonsoft.Json;

public static class OptionsConfigStoreModel
{
    public static OptionsConfigModel Current { get; private set; } = new OptionsConfigModel();
    public static bool HasLoaded { get; private set; } = false;

    public static event Action<OptionsConfigModel> OnConfigLoaded;
    public static event Action<OptionsConfigModel> OnConfigSaved;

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
                return;
            }

            string json = File.ReadAllText(ConfigPath);
            var cfg = JsonConvert.DeserializeObject<OptionsConfigModel>(json);
            if (cfg != null)
                Current = cfg;

            HasLoaded = true;
            OnConfigLoaded?.Invoke(Current);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[OptionsConfigStore] Erreur lors du chargement : {ex.Message}");
            HasLoaded = true;
            OnConfigLoaded?.Invoke(Current);
        }
    }

    public static void Save(OptionsConfigModel cfg)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath)!);
            string json = JsonConvert.SerializeObject(cfg, Formatting.Indented);
            File.WriteAllText(ConfigPath, json);
            Current = cfg;
            OnConfigSaved?.Invoke(Current);
#if UNITY_EDITOR
            UnityEditor.AssetDatabase.Refresh();
#endif
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[OptionsConfigStore] Erreur lors de la sauvegarde : {ex.Message}");
        }
    }
}