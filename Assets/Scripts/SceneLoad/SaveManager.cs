using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    private static string SlotPath(int slot) =>
        Application.persistentDataPath + $"/save_slot{slot + 1}.json";

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public bool HasData(int slot) => File.Exists(SlotPath(slot));

    public SaveData Load(int slot)
    {
        try { return JsonUtility.FromJson<SaveData>(File.ReadAllText(SlotPath(slot))); }
        catch (Exception) { return null; }
    }

    public void Save(int slot, SaveData data) =>
        File.WriteAllText(SlotPath(slot), JsonUtility.ToJson(data, true));

    public void Delete(int slot)
    {
        if (HasData(slot)) File.Delete(SlotPath(slot));
    }

    // Lượt chơi mới: ưu tiên slot trống 1 -> 2 -> 3.
    // Nếu cả 3 slot đều có dữ liệu -> ghi đè slot 3 (quy tắc lần save thứ 4 của bạn).
    public int GetTargetSlotForNewGame()
    {
        for (int i = 0; i < 3; i++)
            if (!HasData(i)) return i;
        return 2;
    }

    public static SaveData Capture()
    {
        var data = new SaveData();
        GameObject player = Player.Instance.gameObject;
        PlayerStatus status = player.GetComponent<PlayerStatus>();

        data.sceneName = SceneManager.GetActiveScene().name;
        data.health = status.CurrentHealth;
        data.maxHealth = status.MaxHealth;
        data.mana = status.CurrentMana;
        data.gold = player.GetComponent<GoldManager>().Gold;
        data.speedBuff = status.SpeedBuff;
        data.manaRegen = status.ManaRegen;

        WeaponHolder holder = player.GetComponentInChildren<WeaponHolder>();
        OwnedWeapon owned = player.GetComponent<OwnedWeapon>();

        var ids = new System.Collections.Generic.List<int>();
        foreach (Weapon w in holder.GetComponentsInChildren<Weapon>(true))
            if (w.Have) ids.Add((int)w.WeaponIDGet);
        data.ownedWeaponIDs = ids.ToArray();

        data.slot1WeaponID = owned.Slot1 != null ? (int)owned.Slot1.WeaponIDGet : -1;
        data.slot2WeaponID = owned.Slot2 != null ? (int)owned.Slot2.WeaponIDGet : -1;

        CompanionManager companions = UnityEngine.Object.FindAnyObjectByType<CompanionManager>();
        if (companions != null)
            for (int i = 0; i < 3; i++)
                data.ownedCompanions[i] = companions.HasCompanion((CompanionID)i);

        return data;
    }
}