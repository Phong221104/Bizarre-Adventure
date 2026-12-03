using UnityEngine;

public class WereBearEffect : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    private bool hasHit;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit || !other.CompareTag("Player"))
            return;

        PlayerStatus status = other.GetComponentInParent<PlayerStatus>();
        if (status == null)
            return;

        hasHit = true;
        status.TakeDamage(damage);
    }
}