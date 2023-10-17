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
    /// <summary> 복귀하는 최대 거리 비율 </summary>
    public float wallLimit = 0.9f;

    protected override void Awake()
    {
        base.Awake();

        wallX *= wallLimit;
        wallY *= wallLimit;
    }

    protected override void Update()
    {
        base.Update();

        // 공격 쿨타임 중에는 추격하지 않고 정지
        if (state == State.idle)
            FindRandomAndChasing();

        // 정지 중에 공격 쿨타임이 끝났다면
        if (state == State.stop && !IsAttackCooldown())
            StartIdle();
    }

    /// <summary> 시야 안의 랜덤한 적을 추격 (Idle 상태에서만 호출) </summary>
    void FindRandomAndChasing()
    {
        LayerMask enemyLayer = LayerMask.GetMask("Enemy");
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, sightRange, enemyLayer);

        // 시야 안에 아무도 없으면 가만히
        if (hitColliders.Length == 0) return;

        // 타게팅 가능한 적들에 대해서
        List<Enemy> canTargets = new List<Enemy>();
        foreach (Collider2D col in hitColliders)
        {
            Enemy enemy = EnemySpawner.colliderEnemyDict[col as CircleCollider2D];
            if (enemy.CanTargeted(this))
                canTargets.Add(enemy);
        }

        // 타게팅 가능한 적이 있다면
        if (canTargets.Count > 0)
        {
            // 비행 소환수는 랜덤한 적을 타겟
            Enemy random = canTargets[Random.Range(0, canTargets.Count)];
            StartChasing(random);
        }
        else StartComeback();

        return;
    }

    // 트리거시 공격 (비행 전용)
    private void OnTriggerStay2D(Collider2D other)
    {
        // 적과의 충돌만 감지
        if (!other.gameObject.CompareTag("Enemy")) return;

        // 공격 쿨타임이 끝났다면
        if (!Util.Cooldown(attackCooltime, ref endAttackCooltime))
        {
            EnemySpawner.colliderEnemyDict[other as CircleCollider2D].Attacked(this);
            // 공격 후에는 잠시 정지
            StartStop();
        }
    }

    protected override void Move()
    {
        float playerSummonDistance = Vector3.Distance(GameManager.instance.player.transform.position, transform.position);

        // 화면 끝을 나가려 하면 복귀
        if (Math.Abs(transform.position.x) > wallX || Math.Abs(transform.position.y) > wallY)
        {
            StartComeback();
        }

        switch (state)
        {
            case State.idle:
                // 원래 자리를 향하는 방향
                direction = (myOriginPos - transform.position).normalized;
                float originDistance = Vector3.Distance(myOriginPos, transform.position);
                if (originDistance < originRange)
                {
                    rb.velocity = Vector3.zero;
                }
                else rb.velocity = direction * moveSpeed;
                break;

            case State.chasing:
                // 쫒던 적이 죽었다면 다시 위치 사수
                if (!chasingEnemy.gameObject.activeSelf) StartIdle();

                // 적을 추격하는 방향
                direction = (chasingEnemy.transform.position - transform.position).normalized;
                rb.velocity = direction * moveSpeed;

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
                // 원래 자리를 향하는 방향
                direction = (myOriginPos - transform.position).normalized;
                if (playerSummonDistance < originRadius * 1.1f)
                {
                    StartIdle();
                }
                else rb.velocity = direction * moveSpeed;
                break;

            // 원거리 전용
            case State.shooting:
                rb.velocity = Vector3.zero;
                break;

            // 비행 전용
            case State.stop:
                rb.velocity = Vector3.zero;
                break;
        }
    }

    // 정지
    public void StartStop()
    {
        if (chasingEnemy)
        {
            chasingEnemy.Untargeted(this);
            chasingEnemy = null;
        }
        state = State.stop;
    }
}
