using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class WeaponShop : MonoBehaviour
{
    [Serializable]
    private class TierData
    {
        public string tierName;

        [Min(0)]
        public int tierWeight = 25;

        [Tooltip("Các prefab vũ khí thuộc tier này.")]
        public List<GameObject> weaponPrefabs =
            new List<GameObject>();
    }

    [Header("Reload Interaction")]
    [SerializeField] private KeyCode reloadKey = KeyCode.F;

    [Tooltip("Giá reroll ban đầu. Đặt 0 nếu lần reroll đầu miễn phí.")]
    [SerializeField, Min(0)]
    private int reloadPrice = 0;

    [Tooltip("Giá tăng thêm sau mỗi lần reroll thành công.")]
    [SerializeField, Min(0)]
    private int priceIncreaseAfterReload = 2;

    [SerializeField]
    private TextMeshProUGUI reloadPriceText;

    [Header("Weapon Spawn Slots")]
    [Tooltip("Gán Slot_1, Slot_2, Slot_3, Slot_4 vào đây.")]
    [SerializeField]
    private Transform[] spawnSlots = new Transform[4];

    [Header("Tier Roll")]
    [SerializeField]
    private List<TierData> tiers =
        new List<TierData>();

    [Tooltip("Tổng trọng số dùng để roll tier.")]
    [SerializeField, Min(1)]
    private int totalTierWeight = 100;

    private readonly List<GameObject> spawnedWeapons =
        new List<GameObject>();

    // Ngăn nhiều Collider2D xử lý cùng một lần nhấn F.
    private int lastRerollFrame = -1;

    private void Start()
    {
        ValidateSpawnSlots();

        UpdateReloadPriceText();

        // Spawn 4 weapon ban đầu, không trừ gold.
        RerollAllWeapons();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.GetComponentInParent<PlayerStatus>() == null)
            return;

        if (!Input.GetKeyDown(reloadKey))
            return;

        // OnTriggerStay2D có thể được gọi nhiều lần trong cùng một frame
        // nếu Player có nhiều Collider2D.
        if (lastRerollFrame == Time.frameCount)
            return;

        lastRerollFrame = Time.frameCount;

        GoldManager goldManager =
            collision.GetComponentInParent<GoldManager>();

        if (goldManager == null)
        {
            Debug.LogWarning(
                "Không tìm thấy GoldManager trên Player " +
                "hoặc object cha của Player."
            );

            return;
        }

        Debug.Log(
            "WeaponShop: " +
            gameObject.name +
            " | Gold: " +
            goldManager.Gold +
            " | Giá reroll: " +
            reloadPrice +
            " | Mức tăng: " +
            priceIncreaseAfterReload
        );

        // Giá bằng 0 thì reroll miễn phí.
        if (reloadPrice > 0)
        {
            if (!goldManager.Spend(reloadPrice))
            {
                Debug.LogWarning(
                    "Không đủ vàng để reroll. Gold: " +
                    goldManager.Gold +
                    " | Price: " +
                    reloadPrice
                );

                return;
            }
        }
        else
        {
            Debug.Log("Reroll miễn phí.");
        }

        // Xóa prefab cũ và spawn prefab mới.
        RerollAllWeapons();

        // Tăng giá đúng một lần sau mỗi lần reroll thành công.
        int oldPrice = reloadPrice;

        reloadPrice += priceIncreaseAfterReload;

        UpdateReloadPriceText();

        Debug.Log(
            "Reroll thành công. " +
            "Giá cũ: " + oldPrice +
            " | Tăng: " + priceIncreaseAfterReload +
            " | Giá lần tiếp theo: " + reloadPrice
        );
    }

    private void RerollAllWeapons()
    {
        ClearSpawnedWeapons();

        if (spawnSlots == null)
            return;

        for (int i = 0; i < spawnSlots.Length; i++)
        {
            Transform spawnSlot = spawnSlots[i];

            if (spawnSlot == null)
            {
                Debug.LogWarning(
                    "Spawn slot " + i + " chưa được gán."
                );

                continue;
            }

            GameObject weaponPrefab =
                RollWeaponPrefab();

            if (weaponPrefab == null)
            {
                Debug.LogWarning(
                    "Không roll được weapon cho slot " + i
                );

                continue;
            }

            GameObject spawnedWeapon =
                Instantiate(
                    weaponPrefab,
                    spawnSlot.position,
                    spawnSlot.rotation,
                    spawnSlot
                );

            spawnedWeapons.Add(spawnedWeapon);
        }
    }

    private GameObject RollWeaponPrefab()
    {
        TierData selectedTier = RollTier();

        if (selectedTier == null)
            return null;

        if (selectedTier.weaponPrefabs == null)
            return null;

        List<GameObject> validWeapons =
            new List<GameObject>();

        foreach (GameObject weaponPrefab
                 in selectedTier.weaponPrefabs)
        {
            if (weaponPrefab != null)
                validWeapons.Add(weaponPrefab);
        }

        if (validWeapons.Count == 0)
            return null;

        // Các prefab trong cùng tier có xác suất ngang nhau.
        int randomIndex =
            UnityEngine.Random.Range(
                0,
                validWeapons.Count
            );

        return validWeapons[randomIndex];
    }

    private TierData RollTier()
    {
        if (tiers == null || tiers.Count == 0)
            return null;

        if (totalTierWeight <= 0)
            return null;

        int roll =
            UnityEngine.Random.Range(
                1,
                totalTierWeight + 1
            );

        int accumulatedWeight = 0;

        foreach (TierData tier in tiers)
        {
            if (tier == null)
                continue;

            if (tier.tierWeight <= 0)
                continue;

            if (tier.weaponPrefabs == null)
                continue;

            if (!HasValidPrefab(tier.weaponPrefabs))
                continue;

            accumulatedWeight += tier.tierWeight;

            if (roll <= accumulatedWeight)
                return tier;
        }

        return null;
    }

    private bool HasValidPrefab(
        List<GameObject> weaponPrefabs
    )
    {
        foreach (GameObject weaponPrefab in weaponPrefabs)
        {
            if (weaponPrefab != null)
                return true;
        }

        return false;
    }

    private void ClearSpawnedWeapons()
    {
        if (spawnSlots == null)
            return;

        foreach (Transform spawnSlot in spawnSlots)
        {
            if (spawnSlot == null)
                continue;

            for (int i = spawnSlot.childCount - 1; i >= 0; i--)
            {
                Destroy(
                    spawnSlot.GetChild(i).gameObject
                );
            }
        }

        spawnedWeapons.Clear();
    }

    private void UpdateReloadPriceText()
    {
        if (reloadPriceText == null)
            return;

        reloadPriceText.text =
            reloadPrice.ToString();
    }

    private void ValidateSpawnSlots()
    {
        if (spawnSlots == null)
        {
            Debug.LogWarning(
                "WeaponShop chưa có spawn slots."
            );

            return;
        }

        if (spawnSlots.Length != 4)
        {
            Debug.LogWarning(
                "WeaponShop cần đúng 4 spawn slots. " +
                "Hiện tại: " +
                spawnSlots.Length
            );
        }
    }

    private void OnValidate()
    {
        reloadPrice =
            Mathf.Max(0, reloadPrice);

        priceIncreaseAfterReload =
            Mathf.Max(0, priceIncreaseAfterReload);

        totalTierWeight =
            Mathf.Max(1, totalTierWeight);
    }
}