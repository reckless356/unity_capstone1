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
    List<SummonMelee> meleeSummons = new List<SummonMelee>();
    List<SummonRanger> rangerSummons = new List<SummonRanger>();
    List<SummonFlight> flightSummons = new List<SummonFlight>();

    // public int maxSummons = 5;
    public int numOfSummons = 0;
    public float meleeRadius = 5f;
    public float rangerRadius = 3f;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        CalculateSummonPositions();

        // Z 를 눌러서 근접 소환수 하나 추가
        if (Input.GetKeyDown(KeyCode.Z))
        {
            AddSummon((int)PoolManager.PoolIndex.meleeSummon);
        }

        // X 를 눌러서 원거리 소환수 하나 추가
        if (Input.GetKeyDown(KeyCode.X))
        {
            AddSummon((int)PoolManager.PoolIndex.rangerSummon);
        }

        // C 를 눌러서 비행 소환수 하나 추가
        if (Input.GetKeyDown(KeyCode.C))
        {
            AddSummon((int)PoolManager.PoolIndex.flightSummon);
        }

        // M 을 눌러서 마지막 소환수 제거
        if (Input.GetKeyDown(KeyCode.M) && summons.Count > 0)
        {
            DeleteSummon(summons[summons.Count - 1]);
        }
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
    }


    /// <summary>
    /// 소환수를 한 마리 추가하는 함수
    /// </summary>
    /// <param name="index"> 소환수 번호 </param>"
    public void AddSummon(int index)
    {
        numOfSummons++;
        GameObject newSummon = GameManager.instance.pool.Get(index, transform.position);

        Summon summonScript = newSummon.GetComponent<Summon>();
        summons.Add(summonScript);

        switch (summonScript.summonType)
        {
            case Summon.SummonType.melee:
                meleeSummons.Add(newSummon.GetComponent<SummonMelee>());
                break;
            case Summon.SummonType.ranger:
                rangerSummons.Add(newSummon.GetComponent<SummonRanger>());
                break;
            case Summon.SummonType.flight:
                flightSummons.Add(newSummon.GetComponent<SummonFlight>());
                break;
        }

        CalculateSummonPositions();
    }

    /// <summary>
    /// 특정 소환수를 리스트에서 제거하는 함수, 소환수가 죽거나 합쳐질 때 호출
    /// </summary>
    /// <param name="summon">소환수 스크립트</param>
    public void DeleteSummon(Summon summon)
    {
        numOfSummons--;
        summons.Remove(summon);
        summon.gameObject.SetActive(false);

        switch (summon.summonType)
        {
            case Summon.SummonType.melee:
                meleeSummons.Remove(summon.GetComponent<SummonMelee>());
                break;
            case Summon.SummonType.ranger:
                rangerSummons.Remove(summon.GetComponent<SummonRanger>());
                break;
            case Summon.SummonType.flight:
                flightSummons.Add(summon.GetComponent<SummonFlight>());
                break;
        }

        CalculateSummonPositions();
    }

}
