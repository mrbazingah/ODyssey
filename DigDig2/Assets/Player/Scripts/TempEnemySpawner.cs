using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class TempEnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] List<GameObject> enemies;
    [SerializeField] float spawnDelay;
    [SerializeField] float maxXZ, minXZ, staticY;
    [SerializeField] int maxEnemies;

    bool isSpawning;

    void Update()
    {
        CheckList();
        SpawnEnemy();
    }

    void SpawnEnemy()
    {
        if (isSpawning || enemies.Count >= maxEnemies) return;
        StartCoroutine(ProcessEnemySpawn());
    }

    IEnumerator ProcessEnemySpawn()
    {
        isSpawning = true;

        Vector3 spawnPos = new Vector3(Random.Range(minXZ, maxXZ), staticY, Random.Range(minXZ, maxXZ));
        GameObject currentEnemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

        enemies.Add(currentEnemy);

        yield return new WaitForSeconds(spawnDelay);

        isSpawning = false;
    }

    void CheckList()
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            if (enemies[i] == null)
            {
                enemies.RemoveAt(i);
            }
        }
    }
}
