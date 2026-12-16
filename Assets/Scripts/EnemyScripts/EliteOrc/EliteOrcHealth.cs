using UnityEngine;

public class EliteOrcHealth : EnemyHealth
{
    private EliteOrcAI ai;
    public bool BulletImmune => ai != null && ai.BulletImmune;
    protected override void Awake()
    {
        base.Awake();
        ai = GetComponent<EliteOrcAI>();
    }

    protected override void Die()
    {
        if (isDead) return;
        isDead = true;
        RaiseDeath();
        ai.Die();
        foreach (var c in GetComponents<Collider2D>()) c.enabled = false;
        Destroy(gameObject, 3f);
    }
}