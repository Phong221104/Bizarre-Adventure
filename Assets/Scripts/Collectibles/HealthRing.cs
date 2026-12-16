using UnityEngine;

public class HealthRing : MonoBehaviour, IShopItem
{
    [SerializeField] private int price;
    public int Price => price;
    private bool isPurchased;

    private void OnTriggerStay2D(Collider2D collision)
    {
        PlayerStatus playerStatus = collision.GetComponent<PlayerStatus>();
        GoldManager goldManager = collision.GetComponent<GoldManager>();

        if (isPurchased || !collision.CompareTag("Player") || playerStatus.maxedHealth)
            return;

        if (!Input.GetKeyDown(KeyCode.F))
            return;

        if (playerStatus == null || goldManager == null)
            return;

        if (!goldManager.CanAfford(price))
            return;

        playerStatus.IncreaseMaxHealth(2);
        goldManager.Spend(price);
        playerStatus.maxedHealth = true;
        isPurchased = true;

        Destroy(gameObject);
    }
}