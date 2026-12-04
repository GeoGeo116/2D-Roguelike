using UnityEngine;

public class CombatController : MonoBehaviour
{
    [SerializeField] private EnemyHealth[] enemyPrefabs;
    [SerializeField] private Transform[] spawnPoints;

    [SerializeField, Min(1)] private int killQuota = 5;
    [SerializeField, Min(1)] private int maxAlive = 2;

    [SerializeField] private GameObject clearedRoomPrefab;

    public RouteManager routeManager;

    private int spawnedCount;
    private int defeatedCount;
    private int aliveCount;
    private bool roomComplete;

    void Start()
    {
        killQuota = Mathf.Max(1, killQuota);
        maxAlive = Mathf.Max(1, maxAlive);

        if (!ValidateSetup())
        {
            enabled = false;
            return;
        }

        SpawnEnemies();
    }

    private bool ValidateSetup()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogError("CombatController needs at least one enemy prefab.", this);
            return false;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("CombatController needs at least one spawn point.", this);
            return false;
        }

        for (int i = 0; i < enemyPrefabs.Length; i++)
        {
            if (enemyPrefabs[i] == null)
            {
                Debug.LogError("Enemy prefab slot " + i + " is unassigned.", this);
                return false;
            }
        }

        for (int i = 0; i < spawnPoints.Length; i++)
        {
            if (spawnPoints[i] == null)
            {
                Debug.LogError("Spawn point slot " + i + " is unassigned.", this);
                return false;
            }
        }

        return true;
    }

    private void SpawnEnemies()
    {
        while(aliveCount < maxAlive && spawnedCount < killQuota)
        {
            SpawnEnemy();
        }
    }

    private void SpawnEnemy()
    {
        EnemyHealth prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        EnemyHealth enemy = Instantiate(prefab,spawnPoint.position,spawnPoint.rotation,transform);

        enemy.Died += HandleEnemyDied;
        spawnedCount++;
        aliveCount++;
    }

    private void HandleEnemyDied(EnemyHealth enemy)
    {
        enemy.Died -= HandleEnemyDied;
        aliveCount--;
        defeatedCount++;

        Debug.Log("Defeated " + defeatedCount + " of " + killQuota +
                  "; enemies still alive: " + aliveCount, this);

        if (defeatedCount >= killQuota && aliveCount == 0)
        {
            CompleteRoom();
            return;
        }

        SpawnEnemies();
    }

    private void CompleteRoom()
    {
        if (roomComplete)
            return;

        if (routeManager == null)
        {
            Debug.LogError("CombatController needs a RouteManager reference.", this);
            return;
        }

        roomComplete = true;
        routeManager.LoadRoom(RoomType.CombatEnd, false);
    }
}
