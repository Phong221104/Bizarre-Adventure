using TMPro;
using UnityEngine;

public class WeaponInfoPanel : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject panelRoot;

    [Header("Text")]
    [SerializeField] private TextMeshProUGUI weaponNameText;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private TextMeshProUGUI fireRateText;
    [SerializeField] private TextMeshProUGUI manaCostText;

    [Header("Weapon")]
    [SerializeField] private Weapon.WeaponID weaponID;

    [Header("Pickup Settings")]
    [Tooltip("Bật nếu đây là WeaponPickUp miễn phí.")]
    [SerializeField] private bool isFreePickup;

    private WeaponHolder weaponHolder;

    private void Awake()
    {
        ShopWeapon shopWeapon =
            GetComponent<ShopWeapon>();

        if (shopWeapon != null)
            weaponID = shopWeapon.WeaponID;

        WeaponPickup pickup =
            GetComponent<WeaponPickup>();

        if (pickup != null)
            weaponID = pickup.WeaponID;

        weaponHolder = FindFirstObjectByType<WeaponHolder>();

        Hide();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!IsPlayer(collision))
            return;

        Show();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!IsPlayer(collision))
            return;

        Hide();
    }

    private bool IsPlayer(Collider2D collision)
    {
        return collision.CompareTag("Player") ||
               collision.GetComponentInParent<PlayerStatus>() != null;
    }

    private void Show()
    {
        UpdateInformation();

        if (panelRoot != null)
            panelRoot.SetActive(true);
    }

    private void Hide()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }

    private void UpdateInformation()
    {
        Weapon weapon = null;

        if (weaponHolder != null)
            weapon = weaponHolder.GetWeapon(weaponID);

        if (weaponNameText != null)
            weaponNameText.text = weaponID.ToString();

        if (priceText != null)
        {
            int price = GetPrice();

            if (isFreePickup)
                priceText.text = "Giá: Miễn phí";
            else
                priceText.text = "Giá: " + price;
        }

        if (fireRateText != null)
        {
            if (weapon != null)
                fireRateText.text =
                    "Fire rate: " + weapon.FireRate.ToString("0.##");
            else
                fireRateText.text = "Tốc độ bắn: -";
        }

        if (manaCostText != null)
        {
            if (weapon != null)
                manaCostText.text =
                    "Mana: " + weapon.ManaCost.ToString("0.##");
            else
                manaCostText.text = "Mana: -";
        }
    }

    private int GetPrice()
    {
        ShopWeapon shopWeapon =
            GetComponentInParent<ShopWeapon>();

        if (shopWeapon != null)
            return shopWeapon.Price;

        WeaponDatabase database =
            FindFirstObjectByType<WeaponDatabase>();

        if (database != null)
        {
            WeaponDatabase.WeaponData data =
                database.Get(weaponID);

            if (data != null)
                return data.price;
        }

        return 0;
    }
}