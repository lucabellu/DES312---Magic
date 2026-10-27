using System.Collections.Generic;
using UnityEngine;

public class RockSpawner : MonoBehaviour
{
    [SerializeField] private List<Sprite> rockSprites;
    [SerializeField] private GameObject rockPrefab;
    [SerializeField] private int rocksCount;
    [SerializeField] private int spawnRange;

    private void Start() {

        for (int i = 0; i < rocksCount; i++) {
            SpawnRock(RandomPosition());
        }
    }

    private void SpawnRock(Vector3 spawnPosition) {
        Sprite randomSprite = rockSprites[Random.Range(0, rockSprites.Count)];

        GameObject rockPrefab = Instantiate(this.rockPrefab, spawnPosition, Quaternion.identity);
        Rock rock = rockPrefab.GetComponent<Rock>();

        rock.spriteRenderer.sprite = randomSprite;
        rock.boxCollider.size = rock.spriteRenderer.bounds.size;
        rock.boxCollider.offset = new Vector2(0, 1.2f);
    }

    private Vector3 RandomPosition() {
        return new Vector3(Random.Range(-spawnRange, spawnRange), Random.Range(-spawnRange, spawnRange), 0);
    }
}
