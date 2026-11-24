
using UnityEngine;

public class ItemDrop : MonoBehaviour
{
    [Header("Gold Drop")]
    [SerializeField] private GameObject goldPrefab;
    [SerializeField] private int minGoldDrop;
    [SerializeField] private int maxGoldDrop;

    [Header("Mana Drop")]
    [SerializeField] private GameObject manaPrefab;
    [SerializeField, Range(0, 100)] private int oneManaChance = 30;
    [SerializeField, Range(0, 100)] private int twoManaChance = 20;

    private bool hasDropped;

    public void DropItems()
    {
        if (hasDropped)
            return;

        hasDropped = true;

        DropGold();
        DropMana();
    }

    private void DropGold()
    {
        if (goldPrefab == null || maxGoldDrop <= 0)
            return;

        int goldAmount = Random.Range(minGoldDrop, maxGoldDrop + 1);

        for (int i = 0; i < goldAmount; i++)
        {
            Vector3 randomOffset = new Vector3(
                Random.Range(-0.3f, 0.3f),
                Random.Range(-0.3f, 0.3f),
                0f
            );

            Instantiate(
                goldPrefab,
                transform.position + randomOffset,
                Quaternion.identity
            );
        }
    }

    private void DropMana()
    {
        if (manaPrefab == null)
            return;

        int roll = Random.Range(0, 100);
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
            Vector3 randomOffset = new Vector3(
                Random.Range(-0.3f, 0.3f),
                Random.Range(-0.3f, 0.3f),
                0f
            );

            Instantiate(
                manaPrefab,
                transform.position + randomOffset,
                Quaternion.identity
            );
        }
    }
}
