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
    public int curElites = 0;
    public int eliteIndex = 0;

    public Boss curBoss;
    public Boss lastElite;

    void Start()
    {
        GM = GameManager.instance;
    }

    void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.B)) SpawnBoss(spawnIndex % 3);
        if (Input.GetKeyDown(KeyCode.H)) SpawnElite(spawnIndex % 11);
        if (Input.GetKeyDown(KeyCode.N)) spawnIndex++;
#endif
    }

    public void EliteKilled()
    {
        if (GM.audioManager.isPlaying != (int)AudioManager.BGM.ingameBGM)
        {
            GM.audioManager.PlayBgm(AudioManager.BGM.ingameBGM);
        }
        curElites--;
        leftTime /= 2;

        // 짝수 번째 엘리트가 죽으면 이번 맵은 끝
        if (eliteIndex % 2 == 1) GM.mapColorManager.FinishCurMap();
    }

    public void BossKilled()
    {
        if (GM.audioManager.isPlaying != (int)AudioManager.BGM.ingameBGM)
        {
            GM.audioManager.PlayBgm(AudioManager.BGM.ingameBGM);
        }
        GM.timerManager.isBossOn = false;
    }

    public int leftTime = 60;
    bool isSpawning = false;
    public IEnumerator StartEliteRoutine()
    {
        while (eliteIndex < Data.eliteIndexCount)
        {
            if (curElites == 0)
            {
                if (!isSpawning)
                {
                    isSpawning = true;
                    leftTime = 60;
                }
            }
            else if (curElites == 1)
            {
                if (!isSpawning)
                {
                    isSpawning = true;
                    leftTime = 120;
                }
            }

            if (curElites == 2)
            {
                leftTime = 999;
            }
            else leftTime--;

            // 0초가 되면 다음 엘리트 스폰
            if (leftTime <= 0)
            {
                SpawnElite(eliteIndex++);
                isSpawning = false;
            }

            yield return Util.wait1sec;
        }
    }

    public void SpawnBoss(int bossIndex)
    {
        // 화면 맨 위에 소환
        Vector3 spawnPos = GM.playerPos;
        spawnPos.y += GM.enemySpawner.spawnRadius * GM.camMultiplier * 0.4f;

        GM.audioManager.PlayBgm((AudioManager.BGM) bossIndex+4);

        SpawnBossElite(bossIndex, spawnPos);
    }

    const float dotThreshold = 0.7f;
    public void SpawnElite(int eliteIndex)
    {
        Vector3 pos, spawnPos = Vector3.zero;

        // 엘리트는 차곡차곡 위쪽으로 쌓인다
        if (curElites == 0)
        {
            pos = GM.playerPos;

            // 플레이어 기준 위쪽 부채꼴 240도 25~35m + 엘리트인덱스m * 2 에 소환
            float randomRadius = Random.Range(25, 35) + eliteIndex * 2;
            float randomDegree = Random.Range(-30, 210f);
            spawnPos = Util.CalculateCirclePos(pos, randomRadius, randomDegree);

        }
        else
        {
            pos = lastElite.transform.position;

            int count = 0;
            Vector2 lastDir = (GM.playerPos - lastElite.transform.position).normalized;
            float lastSqrD = (GM.playerPos - lastElite.transform.position).sqrMagnitude;
            while (count++ < 50)
            {
                // 플레이어 기준 위쪽 부채꼴 240도 25~35m + 엘리트인덱스m * 2 에 소환
                float randomRadius = Random.Range(25, 35) + eliteIndex * 2;
                float randomDegree = Random.Range(-30, 210f);

                spawnPos = Util.CalculateCirclePos(pos, randomRadius, randomDegree);
                Vector2 newDir = (GM.playerPos - spawnPos).normalized;
                float newSqrD = (GM.playerPos - spawnPos).sqrMagnitude;

                float dot = Vector2.Dot(lastDir, newDir);

                // 두 엘리트가 너무 같은 방향을 바라보지 않고, 새 엘리트가 플레이어에 너무 가까이 있지 않으면 생성
                if (dot < dotThreshold && newSqrD * 0.8f > lastSqrD) break;
            }
            // if (count > 40) print("Too many Elite ReCaculate");
        }

        SpawnBossElite(eliteIndex + Data.bossIndexCount, spawnPos);

        // 짝수 번째 엘리트가 생성될때마다 현재 위치와 다음 엘리트 위치를 전달
        if (eliteIndex % 2 == 1) GM.mapColorManager.SetNextMapPos(GM.playerPos, spawnPos);
        curElites++;
    }

    public void SpawnBossElite(int index, Vector2 spawnPos)
    {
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
        bossScript.InitiateStat((Data.EnemyIndex)(6 + index), 0);

        if (!bossScript.isElite) curBoss = bossScript;
        else lastElite = bossScript;
    }
}
