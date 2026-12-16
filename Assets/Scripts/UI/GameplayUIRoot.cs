using UnityEngine;
using UnityEngine.SceneManagement;

public class GameplayUIRoot : MonoBehaviour
{
    public static GameplayUIRoot Instance { get; private set; }

    [SerializeField] private GameObject gameplayHud;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject gameVictoryPanel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        if (pauseMenu != null)
        {
            pauseMenu.SetActive(false);
        }
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;

        bool endScreenShown =
            (gameOverPanel != null && gameOverPanel.activeSelf) ||
            (gameVictoryPanel != null && gameVictoryPanel.activeSelf);

        if (!endScreenShown)
            TogglePauseMenu();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(
        Scene scene,
        LoadSceneMode mode
    )
    {
        bool isMainMenu = scene.name == "Main Menu";

        if (gameplayHud != null)
        {
            gameplayHud.SetActive(!isMainMenu);
        }

        if (pauseMenu != null)
        {
            pauseMenu.SetActive(false);
        }

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (gameVictoryPanel != null) gameVictoryPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    public void OpenPauseMenu()
    {
        if (pauseMenu == null)
        {
            return;
        }

        pauseMenu.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ClosePauseMenu()
    {
        AudioManager.Instance?.PlayButtonClick();
        if (pauseMenu == null)
        {
            return;
        }

        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ShowGameOver()
    {
        if (pauseMenu != null) pauseMenu.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    public void ShowVictory()
    {
        if (pauseMenu != null) pauseMenu.SetActive(false);
        if (gameVictoryPanel != null) gameVictoryPanel.SetActive(true);
    }

    public void TogglePauseMenu()
    {
        if (pauseMenu == null)
        {
            return;
        }

        bool shouldOpen =
            !pauseMenu.activeSelf;

        if (shouldOpen)
        {
            OpenPauseMenu();
        }
        else
        {
            ClosePauseMenu();
        }
    }

    public void HideGameplayUI()
    {
        if (gameplayHud != null)
        {
            gameplayHud.SetActive(false);
        }

        if (pauseMenu != null)
        {
            pauseMenu.SetActive(false);
        }

        Time.timeScale = 1f;
    }

    public void OnRestartPressed()
    {
        AudioManager.Instance?.PlayButtonClick();
        GameFlowManager.Instance?.RestartCurrentScene();
    }
    public void OnMainMenuPressed()
    {
        AudioManager.Instance?.PlayButtonClick();
        GameFlowManager.Instance?.ReturnToMainMenu();
    }
    public void OnQuitPressed()
    {
        AudioManager.Instance?.PlayButtonClick();
        GameFlowManager.Instance?.QuitGame();
    }
}