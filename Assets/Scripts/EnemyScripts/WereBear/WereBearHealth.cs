using UnityEngine;

public class WereBearHealth : EnemyHealth
{
    [SerializeField] private float destroyDelay = 3f;

    private WereBearAI ai;

    protected override void Awake()
    {
        base.Awake();
        ai = GetComponent<WereBearAI>();
    }

    protected override void Die()
    {
        if (isDead)
            return;

        isDead = true;

        ai.Die();

        foreach (Collider2D col in GetComponents<Collider2D>())
            col.enabled = false;

        Destroy(gameObject, destroyDelay);
    }
}