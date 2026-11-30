using System.Collections;
using UnityEngine;

public class RuinGuardHealth : EnemyHealth
{
    [Header("Hurt")]
    [SerializeField] private Material onDamageMat;
    [SerializeField] private float hurtFlashTime = 0.1f;

    [Header("Death")]
    [SerializeField] private float destroyDelay = 4f;

    private SpriteRenderer spriteRenderer;
    private Material originalMat;
    private Coroutine hurtCoroutine;
    private WaitForSeconds flashWait;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    protected override void Awake()
    {
        base.Awake();

        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
            originalMat = spriteRenderer.sharedMaterial;

        flashWait = new WaitForSeconds(hurtFlashTime);
    }

    protected override void PlayHurtEffect()
    {
        if (isDead || spriteRenderer == null || onDamageMat == null)
            return;

        if (hurtCoroutine != null)
            StopCoroutine(hurtCoroutine);

        hurtCoroutine = StartCoroutine(HurtFlash());
    }

    private IEnumerator HurtFlash()
    {
        spriteRenderer.sharedMaterial = onDamageMat;

        yield return flashWait;

        if (spriteRenderer != null)
            spriteRenderer.sharedMaterial = originalMat;

        hurtCoroutine = null;
    }

    protected override void Die()
    {
        if (isDead)
            return;

        isDead = true;

        RuinGuardAI ai = GetComponent<RuinGuardAI>();

        if (ai != null)
        {
            ai.Die();
        }
        else
        {
            animator.SetTrigger("Death");
        }

        Collider2D[] colliders =
            GetComponents<Collider2D>();

        foreach (Collider2D collider in colliders)
        {
            collider.enabled = false;
        }

        Destroy(gameObject, destroyDelay);
    }
}