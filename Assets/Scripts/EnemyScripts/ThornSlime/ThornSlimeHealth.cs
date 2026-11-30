using System.Collections;
using UnityEngine;

public class ThornSlimeHealth : EnemyHealth
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Material onDamageMat;
    [SerializeField] private float flashTime = 0.08f;
    [SerializeField] private int damage = 1;

    private Material originalMat;
    private Coroutine flashRoutine;
    private WaitForSeconds flashWait;

    protected override void Awake()
    {
        base.Awake();

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
            originalMat = spriteRenderer.sharedMaterial;

        flashWait = new WaitForSeconds(flashTime);
    }

    protected override void PlayHurtEffect()
    {
        if (spriteRenderer == null || onDamageMat == null)
            return;

        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashRoutine = StartCoroutine(FlashWhite());
    }

    private IEnumerator FlashWhite()
    {
        spriteRenderer.sharedMaterial = onDamageMat;

        yield return flashWait;

        spriteRenderer.sharedMaterial = originalMat;
        flashRoutine = null;
    }

    protected override void OnCollisionEnter2D(
        Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        PlayerStatus playerHealth =
            collision.gameObject.GetComponent<PlayerStatus>();

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
        }
    }
}