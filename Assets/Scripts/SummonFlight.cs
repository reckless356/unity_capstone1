using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class SummonFlight : Summon
{
    float wallX = 9f;
    float wallY = 5f;
    /// <summary> 회전을 시작하는 시점 </summary>
    public float wallRotateStart = 0.8f;
    public float rotationSpeed = 60;

    float flightAngle = 0f;

    protected override void Awake()
    {
        base.Awake();
        
        wallX *= wallRotateStart;
        wallY *= wallRotateStart;
    }

    protected override void Update()
    {
        base.Update();
    }

    void RotateToDirection(Vector3 direction)
    {
        // 목표 회전 방향의 쿼터니언 계산
        Quaternion targetRotation = Quaternion.LookRotation(Vector3.forward, direction);

        // 점진적으로 회전시키기
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        
    }

    protected override void Move()
    {
        if (transform.position.x > wallX * wallRotateStart || transform.position.x < -wallX * wallRotateStart
        || transform.position.y > wallY * wallRotateStart || transform.position.y < -wallY * wallRotateStart)
        {
            StartComeback();
        }
        else
        {
            StartIdle();
        }

        switch (state)
        {
            case State.idle:
                transform.Translate(transform.up * moveSpeed * Time.deltaTime, Space.World);
                //transform.Rotate(0, 0, rotationSpeed * Time.deltaTime * 0.1f);
                break;

            case State.chasing:
                // // 쫒던 적이 죽었다면 다시 위치 사수
                // if (!chasingEnemy.gameObject.activeSelf) StartIdle();

                // // 적을 추격하는 방향
                // direction = (chasingEnemy.transform.position - transform.position).normalized;
                // rb.velocity = direction * moveSpeed;

                // float enemyPlayerDistance = (chasingEnemy.transform.position - GameManager.instance.player.transform.position).sqrMagnitude;
                // float summonPlayerDistance = (transform.position - GameManager.instance.player.transform.position).sqrMagnitude;

                // // 따라잡히면 지키기 위해 플레이어와 적 사이로 부스트
                // if (chasingEnemy && (enemyPlayerDistance < summonPlayerDistance))
                // {
                //     Vector3 protectDirection = (GameManager.instance.player.transform.position - transform.position
                //     + chasingEnemy.transform.position - transform.position).normalized;
                //     rb.velocity = protectDirection * moveSpeed * protectBoost;
                // }
                break;

            case State.comeback:
                transform.Translate(transform.up * moveSpeed * Time.deltaTime, Space.World);
                //transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
                RotateToDirection(GameManager.instance.player.transform.position - transform.position);
                break;
        }
    }

}
