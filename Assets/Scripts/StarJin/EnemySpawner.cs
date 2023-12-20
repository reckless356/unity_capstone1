using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    GameManager GM;

    public List<Data.EnemyIndex> enemyIndex = new List<Data.EnemyIndex>();
    public float spawnRadius = 12;

    void Start()
    {
        GM = GameManager.instance;
        enemyIndex[0] = 0;
    }

    void Update()
    {
        // // R 을 눌러서 적 10마리 생성
        // if (Input.GetKeyDown(KeyCode.R))
        // {
        //     for (int i = 0; i < 10; i++)
        //         SpawnEnemy(enemyIndex, 0, 0);
        // }

        // // T 을 눌러서 적 100마리 생성
        // if (Input.GetKeyDown(KeyCode.T))
        // {
        //     for (int i = 0; i < 100; i++)
        //         SpawnEnemy(enemyIndex, 0, 0);
        // }

        // // F 를 눌러서 적 인덱스 변경
        // if (Input.GetKeyDown(KeyCode.F))
        // {
        //     enemyIndex[0] = (Data.EnemyIndex)((int)(enemyIndex[0] + 1) % Data.enemyIndexCount);
        // }
    }

    public bool isSpawnStop = false;
    public bool isRelicEnemy = false;
    public void SpawnEnemy(List<Data.EnemyIndex> index, SpawnSeedManager.How how, SpawnSeedManager.Special special, int num = 1, bool isGiant = false)
    {
        // 보스 전투 중에는 생성 안함
        if (GM.playerSummon.combatBoss) return;

        if (isSpawnStop) return;

        // 랜덤한 각도에서 적 생성
        int randomAngle = Random.Range(0, 360);
        Vector3 randomPos = Util.CalculateCirclePos(transform.position, spawnRadius * GM.camMultiplier, randomAngle);

        GameObject enemy;
        Enemy enemyScript;
        int indexOrder = 0;
        if (isGiant)
        {
            enemy = GameManager.instance.pool.Get(index[0], randomPos);
            enemyScript = enemy.GetComponent<Enemy>();
            enemyScript.InitiateStat(index[0], special, num);
        }
        else
        {
            for (int i = 0; i < num; i++)
            {
                if (how == SpawnSeedManager.How.circle)
                {
                    randomAngle = Random.Range(0, 360);
                    randomPos = Util.CalculateCirclePos(transform.position, spawnRadius * GM.camMultiplier, randomAngle);
                }
                indexOrder = (indexOrder + 1) % index.Count;
                enemy = GameManager.instance.pool.Get(index[indexOrder], randomPos);
                randomPos.x += 0.001f;
                enemyScript = enemy.GetComponent<Enemy>();

                if (isRelicEnemy && special == SpawnSeedManager.Special.normal && i == num - 1)
                {
                    special = SpawnSeedManager.Special.relic;
                    isRelicEnemy = false;
                }

                enemyScript.InitiateStat(index[indexOrder], special);
            }
        }
    }
}
