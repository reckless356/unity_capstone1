using System;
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
        while (sec <= 1800)
        {
            DisableRelic(Data.RelicIndex.Restart, 20);

            PlusRelic(Data.RelicIndex.SmallRelicFragments, 11, 1);
            PlusRelic(Data.RelicIndex.SmallRelicFragments, 16, 1);
            PlusRelic(Data.RelicIndex.SmallRelicFragments, 21, 1);

            PlusRelic(Data.RelicIndex.GreenRelicFragments, 11, 1);
            PlusRelic(Data.RelicIndex.GreenRelicFragments, 21, 1);

            PlusRelic(Data.RelicIndex.BlueRelicsFragments, 11, 1);
            PlusRelic(Data.RelicIndex.BlueRelicsFragments, 21, 1);

            PlusRelic(Data.RelicIndex.GreenAlchemy, 11);
            PlusRelic(Data.RelicIndex.GreenAlchemy, 21);

            PlusRelic(Data.RelicIndex.BlueAlchemy, 16);

            if (sec == 1 * 60 - 10) GM.enemySpawner.isRelicEnemy = true;
            if (sec == 7 * 60 - 10) GM.enemySpawner.isRelicEnemy = true;
            if (sec == 14 * 60 - 10) GM.enemySpawner.isRelicEnemy = true;
            if (sec == 22 * 60 - 10) GM.enemySpawner.isRelicEnemy = true;
            if (sec == 26 * 60 - 10) GM.enemySpawner.isRelicEnemy = true;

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

    void PlusRelic(Data.RelicIndex relicIndex, int min, int flag = 0)
    {
        if (sec == min * 60)
        {
            AddToPool(relicIndex, flag);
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

    // 풀에서 해당 유물을 제거 (획득 했을때 or 상점에 등장 했을때), 1 = 파편 전용, 2 = 축복 전용
    public void RemoveToPool(Data.RelicIndex index, int flag = 0)
    {
        int grade = (int)GM.data.relicDatas[(int)index].grade;

        // 파편 전용 유물 추가
        if (flag == 0 && Util.IsFragment(index))
            return;
        // 축복 전용 유물 추가
        else if (flag == 0 && GM.data.relicDatas[(int)index].IsGodsBless())
            return;

        relicPool[grade].Remove((int)index);
        //print($"RemoveToPool : {index}");
    }

    // 풀에 해당 유물을 다시 추가 (돼지저금통이나 파편 or 구매하지 않았을때), 1 = 파편 전용, 2 = 축복 전용
    public void AddToPool(Data.RelicIndex index, int flag = 0)
    {
        int grade = (int)GM.data.relicDatas[(int)index].grade;

        // 파편 전용 유물 추가
        if (flag == 0 && (index == Data.RelicIndex.SmallRelicFragments || index == Data.RelicIndex.GreenRelicFragments
        || index == Data.RelicIndex.BlueRelicsFragments))
            return;
        // 축복 전용 유물 추가
        else if (flag == 0 && GM.data.relicDatas[(int)index].IsGodsBless())
            return;

        relicPool[grade].Add((int)index);
        //print($"AddToPool : {index}");
    }

    /// <summary>
    /// relicPool에 존재하는 유물중에서 등급에 맞는 랜덤 유물 인덱스 리스트 반환
    /// flag 1 = 파편조합, flag 2 = 네임드처치, flag 3 = 상점구매
    /// </summary>
    public List<int> GetRandomRelic(Data.RelicGrade grade, int num, int flag = 0)
    {
        List<int> selectedRelics = new List<int>();
        List<int> leftRelics = new List<int>();
        int randomIndex;
        int numCount = 0;

        while (numCount < num)
        {
            leftRelics.Clear();
            // 골라진 유물을 제외하고 leftRelics 리스트를 채우자
            for (int i = 0; i < relicPool[(int)grade].Count; i++)
            {
                Data.RelicIndex relicIndex = (Data.RelicIndex)relicPool[(int)grade][i];
                bool checkFragments = false;

                switch (flag)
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

            int randomRelic = (int)Data.RelicIndex.StrangeSeeds;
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
                randomIndex = UnityEngine.Random.Range(0, leftRelics.Count);
                randomRelic = leftRelics[randomIndex];
            }

            selectedRelics.Add(randomRelic);
            // 상점에 등장하는 유물은 잠시 풀에서 제거, 이 함수를 호출한 함수에서 AddToPool 함수를 꼭 호출해줘야한다.
            if (flag == 3) RemoveToPool((Data.RelicIndex)randomRelic);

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

        // 생성할 때 드랍 풀에서 1개 제거, 파편 제외
        if (index != Data.RelicIndex.SmallRelicFragments && index != Data.RelicIndex.GreenRelicFragments && index != Data.RelicIndex.BlueRelicsFragments)
            GM.relicDropsSpawner.RemoveToPool(index);

        float groundDistance = 0.3f + UnityEngine.Random.Range(0, 0.3f);

        relic.GetComponent<Drops>().InitiateRelic(groundDistance, (int)index, 1, 2f);
    }
}
