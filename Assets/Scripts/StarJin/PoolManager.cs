using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    Data data;
    EnemySpawner enemySpawner;

    public enum PoolIndex
    {
        damageEffect, upgradeSoul, bloodyCoin, coin
    }
    /// <summary> 소환수 풀의 시작 인덱스 </summary>
    public int summonStart;

    /// <summary> 적 풀의 시작 인덱스 </summary>
    public int enemyStart;

    /// <summary> 투사체 풀의 시작 인덱스 </summary>
    public int projectileStart;

    public List<GameObject> prefabs; // 미리 정의될 프리팹
    public List<GameObject> projectilePrefabs; // 투사체 프리팹

    List<GameObject>[] pools;

    void Start()
    {
        data = GameManager.instance.data;
        enemySpawner = GameManager.instance.enemySpawner;
        summonStart = PoolIndex.coin.GetHashCode() + 1;
        enemyStart = summonStart + data.summonPrefabs.Length;
        projectileStart = enemyStart + enemySpawner.enemyPrefabs.Length;

        // 소환수 프리팹을 Pool에 추가
        foreach (var prefab in data.summonPrefabs)
            prefabs.Add(prefab);

        // 적 프리팹을 Pool에 추가
        foreach (var prefab in enemySpawner.enemyPrefabs)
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
            select.transform.SetParent(transform, false);
            pools[index].Add(select);
        }

        return select;
    }

    /// <summary> 미리 정의된 풀에서 하나 가져오기 </summary>
    public GameObject Get(PoolIndex poolIndex, Vector3 _position)
    {
        int index = (int)poolIndex;
        return GetInPool(index, _position);
    }


    /// <summary> 소환사 풀에서 하나 가져오기 </summary>
    public GameObject Get(Data.SummonIndex summonIndex, Vector3 _position)
    {
        int index = (int)summonIndex + summonStart;
        return GetInPool(index, _position);
    }

    /// <summary> 적 풀에서 하나 가져오기 </summary>
    public GameObject Get(Data.EnemyIndex enemyIndex, Vector3 _position)
    {
        int index = (int)enemyIndex + enemyStart;
        return GetInPool(index, _position);
    }

    /// <summary> 투사체 풀에서 하나 가져오기 </summary>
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