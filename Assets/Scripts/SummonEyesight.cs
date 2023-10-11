using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SummonEyesight : MonoBehaviour
{
    public Summon summon;
    Transform playerTransform;
    Collider closestCollider = null;

    float closestDistance = float.MaxValue;

    // Start is called before the first frame update
    void Start()
    {
        summon = GetComponentInParent<Summon>();
        playerTransform = summon.playerTransform;
    }

    // Update is called once per frame
    void Update()
    {
        // 적을 포착했다면
        if (closestCollider != null)
        {
            // 추격 시작
            summon.StartChasing(closestCollider.transform.position);
            closestCollider = null;
            closestDistance = float.MaxValue;
        }
        else
        {
            summon.StartIdle();
        }
    }


    /// <summary>
    /// 시야 안에 적이 존재하면 플레이어와 가장 가까운 적을 찾는다
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            // 플레이어와의 거리
            float distance = Vector3.Distance(playerTransform.position, other.transform.position);

            // 가장 가까운 오브젝트 업데이트
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestCollider = other;
            }
        }
    }
}
