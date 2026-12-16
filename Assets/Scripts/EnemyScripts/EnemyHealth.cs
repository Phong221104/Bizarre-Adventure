using System;
using UnityEngine;

public abstract class EnemyHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] protected int maxHealth = 5;
    [SerializeField] protected int contactDamage = 1;

    [SerializeField] protected int currentHealth;
    [SerializeField] protected bool isDead;

    public event Action<int, int> HealthChanged;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => isDead;

    [Header("Hurt Flash")]
    [SerializeField] private float hurtFlashTime = 0.1f;

    private static readonly int FlashId = Shader.PropertyToID("_FlashAmount");

    private SpriteRenderer[] renderers;
    private MaterialPropertyBlock mpb;
    private float flashTimer;

    public System.Action OnDeath;

    protected Animator animator;
    private ItemDrop itemDrop;

    protected virtual void Awake()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        itemDrop = GetComponent<ItemDrop>();

        renderers = GetComponentsInChildren<SpriteRenderer>();
        mpb = new MaterialPropertyBlock();
    }

    protected virtual void Update()
    {
        if (flashTimer <= 0f) return;

        flashTimer -= Time.deltaTime;
        if (flashTimer <= 0f)
            SetFlash(0f);
    }

    public virtual void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
            return;

        int oldHealth = currentHealth;

        currentHealth = Mathf.Max(
            currentHealth - damage,
            0
        );

        HealthChanged?.Invoke(
            oldHealth,
            currentHealth
        );

        PlayHurtEffect();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        Debug.Log(
            gameObject.name +
            " | EnemyHealth.Die() được gọi"
        );

        if (isDead)
            return;

        isDead = true;

        itemDrop?.DropItems();

        Debug.Log(
            gameObject.name +
            " | Đang gọi OnDeath"
        );

        OnDeath?.Invoke();

        animator.SetTrigger("Die");

        GetComponent<Collider2D>().enabled = false;
        GetComponent<Rigidbody2D>().simulated = false;

        Destroy(gameObject, 0.5f);
    }

    protected virtual void PlayHurtEffect()
    {
        if (isDead) return;
        flashTimer = hurtFlashTime;
        SetFlash(1f);
    }

    private void SetFlash(float amount)
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            var r = renderers[i];
            r.GetPropertyBlock(mpb);
            mpb.SetFloat(FlashId, amount);
            r.SetPropertyBlock(mpb);
        }
    }

    protected void RaiseDeath()
    {
        OnDeath?.Invoke();
    }

    protected virtual void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        collision.gameObject.GetComponent<PlayerStatus>().TakeDamage(contactDamage);
    }
}
