using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using System.Net;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerSummon : MonoBehaviour
{
    GameManager GM;
    public Camera cam;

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

    public float rangerRadius;
    public float meleeRadius;
    public float flightRadius;

    public float baseRangerRadius = 0.5f;
    public float baseMeleeRadius = 1.1f;
    public float baseFlightRadius = 2f;

    public int spawnIndex = 0;
    public Boss combatBoss = null;

    void Start()
    {
        GM = GameManager.instance;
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
        SmoothCameraMove();

        // Z 를 눌러서 소환수 하나 추가
        if (Input.GetKeyDown(KeyCode.Z))
            AddSummon((Data.SummonIndex)spawnIndex, 0);

        // 1 눌러서 다음 소환수
        if (Input.GetKeyDown(KeyCode.Alpha1))
            spawnIndex = (spawnIndex + 1) % Data.summonIndexCount;

        // M 을 눌러서 마지막 소환수 제거
        if (Input.GetKeyDown(KeyCode.M) && summons.Count > 0)
        {
            summons[summons.Count - 1].Damaged(10000);
        }
    }

    public float summonPopulation = 0;
    /// <summary> 보유 중인 소환수의 총 인구 수 </summary>
    public float GetSummonCount()
    {
        if (!GM.relicManager.isSmallFood)
            return summons.Count;
        else
            return summonPopulation;
    }

    // 소환수가 Add되거나 Delete될 때만 새로 계산하자
    public void RefreshSummonPopulation()
    {
        float population = 0;
        foreach (Summon summon in summons)
        {
            int c = summon.stat.cost;
            population += GM.relicManager.smallFoods[c - 1];
        }
        summonPopulation = population;
    }

    //float summonRadiusPow = 0.5f;
    void CalculateSummonRadius()
    {
        rangerRadius = baseRangerRadius * Mathf.Pow(rangerSummons.Count, 0.42f);
        meleeRadius = baseMeleeRadius * Mathf.Pow(meleeSummons.Count, 0.4f);
        flightRadius = baseFlightRadius * Mathf.Pow(flightSummons.Count, 0.46f);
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
                float angle = i * angleBetweenSummons + 120;
                Vector3 pos = Util.CalculateCirclePos(transform.position, rangerRadius, angle);

                rangerSummons[i].SetMyOriginPos(pos, rangerRadius); // 소환수들에게 자신의 위치 전달
            }
        }

        if (flightSummons.Count > 0)
        {
            angleBetweenSummons = 360f / flightSummons.Count; // 소환수 사이의 각도

            for (int i = 0; i < flightSummons.Count; i++)
            {
                float angle = i * angleBetweenSummons + 240;
                Vector3 pos = Util.CalculateCirclePos(transform.position, flightRadius, angle);

                flightSummons[i].SetMyOriginPos(pos, flightRadius); // 소환수들에게 자신의 위치 전달
            }
        }
    }

    public float camVar = 2;
    public float camMul = 1.6f;
    public float camPow = 0.8f;
    /// <summary>
    /// 소환수를 한 마리 추가하는 함수
    /// </summary>
    public void AddSummon(Data.SummonIndex index, int star, Vector3? pos = null)
    {
        if (pos == null) pos = transform.position;
        GameObject newSummon = GameManager.instance.pool.Get(index, (Vector3)pos);

        Summon summon = newSummon.GetComponent<Summon>();
        summon.InitiateStat(index, star);

        int listIndex;
        summons.Add(summon);

        unitList.summonList[(int)index, star].Add(summon);
        unitList.num[(int)index, star]++;
        if (unitList.num[(int)index, 0] + unitList.num[(int)index, 1] + unitList.num[(int)index, 2] == 1)
        {
            unitList.totalnum++;
        }
        if (unitList.num[(int)index, 0] * unitList.num[(int)index, 1] * unitList.num[(int)index, 2] != 0)
        {
            unitList.unitFlag[(int)index] = true;
        }
        unitList.refresh();

        switch (summon.stat.type)
        {
            case Data.SummonType.melee:
                listIndex = Random.Range(0, meleeSummons.Count + 1);
                meleeSummons.Insert(listIndex, newSummon.GetComponent<SummonMelee>());
                break;
            case Data.SummonType.ranger:
                listIndex = Random.Range(0, rangerSummons.Count + 1);
                rangerSummons.Insert(listIndex, newSummon.GetComponent<SummonRanger>());
                break;
            case Data.SummonType.flight:
                listIndex = Random.Range(0, flightSummons.Count + 1);
                flightSummons.Insert(listIndex, newSummon.GetComponent<SummonFlight>());
                break;
        }

        RefreshInfos(summon);
        if (GM.relicManager.isSmallFood) RefreshSummonPopulation();
    }

    /// <summary>
    /// 특정 소환수를 리스트에서 제거하는 함수, 소환수가 죽거나 합쳐질 때 호출
    /// </summary>
    /// <param name="summon">소환수 스크립트</param>
    public void DeleteSummon(Summon summon)
    {
        summons.Remove(summon);
        unitList.DeathUnit(summon);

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

        RefreshInfos(summon);
        if (GM.relicManager.isSmallFood) RefreshSummonPopulation();
    }

    public IEnumerator UpgradeSummon(Summon summon, int star)
    {
        int nextStar = star + 1;
        var index = summon.stat.index;

        unitList.DeathUnit(summon);
        unitList.summonList[(int)index, nextStar].Add(summon);
        unitList.num[(int)index, nextStar]++;
        if (unitList.num[(int)index, 0] + unitList.num[(int)index, 1] + unitList.num[(int)index, 2] == 1)
        {
            unitList.totalnum++;
        }
        if (unitList.num[(int)index, 0] * unitList.num[(int)index, 1] * unitList.num[(int)index, 2] != 0)
        {
            unitList.unitFlag[(int)index] = true;
        }
        unitList.refresh();

        yield return new WaitForSeconds(0.5f);

        summon.InitiateStat(index, nextStar);
    }

    void RefreshInfos(Summon summon)
    {
        CalculateSummonRadius();
        CalculateSummonPositions();
        foreach (var _summon in summons)
            _summon.RePosition(summon.stat.type);
        startValue = cam.orthographicSize;
        endValue = camVar + Mathf.Pow(GetSummonCount(), camPow) * camMul;
        currentTime = 0;
    }

    float duration = 1f;
    float currentTime = 1f;
    float startValue;
    float endValue;
    void SmoothCameraMove()
    {
        if (currentTime < duration)
        {
            currentTime += Time.deltaTime;
            float t = currentTime / duration;
            t = Mathf.SmoothStep(0f, 1f, t); // SmoothStep을 사용하여 보간

            float smoothedValue = Mathf.Lerp(startValue, endValue, t);

            cam.orthographicSize = smoothedValue;
            GameManager.instance.camMultiplier = smoothedValue / GameManager.instance.camOriginSize;
        }
    }
}
