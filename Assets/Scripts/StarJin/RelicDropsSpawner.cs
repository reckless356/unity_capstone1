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

    [ContextMenu("RandomSeedTest")]
    void RandomSeedTest()
    {
        print(SetRandomSeed(Data.RelicGrade.common));
        print(SetRandomSeed(Data.RelicGrade.uncommon));
        print(SetRandomSeed(Data.RelicGrade.rare));
    }

    const int min = 60;
    int sec = 0;
    public IEnumerator RelicCoditionTimer()
    {

        while (sec <= 1800)
        {
            DisableRelic(Data.RelicIndex.SummoningRitual, 10);
            DisableRelic(Data.RelicIndex.StolenTreasure, 19);
            DisableRelic(Data.RelicIndex.Restart, 19);
            DisableRelic(Data.RelicIndex.BountyHunter, 21);
            DisableRelic(Data.RelicIndex.LoanShark, 24);

            yield return Util.wait1sec;
            sec++;
        }
    }

    void DisableRelic(Data.RelicIndex relicIndex, int min)
    {
        if (sec == min * 60)
        {
            var relicData = GM.data.relicDatas[(int)relicIndex];
            relicData.dropNum = 0;
            SetRandomSeed(relicData.grade);
        }
    }

    // 미 보유중인 유물중에서 등급에 맞는 랜덤 유물 인덱스 반환
    public int GetRandomRelic(Data.RelicGrade grade, bool isDrop = false)
    {
        if (relicSeeds[(int)grade].Count <= 3)
            SetRandomSeed(grade);

        if (relicSeeds[(int)grade].Count == 0)
        {
            print("등급 내의 남은 유물 없음");
            return (int)Data.RelicIndex.WoodenSword; // 목검
        }

        var relic = relicSeeds[(int)grade][0];
        relicSeeds[(int)grade].RemoveAt(0);
        return relic;
    }

    public void SpawnRelic(int index, Vector2 position)
    {
        var relic = Instantiate(relicDropsPrefab, position, Quaternion.identity);
        var relicSR = relic.GetComponentInChildren<SpriteRenderer>();
        relicSR.sprite = sprites[index];

        var relicData = GM.data.relicDatas[(int)index];
        int grade = (int)relicData.grade;
        relicSR.material = gradeMaterials[grade];
        relicData.dropNum--;

        float groundDistance = 0.3f + Random.Range(0, 0.3f);

        relic.GetComponent<Drops>().InitiateRelic(groundDistance, index, 1, 2f);
    }

    // 유물 등장 순서를 정하는 함수
    public int SetRandomSeed(Data.RelicGrade grade)
    {
        List<int> all = new List<int>();
        for (int i = 3; i < Data.relicIndexCount; i++)
        {
            var relicData = GM.data.relicDatas[i];
            if (relicData.grade == grade)
            {
                // 드랍 가능 개수만큼 집어넣고
                for (int j = 0; j < relicData.dropNum; j++)
                    all.Add(i);
            }
        }
        relicSeeds[(int)grade].Clear();

        int shuffles = 1;
        Util.Shuffle(all);
        // 유효한 시드가 나올때까지 반복
        while (!IsValidSeed(all))
        {
            Util.Shuffle(all);
            shuffles++;

            if (shuffles > 100)
            {
                print("100번 넘게 시드 섞임");
                break;
            }
        }
        relicSeeds[(int)grade] = all;

        // 총 몇번 섞었는지 궁금하니깐
        return shuffles;
    }


    // 인접한 2칸 이내에 동일한 유물이 있으면 안됨
    bool IsValidSeed(List<int> list)
    {
        for (int i = 2; i < list.Count; i++)
        {
            if (list[i] == list[i - 1] || list[i] == list[i - 2])
            {
                return false;
            }
        }
        return true;
    }
}
