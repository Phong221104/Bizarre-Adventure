using System.Collections;
using TMPro;
using UnityEngine;

public class GoldUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private RectTransform goldIcon;

    [Header("Gold Count Animation")]
    [SerializeField] private float countDuration = 0.35f;

    [Header("Icon Animation")]
    [SerializeField] private float punchScale = 1.2f;
    [SerializeField] private float punchDuration = 0.2f;

    private GoldManager goldManager;

    private Coroutine countCoroutine;
    private Coroutine punchCoroutine;

    private int displayedGold;
    private Vector3 defaultIconScale;

    private void Awake()
    {
        if (goldIcon != null)
        {
            defaultIconScale = goldIcon.localScale;
        }
    }

    private void Start()
    {
        if (Player.Instance == null)
        {
            Debug.LogError(
                "GoldUI không tìm thấy Player.Instance.",
                this
            );

            return;
        }

        goldManager =
            Player.Instance.GetComponent<GoldManager>();

        if (goldManager == null)
        {
            Debug.LogError(
                "GoldUI không tìm thấy GoldManager trên Player.",
                this
            );

            return;
        }

        displayedGold = goldManager.Gold;
        UpdateGoldText(displayedGold);

        goldManager.GoldChanged += OnGoldChanged;
    }

    private void OnDestroy()
    {
        if (goldManager != null)
        {
            goldManager.GoldChanged -= OnGoldChanged;
        }
    }

    private void OnGoldChanged(int oldGold, int newGold)
    {
        if (countCoroutine != null)
        {
            StopCoroutine(countCoroutine);
        }

        countCoroutine = StartCoroutine(
            AnimateGoldCount(
                displayedGold,
                newGold
            )
        );

        if (newGold > oldGold)
        {
            PlayIconPunch();
        }
    }

    private IEnumerator AnimateGoldCount(
        int startValue,
        int targetValue
    )
    {
        float elapsed = 0f;

        while (elapsed < countDuration)
        {
            elapsed += Time.deltaTime;

            float progress =
                Mathf.Clamp01(
                    elapsed / countDuration
                );

            progress = Mathf.SmoothStep(
                0f,
                1f,
                progress
            );

            displayedGold = Mathf.RoundToInt(
                Mathf.Lerp(
                    startValue,
                    targetValue,
                    progress
                )
            );

            UpdateGoldText(displayedGold);

            yield return null;
        }

        displayedGold = targetValue;
        UpdateGoldText(displayedGold);

        countCoroutine = null;
    }

    private void PlayIconPunch()
    {
        if (goldIcon == null)
        {
            return;
        }

        if (punchCoroutine != null)
        {
            StopCoroutine(punchCoroutine);
        }

        punchCoroutine = StartCoroutine(
            AnimateIconPunch()
        );
    }

    private IEnumerator AnimateIconPunch()
    {
        float elapsed = 0f;

        while (elapsed < punchDuration)
        {
            elapsed += Time.deltaTime;

            float progress =
                Mathf.Clamp01(
                    elapsed / punchDuration
                );

            float scaleProgress;

            if (progress < 0.5f)
            {
                scaleProgress = Mathf.Lerp(
                    1f,
                    punchScale,
                    progress * 2f
                );
            }
            else
            {
                scaleProgress = Mathf.Lerp(
                    punchScale,
                    1f,
                    (progress - 0.5f) * 2f
                );
            }

            goldIcon.localScale =
                defaultIconScale * scaleProgress;

            yield return null;
        }

        goldIcon.localScale = defaultIconScale;
        punchCoroutine = null;
    }

    private void UpdateGoldText(int value)
    {
        if (goldText == null)
        {
            return;
        }

        goldText.text = value.ToString("N0");
    }
}