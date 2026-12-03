
using UnityEngine;

public class ManaParticle : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private float detectionRadius = 3f;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Mana")]
    [SerializeField] private int manaAmount = 10;

    private Transform player;
    private PlayerStatus playerStatus;
    private bool isAttracted;

    private void Update()
    {
        if (player == null)
        {
            FindPlayer();
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (!isAttracted && distance <= detectionRadius)
        {
            isAttracted = true;
        }

        if (isAttracted)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                player.position,
                moveSpeed * Time.deltaTime
            );
        }
    }

    private void FindPlayer()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject == null)
            return;

        player = playerObject.transform;
        playerStatus = playerObject.GetComponent<PlayerStatus>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (playerStatus == null)
            playerStatus = other.GetComponent<PlayerStatus>();

        if (playerStatus == null)
            return;

        playerStatus.RestoreMana(manaAmount);

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
