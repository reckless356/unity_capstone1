using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossSpawner : MonoBehaviour
{
    GameManager GM;

    [SerializeField]
    GameObject[] bossElitePrefabs;
    [SerializeField]
    GameObject bossCirclePrefab;

    public int spawnIndex = 0;

    void Start()
    {
        GM = GameManager.instance;
    }

    void Update()
    {
        if (GM.timer.curTime == 600) SpawnBoss(0);

        if (Input.GetKeyDown(KeyCode.B)) SpawnBoss(spawnIndex % 3);
        if (Input.GetKeyDown(KeyCode.H)) SpawnElite(spawnIndex % 11);
        if (Input.GetKeyDown(KeyCode.N)) spawnIndex++;
    }

    public void SpawnBoss(int bossIndex)
    {
        SpawnBossElite(bossIndex);
    }

    public void SpawnElite(int eliteIndex)
    {
        SpawnBossElite(eliteIndex + Data.bossIndexCount);
    }

    public void SpawnBossElite(int index)
    {
        // 화면 맨 위에 소환
        Vector3 spawnPos = GM.playerPos;
        spawnPos.y += GM.enemySpawner.spawnRadius * GM.camMultiplier * 0.5f;

        // 보스와 보스구역 소환
        var boss = Instantiate(bossElitePrefabs[index], spawnPos, Quaternion.identity);
        var bossCircle = Instantiate(bossCirclePrefab, spawnPos, Quaternion.identity);

        // 정보 초기화
        var bossScript = boss.GetComponent<Boss>();
        var bossCircleScript = bossCircle.GetComponent<BossCircle>();
        bossScript.bossOriginPos = spawnPos;
        bossScript.bossCircle = bossCircleScript;
        bossCircleScript.boss = bossScript;
        bossCircleScript.radius = bossScript.bossRadius;
        bossScript.InitiateStat((Data.EnemyIndex)(6 + index));
    }
}
