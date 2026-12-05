using UnityEngine;
using UnityEngine.SceneManagement;

// Put this on an empty GameObject in the MainMenu scene (e.g. "MenuManager").
public class MainMenu : MonoBehaviour
{
    [SerializeField] string gameSceneName = "Arena";

    void Start()
    {
        // The game scene locks the cursor, so free it and un-freeze time when we arrive here.
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Play()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
