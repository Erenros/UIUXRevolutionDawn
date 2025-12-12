using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneFlow : MonoBehaviour
{
    [SerializeField] private List<string> uiAutoLoadScenes = new List<string>();
    [SerializeField] private string firstScene;
    [SerializeField] private bool autoLoadFirstScene = true;

    private bool isTransitioning = false;
    public static SceneFlow Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (autoLoadFirstScene && !string.IsNullOrEmpty(firstScene))
        {
            LoadScene(firstScene);
        }
    }

    public void LoadScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName) || isTransitioning) return;
        StartCoroutine(Go(sceneName));
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private IEnumerator Go(string targetSceneName)
    {
        isTransitioning = true;

        // Charger la scène de jeu en Single
        var opLoad = SceneManager.LoadSceneAsync(targetSceneName, LoadSceneMode.Single);
        while (!opLoad.isDone) yield return null;

        // Charger les UI en Additive si besoin
        foreach (var uiScene in uiAutoLoadScenes)
        {
            if (!SceneManager.GetSceneByName(uiScene).isLoaded)
            {
                var opUI = SceneManager.LoadSceneAsync(uiScene, LoadSceneMode.Additive);
                while (!opUI.isDone) yield return null;
            }
        }

        isTransitioning = false;
    }
}
