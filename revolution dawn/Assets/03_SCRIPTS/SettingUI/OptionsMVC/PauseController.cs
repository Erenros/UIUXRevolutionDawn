using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PauseController : MonoBehaviour
{
    [SerializeField] public InputAction pauseAction;
    [SerializeField] public bool isPaused { get; private set; }
    [SerializeField] public GameObject pauseMenuView;

    [SerializeField]
    public List<GameObject> exceptionObjects = new List<GameObject>();

    void Awake()
    {
        pauseAction?.Enable();
        if (pauseMenuView != null) pauseMenuView.SetActive(false);
    }

    void Update()
    {
        if (pauseAction != null && pauseAction.triggered)
        {
            TogglePause();
        }
    }

    void TogglePause()
    {
        isPaused = !isPaused;

        Time.timeScale = isPaused ? 0f : 1f;

        Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isPaused;

        if (pauseMenuView != null)
            pauseMenuView.SetActive(isPaused);
    }
}