using UnityEngine;

public class EliteOrcDamage : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private float hitInterval = 0.5f;
    private float nextHitTime;

    private void OnEnable() => nextHitTime = 0f;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (Time.time < nextHitTime || !other.CompareTag("Player"))
            return;

        PlayerStatus status = other.GetComponentInParent<PlayerStatus>();
        if (status == null)
            return;

        status.TakeDamage(damage);
        nextHitTime = Time.time + hitInterval;
    }
}