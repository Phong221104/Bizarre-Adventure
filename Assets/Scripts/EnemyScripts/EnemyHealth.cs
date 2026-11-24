
using UnityEngine;

public abstract class EnemyHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] protected int maxHealth = 5;
    [SerializeField] protected int contactDamage = 1;

    [SerializeField] protected int currentHealth;
    [SerializeField] protected bool isDead;

    public System.Action OnDeath;

    protected Animator animator;
    private ItemDrop itemDrop;

    protected virtual void Awake()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        itemDrop = GetComponent<ItemDrop>();
    }

    public virtual void TakeDamage(int damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;

        PlayHurtEffect();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        if (isDead)
            return;

        isDead = true;

        itemDrop?.DropItems();
        OnDeath?.Invoke();

        animator.SetTrigger("Die");

        GetComponent<Collider2D>().enabled = false;
        GetComponent<Rigidbody2D>().simulated = false;

        Destroy(gameObject, 0.5f);
    }

    protected abstract void PlayHurtEffect();

    protected virtual void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        collision.gameObject.GetComponent<PlayerStatus>().TakeDamage(contactDamage);
    }
}
