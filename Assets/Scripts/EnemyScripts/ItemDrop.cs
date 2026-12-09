using System;
using System.Collections.Generic;
using UnityEngine;

public class ItemDrop : MonoBehaviour
{
    [Serializable]
    private class WeightedItemDrop
    {
        public GameObject itemPrefab;

        [Min(0)]
        public int dropWeight = 25;
    }

    [Header("Gold Drop")]
    [SerializeField] private GameObject goldPrefab;
    [SerializeField] private int minGoldDrop;
    [SerializeField] private int maxGoldDrop;

    [Header("Mana Drop")]
    [SerializeField] private GameObject manaPrefab;
    [SerializeField, Range(0, 100)] private int oneManaChance = 30;
    [SerializeField, Range(0, 100)] private int twoManaChance = 20;

    [Header("Additional Item Drops")]
    [SerializeField] private List<WeightedItemDrop> possibleItemDrops = new List<WeightedItemDrop>();

    [SerializeField, Min(1)]
    private int totalDropWeight = 100;

    [Tooltip("False: chỉ drop vật phẩm đầu tiên roll thành công. True: mỗi vật phẩm sẽ được roll riêng.")]
    [SerializeField] private bool canDropMultipleItems = false;

    private bool hasDropped;

    public void DropItems()
    {
        if (hasDropped)
            return;

        hasDropped = true;

        // Gold và Mana luôn được xử lý độc lập với danh sách item phụ.
        DropGold();
        DropMana();

        DropAdditionalItems();
    }

    private void DropGold()
    {
        if (goldPrefab == null || maxGoldDrop <= 0)
            return;

        int goldAmount = UnityEngine.Random.Range(
            Mathf.Max(0, minGoldDrop),
            maxGoldDrop + 1
        );

        for (int i = 0; i < goldAmount; i++)
        {
            SpawnItem(goldPrefab);
        }
    }

    private void DropMana()
    {
        if (manaPrefab == null)
            return;

        int roll = UnityEngine.Random.Range(0, 100);
        int manaAmount = 0;

        if (roll < oneManaChance)
        {
            manaAmount = 1;
        }
        else if (roll < oneManaChance + twoManaChance)
        {
            manaAmount = 2;
        }

        for (int i = 0; i < manaAmount; i++)
        {
            SpawnItem(manaPrefab);
        }
    }

    private void DropAdditionalItems()
    {
        if (possibleItemDrops == null || possibleItemDrops.Count == 0)
            return;

        if (totalDropWeight <= 0)
            return;

        foreach (WeightedItemDrop itemDrop in possibleItemDrops)
        {
            if (itemDrop == null)
                continue;

            if (itemDrop.itemPrefab == null)
                continue;

            if (itemDrop.dropWeight <= 0)
                continue;

            int roll = UnityEngine.Random.Range(1, totalDropWeight + 1);

            if (roll <= itemDrop.dropWeight)
            {
                SpawnItem(itemDrop.itemPrefab);

                // Chỉ drop tối đa một vật phẩm nếu bool đang tắt.
                if (!canDropMultipleItems)
                    break;
            }
        }
    }

    private void SpawnItem(GameObject itemPrefab)
    {
        Vector3 randomOffset = new Vector3(
            UnityEngine.Random.Range(-0.3f, 0.3f),
            UnityEngine.Random.Range(-0.3f, 0.3f),
            0f
        );

        Instantiate(
            itemPrefab,
            transform.position + randomOffset,
            Quaternion.identity
        );
    }
}