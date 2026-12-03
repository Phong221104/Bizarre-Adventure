using UnityEngine;

public class ArcherArrow : MonoBehaviour
{
    [Header("Arrow")]
    [SerializeField] private float speed;
    [SerializeField] private float lifeTime;
    [SerializeField] private int damage;

    [SerializeField] private LayerMask obstacleLayer;


    private Rigidbody2D rb;
    private bool hasHit;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    public void Fire(Vector2 direction)
    {
        direction.Normalize();

        rb.linearVelocity = direction * speed;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit)
            return;

        if (((1 << collision.gameObject.layer) & obstacleLayer) != 0)
        {
            hasHit = true;
            Destroy(gameObject);
            return;
        }

        EnemyHealth enemy = collision.GetComponentInParent<EnemyHealth>();
        if (enemy == null)
            return;

        hasHit = true;
        enemy.TakeDamage(damage);
        Destroy(gameObject);
    }
}