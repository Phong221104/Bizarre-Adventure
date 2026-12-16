using UnityEngine;

public class ManaNecklace : MonoBehaviour, IShopItem
{
    [SerializeField] private int price;
    public int Price => price;
    private bool isPurchased;


    private void OnTriggerStay2D(Collider2D collision)
    {
        PlayerStatus playerStatus = collision.GetComponent<PlayerStatus>();
        GoldManager goldManager = collision.GetComponent<GoldManager>();

        if (isPurchased || !collision.CompareTag("Player") || playerStatus.ManaRegen)
            return;

        if (!Input.GetKeyDown(KeyCode.F))
            return;

        if (playerStatus == null || goldManager == null)
            return;

        if (!goldManager.CanAfford(price))
            return;

        playerStatus.ActivateManaRegen();
        goldManager.Spend(price);
        isPurchased = true;

        Destroy(gameObject);
    }
}