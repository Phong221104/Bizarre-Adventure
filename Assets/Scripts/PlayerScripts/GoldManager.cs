using System;
using UnityEngine;

public class GoldManager : MonoBehaviour
{
    [SerializeField] private int gold;

    public event Action<int, int> GoldChanged;

    public int Gold => gold;

    public bool CanAfford(int amount)
    {
        return gold >= amount;
    }

    public bool Spend(int amount)
    {
        if (amount <= 0)
            return false;

        if (gold < amount)
            return false;

        int oldGold = gold;

        gold -= amount;

        GoldChanged?.Invoke(
            oldGold,
            gold
        );

        return true;
    }

    public void AddGold(int amount)
    {
        if (amount <= 0)
            return;

        int oldGold = gold;

        gold += amount;

        GoldChanged?.Invoke(
            oldGold,
            gold
        );
    }

    public void SetGold(int amount)
    {
        int oldGold = gold;
        gold = Mathf.Max(0, amount);
        GoldChanged?.Invoke(oldGold, gold);
    }
}