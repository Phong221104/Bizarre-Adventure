using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class ThornSlimeBullet : MonoBehaviour
{
    [Header("Damage")]
    [SerializeField] private int damage = 1;

    [Header("Movement")]
    [SerializeField] private float initialSpeed = 8f;
    [Tooltip("Lượng tốc độ bị giảm mỗi giây.")]
    [SerializeField] private float deceleration = 3f;
    [SerializeField] private float lifeTime = 2f;

    [Header("Hit Effect")]
    [SerializeField] private GameObject hitEffect;
    [SerializeField] private float hitEffectLifeTime = 1f;

    private Rigidbody2D rb;
    private bool hasHit;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        Destroy(gameObject, lifeTime);
    }

    public void Launch(Vector2 direction)
    {
        direction.Normalize();
        rb.linearVelocity = direction * initialSpeed;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = Vector2.MoveTowards(
            rb.linearVelocity,
            Vector2.zero,
            deceleration * Time.fixedDeltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit || !collision.CompareTag("Player"))
            return;

        hasHit = true;

        PlayerStatus player = collision.GetComponentInParent<PlayerStatus>();
        if (player != null)
            player.TakeDamage(damage);

        if (hitEffect != null)
        {
            GameObject effect = Instantiate(hitEffect, transform.position, Quaternion.identity);
            Destroy(effect, hitEffectLifeTime);
        }

        Destroy(gameObject);
    }
}