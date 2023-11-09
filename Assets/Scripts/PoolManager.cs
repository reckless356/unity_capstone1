using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    Data data;

    public enum PoolIndex
    {
        enemy, coin
    }
    /// <summary> 소환수 풀의 시작 인덱스 </summary>
    int summonStart;

    /// <summary> 투사체 풀의 시작 인덱스 </summary>
    int projectileStart;

    public List<GameObject> prefabs; // 미리 정의될 프리팹
    public List<GameObject> projectilePrefabs; // 투사체 프리팹

    List<GameObject>[] pools;

    void Start()
    {
        data = GameManager.instance.data;
        summonStart = PoolIndex.coin.GetHashCode() + 1;
        projectileStart = summonStart + data.summonPrefabs.Length;

        // 소환수 프리팹을 Pool에 추가
        foreach (var prefab in data.summonPrefabs)
            prefabs.Add(prefab);

        // 투사체 프리팹을 Pool에 추가
        foreach (var prefab in projectilePrefabs)
            prefabs.Add(prefab);

        pools = new List<GameObject>[prefabs.Count];

        for (int index = 0; index < pools.Length; index++)
            pools[index] = new List<GameObject>();
    }

    GameObject GetInPool(int index, Vector3 _position)
    {
        GameObject select = null;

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

    /// <summary>
    /// 미리 정의된 풀에서 하나 가져오기
    /// </summary>
    /// <param name="index"> 가져올 오브젝트 번호 </param>
    public GameObject Get(PoolIndex poolIndex, Vector3 _position)
    {
        int index = (int)poolIndex;
        return GetInPool(index, _position);
    }


    /// <summary>
    /// 소환사 풀에서 하나 가져오기
    /// </summary>
    /// <param name="index"> 가져올 소환수 번호 </param>
    public GameObject Get(Data.SummonIndex summonIndex, Vector3 _position)
    {
        int index = (int)summonIndex + summonStart;
        return GetInPool(index, _position);
    }

    /// <summary>
    /// 투사체 풀에서 하나 가져오기
    /// </summary>
    /// <param name="index"> 가져올 소환수 번호 </param>
    public GameObject Get(Projectile.ProjIndex projIndex, Vector3 _position)
    {
        int index = (int)projIndex + projectileStart;
        return GetInPool(index, _position);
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