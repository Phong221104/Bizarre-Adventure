using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFlowManager : MonoBehaviour
{
    public static GameFlowManager Instance { get; private set; }

    [Header("Prefabs")]
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private GameObject gameplayUIPrefab;

    private const string MenuSceneName = "Main Menu";

    public int CurrentSlot { get; private set; } = -1;
    private bool isEnded;           // đã GameOver/Victory, chặn polling
    private bool applyPending;
    private bool skipSaveOnce;
    private SaveData pendingData;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable() { SceneManager.sceneLoaded += OnSceneLoaded; }
    private void OnDisable() { SceneManager.sceneLoaded -= OnSceneLoaded; }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        isEnded = false;

        if (scene.name == MenuSceneName)
        {
            DespawnSession();       // dọn Player + UI cũ khi về menu
            CurrentSlot = -1;
            return;
        }

        StartCoroutine(SceneStartRoutine(scene.name));
    }

    private IEnumerator SceneStartRoutine(string sceneName)
    {
        EnsurePlayerAndUI();

        yield return null;          // chờ Start() của Player/UI chạy xong (equip súng, UI bind)

        if (applyPending && pendingData != null)
        {
            ApplySave(pendingData);
            applyPending = false;
        }

        if (ShouldSave(sceneName) && !skipSaveOnce)
        {
            if (CurrentSlot < 0)
                CurrentSlot = SaveManager.Instance.GetTargetSlotForNewGame();
            Debug.Log("Saved");

            SaveManager.Instance.Save(CurrentSlot, SaveManager.Capture());
        }
        skipSaveOnce = false;
    }

    private static bool ShouldSave(string sceneName) =>
        sceneName == "Level 2" || sceneName == "Level 3" || sceneName == "Level 4";

    // ================= Điều khiển từ menu =================

    public void StartNewGame()
    {
        Time.timeScale = 1f;
        DespawnSession();
        CurrentSlot = -1;
        applyPending = false;
        skipSaveOnce = false;
        SceneManager.LoadScene("Level 1");
    }

    public void ContinueFromSlot(int slot)
    {
        SaveData data = SaveManager.Instance.Load(slot);
        if (data == null) return;

        Time.timeScale = 1f;
        DespawnSession();

        CurrentSlot = slot;
        pendingData = data;
        applyPending = true;
        skipSaveOnce = true;        // file đang có sẵn đúng dữ liệu này, không save đè

        SceneManager.LoadScene(data.sceneName);
    }

    public void RestartCurrentScene()
    {
        Time.timeScale = 1f;
        DespawnSession();           // player cũ đã chết -> tạo lại hoàn toàn
        applyPending = false;
        skipSaveOnce = false;
        // CurrentSlot giữ nguyên: chết đã xóa file, save đầu scene sẽ ghi đè lại đúng slot này
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        Debug.Log("Returned");
        SceneManager.LoadScene(MenuSceneName);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ================= Spawn / dọn =================

    private void EnsurePlayerAndUI()
    {
        if (Player.Instance == null && playerPrefab != null)
        {
            GameObject player = Instantiate(playerPrefab);

            GameObject spawn = GameObject.FindGameObjectWithTag("SpawnPoint");
            if (spawn != null)
                player.transform.position = spawn.transform.position;
        }

        if (GameplayUIRoot.Instance == null && gameplayUIPrefab != null)
            Instantiate(gameplayUIPrefab);
    }

    private void DespawnSession()
    {
        if (Player.Instance != null)
            Destroy(Player.Instance.gameObject);

        if (GameplayUIRoot.Instance != null)
            Destroy(GameplayUIRoot.Instance.gameObject);
    }

    private void ApplySave(SaveData data)
    {
        Debug.Log("ApplySave đã được gọi");
        GameObject player = Player.Instance.gameObject;

        player.GetComponent<PlayerStatus>()
              .ApplySavedStats(data.maxHealth, data.health, data.mana, data.speedBuff, data.manaRegen);
        player.GetComponent<GoldManager>().SetGold(data.gold);

        WeaponHolder holder = player.GetComponentInChildren<WeaponHolder>();
        OwnedWeapon owned = player.GetComponent<OwnedWeapon>();

        foreach (Weapon w in holder.GetComponentsInChildren<Weapon>(true))
            w.Have = false;

        if (data.ownedWeaponIDs != null)
            foreach (int id in data.ownedWeaponIDs)
            {
                Weapon w = holder.GetWeapon((Weapon.WeaponID)id);
                if (w != null) w.Have = true;
            }

        owned.RestoreSlots(holder, data.slot1WeaponID, data.slot2WeaponID);


        CompanionManager companionManager =
            FindAnyObjectByType<CompanionManager>();

        Debug.Log("CompanionManager tìm thấy: " + companionManager);

        if (companionManager != null)
        {
            companionManager.RestoreOwned(data.ownedCompanions);
        }

        //FindAnyObjectByType<CompanionManager>()?.RestoreOwned(data.ownedCompanions);
    }

    public void GoToLevel(string sceneName)
    {
        Time.timeScale = 1f;

        pendingData = SaveManager.Capture(); // chụp khi scene cũ còn tồn tại
        applyPending = true;
        skipSaveOnce = false;                // vẫn auto-save ở màn mới

        SceneManager.LoadScene(sceneName);
    }

    // ================= Game Over / Victory =================

    private void Update()
    {
        if (isEnded || Player.Instance == null) return;

        PlayerStatus status = Player.Instance.GetComponent<PlayerStatus>();
        if (status != null && status.IsDead)
            ShowGameOver();
    }

    public void ShowGameOver()
    {
        if (isEnded) return;
        isEnded = true;

        if (CurrentSlot >= 0)
            SaveManager.Instance.Delete(CurrentSlot);

        AudioManager.Instance?.StopMusic();
        AudioManager.Instance?.PlayGameOver();

        Time.timeScale = 0f;
        GameplayUIRoot.Instance?.ShowGameOver();
    }

    public void ShowVictory()
    {
        if (isEnded) return;
        isEnded = true;

        if (CurrentSlot >= 0)
            SaveManager.Instance.Delete(CurrentSlot);

        AudioManager.Instance?.StopMusic();
        AudioManager.Instance?.PlayGameVictory();

        Time.timeScale = 0f;
        GameplayUIRoot.Instance?.ShowVictory();
    }
}