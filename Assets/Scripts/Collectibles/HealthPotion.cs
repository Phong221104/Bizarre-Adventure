using UnityEngine;

public class HealthPotion : MonoBehaviour
{
    [SerializeField] private GameObject potionDisappearEffect;
    private bool isCollected;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player") || isCollected)
            return;

        PlayerStatus playerStatus = collision.GetComponent<PlayerStatus>();

        if (playerStatus != null)
        {
            isCollected = true;
            playerStatus.RestoreHealth(3);

            if (potionDisappearEffect != null)
            {
                Instantiate(
                    potionDisappearEffect,
                    transform.position,
                    Quaternion.identity
                );
            }

            Destroy(gameObject);
        }
    }
}