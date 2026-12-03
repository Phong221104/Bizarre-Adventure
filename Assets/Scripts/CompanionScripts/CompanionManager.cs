using UnityEngine;
using UnityEngine.SceneManagement;

public class CompanionManager : MonoBehaviour
{
    [Header("Companion Prefabs")]
    [SerializeField] private GameObject[] companionPrefabs = new GameObject[3];

    [Header("Companion Positions")]
    [SerializeField] private Transform[] companionPositions = new Transform[3];

    private bool[] ownedCompanions = new bool[3];
    private GameObject[] activeCompanions = new GameObject[3];

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        for (int i = 0; i < activeCompanions.Length; i++)
        {
            activeCompanions[i] = null;
        }

        SpawnOwnedCompanions();
    }

    public bool HasCompanion(CompanionID id)
    {
        int index = (int)id;

        if (index < 0 || index >= ownedCompanions.Length)
            return false;

        return ownedCompanions[index];
    }

    public bool TryUnlockCompanion(CompanionID id)
    {
        int index = (int)id;

        if (index < 0 || index >= ownedCompanions.Length)
            return false;

        if (ownedCompanions[index])
            return false;

        if (companionPrefabs[index] == null ||
            companionPositions[index] == null)
            return false;

        SpawnCompanion(index);

        ownedCompanions[index] = true;

        return true;
    }

    private void SpawnCompanion(int index)
    {
        if (companionPrefabs[index] == null ||
            companionPositions[index] == null)
        {
            return;
        }

        if (activeCompanions[index] != null)
        {
            Destroy(activeCompanions[index]);
            activeCompanions[index] = null;
        }

        activeCompanions[index] = Instantiate(
            companionPrefabs[index],
            companionPositions[index].position,
            companionPositions[index].rotation
        );

        CompanionMovement movement =
            activeCompanions[index].GetComponent<CompanionMovement>();

        if (movement != null)
        {
            movement.Initialize(companionPositions[index]);
        }
    }

    public void DespawnAll()
    {
        for (int i = 0; i < activeCompanions.Length; i++)
        {
            if (activeCompanions[i] != null)
            {
                Destroy(activeCompanions[i]);
                activeCompanions[i] = null;
            }
        }
    }

    public void SpawnOwnedCompanions()
    {
        for (int i = 0; i < ownedCompanions.Length; i++)
        {
            if (ownedCompanions[i] &&
                companionPrefabs[i] != null &&
                companionPositions[i] != null)
            {
                SpawnCompanion(i);
            }
        }
    }
}