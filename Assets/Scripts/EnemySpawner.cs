using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab1;

    // public int numberOfEnemies;
    // public float spawnRadius;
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
            SpawnEnemy(enemyPrefab1);
        }
    }

    void SpawnEnemy(GameObject enemyPrefab)
    {
        Instantiate(enemyPrefab, transform.position, Quaternion.identity);
    }
}
