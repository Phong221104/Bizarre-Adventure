using UnityEngine;

public class HeathRing : MonoBehaviour
{
    [SerializeField] private int price;
    private bool isPurchased;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (isPurchased || !collision.CompareTag("Player"))
            return;

        if (!Input.GetKeyDown(KeyCode.F))
            return;

        isPurchased = true;
        PlayerStatus playerStatus = collision.GetComponent<PlayerStatus>();
        GoldManager goldManager = collision.GetComponent<GoldManager>();

        if (playerStatus == null || goldManager == null)
            return;

        if (!goldManager.CanAfford(price))
            return;

        playerStatus.IncreaseMaxHealth(2);
        goldManager.Spend(price);

        Destroy(gameObject);
    }
}