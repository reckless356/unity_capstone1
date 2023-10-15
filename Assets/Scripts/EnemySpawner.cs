using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab1;

    /// <summary> 콜라이더에 대응하는 Enemy 사전 </summary>
    public static Dictionary<CircleCollider2D, Enemy> colliderEnemyDict = new Dictionary<CircleCollider2D, Enemy>();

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
        // 랜덤한 각도에서 적 생성
        int randomAngle = Random.Range(0, 360);
        Vector3 randomPos = Util.CalculateCirclePos(transform.position, spawnRadius, randomAngle);

        GameObject enemy = Instantiate(enemyPrefab, randomPos, Quaternion.identity);
        enemy.name = "Enemy" + index++;

        // 콜라이더 사전을 만든다 (Summon의 시야 감지에서 사용)
        CircleCollider2D circleCollider2D = enemy.GetComponent<CircleCollider2D>();
        Enemy enemyScript = enemy.GetComponent<Enemy>();
        colliderEnemyDict.Add(circleCollider2D, enemyScript);
    }
}
