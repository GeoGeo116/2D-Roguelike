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

    /// <summary>
    /// To make sure that the spawn points and enemy prefabs lists are valid
    /// (AI-GENERATED FUNCTION)
    /// </summary>
    /// <returns>True if the setup is valid, false if not</returns>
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

    /// <summary>
    /// Spawns the enemies continuously until the required amount is met
    /// Will not have more than maxAlive alive at any time
    /// </summary>
    private void SpawnEnemies()
    {
        while(aliveCount < maxAlive && spawnedCount < killQuota)
        {
            SpawnEnemy();
        }
    }

    /// <summary>
    /// Spawns a random enemy from the list of enemy prefabs
    /// </summary>
    private void SpawnEnemy()
    {
        EnemyHealth prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        EnemyHealth enemy = Instantiate(prefab,spawnPoint.position,spawnPoint.rotation,transform);

        enemy.Died += HandleEnemyDied; //Adds a listner so that the game knows when the enemy dies
        spawnedCount++;
        aliveCount++;
    }

    /// <summary>
    /// Updates variables to do with enemy counts
    /// Once all enemies killed, calls CompleteRoom()
    /// </summary>
    /// <param name="enemy">The enemy (specifically health script) of the enemy that has died</param>
    private void HandleEnemyDied(EnemyHealth enemy)
    {
        enemy.Died -= HandleEnemyDied;  //Removes listner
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

    /// <summary>
    /// Once all enemies are killed, loads the end room prefab for treasure
    /// </summary>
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
