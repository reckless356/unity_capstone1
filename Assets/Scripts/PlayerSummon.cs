using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;

public class PlayerSummon : MonoBehaviour
{
    public GameObject summonPrefab;
    public List<Summon> summons = new List<Summon>();

    // public int maxSummons = 5;
    public int numOfSummons = 0;
    public float radius = 10f;

    // List<Vector3> summonPositions = new List<Vector3>();

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    // 소환수들의 위치를 다시 계산하는 함수 
    public void CalculateSummonPositions()
    {
        float angleBetweenSummons = 360f / numOfSummons; // 소환수 사이의 각도

        for(int i = 0; i < numOfSummons; i++)
        {
            float angle = i * angleBetweenSummons;
            Vector3 pos = CalculatePositionOnCircle(angle);
            summons[i].myOriginPos = pos; // 소환수 자신의 위치 전달
        }
    }

    private Vector3 CalculatePositionOnCircle(float angleInDegrees)
    {
        float angleInRadians = angleInDegrees * Mathf.Deg2Rad;

        // Calculate x and y position
        float x = transform.position.x + radius * Mathf.Cos(angleInRadians);
        float y = transform.position.y + radius * Mathf.Sin(angleInRadians);
        float z = transform.position.z;

        return new Vector3(x, y, z);
    }

    public void AddSummon()
    {
        numOfSummons++;

        GameObject newSummon = Instantiate(summonPrefab, transform.position, Quaternion.identity);
        Summon summonScript = newSummon.GetComponent<Summon>();
        summonScript.playerSummon = this;
        summons.Add(summonScript);
        
        CalculateSummonPositions();
    }

}
