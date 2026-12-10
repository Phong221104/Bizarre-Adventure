using System;
using System.Collections;
using UnityEngine;

public class PlayerStatus : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 5;
    [SerializeField] private int currentHealth;
    [SerializeField] private int baseMaxHealth = 5;
    [SerializeField] public bool maxedHealth;

    public bool HasMaxHealthBuff => maxHealth > baseMaxHealth;

    [Header("Armor")]
    [SerializeField] private int maxArmor = 5;
    [SerializeField] private int currentArmor;
    [SerializeField] private float armorRegenerationDelay = 5f;
    [SerializeField] private float armorRegenerationInterval = 1f;
    [SerializeField] private int armorRegenerationAmount = 1;

    [Header("Invincibility")]
    [SerializeField] private float invincibleTime = 0.5f;

    private float lastDamageTime = -Mathf.Infinity;

    [Header("Mana")]
    [SerializeField] private int maxMana = 200;
    [SerializeField] private int currentMana;
    [SerializeField] private float manaRegenerationInterval = 5f;
    [SerializeField] private int manaRegenerationAmount = 10;

    [Header("Speed Buff")]
    public bool SpeedBuff;
    [SerializeField] private float baseSpeed = 4f;
    [SerializeField] private float speedBuffMultiplier = 1.25f;

    [Header("Mana Regeneration")]
    public bool ManaRegen;

    [Header("Toxin Debuff")]
    [SerializeField] private float toxinDamageMultiplier = 2f;
    [SerializeField] private float toxinDuration = 4f;
    [SerializeField] private int toxinTickDamage = 1;
    [SerializeField] private float toxinTickInterval = 2.5f;
    [SerializeField] private int toxinTickCount = 2;

    public event Action<int, int> HealthChanged;
    public event Action<int, int> MaxHealthChanged;
    public event Action<int, int> ArmorChanged;
    public event Action<int, int> ManaChanged;

    private bool isDead;
    private bool isToxinActive;
    private bool isSpeedBuffApplied;

    private Animator animator;
    private PlayerMovement playerMovement;

    private Coroutine toxinCoroutine;
    private Coroutine armorRegenerationCoroutine;
    private Coroutine manaRegenerationCoroutine;
    private Coroutine toxinTickCoroutine;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    public int CurrentArmor => currentArmor;
    public int MaxArmor => maxArmor;

    public int CurrentMana => currentMana;
    public int MaxMana => maxMana;

    public bool IsDead => isDead;
    public bool IsToxinActive => isToxinActive;

    private void Awake()
    {
        currentHealth = maxHealth;
        currentArmor = maxArmor;
        currentMana = maxMana;

        animator = GetComponent<Animator>();
        playerMovement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        if (SpeedBuff && !isSpeedBuffApplied)
        {
            playerMovement.speed *= speedBuffMultiplier;
            isSpeedBuffApplied = true;
        }

        if (ManaRegen && manaRegenerationCoroutine == null && currentMana < maxMana && !isDead)
        {
            manaRegenerationCoroutine = StartCoroutine(ManaRegenerationRoutine());
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
            return;

        if (Time.time < lastDamageTime + invincibleTime)
            return;

        lastDamageTime = Time.time;

        int finalDamage = isToxinActive
            ? Mathf.RoundToInt(damage * toxinDamageMultiplier)
            : damage;

        ApplyDamage(finalDamage);
    }

    private void ApplyDamage(int amount)
    {
        if (isDead || amount <= 0)
            return;

        if (currentArmor > 0)
        {
            int oldArmor = currentArmor;
            currentArmor = Mathf.Max(0, currentArmor - amount);
            NotifyArmorChanged(oldArmor);
        }
        else
        {
            int oldHealth = currentHealth;
            currentHealth = Mathf.Max(0, currentHealth - amount);
            NotifyHealthChanged(oldHealth);

            if (currentHealth == 0)
            {
                Die();
                return;
            }
        }

        Hurt();
        StartArmorRegeneration();
    }

    public bool UseMana(float amount)
    {
        if (isDead || amount < 0)
            return false;

        int manaAmount = Mathf.CeilToInt(amount);

        if (currentMana < manaAmount)
            return false;

        int oldMana = currentMana;

        currentMana -= manaAmount;

        NotifyManaChanged(oldMana);

        return true;
    }

    private IEnumerator ManaRegenerationRoutine()
    {
        while (!isDead && ManaRegen && currentMana < maxMana)
        {
            yield return new WaitForSeconds(manaRegenerationInterval);

            if (!ManaRegen || isDead)
                break;

            int oldMana = currentMana;

            currentMana = Mathf.Min(
                currentMana + manaRegenerationAmount,
                maxMana
            );

            NotifyManaChanged(oldMana);
        }

        manaRegenerationCoroutine = null;
    }

    public void RestoreMana(int amount)
    {
        if (isDead || amount <= 0)
        {
            return;
        }

        int oldMana = currentMana;

        currentMana = Mathf.Min(
            currentMana + amount,
            maxMana
        );

        NotifyManaChanged(oldMana);
    }

    private void Hurt()
    {
        animator.SetTrigger("Hurt");
    }

    public void ApplyToxinDebuff()
    {
        if (isDead)
            return;

        bool wasActive = isToxinActive;

        if (toxinCoroutine != null)
            StopCoroutine(toxinCoroutine);

        toxinCoroutine = StartCoroutine(ToxinRoutine());

        if (!wasActive)
        {
            if (toxinTickCoroutine != null)
                StopCoroutine(toxinTickCoroutine);

            toxinTickCoroutine = StartCoroutine(ToxinTickRoutine());
        }
    }

    private IEnumerator ToxinTickRoutine()
    {
        for (int i = 0; i < toxinTickCount; i++)
        {
            if (i > 0)
                yield return new WaitForSeconds(toxinTickInterval);

            ApplyDamage(toxinTickDamage);

            if (isDead)
                yield break;
        }

        toxinTickCoroutine = null;
    }

    private IEnumerator ToxinRoutine()
    {
        isToxinActive = true;

        yield return new WaitForSeconds(toxinDuration);

        isToxinActive = false;
        toxinCoroutine = null;
    }

    private void StartArmorRegeneration()
    {
        if (armorRegenerationCoroutine != null)
        {
            StopCoroutine(armorRegenerationCoroutine);
        }

        armorRegenerationCoroutine =
            StartCoroutine(ArmorRegenerationRoutine());
    }

    private IEnumerator ArmorRegenerationRoutine()
    {
        yield return new WaitForSeconds(armorRegenerationDelay);

        while (!isDead && currentArmor < maxArmor)
        {
            int oldArmor = currentArmor;

            currentArmor = Mathf.Min(
                currentArmor + armorRegenerationAmount,
                maxArmor
            );

            NotifyArmorChanged(oldArmor);

            if (currentArmor >= maxArmor)
                break;

            yield return new WaitForSeconds(
                armorRegenerationInterval
            );
        }

        armorRegenerationCoroutine = null;
    }

    private void NotifyHealthChanged(int oldHealth)
    {
        if (oldHealth != currentHealth)
        {
            HealthChanged?.Invoke(oldHealth, currentHealth);
        }
    }

    private void NotifyMaxHealthChanged(int oldMaxHealth)
    {
        if (oldMaxHealth != maxHealth)
        {
            MaxHealthChanged?.Invoke(oldMaxHealth, maxHealth);
        }
    }

    private void NotifyArmorChanged(int oldArmor)
    {
        if (oldArmor != currentArmor)
        {
            ArmorChanged?.Invoke(oldArmor, currentArmor);
        }
    }

    private void NotifyManaChanged(int oldMana)
    {
        if (oldMana != currentMana)
        {
            ManaChanged?.Invoke(oldMana, currentMana);
        }
    }

    public void ApplySavedStats(int savedMaxHealth, int savedHealth, int savedMana, bool speed, bool regen)
    {
        maxHealth = Mathf.Max(1, savedMaxHealth);
        currentHealth = Mathf.Clamp(savedHealth, 1, maxHealth);
        currentMana = Mathf.Clamp(savedMana, 0, maxMana);
        SpeedBuff = speed;
        ManaRegen = regen;
    }

    public void RestoreHealth(int amount)
    {
        if (isDead || amount <= 0)
            return;

        int oldHealth = currentHealth;

        currentHealth = Mathf.Min(
            currentHealth + amount,
            maxHealth
        );

        NotifyHealthChanged(oldHealth);
    }

    public void IncreaseMaxHealth(int amount)
    {
        if (maxedHealth)
            return;
        if (amount <= 0)
            return;

        int oldMaxHealth = maxHealth;
        int oldHealth = currentHealth;

        maxHealth += amount;
        currentHealth += amount;

        NotifyMaxHealthChanged(oldMaxHealth);
        NotifyHealthChanged(oldHealth);
    }

    public void ActivateSpeedBuff()
    {
        SpeedBuff = true;
    }

    public void ActivateManaRegen()
    {
        ManaRegen = true;
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        if (armorRegenerationCoroutine != null)
        {
            StopCoroutine(armorRegenerationCoroutine);
            armorRegenerationCoroutine = null;
        }

        if (toxinCoroutine != null)
        {
            StopCoroutine(toxinCoroutine);
            toxinCoroutine = null;
        }

        if (manaRegenerationCoroutine != null)
        {
            StopCoroutine(manaRegenerationCoroutine);
            manaRegenerationCoroutine = null;
        }

        if (toxinTickCoroutine != null)
        {
            StopCoroutine(toxinTickCoroutine);
            toxinTickCoroutine = null;
        }

        animator.SetTrigger("Die");
        gameObject.SetActive(false);
    }
}
