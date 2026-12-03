using UnityEngine;

public class CompanionShop : MonoBehaviour
{
    [Header("Companion")]
    [SerializeField] private CompanionID companionID;
    [SerializeField] private int price;

    private bool purchased;

    private void Awake()
    {
        Debug.Log("CompanionShop đã Awake: " + gameObject.name);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Trigger Enter: " + collision.name);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (purchased)
            return;

        if (collision.GetComponentInParent<PlayerStatus>() == null)
            return;

        Debug.Log("Đã phát hiện Player");

        if (!Input.GetKeyDown(KeyCode.F))
            return;

        Debug.Log("Đã nhấn F");

        CompanionManager companionManager =
            collision.GetComponentInParent<CompanionManager>();

        GoldManager goldManager =
            collision.GetComponentInParent<GoldManager>();

        Debug.Log("CompanionManager: " + companionManager);
        Debug.Log("GoldManager: " + goldManager);

        if (companionManager == null || goldManager == null)
            return;

        Debug.Log("Companion ID: " + companionID);
        Debug.Log("Has Companion: " + companionManager.HasCompanion(companionID));

        if (!goldManager.CanAfford(price))
        {
            Debug.Log("Không đủ vàng!");
            return;
        }

        Debug.Log("Đủ vàng");

        if (!companionManager.TryUnlockCompanion(companionID))
        {
            Debug.Log("TryUnlockCompanion thất bại!");
            return;
        }

        Debug.Log("Spawn Companion thành công");

        goldManager.Spend(price);
        purchased = true;

        Destroy(gameObject);
    }
}