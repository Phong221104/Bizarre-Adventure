using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Gắn vào prefab Assets/Resources/LoadingScreen (không cần đặt vào scene)
public class LoadingScreen : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject panel;      // nền đen + chữ
    [SerializeField] private TMP_Text loadingText;  // chữ "Loading"

    [Header("Timing")]
    [SerializeField] private float duration = 2f;
    [SerializeField] private float dotStep = 0.35f;
    [SerializeField] private float fadeSpeed = 5f;

    public static bool IsLoading { get; private set; }

    private string baseText;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        IsLoading = false;

        LoadingScreen prefab = Resources.Load<LoadingScreen>("LoadingScreen");

        if (prefab == null)
        {
            Debug.LogError("Không tìm thấy prefab Assets/Resources/LoadingScreen");
            return;
        }

        DontDestroyOnLoad(Instantiate(prefab).gameObject);
    }

    private void Awake()
    {
        baseText = loadingText.text.TrimEnd('.');
        panel.SetActive(false);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single || !IsLevel(scene.name))
            return;

        StopAllCoroutines();
        StartCoroutine(Show());
    }

    private static bool IsLevel(string sceneName)
    {
        return sceneName == "Level 1" || sceneName == "Level 2" ||
               sceneName == "Level 3" || sceneName == "Level 4";
    }

    private IEnumerator Show()
    {
        IsLoading = true;
        panel.SetActive(true);
        Time.timeScale = 0f;

        float elapsed = 0f;
        float[] alpha = { 1f, 0f, 0f };

        while (elapsed < duration)
        {
            float delta = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            elapsed += delta;

            int dotCount = (int)(elapsed / dotStep) % 3 + 1;
            string content = baseText;

            for (int i = 0; i < 3; i++)
            {
                float target = i < dotCount ? 1f : 0f;
                alpha[i] = Mathf.MoveTowards(alpha[i], target, fadeSpeed * delta);

                int a = Mathf.RoundToInt(alpha[i] * 255f);
                content += $"<alpha=#{a:X2}>.";
            }

            loadingText.text = content;
            yield return null;
        }

        Time.timeScale = 1f;
        panel.SetActive(false);
        IsLoading = false;
    }
}