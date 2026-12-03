using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DashCooldownUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Image dimmedIcon;
    [SerializeField] private Image cooldownFill;
    [SerializeField] private TMP_Text cooldownText;

    [Header("Visuals")]
    [SerializeField, Range(0f, 1f)] private float readyAlpha = 1f;
    [SerializeField, Range(0f, 1f)] private float cooldownAlpha = 0.35f;
    [SerializeField] private bool showSeconds = true;

    private PlayerMovement playerMovement;

    private void Start()
    {
        if (Player.Instance == null)
        {
            Debug.LogError("DashCooldownUI không tìm thấy Player.Instance.");
            return;
        }

        playerMovement = Player.Instance.GetComponent<PlayerMovement>();

        if (playerMovement == null)
        {
            Debug.LogError(
                "DashCooldownUI không tìm thấy PlayerMovement trên Player."
            );
        }
    }

    private void Update()
    {
        if (playerMovement == null)
        {
            return;
        }

        float cooldownRemaining = playerMovement.DashCooldownRemaining;
        float cooldownDuration = playerMovement.DashCooldownDuration;

        float normalizedCooldown = 0f;

        if (cooldownDuration > 0f)
        {
            normalizedCooldown = Mathf.Clamp01(
                cooldownRemaining / cooldownDuration
            );
        }

        if (cooldownFill != null)
        {
            cooldownFill.fillAmount = normalizedCooldown;
        }

        bool isCoolingDown = cooldownRemaining > 0f;

        SetIconAlpha(
            isCoolingDown ? cooldownAlpha : readyAlpha
        );

        if (cooldownText != null)
        {
            if (!showSeconds || !isCoolingDown)
            {
                cooldownText.text = string.Empty;
            }
            else
            {
                cooldownText.text = cooldownRemaining.ToString("0.0");
            }
        }
    }

    private void SetIconAlpha(float alpha)
    {
        if (dimmedIcon != null)
        {
            Color color = dimmedIcon.color;
            color.a = alpha;
            dimmedIcon.color = color;
        }

        if (cooldownFill != null)
        {
            Color color = cooldownFill.color;
            color.a = alpha;
            cooldownFill.color = color;
        }
    }
}