using System.Collections;
using UnityEngine;

public class ThornSlimeHealth : EnemyHealth
{

    [SerializeField] private int damage = 1;


    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnCollisionEnter2D(
        Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        PlayerStatus playerHealth =
            collision.gameObject.GetComponent<PlayerStatus>();

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
        }
    }
}