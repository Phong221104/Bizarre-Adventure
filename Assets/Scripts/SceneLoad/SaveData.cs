[System.Serializable]
public class SaveData
{
    public string sceneName;
    public int health;
    public int maxHealth;
    public int mana;
    public int gold;
    public int[] ownedWeaponIDs;
    public int slot1WeaponID = -1;
    public int slot2WeaponID = -1;
    public bool speedBuff;
    public bool manaRegen;
    public bool[] ownedCompanions = new bool[3];
}