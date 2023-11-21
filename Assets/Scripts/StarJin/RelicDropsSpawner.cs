using System.Collections;
using System.Collections.Generic;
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

    void Start()
    {
        GM = GameManager.instance;
    }

    List<int> randomIndexes = new List<int>();
    // 미 보유중인 유물중에서 등급에 맞는 랜덤 유물 인덱스 반환
    public int RandomRelic(Data.RelicGrade grade)
    {
        randomIndexes.Clear();

        int TEMP = 40; // 임시로 40개
        for (int i = 3; i < TEMP; i++)
        {
            if (GM.data.relicDatas[i].grade == grade && GM.relicManager.ownedRelic[i] == 0)
            {
                randomIndexes.Add(i);
            }
        }
        if (randomIndexes.Count == 0)
        {
            print("Cannot get any Relic with that Grade !");
        }

        int randomIndex = Random.Range(0, randomIndexes.Count);
        int randomRelic = randomIndexes[randomIndex];
        return randomRelic;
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
}
