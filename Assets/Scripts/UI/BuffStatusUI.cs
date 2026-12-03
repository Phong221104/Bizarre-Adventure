using UnityEngine;

public class BuffStatusUI : MonoBehaviour
{
    [Header("Buff Icons")]
    [SerializeField] private BuffIconUI speedBuffIcon;
    [SerializeField] private BuffIconUI manaRegenIcon;
    [SerializeField] private BuffIconUI maxHealthIcon;
    [SerializeField] private BuffIconUI toxinIcon;

    private PlayerStatus playerStatus;

    private bool lastSpeedBuff;
    private bool lastManaRegen;
    private bool lastMaxHealthBuff;
    private bool lastToxin;

    private void Start()
    {
        FindPlayerStatus();

        if (playerStatus == null)
        {
            Debug.LogError(
                "BuffStatusUI không tìm thấy PlayerStatus."
            );

            return;
        }

        RefreshAll(true);
    }

    private void Update()
    {
        if (playerStatus == null)
        {
            FindPlayerStatus();
            return;
        }

        RefreshAll(false);
    }

    private void FindPlayerStatus()
    {
        if (Player.Instance == null)
        {
            return;
        }

        playerStatus =
            Player.Instance.GetComponent<PlayerStatus>();
    }

    private void RefreshAll(bool forceRefresh)
    {
        bool currentSpeedBuff =
            playerStatus.SpeedBuff;

        bool currentManaRegen =
            playerStatus.ManaRegen;

        bool currentMaxHealthBuff =
            playerStatus.HasMaxHealthBuff;

        bool currentToxin =
            playerStatus.IsToxinActive;

        if (forceRefresh ||
            currentSpeedBuff != lastSpeedBuff)
        {
            if (speedBuffIcon != null)
            {
                speedBuffIcon.SetActive(
                    currentSpeedBuff
                );
            }

            lastSpeedBuff = currentSpeedBuff;
        }

        if (forceRefresh ||
            currentManaRegen != lastManaRegen)
        {
            if (manaRegenIcon != null)
            {
                manaRegenIcon.SetActive(
                    currentManaRegen
                );
            }

            lastManaRegen = currentManaRegen;
        }

        if (forceRefresh ||
            currentMaxHealthBuff != lastMaxHealthBuff)
        {
            if (maxHealthIcon != null)
            {
                maxHealthIcon.SetActive(
                    currentMaxHealthBuff
                );
            }

            lastMaxHealthBuff = currentMaxHealthBuff;
        }

        if (forceRefresh ||
            currentToxin != lastToxin)
        {
            if (toxinIcon != null)
            {
                toxinIcon.SetActive(
                    currentToxin
                );
            }

            lastToxin = currentToxin;
        }
    }
}