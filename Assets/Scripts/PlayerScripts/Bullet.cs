using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] protected float speed;
    [SerializeField] protected float lifeTime;
    [SerializeField] protected int damage;

    [Header("Collision")]
    [SerializeField] protected LayerMask obstacleLayer;

    [Header("Hit Effect")]
    [SerializeField] protected GameObject hitEffectPrefab;
    [SerializeField] protected float hitEffectLifeTime = 0.5f;

    protected Rigidbody2D rb;
    protected float timer;
    protected bool hasHit;

    public int Damage => damage;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public virtual void Fire(Vector3 position, Quaternion rotation)
    {
        transform.SetPositionAndRotation(position, rotation);

        gameObject.SetActive(true);

        hasHit = false;
        timer = lifeTime;

        rb.linearVelocity = transform.right * speed;
    }

    protected virtual void Update()
    {
        if (hasHit)
            return;

        timer -= Time.deltaTime;

        if (timer <= 0f)
            ReturnPool();
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit || collision == null)
            return;

        // Va chạm tường / vật cản
        if (IsObstacle(collision))
        {
            hasHit = true;
            SpawnHitEffect();
            ReturnPool();
            return;
        }

        if (collision.CompareTag("Hazard"))
            return;

        EnemyHealth enemy = collision.GetComponentInParent<EnemyHealth>();

        if (enemy == null)
            return;

        hasHit = true;

        if (enemy is EliteOrcHealth orc && orc.BulletImmune)
        {
            SpawnHitEffect();
            ReturnPool();
            return;
        }

        enemy.TakeDamage(damage);
        SpawnHitEffect();
        ReturnPool();
    }

    protected bool IsObstacle(Collider2D collision)
    {
        return ((1 << collision.gameObject.layer) & obstacleLayer) != 0;
    }

    protected void SpawnHitEffect()
    {
        if (hitEffectPrefab == null)
            return;

        GameObject effect = Instantiate(
            hitEffectPrefab,
            transform.position,
            transform.rotation
        );

        Destroy(effect, hitEffectLifeTime);
    }

    protected virtual void ReturnPool()
    {
        rb.linearVelocity = Vector2.zero;

        BulletPoolManager.Instance.ReturnBullet(this);
    }
}