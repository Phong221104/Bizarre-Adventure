using System.Collections;
using UnityEngine;

public class RuinGuardHealth : EnemyHealth
{
    [Header("Death")]
    [SerializeField] private float destroyDelay = 4f;


    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    protected override void Awake()
    {
        base.Awake();
    }


    protected override void Die()
    {
        if (isDead) return;
        isDead = true;

        RuinGuardAI ai = GetComponent<RuinGuardAI>();
        if (ai != null)
            ai.Die();
        
        Animator anim = GetComponentInChildren<Animator>();
        if (anim != null)
        {
            anim.enabled = true;
            anim.speed = 1f;
            anim.Play("RuinGuard_Death", 0, 0f);
        }

        GameFlowManager.Instance?.ShowVictory();

        foreach (Collider2D col in GetComponents<Collider2D>())
            col.enabled = false;

        Destroy(gameObject, destroyDelay);
    }
}