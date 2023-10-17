using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    public enum PoolIndex
    {
        bullet, enemy, flightSummon, meleeSummon, rangerSummon, coin
    }

    public GameObject[] prefabs; // 인스펙터에서 초기화
    List<GameObject>[] pools;

    void Awake()
    {
        pools = new List<GameObject>[prefabs.Length];

        for (int index = 0; index < pools.Length; index++)
            pools[index] = new List<GameObject>();
    }

    /// <summary>
    /// 오브젝트 풀에서 하나 가져오기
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

    /// <summary> Get의 Enemy를 생성하는 버전 </summary>
    public GameObject GetEnemy(PoolIndex poolIndex, Vector3 _position)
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

            // 콜라이더 사전을 만든다 (Summon의 시야 감지에서 사용)
            CircleCollider2D circleCollider2D = select.GetComponent<CircleCollider2D>();
            Enemy enemyScript = select.GetComponent<Enemy>();
            Dictionaries.colliderEnemyDict[circleCollider2D] = enemyScript;
        }

        return select;
    }

    /// <summary> Get의 Drops를 생성하는 버전 </summary>
    public GameObject GetDrops(PoolIndex poolIndex, Vector3 _position)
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

            // 콜라이더 사전을 만든다 (Summon의 시야 감지에서 사용)
            CircleCollider2D circleCollider2D = select.GetComponent<CircleCollider2D>();
            Drops drops = select.GetComponent<Drops>();
            Dictionaries.colliderDropsDict[circleCollider2D] = drops;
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