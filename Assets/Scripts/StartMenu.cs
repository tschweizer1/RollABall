using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    [SerializeField] private string firstSceneName; // Scene a new game starts in

    public void NewGame()
    {
        Time.timeScale = 1f; // In case the game was paused before returning here
        SceneManager.LoadScene(firstSceneName);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Stops Play mode
#else
        Application.Quit();
#endif
    }
}