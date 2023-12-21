using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RelicDropsSpawner : MonoBehaviour
{
    GameManager GM;


    public Sprite[] sprites; // index는 3부터 시작
    [SerializeField]
    public Material[] gradeMaterials = new Material[5];
    [SerializeField]
    GameObject relicDropsPrefab;

    public List<int>[] relicSeeds = new List<int>[5];

    void Start()
    {
        GM = GameManager.instance;
        for (int i = 0; i < 5; i++)
        {
            relicSeeds[i] = new List<int>();
        }
    }

    const int min = 60;
    public int sec = 0;
    public IEnumerator RelicCoditionTimer()
    {
        int firstRandom = Random.Range(40, 61);

        while (sec <= 1800)
        {
            //DisableRelic(Data.RelicIndex.SummoningRitual, 19);
            DisableRelic(Data.RelicIndex.StolenTreasure, 19);
            DisableRelic(Data.RelicIndex.Restart, 19);
            DisableRelic(Data.RelicIndex.BountyHunter, 24);
            DisableRelic(Data.RelicIndex.LoanShark, 24);

            if (sec == firstRandom - 10) GM.enemySpawner.isRelicEnemy = true;
            if (sec == 900 - 10) GM.enemySpawner.isRelicEnemy = true;
            if (sec == 1500 - 10) GM.enemySpawner.isRelicEnemy = true;

            yield return Util.wait1sec;
            sec++;
        }
    }

    void DisableRelic(Data.RelicIndex relicIndex, int min)
    {
        if (sec == min * 60)
        {
            RemoveToPool(relicIndex);
        }
    }

    public List<int>[] relicPool = new List<int>[5];
    public void InitiateRelicPool()
    {
        for (int i = 0; i < 5; i++)
        {
            relicPool[i] = new List<int>();
        }

        for (int i = 3; i < Data.relicIndexCount; i++)
        {
            var relicData = GM.data.relicDatas[i];
            int grade = (int)relicData.grade;

            // 드랍 가능 개수만큼 집어넣음
            for (int j = 0; j < relicData.dropNum; j++)
                relicPool[grade].Add(i);
        }
    }

    // 풀에서 해당 유물을 제거 (획득 했을때)
    public void RemoveToPool(Data.RelicIndex index)
    {
        int grade = (int)GM.data.relicDatas[(int)index].grade;
        relicPool[grade].Remove((int)index);
    }

    // 풀에 해당 유물을 추가 (돼지저금통이나 파편)
    public void AddToPool(Data.RelicIndex index)
    {
        int grade = (int)GM.data.relicDatas[(int)index].grade;
        relicPool[grade].Add((int)index);
    }

    List<int> selectedRelics = new List<int>();
    List<int> leftRelics = new List<int>();
    /// <summary>
    /// relicPool에 존재하는 유물중에서 등급에 맞는 랜덤 유물 인덱스 리스트 반환
    /// flag = 1, 파편조합, flag = 2, 네임드처치
    /// </summary>
    public List<int> GetRandomRelic(Data.RelicGrade grade, int num, int fragmentFlag = 0)
    {
        int randomIndex;
        int numCount = 0;
        selectedRelics.Clear();
        while (numCount < num)
        {
            // 골라진 유물을 제외하고 leftRelics 리스트를 채우자
            leftRelics.Clear();
            for (int i = 0; i < relicPool[(int)grade].Count; i++)
            {
                Data.RelicIndex relicIndex = (Data.RelicIndex)relicPool[(int)grade][i];
                bool checkFragments = false;

                switch (fragmentFlag)
                {
                    case 1:
                        // 파편 조합시에는 파편과 씨앗 출력 금지
                        checkFragments = relicIndex == Data.RelicIndex.SmallRelicFragments || relicIndex == Data.RelicIndex.GreenRelicFragments
                        || relicIndex == Data.RelicIndex.BlueRelicsFragments || relicIndex == Data.RelicIndex.StrangeSeeds;
                        break;
                    case 2:
                        // 네임드 보상 금지 목록
                        // 파편, 씨앗, 연금술, 빼앗긴보물
                        checkFragments = relicIndex == Data.RelicIndex.SmallRelicFragments || relicIndex == Data.RelicIndex.GreenRelicFragments
                        || relicIndex == Data.RelicIndex.BlueRelicsFragments || relicIndex == Data.RelicIndex.BlueAlchemy || relicIndex == Data.RelicIndex.GreenAlchemy
                        || relicIndex == Data.RelicIndex.StolenTreasure;
                        break;
                }


                if (!selectedRelics.Contains((int)relicIndex) && !checkFragments) leftRelics.Add((int)relicIndex);
            }

            int randomRelic = 3;
            // 만약 풀에 더이상 남아있는 유물이 없다면
            if (leftRelics.Count == 0)
            {
                switch (grade)
                {
                    // 일반 유물은 씨앗
                    case Data.RelicGrade.common: randomRelic = (int)Data.RelicIndex.StrangeSeeds; break;
                    // 고급 유물은 초록 연금술
                    case Data.RelicGrade.uncommon: randomRelic = (int)Data.RelicIndex.GreenAlchemy; break;
                    // 레어 유물은 푸른 연금술
                    case Data.RelicGrade.rare: randomRelic = (int)Data.RelicIndex.BlueAlchemy; break;
                }
            }
            else
            {
                // leftRelics 리스트에서 하나 랜덤으로 선택
                randomIndex = Random.Range(0, leftRelics.Count);
                randomRelic = leftRelics[randomIndex];
            }

            selectedRelics.Add(randomRelic);
            numCount++;
        }

        return selectedRelics;
    }

    public void SpawnRelic(Data.RelicIndex index, Vector2 position)
    {
        var relic = Instantiate(relicDropsPrefab, position, Quaternion.identity);
        var relicSR = relic.GetComponentInChildren<SpriteRenderer>();
        relicSR.sprite = sprites[(int)index];

        var relicData = GM.data.relicDatas[(int)index];
        int grade = (int)relicData.grade;
        relicSR.material = gradeMaterials[grade];

        // 먹었다면 드랍 풀에서 1개 제거, 파편 제외
        if (index != Data.RelicIndex.SmallRelicFragments && index != Data.RelicIndex.GreenRelicFragments && index != Data.RelicIndex.BlueRelicsFragments)
            GM.relicDropsSpawner.RemoveToPool(index);

        float groundDistance = 0.3f + Random.Range(0, 0.3f);

        relic.GetComponent<Drops>().InitiateRelic(groundDistance, (int)index, 1, 2f);
    }

    // // 유물 등장 순서를 정하는 함수
    // public int SetRandomSeed(Data.RelicGrade grade)
    // {
    //     List<int> all = new List<int>();
    //     for (int i = 3; i < Data.relicIndexCount; i++)
    //     {
    //         var relicData = GM.data.relicDatas[i];
    //         if (relicData.grade == grade)
    //         {
    //             // 드랍 가능 개수만큼 집어넣고
    //             for (int j = 0; j < relicData.dropNum; j++)
    //                 all.Add(i);
    //         }
    //     }
    //     relicSeeds[(int)grade].Clear();

    //     int shuffles = 1;
    //     Util.Shuffle(all);
    //     // 유효한 시드가 나올때까지 반복
    //     while (!IsValidSeed(all))
    //     {
    //         Util.Shuffle(all);
    //         shuffles++;

    //         if (shuffles > 100)
    //         {
    //             print("100번 넘게 시드 섞임");
    //             break;
    //         }
    //     }
    //     relicSeeds[(int)grade] = all;

    //     // 총 몇번 섞었는지 궁금하니깐
    //     return shuffles;
    // }


    // // 인접한 2칸 이내에 동일한 유물이 있으면 안됨
    // bool IsValidSeed(List<int> list)
    // {
    //     for (int i = 2; i < list.Count; i++)
    //     {
    //         if (list[i] == list[i - 1] || list[i] == list[i - 2])
    //         {
    //             return false;
    //         }
    //     }
    //     return true;
    // }
}
