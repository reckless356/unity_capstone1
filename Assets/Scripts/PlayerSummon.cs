using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;

public class PlayerSummon : MonoBehaviour
{
    /// <summary> 소환수 프리팹 1 </summary>
    public GameObject summonPrefab1;
    /// <summary> 모든 소환수의 스크립트 정보를 담는 리스트 </summary>
    public List<Summon> summons = new List<Summon>();

    // public int maxSummons = 5;
    public int numOfSummons = 0;
    public float radius = 5f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        CalculateSummonPositions();

        // N 을 눌러서 소환수 하나 추가
        if(Input.GetKeyDown(KeyCode.N))
        {
            AddSummon(summonPrefab1);
        }

        // M 을 눌러서 마지막 소환수 제거
        if(Input.GetKeyDown(KeyCode.M) && summons.Count > 0)
        {
            DeleteSummon(summons[summons.Count - 1]);
        }
    }
    

    /// <summary>
    /// 소환수들의 위치를 다시 계산해서 소환수들에게 위치를 전달하는 함수 
    /// </summary>
    public void CalculateSummonPositions()
    {
        float angleBetweenSummons = 360f / numOfSummons; // 소환수 사이의 각도

        for(int i = 0; i < numOfSummons; i++)
        {
            float angle = i * angleBetweenSummons;
            Vector3 pos = Util.CalculateCirclePos(transform.position, radius, angle);

            summons[i].SetMyOriginPos(pos, radius * 2); // 소환수들에게 자신의 위치 전달
        }
    }


    /// <summary>
    /// 소환수를 한 마리 추가하는 함수
    /// </summary>
    /// <param name="summonPrefab">소환수 종류</param>"
    public void AddSummon(GameObject summonPrefab)
    {
        numOfSummons++;
        GameObject newSummon = Instantiate(summonPrefab, transform.position, Quaternion.identity);
        Summon summonScript = newSummon.GetComponent<Summon>();
        summons.Add(summonScript);
        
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
        Destroy(summon.gameObject);

        CalculateSummonPositions();
    }

}
