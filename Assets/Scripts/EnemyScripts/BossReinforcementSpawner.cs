using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(EnemyRoom))]
public class BossReinforcementSpawner : MonoBehaviour
{
    private const int MinWaves = 2;

    [System.Serializable]
    public class ReinforcementWave
    {
        public EnemyRoom.EnemySpawn[] enemies;
    }

    [Tooltip("Số giây giữa các đợt (đợt đầu tính từ lúc Player vào phòng).")]
    [SerializeField, Min(0.1f)] private float spawnInterval;

    [Tooltip("Ít nhất 2 đợt. Mỗi đợt chỉ spawn một lần.")]
    [SerializeField] private ReinforcementWave[] waves = new ReinforcementWave[MinWaves];

    private readonly List<GameObject> spawnedEnemies = new List<GameObject>();
    private EnemyRoom room;
    private bool isStarted;
    private bool isStopped;

    private void Awake()
    {
        room = GetComponent<EnemyRoom>();
        room.OnRoomCleared += HandleRoomCleared;
    }

    private void OnDestroy()
    {
        if (room != null)
            room.OnRoomCleared -= HandleRoomCleared;
    }

    private void OnValidate()
    {
        if (waves == null || waves.Length < MinWaves)
            System.Array.Resize(ref waves, MinWaves);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isStarted || isStopped || !collision.CompareTag("Player"))
            return;

        isStarted = true;
        StartCoroutine(SpawnLoop(collision.gameObject));
    }

    private IEnumerator SpawnLoop(GameObject player)
    {
        WaitForSeconds wait = new WaitForSeconds(spawnInterval);

        foreach (ReinforcementWave wave in waves)
        {
            yield return wait;

            if (player == null || !player.activeInHierarchy)
                yield break;

            SpawnWave(wave);
        }
    }

    private void SpawnWave(ReinforcementWave wave)
    {
        if (wave == null || wave.enemies == null)
            return;

        spawnedEnemies.RemoveAll(enemy => enemy == null);

        foreach (EnemyRoom.EnemySpawn spawn in wave.enemies)
        {
            if (spawn == null || spawn.enemyPrefab == null || spawn.spawnPoint == null)
                continue;

            GameObject enemy = Instantiate(
                spawn.enemyPrefab,
                spawn.spawnPoint.position,
                spawn.spawnPoint.rotation);

            spawnedEnemies.Add(enemy);
        }
    }

    public void HandleRoomCleared()
    {
        isStopped = true;
        StopAllCoroutines();

        foreach (GameObject enemy in spawnedEnemies)
        {
            if (enemy != null)
                Destroy(enemy);
        }

        spawnedEnemies.Clear();
        enabled = false;
    }
}