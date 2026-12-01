using System.Collections.Generic;
using UnityEngine;

public class BushSpawner : MonoBehaviour
{
    [SerializeField] private List<Sprite> bushSprites;
    [SerializeField] private GameObject bushPrefab;
    [SerializeField] private int bushCount;
    [SerializeField] private int spawnRange;

    private void Start() {

        for (int i = 0; i < bushCount; i++) {
            SpawnBush(RandomPosition());
        }
    }

    private void SpawnBush(Vector3 spawnPosition) {
        Sprite randomSprite = bushSprites[Random.Range(0, bushSprites.Count)];

        GameObject bushPrefab = Instantiate(this.bushPrefab, spawnPosition, Quaternion.identity);
        Bush bush = bushPrefab.GetComponent<Bush>();

        bush.spriteRenderer.sprite = randomSprite;
    }

    private Vector3 RandomPosition() {
        return new Vector3(Random.Range(-spawnRange, spawnRange), Random.Range(-spawnRange, spawnRange), 0);
    }
}
