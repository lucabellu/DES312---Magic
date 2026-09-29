using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public static EnemySpawner Instance { get; private set; }

    [SerializeField] private float timeBetweenEnemySpawns;
    private float enemySpawnTimer;
    [SerializeField] private float spawnRadius;

    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float enemyMoveSpeed;
    [SerializeField] private float enemyAttackDelay;
    [SerializeField] private float enemyDamage;
    [SerializeField] private float enemyHealth;

    public List<Transform> Enemies;

    private void Awake() {

        if (Instance == null) {
            Instance = this;
        }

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
        Enemies.Add(enemy.transform);
    }
}
