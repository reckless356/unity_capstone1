using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Summon : MonoBehaviour
{
    Rigidbody2D rb;

    /// <summary> 나의 원래 위치 </summary>
    Vector3 myOriginPos;
    float originRange = 0.1f;
    float originMaxRadius;
    //float decelerationStartDistance = 2f;
    public float moveSpeed = 10f;
    public float attackCooltime = 1f;
    public float attackRange = 2f;
    public float attackForce = 10f;

    Vector3 direction;
    Enemy chasingEnemy = null;
    Rigidbody2D chasingRb = null;
    public enum State
    {
        idle, chasing, comeback
    }
    public State state;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    float lastAttackTime = 0;
    float prev = 0;
    // Update is called once per frame
    void FixedUpdate()
    {
        Move();

        if (lastAttackTime != prev)
        {
            prev = lastAttackTime;
            print(lastAttackTime);
        }

        // 추격중인 적이 존재하고
        if (chasingEnemy != null)
        {
            float distance = Vector3.Distance(chasingEnemy.transform.position, transform.position);
            // 사거리 안에 있다면
            if (distance < attackRange)
            {
                // 공격 쿨타임이 끝났다면
                if (!Util.Cooldown(attackCooltime, ref lastAttackTime))
                {
                    chasingEnemy.Attacked(this);
                }
            }
        }
    }

    void Move()
    {
        //float dotProduct = Vector3.Dot(rb.velocity.normalized, direction);
        float originDistance = Vector3.Distance(myOriginPos, transform.position);

        if (originDistance > originMaxRadius)
        {
            state = State.comeback;
        }

        switch (state)
        {
            case State.idle:
                // 원래 자리를 향하는 방향
                direction = (myOriginPos - transform.position).normalized;
                if (originDistance < originRange)
                {
                    rb.velocity = Vector3.zero;
                }
                else rb.velocity = direction * moveSpeed;
                break;

            case State.chasing:
                // 적을 추격하는 방향
                direction = (chasingEnemy.transform.position - transform.position).normalized;
                rb.velocity = direction * moveSpeed;

                // // 가야하는 방향과 현재 속도의 방향이 다를때
                // if (dotProduct < 0)
                // {
                //     // 속도를 줄이고
                //     rb.velocity *= 0.9f;
                //     // 올바른 방향으로 속도 조정
                //     rb.AddForce(direction * moveSpeed * 0.1f, ForceMode2D.Force);
                // }
                // // 최대 속도를 초과하지 않을때
                // if (Vector3.Dot(rb.velocity, direction) < moveSpeed)
                // {
                //     // 가야하는 방향으로 힘을 가함
                //     rb.AddForce(direction * moveSpeed * 0.1f, ForceMode2D.Impulse);
                // }
                break;

            case State.comeback:
                // 원래 자리를 향하는 방향
                direction = (myOriginPos - transform.position).normalized;
                if (originDistance < originRange)
                {
                    rb.velocity = Vector3.zero;
                    StartIdle();
                }
                else rb.velocity = direction * moveSpeed;
                break;
        }
    }


    public void SetMyOriginPos(Vector3 pos, float maxRadius)
    {
        myOriginPos = pos;
        originMaxRadius = maxRadius;
    }

    // 추격
    public void StartChasing(Enemy chasing)
    {
        if (chasingEnemy != chasing)
        {
            chasingEnemy = chasing;
            chasingRb = chasing.GetComponent<Rigidbody2D>();
            state = State.chasing;
        }
    }

    // 복귀
    public void StartIdle()
    {
        chasingEnemy = null;
        chasingRb = null;
        state = State.idle;
    }
}
