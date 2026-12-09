using UnityEngine;

public class CompanionShop : MonoBehaviour
{
    [Header("Companion")]
    [SerializeField] private CompanionID companionID;

    [SerializeField, Min(0)]
    private int price;

    private bool purchased;

    private int lastPurchaseFrame = -1;

    private void Awake()
    {
        Debug.Log(
            "CompanionShop đã Awake: " +
            gameObject.name
        );
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log(
            "CompanionShop Trigger Enter: " +
            collision.name
        );
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (purchased)
            return;

        if (lastPurchaseFrame == Time.frameCount)
            return;

        PlayerStatus playerStatus =
            collision.GetComponentInParent<PlayerStatus>();

        if (playerStatus == null)
            return;

        if (!Input.GetKeyDown(KeyCode.F))
            return;

        lastPurchaseFrame = Time.frameCount;

        Debug.Log("Đã nhấn F mua Companion.");

        // GoldManager vẫn nằm trên Player.
        GoldManager goldManager =
            collision.GetComponentInParent<GoldManager>();

        // CompanionManager đã tách khỏi Player,
        // nên phải tìm trong toàn Scene.
        CompanionManager companionManager =
            FindAnyObjectByType<CompanionManager>();

        Debug.Log(
            "CompanionManager: " +
            companionManager
        );

        Debug.Log(
            "GoldManager: " +
            goldManager
        );

        if (companionManager == null)
        {
            Debug.LogWarning(
                "Không tìm thấy CompanionManager " +
                "trong Scene."
            );

            return;
        }

        if (goldManager == null)
        {
            Debug.LogWarning(
                "Không tìm thấy GoldManager trên Player."
            );

            return;
        }

        Debug.Log(
            "Companion ID: " +
            companionID +
            " | Giá: " +
            price +
            " | Gold hiện tại: " +
            goldManager.Gold
        );

        if (companionManager.HasCompanion(companionID))
        {
            Debug.Log(
                "Player đã sở hữu Companion này."
            );

            return;
        }

        if (price > 0 &&
            !goldManager.CanAfford(price))
        {
            Debug.Log(
                "Không đủ vàng để mua Companion."
            );

            return;
        }

        if (!companionManager.TryUnlockCompanion(companionID))
        {
            Debug.LogWarning(
                "TryUnlockCompanion thất bại."
            );

            return;
        }

        if (price > 0)
        {
            bool spent =
                goldManager.Spend(price);

            if (!spent)
            {
                Debug.LogError(
                    "Companion đã được mở khóa nhưng " +
                    "không thể trừ Gold."
                );

                return;
            }
        }

        purchased = true;

        Debug.Log(
            "Mua Companion thành công: " +
            companionID
        );

        Destroy(gameObject);
    }
}