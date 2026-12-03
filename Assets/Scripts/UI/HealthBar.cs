using System.Collections.Generic;
using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private List<HeartUI> hearts = new();

    [Header("Initial health")]
    [SerializeField] private int startingMaxHealth = 5;
    [SerializeField] private int startingCurrentHealth = 5;

    private PlayerStatus playerStatus;

    private int currentHealth;
    private int maxHealth;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    private void Awake()
    {
        RefreshHiddenHearts();
    }

    private void Start()
    {
        playerStatus = Player.Instance.GetComponent<PlayerStatus>();

        if (playerStatus == null)
        {
            Debug.LogError("HealthBar không tìm thấy PlayerStatus trên Player.");
            return;
        }

        playerStatus.HealthChanged += OnPlayerHealthChanged;
        playerStatus.MaxHealthChanged += OnPlayerMaxHealthChanged;

        maxHealth = Mathf.Clamp(
            playerStatus.MaxHealth,
            0,
            hearts.Count
        );

        currentHealth = Mathf.Clamp(
            playerStatus.CurrentHealth,
            0,
            maxHealth
        );

        RefreshInstant();
    }

    private void OnDestroy()
    {
        if (playerStatus == null)
        {
            return;
        }

        playerStatus.HealthChanged -= OnPlayerHealthChanged;
        playerStatus.MaxHealthChanged -= OnPlayerMaxHealthChanged;
    }

    private void OnPlayerHealthChanged(int oldHealth, int newHealth)
    {
        currentHealth = Mathf.Clamp(newHealth, 0, maxHealth);

        if (newHealth < oldHealth)
        {
            PlayDamageAnimation(oldHealth, newHealth);
        }
        else if (newHealth > oldHealth)
        {
            PlayHealAnimation(oldHealth, newHealth);
        }
    }

    private void OnPlayerMaxHealthChanged(int oldMaxHealth, int newMaxHealth)
    {
        maxHealth = Mathf.Clamp(newMaxHealth, 0, hearts.Count);
        RefreshInstant();
    }

    public void SetHealth(int newHealth)
    {
        newHealth = Mathf.Clamp(newHealth, 0, maxHealth);

        if (newHealth == currentHealth)
        {
            return;
        }

        int oldHealth = currentHealth;
        currentHealth = newHealth;

        if (newHealth < oldHealth)
        {
            PlayDamageAnimation(oldHealth, newHealth);
        }
        else
        {
            PlayHealAnimation(oldHealth, newHealth);
        }
    }

    private void RefreshHiddenHearts()
    {
        for (int i = maxHealth; i < hearts.Count; i++)
        {
            hearts[i].SetVisible(false);
        }
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0)
        {
            return;
        }

        SetHealth(currentHealth - damage);
    }

    public void Heal(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        SetHealth(currentHealth + amount);
    }

    public void IncreaseMaxHealth(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        int oldMaxHealth = maxHealth;
        maxHealth = Mathf.Clamp(maxHealth + amount, 0, hearts.Count);

        for (int i = oldMaxHealth; i < maxHealth; i++)
        {
            hearts[i].SetVisible(true);
            hearts[i].SetFilledInstant(false);
        }

        // Nếu muốn nhận HealthRing đồng thời hồi đầy 2 máu,
        // gọi Heal(amount) bên ngoài sau hàm này.
        RefreshInstant();
    }

    private void PlayDamageAnimation(int oldHealth, int newHealth)
    {
        // Ví dụ: 5 -> 3 sẽ chạy index 4 rồi index 3.
        // Tức là từ phải sang trái.
        for (int i = oldHealth - 1; i >= newHealth; i--)
        {
            hearts[i].SetFilled(false, true);
        }
    }

    private void PlayHealAnimation(int oldHealth, int newHealth)
    {
        // Ví dụ: 2 -> 4 sẽ chạy index 2 rồi index 3.
        // Tức là từ trái sang phải.
        for (int i = oldHealth; i < newHealth; i++)
        {
            hearts[i].SetFilled(true, true);
        }
    }

    private void RefreshInstant()
    {
        for (int i = 0; i < hearts.Count; i++)
        {
            bool isActiveHeart = i < maxHealth;
            hearts[i].SetVisible(isActiveHeart);

            if (!isActiveHeart)
            {
                continue;
            }

            hearts[i].SetFilledInstant(i < currentHealth);
        }
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        RefreshInstant();
    }
}