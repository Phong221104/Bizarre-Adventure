
using System.Collections;
using UnityEngine;

public class SpikeTrap : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float attackInterval;
    [SerializeField] private int damage;

    private Animator animator;
    private Collider2D damageCollider;

    private bool isAttacking;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        damageCollider = GetComponent<BoxCollider2D>();
    }

    private void Start()
    {
        damageCollider.enabled = false;
        StartCoroutine(TrapRoutine());
    }

    private IEnumerator TrapRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(attackInterval);

            isAttacking = true;
            animator.Play(0, 0, 0f);

            yield return new WaitUntil(() => !isAttacking);
        }
    }

    public void EnableDamage()
    {
        damageCollider.enabled = true;
    }

    public void DisableDamage()
    {
        damageCollider.enabled = false;
        isAttacking = false;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerStatus player = other.GetComponentInParent<PlayerStatus>();

        if (player != null)
            player.TakeDamage(damage);
    }
}
