using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;

    public float spawnRadius = 12;
    // public int numberOfEnemies;
    // public float spawnDelay;
    // public float spawnTime;
    // public float spawnTimeIncrease;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // E 을 눌러서 적 하나 생성
        if (Input.GetKeyDown(KeyCode.E))
        {
            SpawnEnemy(enemyPrefabs[0]);
        }

        // R 을 눌러서 적 10마리 생성
        if (Input.GetKeyDown(KeyCode.R))
        {
            for (int i = 0; i < 10; i++)
                SpawnEnemy(enemyPrefabs[0]);
        }

        // T 을 눌러서 더미 하나 생성
        if (Input.GetKeyDown(KeyCode.T))
        {
            int randomAngle = Random.Range(0, 360);
            Vector3 randomPos = Util.CalculateCirclePos(transform.position, spawnRadius, randomAngle);
            Instantiate(enemyPrefabs[1], randomPos, Quaternion.identity);
        }
    }

    void SpawnEnemy(GameObject enemyPrefab)
    {
        // 랜덤한 각도에서 적 생성
        int randomAngle = Random.Range(0, 360);
        Vector3 randomPos = Util.CalculateCirclePos(transform.position, spawnRadius, randomAngle);

        GameObject enemy = GameManager.instance.pool.Get(PoolManager.PoolIndex.enemy, randomPos);
    }
}
