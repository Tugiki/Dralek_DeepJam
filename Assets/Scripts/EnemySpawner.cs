
using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public class EnemySpawnSettings
    {
        [Header("Enemy")]
        public GameObject enemyPrefab;

        [Header("Spawn Settings")]
        public int maxAliveEnemies = 10;
        public float spawnInterval = 3f;
        public float startTime = 0f;

        [HideInInspector]
        public int currentAliveEnemies = 0;
    }

    [Header("Enemy Spawn Capsules")]
    [SerializeField] private EnemySpawnSettings[] enemySpawns;

    private float elapsedTime;
    private bool spawning = true;

    private void Start()
    {
        elapsedTime = 0f;

        for (int i = 0; i < enemySpawns.Length; i++)
        {
            StartCoroutine(SpawnEnemyLoop(enemySpawns[i]));
        }
    }

    private void Update()
    {
        if (spawning)
        {
            elapsedTime += Time.deltaTime;
        }
    }

    private IEnumerator SpawnEnemyLoop(EnemySpawnSettings settings)
    {
        while (elapsedTime < settings.startTime)
        {
            if (!spawning)
                yield break;

            yield return null;
        }

        while (spawning)
        {
            if (settings.currentAliveEnemies < settings.maxAliveEnemies)
            {
                SpawnEnemy(settings);
            }

            yield return new WaitForSeconds(settings.spawnInterval);
        }
    }

    private void SpawnEnemy(EnemySpawnSettings settings)
    {
        if (settings.enemyPrefab == null)
        {
            Debug.LogError("Enemy Prefab atanmamis!");
            return;
        }

        GameObject enemy = Instantiate(settings.enemyPrefab);

        EnemySpawnCounter counter =
            enemy.AddComponent<EnemySpawnCounter>();

        counter.SetSpawner(this, settings);

        settings.currentAliveEnemies++;

        Debug.Log(
            settings.enemyPrefab.name +
            " spawn oldu. Canli sayisi: " +
            settings.currentAliveEnemies
        );
    }

    public void EnemyRemoved(EnemySpawnSettings settings)
    {
        if (settings != null)
        {
            settings.currentAliveEnemies =
                Mathf.Max(0, settings.currentAliveEnemies - 1);
        }
    }

    [ContextMenu("Test: Stop Spawning")]
    public void StopSpawning()
    {
        spawning = false;
        StopAllCoroutines();

        Debug.Log("Enemy spawn sistemi durduruldu!");
    }

    [ContextMenu("Test: Clear All Enemies")]
    public void ClearAllEnemies()
    {
        EnemySpawnCounter[] enemies =
            FindObjectsByType<EnemySpawnCounter>(
                FindObjectsSortMode.None
            );

        foreach (EnemySpawnCounter enemy in enemies)
        {
            Destroy(enemy.gameObject);
        }

        Debug.Log("Sahnedeki düþmanlar temizlendi!");
    }

}

public class EnemySpawnCounter : MonoBehaviour
{
    private EnemySpawner spawner;
    private EnemySpawner.EnemySpawnSettings settings;
    private bool counted = false;

    public void SetSpawner(
        EnemySpawner owner,
        EnemySpawner.EnemySpawnSettings spawnSettings)
    {
        spawner = owner;
        settings = spawnSettings;
        counted = true;
    }

    private void OnDestroy()
    {
        if (counted && spawner != null)
        {
            spawner.EnemyRemoved(settings);
        }
    }
}
