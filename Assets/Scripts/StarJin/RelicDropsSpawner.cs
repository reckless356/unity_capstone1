using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RelicDropsSpawner : MonoBehaviour
{
    GameManager GM;

    [SerializeField]
    Sprite[] sprites; // index는 3부터 시작
    [SerializeField]
    Material[] gradeMaterials = new Material[5];
    [SerializeField]
    GameObject relicDropsPrefab;

    public List<int>[] relicSeeds = new List<int>[5];
    int NUMTEMP = 40; // 현재는 40번까지만 존재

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

    // 미 보유중인 유물중에서 등급에 맞는 랜덤 유물 인덱스 반환
    public int GetRandomRelic(Data.RelicGrade grade)
    {
        if (relicSeeds[(int)grade].Count == 0)
            SetRandomSeed(grade);

        if (relicSeeds[(int)grade].Count == 0)
        {
            print("등급 내의 남은 유물 없음");
            return 3; // 바람 부츠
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

        int grade = (int)GM.data.relicDatas[index].grade;
        relicSR.material = gradeMaterials[grade];

        float groundDistance = 0.3f + Random.Range(0, 0.3f);

        relic.GetComponent<Drops>().InitiateRelic(groundDistance, index, -1, 1, 2f, 4f);
    }

    // 유물 등장 순서를 정하는 함수
    int SetRandomSeed(Data.RelicGrade grade)
    {
        List<int> all = new List<int>();
        for (int i = 3; i < NUMTEMP; i++)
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
        Shuffle(all);
        // 유효한 시드가 나올때까지 반복
        while (!IsValidSeed(all))
        {
            Shuffle(all);
            shuffles++;
        }
        relicSeeds[(int)grade] = all;

        // 총 몇번 섞었는지 궁금하니깐
        return shuffles;
    }

    static System.Random rng = new System.Random();
    // Fisher-Yates shuffle algorithm
    void Shuffle<T>(List<T> list)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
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
