using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab1;

    public float spawnRadius = 12;
    // public int numberOfEnemies;
    // public float spawnDelay;
    // public float spawnTime;
    // public float spawnTimeIncrease;
    int index = 1;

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
            SpawnEnemy(enemyPrefab1);
        }
    }

    void SpawnEnemy(GameObject enemyPrefab)
    {
        int randomAngle = Random.Range(0, 360);
        Vector3 randomPos = Util.CalculateCirclePos(transform.position, spawnRadius, randomAngle);
        GameObject enemy = Instantiate(enemyPrefab, randomPos, Quaternion.identity);
        enemy.name = "Enemy" + index++;
    }
}
