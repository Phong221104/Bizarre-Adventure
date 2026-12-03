using UnityEngine;
using UnityEngine.SceneManagement;

public class GameplayUIRoot : MonoBehaviour
{
    public static GameplayUIRoot Instance { get; private set; }

    [SerializeField] private GameObject gameplayHud;
    [SerializeField] private GameObject pauseMenu;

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
        bool isMainMenu =
            scene.name == "MainMenu";

        if (gameplayHud != null)
        {
            gameplayHud.SetActive(!isMainMenu);
        }

        if (pauseMenu != null)
        {
            pauseMenu.SetActive(false);
        }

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
        if (pauseMenu == null)
        {
            return;
        }

        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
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
}