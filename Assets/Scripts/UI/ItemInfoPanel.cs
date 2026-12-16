using TMPro;
using UnityEngine;

public class ItemInfoPanel : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject panelRoot;

    [Header("Text")]
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private TextMeshProUGUI effectText;

    [Header("Thông tin")]
    [TextArea]
    [SerializeField] private string effect;

    [Header("Giá")]
    [Tooltip("Bật nếu vật phẩm miễn phí.")]
    [SerializeField] private bool isFree;
    [Tooltip("Chỉ dùng khi vật phẩm không có IShopItem (ví dụ potion).")]
    [SerializeField] private int manualPrice;

    private void Awake()
    {
        Hide();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!IsPlayer(collision)) return;
        Show();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!IsPlayer(collision)) return;
        Hide();
    }

    private void OnDestroy()
    {
        Hide();
    }

    private bool IsPlayer(Collider2D collision)
    {
        return collision.CompareTag("Player") ||
               collision.GetComponentInParent<PlayerStatus>() != null;
    }

    private void Show()
    {
        if (priceText != null)
            priceText.text = isFree ? "Giá: Miễn phí" : "Giá: " + GetPrice();

        if (effectText != null)
            effectText.text = effect;

        if (panelRoot != null)
            panelRoot.SetActive(true);
    }

    private void Hide()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }

    private int GetPrice()
    {
        IShopItem item = GetComponentInParent<IShopItem>();
        return item != null ? item.Price : manualPrice;
    }
}