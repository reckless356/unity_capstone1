using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

public class SummonFlight : Summon
{
    float wallX = 9f;
    float wallY = 5f;

    List<Enemy> canTargets = new List<Enemy>();

    // /// <summary> 복귀하는 최대 거리 비율 </summary>
    // public float wallLimit = 0.9f;

    protected override void Awake()
    {
        base.Awake();
        circleCollider2D = childTF.GetComponent<CircleCollider2D>();
        // wallX *= wallLimit;
        // wallY *= wallLimit;
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        StartCoroutine(FindCorutine());
    }

    protected override void Update()
    {
        base.Update();

        // 정지 중에 공격 쿨타임이 끝났다면
        if (state == State.stop && !IsAttackCooldown())
            StartIdle();
    }

    IEnumerator FindCorutine()
    {
        while (gameObject.activeSelf == true)
        {
            yield return new WaitForSeconds(0.5f);

            if (state == State.idle)
                FindRandomAndChasing();
        }
    }

    Collider2D[] hitColliders;
    /// <summary> 시야 안의 랜덤한 적을 추격 (Idle 상태에서만 호출) </summary>
    void FindRandomAndChasing()
    {
        Collider2D[] hitColliders = new Collider2D[0];
        hitColliders = Physics2D.OverlapCircleAll(transform.position, stat.sight, enemyLayer);

        // 시야 안에 아무도 없으면 가만히
        if (hitColliders.Length == 0) return;

        canTargets.Clear();
        // 타게팅 가능한 적들에 대해서
        foreach (Collider2D col in hitColliders)
        {
            Enemy enemy = Dictionaries.colliderEnemyDict[col as CircleCollider2D];
            canTargets.Add(enemy);
        }

        // 타게팅 가능한 적이 있다면
        if (canTargets.Count > 0)
        {
            // 비행 소환수는 랜덤한 적을 타겟
            Enemy random = canTargets[Random.Range(0, canTargets.Count)];
            StartChasing(random);
        }
        else StartIdle();

        return;
    }

    // 트리거시 공격 (비행 전용)
    private void OnTriggerStay2D(Collider2D other)
    {
        // 추격 중인 적만 공격 가능
        if (other.gameObject.CompareTag("Enemy") && chasingEnemy == Dictionaries.colliderEnemyDict[other as CircleCollider2D])
        {
            // 공격 쿨타임이 끝났다면
            if (!Util.Cooldown(stat.attackSpeed, ref endAttackCooltime))
            {
                anim.SetTrigger("Attack");
                animShadow.SetTrigger("Attack");
                attackTarget = Dictionaries.colliderEnemyDict[other as CircleCollider2D];
                StartCoroutine(Attack(stat.damage, stat.power, stat.multi, enemyLayer));
                isAttacking = true;
                // 공격 후에는 잠시 정지
                StartStop();
            }
        }
    }

    // private void OnTriggerEnter2D(Collider2D other)
    // {
    //     // 비행 유닛끼리의 Idle 상태에서의 충돌일 때는 서로 밀어낸다
    //     if (other.gameObject.CompareTag("FlightSummon") && state == State.idle)
    //     {
    //         // 너무 가까울때만 밀어내자
    //         if (Vector3.SqrMagnitude(transform.position - other.transform.position) < 1.0f)
    //         {
    //             Vector3 direction = (transform.position - other.transform.position).normalized;
    //             rb.AddForce(direction, ForceMode2D.Force);
    //         }
    //     }
    // }

    protected override void Move()
    {
        float originSummonDistance = Vector3.Distance(myOriginPos, transform.position);

        // 화면 밖을 나가려 하면 복귀
        if (Math.Abs(transform.position.x - GameManager.instance.player.transform.position.x) > wallX
        || Math.Abs(transform.position.y - GameManager.instance.player.transform.position.y) > wallY
        // 복귀 거리를 벗어나면 복귀
        || (state != State.init && originSummonDistance > originComebackDistance * 1.2f))
        {
            StartComeback();
        }

        switch (state)
        {
            case State.idle:
                rb.velocity *= 0.9f;
                break;

            case State.chasing:
                // 쫒던 적이 죽었다면 다시 위치 사수
                if (!chasingEnemy.gameObject.activeSelf)
                {
                    StartIdle();
                    break;
                }

                // 적을 추격하는 방향
                direction = (chasingEnemy.transform.position - transform.position).normalized;
                rb.velocity = direction * stat.moveSpeed;
                break;

            case State.comeback:
                // 원래 자리를 향하는 방향
                direction = (myOriginPos - transform.position).normalized;
                if (originSummonDistance < originRange)
                {
                    StartIdle();
                }
                else rb.velocity = direction * stat.moveSpeed;
                break;

            // 원거리 전용
            case State.shooting:
                rb.velocity = Vector3.zero;
                break;

            // 비행 전용
            case State.stop:
                rb.velocity = Vector3.zero;
                break;

            case State.init:
                float playerSummonDistance = Vector3.Distance(GameManager.instance.player.transform.position, transform.position);

                // 일정 거리까지는 대시해서 이동
                if (playerSummonDistance > originRadius * 0.8f)
                    StartIdle();
                break;
        }
    }

    public override void StartIdle()
    {
        base.StartIdle();
        rb.velocity = Vector3.zero;
    }

    // 추격
    public override void StartChasing(Enemy chasing)
    {
        // 현재 추격중인 적이 아닌 새로운 적이라면
        if (chasingEnemy != chasing)
        {
            chasingEnemy = chasing;
        }
        state = State.chasing;
    }

    // 정지
    public void StartStop()
    {
        if (chasingEnemy)
        {
            chasingEnemy = null;
        }
        state = State.stop;
    }
}
