using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;

public class PlayerSummon : MonoBehaviour
{
    /// <summary> 모든 소환수 프리팹 리스트 </summary>
    public List<GameObject> summonPrefabs = new List<GameObject>();

    /// <summary> 보유중인 모든 소환수의 스크립트 정보를 담는 리스트 </summary>
    public List<Summon> summons = new List<Summon>();

    // 근접, 원거리, 비행 소환수의 위치 계산용 리스트
    List<SummonMelee> meleeSummons = new List<SummonMelee>();
    List<SummonRanger> rangerSummons = new List<SummonRanger>();
    List<SummonFlight> flightSummons = new List<SummonFlight>();

    /// <summary> 모든 소환수 인덱스별 소환수 보유 정보 리스트 </summary>
    public List<Summon>[] indexSummons = new List<Summon>[Data.summonIndexCount];
    UnitList unitList;

    public float flightRadius = 4f;
    public float meleeRadius = 2.2f;
    public float rangerRadius = 0.9f;

    public int spawnIndex = 0;

    void Start() {
        unitList = GameManager.instance.unitList;
    }

    void Awake()
    {
        for (int index = 0; index < indexSummons.Length; index++)
            indexSummons[index] = new List<Summon>();
    }

    // Update is called once per frame
    void Update()
    {
        CalculateSummonPositions();

        // Z 를 눌러서 소환수 하나 추가
        if (Input.GetKeyDown(KeyCode.Z))
            AddSummon((Data.SummonIndex)spawnIndex, 0);

        // 1 눌러서 다음 소환수
        if (Input.GetKeyDown(KeyCode.Alpha1))
            spawnIndex = (spawnIndex+1)%Data.summonIndexCount;

        // M 을 눌러서 마지막 소환수 제거
        if (Input.GetKeyDown(KeyCode.M) && summons.Count > 0)
        {
            summons[summons.Count - 1].Damaged(10000);
        }
    }

    /// <summary> 보유 중인 소환수의 총 갯수 </summary>
    public int NumberOfSummons()
    {
        return summons.Count;
    }


    /// <summary>
    /// 소환수들의 위치를 다시 계산해서 소환수들에게 위치를 전달하는 함수 
    /// </summary>
    public void CalculateSummonPositions()
    {
        float angleBetweenSummons;
        if (meleeSummons.Count > 0)
        {
            angleBetweenSummons = 360f / meleeSummons.Count; // 소환수 사이의 각도

            for (int i = 0; i < meleeSummons.Count; i++)
            {
                float angle = i * angleBetweenSummons;
                Vector3 pos = Util.CalculateCirclePos(transform.position, meleeRadius, angle);

                meleeSummons[i].SetMyOriginPos(pos, meleeRadius); // 소환수들에게 자신의 위치 전달
            }
        }

        if (rangerSummons.Count > 0)
        {
            angleBetweenSummons = 360f / rangerSummons.Count; // 소환수 사이의 각도

            for (int i = 0; i < rangerSummons.Count; i++)
            {
                float angle = i * angleBetweenSummons;
                Vector3 pos = Util.CalculateCirclePos(transform.position, rangerRadius, angle);

                rangerSummons[i].SetMyOriginPos(pos, rangerRadius); // 소환수들에게 자신의 위치 전달
            }
        }

        if (flightSummons.Count > 0)
        {
            angleBetweenSummons = 360f / flightSummons.Count; // 소환수 사이의 각도

            for (int i = 0; i < flightSummons.Count; i++)
            {
                float angle = i * angleBetweenSummons;
                Vector3 pos = Util.CalculateCirclePos(transform.position, flightRadius, angle);

                flightSummons[i].SetMyOriginPos(pos, flightRadius); // 소환수들에게 자신의 위치 전달
            }
        }
    }


    /// <summary>
    /// 소환수를 한 마리 추가하는 함수
    /// </summary>
    public void AddSummon(Data.SummonIndex index, int star)
    {
        GameObject newSummon = GameManager.instance.pool.Get(index, transform.position);

        Summon summonScript = newSummon.GetComponent<Summon>();
        summons.Add(summonScript);
        summonScript.InitiateStat(index, star);
        unitList.summonList[(int)index, star].Add(summonScript);
        unitList.num[(int)index,star]++;
        if (unitList.num[(int)index,0]+unitList.num[(int)index,1]+unitList.num[(int)index,2] == 1) {
            unitList.totalnum++;
        }
        unitList.refresh();

        switch (summonScript.stat.type)
        {
            case Data.SummonType.melee:
                meleeSummons.Add(newSummon.GetComponent<SummonMelee>());
                break;
            case Data.SummonType.ranger:
                rangerSummons.Add(newSummon.GetComponent<SummonRanger>());
                break;
            case Data.SummonType.flight:
                flightSummons.Add(newSummon.GetComponent<SummonFlight>());
                break;
        }
        
        CalculateSummonPositions();
        summonScript.DashToOriginPos();
    }

    /// <summary>
    /// 특정 소환수를 리스트에서 제거하는 함수, 소환수가 죽거나 합쳐질 때 호출
    /// </summary>
    /// <param name="summon">소환수 스크립트</param>
    public void DeleteSummon(Summon summon)
    {
        summons.Remove(summon);

        switch (summon.stat.type)
        {
            case Data.SummonType.melee:
                meleeSummons.Remove(summon.GetComponent<SummonMelee>());
                break;
            case Data.SummonType.ranger:
                rangerSummons.Remove(summon.GetComponent<SummonRanger>());
                break;
            case Data.SummonType.flight:
                flightSummons.Remove(summon.GetComponent<SummonFlight>());
                break;
        }

        CalculateSummonPositions();
    }

}
