
using System.Collections;
using UnityEngine;

public class PlayerStatus : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 5;
    [SerializeField] private int currentHealth;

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

    private bool isDead;
    private bool isToxinActive;
    private bool isSpeedBuffApplied;

    private Animator animator;
    private PlayerMovement playerMovement;

    private Coroutine toxinCoroutine;
    private Coroutine armorRegenerationCoroutine;
    private Coroutine manaRegenerationCoroutine;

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

        if (currentArmor > 0)
        {
            currentArmor = Mathf.Max(0, currentArmor - damage);
            StartArmorRegeneration();
            Hurt();
            return;
        }

        int finalDamage = damage;

        if (isToxinActive)
        {
            finalDamage = Mathf.RoundToInt(
                damage * toxinDamageMultiplier
            );
        }

        currentHealth -= finalDamage;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
            return;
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

        currentMana -= manaAmount;

        return true;
    }

    private IEnumerator ManaRegenerationRoutine()
    {
        while (!isDead && ManaRegen && currentMana < maxMana)
        {
            yield return new WaitForSeconds(manaRegenerationInterval);

            if (!ManaRegen || isDead)
                break;

            currentMana = Mathf.Min(
                currentMana + manaRegenerationAmount,
                maxMana
            );
        }

        manaRegenerationCoroutine = null;
    }

    public void RestoreMana(int amount)
    {
        currentMana = Mathf.Min(currentMana + amount, maxMana);
    }

    private void Hurt()
    {
        animator.SetTrigger("Hurt");
    }

    public void ApplyToxinDebuff()
    {
        if (isDead)
            return;

        if (toxinCoroutine != null)
        {
            StopCoroutine(toxinCoroutine);
        }

        toxinCoroutine = StartCoroutine(ToxinRoutine());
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
            currentArmor = Mathf.Min(
                currentArmor + armorRegenerationAmount,
                maxArmor
            );

            if (currentArmor >= maxArmor)
                break;

            yield return new WaitForSeconds(
                armorRegenerationInterval
            );
        }

        armorRegenerationCoroutine = null;
    }

    public void RestoreHealth(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
    }

    public void IncreaseMaxHealth(int amount)
    {
        maxHealth += amount;
        currentHealth += amount;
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

        animator.SetTrigger("Die");
        gameObject.SetActive(false);
    }
}
