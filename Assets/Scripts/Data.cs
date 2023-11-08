using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;

public class Data : MonoBehaviour
{
    public enum SummonIndex
    {
        goblin, skeleton, slime, crab, mushroom, bat,
        ghostWolf, groundFrog, golem, fireWorm, huntress, demon,
        arachne, darkKnight, minotaur, fireDemon, demonMage, babyDragon,
        rhinoTroll, mage, ancientWeapon
    }
    /// <summary> 소한수 종류의 총 개수 </summary>
    public const int summonIndexCount = 21;
    public GameObject[] summonPrefabs = new GameObject[summonIndexCount];

    public enum SummonType { melee, ranger, flight }

    /// <summary>
    /// 외부에서 이 소환수 배열을 통해 소환수 정보를 얻는다
    /// </summary>
    public SummonData[] summonDatas = new SummonData[summonIndexCount];

    private void Awake()
    {
        for (int i = 0; i < summonIndexCount; i++)
        {
            summonDatas[i] = new SummonData(i, summonPrefabs[i]);
        }
    }

    [System.Serializable]
    /// <summary>
    /// 소환수의 모든 능력치 정보를 담은 데이터
    /// </summary>
    public class SummonStat
    {
        public int cost; // 1, 2, 3, 4코스트
        public SummonType type;
        public int price; // 10, 30, 100, 300골드
        public string name;

        public int multi;
        public float moveSpeed;
        public float sight;
        public float weight;
        public int hp;
        public float regen;
        public float defense;

        public int damage;
        public float attackSpeed;
        public float power;
        public float crit;
        public float lifesteal;

        // 원거리 유닛
        public float range;
        public int projectileNum;
        public float projectileSpeed;
        public float projectileExplosion;
    }

    [System.Serializable]
    /// <summary>
    /// 1/2/3성의 정보, Prefab을 담은 소환수 데이터
    /// </summary>
    public struct SummonData
    {
        public SummonIndex index;
        public GameObject prefab;
        public SummonStat[] star;

        public SummonData(int _index, GameObject _prefab)
        {
            index = (SummonIndex)_index;
            star = new SummonStat[3];
            for (int i = 0; i < 3; i++)
                star[i] = new SummonStat();
            prefab = _prefab;
        }
    }
}
