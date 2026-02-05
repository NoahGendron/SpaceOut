using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance { get; private set; }

    [Header("UI")]
    [Tooltip("The root GameObject of your pause menu.")]
    public GameObject pauseMenuUI;

    [Header("Settings")]
    public string mainMenuSceneName = "MainMenu";

    public bool IsPaused { get; private set; } = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (pauseMenuUI != null)
            pauseMenuUI.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    // ========================== PAUSE / RESUME ==========================

    public void PauseGame()
    {
        if (pauseMenuUI != null)
            pauseMenuUI.SetActive(true);

        Time.timeScale = 0f;   // freeze game
        IsPaused = true;
    }

    public void ResumeGame()
    {
        if (pauseMenuUI != null)
            pauseMenuUI.SetActive(false);

        Time.timeScale = 1f;   // unfreeze
        IsPaused = false;
    }

    // ========================== UI BUTTON FUNCTIONS ==========================

    public void Button_Resume()
    {
        ResumeGame();
    }

    public void Button_RestartScene()
    {
        Time.timeScale = 1f; // make sure physics works again
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Button_MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void Button_QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }
}
