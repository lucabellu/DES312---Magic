using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private float timeBetweenEnemySpawns;
    private float enemySpawnTimer;
    [SerializeField] private float spawnRadius;

    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float enemyMoveSpeed;
    [SerializeField] private float enemyAttackDelay;
    [SerializeField] private float enemyDamage;
    [SerializeField] private float enemyHealth;

    private void Awake() {
        enemySpawnTimer = timeBetweenEnemySpawns;
    }

    private void Update() {
        enemySpawnTimer -= Time.deltaTime;

        if (enemySpawnTimer < 0) {
            SpawnEnemy();
            enemySpawnTimer = timeBetweenEnemySpawns;
        }
    }

    private void SpawnEnemy() {
        Vector2 playerPosition = PlayerMovement.Instance.transform.position;
        Vector2 spawnPosition = playerPosition + Random.onUnitCircle * spawnRadius;

        GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        enemy.GetComponent<Enemy>().InitialiseStats(enemyMoveSpeed, enemyDamage, enemyAttackDelay, enemyHealth);
    }
}
