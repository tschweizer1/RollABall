using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private string mainMenuSceneName = "StartMenu";

    // Other scripts can check this to ignore input while paused
    public static bool IsPaused { get; private set; }

    private void Start()
    {
        SetPaused(false);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            SetPaused(!IsPaused);
    }

    public void ContinueGame()
    {
        SetPaused(false);
    }

    public void QuitToMainMenu()
    {
        SetPaused(false);
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void SetPaused(bool paused)
    {
        IsPaused = paused;
        pausePanel.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f; // Freezes physics and timed movement
        AudioListener.pause = paused;      // Pauses sound
    }

    private void OnDestroy()
    {
        // Don't carry the pause into another scene
        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }
}