using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Shows the game over panel when the player dies and handles Restart.
// Put this on an empty, always-active GameObject (e.g. "GameManager"), NOT on the panel itself.
public class GameOver : MonoBehaviour
{
    [SerializeField] Health playerHealth;
    [SerializeField] WaveSpawner spawner;
    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text statsText;

    bool isOver;

    void Start()
    {
        Time.timeScale = 1f; // in case we arrived here from a paused/dead game
        panel.SetActive(false);
        playerHealth.onDied.AddListener(Show);
    }

    void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.onDied.RemoveListener(Show);
        }
    }

    void Show()
    {
        if (isOver) return;
        isOver = true;

        spawner.StopWaves();
        statsText.text = $"You reached wave {spawner.CurrentWave}\nZombies killed: {spawner.TotalKills}";
        panel.SetActive(true);
        Time.timeScale = 0f;
    }

    // Keep the mouse free so the Restart button can be clicked,
    // even if another script tries to lock the cursor again.
    void LateUpdate()
    {
        if (isOver)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    // Hook this up to the Restart button's On Click ().
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
      // Hook this up to a "Main Menu" button's On Click ().
    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}