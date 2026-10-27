using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public static EnemySpawner Instance { get; private set; }

    [SerializeField] private float timeBetweenEnemySpawns;
    [SerializeField] private float timeBetweenEnemySpawnsScaling;
    private float enemySpawnTimer;
    [SerializeField] private float spawnRadius;

    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private GameObject bigEnemyPrefab;
    [SerializeField] private float bigEnemySpawnChance;


    [SerializeField] private float enemyMoveSpeed;
    [SerializeField] private float enemyAttackDelay;
    [SerializeField] private float enemyDamage;
    [SerializeField] private float enemyHealth;
    [SerializeField] private float scrollDropChance;

    public List<Transform> enemies;
    [SerializeField] private int maxEnemiesCount;

    [SerializeField] private List<Sprite> enemySprites;

    [SerializeField] private AnimationCurve scalingCurve = AnimationCurve.Linear(0, 0, 1, 1);

    [SerializeField] private bool isInMenu = false;



    private void Awake() {

        timeBetweenEnemySpawns = 2f;

        if (Instance == null) {
            Instance = this;
        }

        enemySpawnTimer = timeBetweenEnemySpawns;
    }

    private void Update() {

        if (isInMenu) return;

        enemySpawnTimer -= Time.deltaTime;

        if (enemySpawnTimer < 0 && enemies.Count <= maxEnemiesCount) {
            SpawnEnemy();
            enemySpawnTimer = timeBetweenEnemySpawns;
        }
    }

    private void SpawnEnemy() {
        Vector2 playerPosition = PlayerMovement.Instance.transform.position;
        Vector2 spawnPosition = playerPosition + Random.onUnitCircle * spawnRadius;

        GameObject enemyPrefab = Random.value >= bigEnemySpawnChance ? Instantiate(this.enemyPrefab, spawnPosition, Quaternion.identity) : Instantiate(this.bigEnemyPrefab, spawnPosition, Quaternion.identity);
        Enemy enemy = enemyPrefab.GetComponent<Enemy>();
        float scaling = scalingCurve.Evaluate(TimeTracker.Instance.timeElapsed);
        enemy.InitialiseStats(enemyMoveSpeed * scaling * 0.75f, enemyDamage * scaling, enemyAttackDelay, enemyHealth * scaling, scrollDropChance * 1/(scaling * 2)); //can add seperate scalars for different variables if needed
        enemy.SetSprite(GetRandomEnemySprite());

        enemies.Add(enemy.transform);

        timeBetweenEnemySpawns = Mathf.Max(0.1f, timeBetweenEnemySpawns -= scalingCurve.Evaluate(TimeTracker.Instance.timeElapsed) * timeBetweenEnemySpawnsScaling);
    }

    private Sprite GetRandomEnemySprite() {
        int randomIndex = Random.Range(0, enemySprites.Count);
        return enemySprites[randomIndex];
    }
}
