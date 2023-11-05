using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    Data data;

    public enum PoolIndex
    {
        bullet, enemy, coin
    }
    /// <summary> 소환수 풀의 시작 인덱스 </summary>
    int summonStart;

    public List<GameObject> prefabs; // 미리 정의될 프리팹
    List<GameObject>[] pools;

    void Awake()
    {
        summonStart = PoolIndex.coin.GetHashCode() + 1;
    }

    void Start()
    {
        data = GameManager.instance.data;
        
        // 소환수 프리팹을 Pool에 추가
        foreach (var prefab in data.summonPrefabs)
            prefabs.Add(prefab);

        pools = new List<GameObject>[prefabs.Count];

        for (int index = 0; index < pools.Length; index++)
            pools[index] = new List<GameObject>();
    }

    /// <summary>
    /// 미리 정의된 풀에서 하나 가져오기
    /// </summary>
    /// <param name="index"> 가져올 오브젝트 번호 </param>
    public GameObject Get(PoolIndex poolIndex, Vector3 _position)
    {
        GameObject select = null;

        foreach (GameObject item in pools[(int)poolIndex])
        {
            if (!item.activeSelf)
            {
                select = item;
                select.transform.position = _position;
                select.SetActive(true);
                break;
            }
        }

        if (!select)
        {
            select = Instantiate(prefabs[(int)poolIndex], _position, Quaternion.identity);
            select.transform.parent = this.transform;
            pools[(int)poolIndex].Add(select);
        }

        return select;
    }

    /// <summary>
    /// 소환사 풀에서 하나 가져오기
    /// </summary>
    /// <param name="index"> 가져올 소환수 번호 </param>
    public GameObject Get(Data.SummonIndex summonIndex, Vector3 _position)
    {
        GameObject select = null;
        int index = (int)summonIndex + summonStart;

        foreach (GameObject item in pools[index])
        {
            if (!item.activeSelf)
            {
                select = item;
                select.transform.position = _position;
                select.SetActive(true);
                break;
            }
        }

        if (!select)
        {
            select = Instantiate(prefabs[index], _position, Quaternion.identity);
            select.transform.parent = this.transform;
            pools[index].Add(select);
        }

        return select;
    }

    public void Clear(int index)
    {
        foreach (GameObject item in pools[index])
            item.SetActive(false);
    }

    public void ClearAll()
    {
        for (int index = 0; index < pools.Length; index++)
            foreach (GameObject item in pools[index])
                item.SetActive(false);
    }
}