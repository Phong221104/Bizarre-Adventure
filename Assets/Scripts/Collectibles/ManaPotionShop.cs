using UnityEngine;

public class ManaPotionShop : MonoBehaviour, IShopItem
{
    [SerializeField] private int price;
    public int Price => price;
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

        playerStatus.RestoreMana(75);
        goldManager.Spend(price);

        Destroy(gameObject);
    }
}