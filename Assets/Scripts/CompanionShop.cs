using UnityEngine;

public class CompanionShop : MonoBehaviour
{
    [Header("Companion")]
    [SerializeField] private CompanionID companionID;
    [SerializeField] private int price;

    private bool purchased;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (purchased)
            return;

        if (collision.GetComponentInParent<PlayerStatus>() == null)
            return;

        if (!Input.GetKeyDown(KeyCode.F))
            return;

        CompanionManager companionManager =
            collision.GetComponentInParent<CompanionManager>();

        GoldManager goldManager =
            collision.GetComponentInParent<GoldManager>();

        if (companionManager == null || goldManager == null)
            return;

        if (companionManager.HasCompanion(companionID))
        {
            Debug.Log("Bạn đã sở hữu Companion này!");
            return;
        }

        if (!goldManager.CanAfford(price))
        {
            Debug.Log("Không đủ vàng!");
            return;
        }

        if (!companionManager.TryUnlockCompanion(companionID))
            return;

        goldManager.Spend(price);

        purchased = true;

        Debug.Log("Mua thành công: " + companionID);

        Destroy(gameObject);
    }
}