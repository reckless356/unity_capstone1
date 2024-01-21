using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class SpawnSeedManager : MonoBehaviour
{
    public enum Type { consistent, swarm, hill, giant }
    public enum How { circle, point }
    public enum Special { normal, armor, boots, anger, relic }
    public enum EnemyType { single, ran1, ran2, ran3, ran6 }

    GameManager GM;
    TimeDataManager enemyDataManager;

    public const int threadNum = 2;

    public List<SpawnBlock>[] spawnSeed = new List<SpawnBlock>[threadNum];

    float[] typePercent = { 6.5f, 1.4f, 1.4f, 0.7f };
    float[] enemyPercent = { 7.5f, 1f, 0.7f, 0.5f, 0.3f };
    float[] specialPercent = { 9f, 0.35f, 0.35f, 0.3f };
    public bool isSpecial = false;

    void Start()
    {
        GM = GameManager.instance;
        enemyDataManager = GM.timeDataManager;
        for (int i = 0; i < threadNum; i++) spawnSeed[i] = new List<SpawnBlock>();
    }

    /// <summary> 게임을 시작하는 함수 (각종 타이머가 시작되는 함수) </summary>
    public IEnumerator PlayGame()
    {
        yield return new WaitForSeconds(0.1f);
        StartCoroutine(PlaySeed(spawnSeed));
        StartCoroutine(GM.timerManager.StartTimer());
        StartCoroutine(GM.relicDropsSpawner.RelicCoditionTimer());
        GM.relicDropsSpawner.InitiateRelicPool();
    }

    void GenerateNewBlock(List<SpawnBlock> spawnThread, int sec, float spDelay)
    {
        Type spawnType;
        How spawnHow = 0;
        Special special;
        int tick = 0;
        List<Data.EnemyIndex> enemyTypes = new List<Data.EnemyIndex>();
        EnemyType enemySelect;

        // 어떤 주기로 소환할지
        spawnType = (Type)Util.RandomSelect4(typePercent[0], typePercent[1], typePercent[2], typePercent[3]);

        // 어떤 방식으로 소환할지, 몇 틱동안 소환할지
        switch (spawnType)
        {
            case Type.consistent:
                spawnHow = How.circle;
                tick = (int)(5 / spDelay);
                break;

            case Type.swarm:
                spawnHow = (How)Util.RandomSelect2(2f, 8f);
                tick = (int)((-4 * sec / 1800f + 8) / spDelay);
                break;

            case Type.hill:
                spawnHow = (How)Util.RandomSelect2(8f, 2f);
                tick = (int)(5 * sec / 1800f + 3) * (int)(5 * sec / 1800f + 3);
                break;

            case Type.giant:
                spawnHow = How.point;
                tick = (int)(12 * sec / 1800f + 4); // 4 ~ 16
                break;
        }

        // 적들의 종류를 1종류로? 여러종류로?
        enemySelect = (EnemyType)Util.RandomSelect5(enemyPercent[0], enemyPercent[1], enemyPercent[2], enemyPercent[3], enemyPercent[4]);

        // 그 종류들은 정확히 누구누구?
        switch (enemySelect)
        {
            // single의 적은 1분마다 바뀜
            case EnemyType.single:
                int min = sec / 60;
                enemyTypes.Add((Data.EnemyIndex)(min % 6));
                break;

            case EnemyType.ran1:
                enemyTypes.Add((Data.EnemyIndex)UnityEngine.Random.Range(0, Data.normalEnemyCount));
                break;

            case EnemyType.ran2:
                List<int> indexes = new List<int> { 0, 1, 2, 3, 4, 5 };
                Util.Shuffle(indexes);
                for (int i = 0; i < 2; i++) enemyTypes.Add((Data.EnemyIndex)indexes[i]);
                break;

            case EnemyType.ran3:
                indexes = new List<int> { 0, 1, 2, 3, 4, 5 };
                Util.Shuffle(indexes);
                for (int i = 0; i < 3; i++) enemyTypes.Add((Data.EnemyIndex)indexes[i]);
                break;

            case EnemyType.ran6:
                for (int i = 0; i < 6; i++) enemyTypes.Add((Data.EnemyIndex)i);
                break;
        }

        // 적들에게 어떤 특수효과를?
        float normal = -6.5f * sec / 1800f + specialPercent[0]; // 일반 적의 확률이 최대 9에서 최소 2.5까지 내려감

        // 1분부터 특별 적이 생성됨
        if (isSpecial && sec > 60) special = (Special)Util.RandomSelect4(normal, specialPercent[1], specialPercent[2], specialPercent[3]);
        else special = Special.normal;

        SpawnBlock block = new SpawnBlock(spawnType, spawnHow, special, tick, enemyTypes);
        spawnThread.Add(block);
    }

    // 해당 시드를 플레이 시작
    public IEnumerator PlaySeed(List<SpawnBlock>[] spawnSeed)
    {
        StartCoroutine(enemyDataManager.DataCaluateTimer());

        for (int i = 0; i < threadNum; i++)
        {
            GenerateNewBlock(spawnSeed[i], enemyDataManager.sec, (float)enemyDataManager.spDelay);
            StartCoroutine(PlayThread(spawnSeed[i], 0));
            yield return new WaitForSeconds((float)enemyDataManager.spDelay);
        }
    }

    // 시드 정보
    [TextArea(5, 100)]
    public string SeedInfo;

    List<Data.EnemyIndex> temp = new List<Data.EnemyIndex>();
    // 시드에 포함된 쓰레드 하나를 플레이 시작
    public IEnumerator PlayThread(List<SpawnBlock> spawnThread, int blockIndex)
    {
        SpawnBlock block = spawnThread[blockIndex];
        int totalTick = block.tick;
        int curTick = 0;

        SeedInfo += $"{block.spawnType}, {block.spawnHow}, {block.special}, {block.tick}, {block.enemyTypes[0]}, {block.enemyTypes.Count}\n";

        int tickMiddle = 0, n = 0, hillStart = 0, hillIndex = 0, hillFlag = 0;
        switch (block.spawnType)
        {
            // 무리는 블록의 중간에서 생성
            case Type.swarm:
                tickMiddle = totalTick / 2;
                break;
            // 언덕은 hillStart에서 시작해서 hillIndex씩 소환하다가 1씩 증가해서 최대 n까지 소환 후 다시 감소
            case Type.hill:
                n = (int)Mathf.Sqrt(totalTick);
                hillStart = (totalTick - (2 * n - 1)) / 2;
                hillIndex = 1;
                hillFlag = 1;
                break;
            // 거인은 블록의 중간에서 생성
            case Type.giant:
                tickMiddle = totalTick / 2;
                break;
        }

        int curIndex = 0;
        // 블록의 틱동안
        while (curTick++ < totalTick)
        {
            if (block.enemyTypes.Count > 1)
            {
                curIndex = (curIndex + 1) % block.enemyTypes.Count;
            }

            switch (block.spawnType)
            {
                case Type.consistent:
                    temp.Clear();
                    temp.Add(block.enemyTypes[curIndex]);
                    GM.enemySpawner.SpawnEnemy(temp, block.spawnHow, block.special);
                    break;

                case Type.swarm:
                    if (curTick == tickMiddle) GM.enemySpawner.SpawnEnemy(block.enemyTypes, block.spawnHow, block.special, block.tick);
                    break;

                case Type.hill:
                    if (curTick >= hillStart && hillIndex > 0)
                    {
                        GM.enemySpawner.SpawnEnemy(block.enemyTypes, block.spawnHow, block.special, hillIndex);
                        hillIndex += hillFlag;

                        if (hillIndex == n) hillFlag = -1;
                    }
                    break;

                case Type.giant:
                    if (curTick == tickMiddle) GM.enemySpawner.SpawnEnemy(block.enemyTypes, block.spawnHow, block.special, block.tick, true);
                    break;
            }

            yield return new WaitForSeconds((float)enemyDataManager.spDelay * threadNum);
        }

        // 다음 블록으로 넘어감, 없으면 새 블록 생성하고 넘어감
        if (spawnThread.Count > blockIndex + 1) StartCoroutine(PlayThread(spawnThread, blockIndex + 1));
        else
        {
            GenerateNewBlock(spawnThread, enemyDataManager.sec, (float)enemyDataManager.spDelay);
            StartCoroutine(PlayThread(spawnThread, blockIndex + 1));
        }
    }
}


/// <summary> 몇 틱동안 무슨 적을 어떻게 소환할지에 대한 정보를 담은 블록 </summary>
[System.Serializable]
public struct SpawnBlock
{
    public SpawnSeedManager.Type spawnType;
    public SpawnSeedManager.How spawnHow;
    public SpawnSeedManager.Special special;
    public int tick;
    public List<Data.EnemyIndex> enemyTypes;

    public SpawnBlock(SpawnSeedManager.Type spawnType, SpawnSeedManager.How spawnHow, SpawnSeedManager.Special special, int tick, List<Data.EnemyIndex> enemyTypes)
    {
        this.spawnType = spawnType;
        this.spawnHow = spawnHow;
        this.special = special;
        this.tick = tick;
        this.enemyTypes = enemyTypes;
    }
}
