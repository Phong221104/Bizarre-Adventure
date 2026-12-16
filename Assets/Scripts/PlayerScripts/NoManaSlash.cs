using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class NoManaSlash : MonoBehaviour
{
    [SerializeField] private int damage = 30;

    [Tooltip("Dự phòng nếu quên gắn Animation Event. Phải >= độ dài clip.")]
    [SerializeField] private float maxLifeTime = 1f;

    // Mỗi enemy chỉ nhận sát thương 1 lần cho mỗi đòn
    private readonly HashSet<EnemyHealth> hitEnemies = new HashSet<EnemyHealth>();

    private void Awake()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.linearVelocity = Vector2.zero;

        Destroy(gameObject, maxLifeTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Hazard"))
            return;

        EnemyHealth enemy = collision.GetComponentInParent<EnemyHealth>();

        if (enemy == null || !hitEnemies.Add(enemy))
            return;

        enemy.TakeDamage(damage);
    }

    public void DestroySelf()
    {
        Destroy(gameObject);
    }
}