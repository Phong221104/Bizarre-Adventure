using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ManaBar : MonoBehaviour
{
    [SerializeField] private Image fillImage;
    [SerializeField] private float smoothDuration = 0.2f;

    private PlayerStatus playerStatus;
    private Coroutine fillCoroutine;

    private void Start()
    {
        if (Player.Instance == null)
        {
            Debug.LogError("ManaBar không tìm thấy Player.Instance.");
            return;
        }

        playerStatus = Player.Instance.GetComponent<PlayerStatus>();

        if (playerStatus == null)
        {
            Debug.LogError("ManaBar không tìm thấy PlayerStatus trên Player.");
            return;
        }

        playerStatus.ManaChanged += OnManaChanged;

        SetFillInstant(
            playerStatus.CurrentMana,
            playerStatus.MaxMana
        );
    }

    private void OnDestroy()
    {
        if (playerStatus != null)
        {
            playerStatus.ManaChanged -= OnManaChanged;
        }
    }

    private void OnManaChanged(int oldMana, int newMana)
    {
        SetFillSmooth(
            newMana,
            playerStatus.MaxMana
        );
    }

    private void SetFillInstant(int mana, int maxMana)
    {
        if (fillImage == null || maxMana <= 0)
        {
            return;
        }

        fillImage.fillAmount = Mathf.Clamp01(
            (float)mana / maxMana
        );
    }

    private void SetFillSmooth(int mana, int maxMana)
    {
        if (fillImage == null || maxMana <= 0)
        {
            return;
        }

        float targetFill = Mathf.Clamp01(
            (float)mana / maxMana
        );

        if (fillCoroutine != null)
        {
            StopCoroutine(fillCoroutine);
        }

        fillCoroutine = StartCoroutine(
            AnimateFill(targetFill)
        );
    }

    private IEnumerator AnimateFill(float targetFill)
    {
        float startFill = fillImage.fillAmount;
        float elapsed = 0f;

        while (elapsed < smoothDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / smoothDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            fillImage.fillAmount = Mathf.Lerp(
                startFill,
                targetFill,
                t
            );

            yield return null;
        }

        fillImage.fillAmount = targetFill;
        fillCoroutine = null;
    }
}