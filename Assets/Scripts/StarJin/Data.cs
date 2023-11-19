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

    public enum EnemyIndex
    {
        adventurer, hunter, knight, officer, samurai, soldier,
        swordWarrior, lampSkeleton, lightningGod
    }

    /// <summary> 소한수 종류의 총 개수 </summary>
    public const int summonIndexCount = 21;
    /// <summary> 적 종류의 총 개수 (보스 제외) </summary>
    public const int enemyIndexCount = 9;

    public GameObject[] summonPrefabs = new GameObject[summonIndexCount];

    public enum SummonType { melee, ranger, flight }

    /// <summary>
    /// 외부에서 이 소환수 배열을 통해 소환수 정보를 얻는다
    /// </summary>
    public SummonData[] summonDatas = new SummonData[summonIndexCount];
    public EnemyStat[] enemyStats = new EnemyStat[enemyIndexCount];
    public LevelData[] levelDatas = new LevelData[21];

    private void Awake()
    {
        for (int i = 0; i < summonIndexCount; i++)
        {
            summonDatas[i] = new SummonData(i, summonPrefabs[i]);
        }

        for (int i = 0; i < enemyIndexCount; i++)
        {
            enemyStats[i] = new EnemyStat();
        }
    }

    [System.Serializable]
    /// <summary>
    /// 소환수의 모든 능력치 정보를 담은 데이터
    /// </summary>
    public class SummonStat
    {
        public SummonIndex index;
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
        public int defense;

        public int damage;
        public float attackSpeed;
        public float power;
        public int crit;
        public float lifesteal;

        // 원거리 유닛
        public float range;
        public int projectileNum;
        public float projectileSpeed;
        public float projectileExplosion;
    }

    [System.Serializable]
    public class EnemyStat
    {
        public int hp; // 시간에 따라 달라지는 체력
        public int originHp; // 0분 시점의 체력
        public int defense;

        public int damage;
        public float attackSpeed;
        public float power;
        public int multi;

        public float moveSpeed;
        public float weight;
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
            {
                star[i] = new SummonStat();
                star[i].index = index;
            }
            prefab = _prefab;
        }
    }

    [System.Serializable]
    public class LevelData
    {
        public int maxSummon; // 최대소환수
        public int levelUpCost; // 레벨업 비용
        public int pCost10; // 1코 확률

        public int pCost30; // 2코 확률
        public int pCost100; // 3코 확률
        public int pCost300; // 4코 확률
        public int sumOfPercent; //확률 합계
        public int rerollCost; //리롤 비용
    }
    
}
