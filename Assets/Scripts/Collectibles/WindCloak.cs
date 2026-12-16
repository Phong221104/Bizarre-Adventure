using UnityEngine;

public class WindCloak : MonoBehaviour, IShopItem
{
    [SerializeField] private int price;
    public int Price => price;
    private bool isPurchased;

    private void OnTriggerStay2D(Collider2D collision)
    {
        PlayerStatus playerStatus = collision.GetComponent<PlayerStatus>();
        GoldManager goldManager = collision.GetComponent<GoldManager>();

        if (isPurchased || !collision.CompareTag("Player") || playerStatus.SpeedBuff)
            return;

        if (!Input.GetKeyDown(KeyCode.F))
            return;

        if (playerStatus == null || goldManager == null)
            return;

        if (!goldManager.CanAfford(price))
            return;

        playerStatus.ActivateSpeedBuff();
        goldManager.Spend(price);
        isPurchased = true;

        Destroy(gameObject);
    }
}