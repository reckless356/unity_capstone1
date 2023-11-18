using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public EnemyDataManager dataManager;
    GameManager GM;

    public float spawnRadius = 12;

    void Start()
    {
        StartCoroutine(SpawnEnemyCoroutine());
        GM = GameManager.instance;
    }

    public Data.EnemyIndex enemyIndex = 0;
    void Update()
    {
        // R 을 눌러서 적 10마리 생성
        if (Input.GetKeyDown(KeyCode.R))
        {
            for (int i = 0; i < 10; i++)
                SpawnEnemy(enemyIndex);
        }

        // T 을 눌러서 적 100마리 생성
        if (Input.GetKeyDown(KeyCode.T))
        {
            for (int i = 0; i < 100; i++)
                SpawnEnemy(enemyIndex);
        }

        // F 를 눌러서 적 인덱스 변경
        if (Input.GetKeyDown(KeyCode.F))
        {
            enemyIndex = (Data.EnemyIndex)(((int)enemyIndex + 1) % Data.enemyIndexCount);
        }

        // // T 을 눌러서 더미 하나 생성
        // if (Input.GetKeyDown(KeyCode.T))
        // {
        //     int randomAngle = Random.Range(0, 360);
        //     Vector3 randomPos = Util.CalculateCirclePos(transform.position, spawnRadius, randomAngle);
        //     Instantiate(enemyPrefabs[1], randomPos, Quaternion.identity);
        // }
    }

    void SpawnEnemy(Data.EnemyIndex index)
    {
        // 랜덤한 각도에서 적 생성
        int randomAngle = Random.Range(0, 360);
        Vector3 randomPos = Util.CalculateCirclePos(transform.position, spawnRadius * GM.camMultiplier, randomAngle);

        GameObject enemy = GameManager.instance.pool.Get(index, randomPos);
        Enemy enemyScript = enemy.GetComponent<Enemy>();
        enemyScript.InitiateStat(index);
    }

    IEnumerator SpawnEnemyCoroutine()
    {
        while (true)
        {
            // 일단 normal 적만 존재
            yield return new WaitForSeconds((float)dataManager.spDelay);

            // 보스 전투 중에는 생성 안함
            if(!GM.playerSummon.combatBoss)
                SpawnEnemy(enemyIndex);
        }
    }
}
