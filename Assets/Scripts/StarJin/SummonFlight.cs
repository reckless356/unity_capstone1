using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

public class SummonFlight : Summon
{
    // /// <summary> 복귀하는 최대 거리 비율 </summary>
    // public float wallLimit = 0.9f;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        bodyCollider.isTrigger = true;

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
        while (!isDied)
        {
            yield return new WaitForSeconds(0.2f);

            if (state == State.idle)
                FindEnemy();
        }
    }

    Collider2D[] hitColliders;

    /// <summary> 시야 안의 랜덤한 적을 추격 (Idle 상태에서만 호출) </summary>
    protected override bool FindEnemy()
    {
        SetSightAndOrigin();

        hitColliders = Physics2D.OverlapCircleAll(sightOrigin, sight, enemyLayer);


        // 시야 안에 아무도 없으면 가만히
        if (hitColliders.Length == 0) return false;

        // 비행 소환수는 랜덤한 적을 타겟
        Collider2D random;
        Enemy enemy = null;

        // 보스전 중에는 보스만 타겟
        if (GM.playerSummon.combatBoss)
            for (int i = 0; i < hitColliders.Length; i++)
            {
                enemy = Dictionaries.colliderEnemyDict[hitColliders[i] as CircleCollider2D];
                if (enemy.isNamed) break;
                else enemy = null;
            }
        else
        {
            random = hitColliders[Random.Range(0, hitColliders.Length)];
            enemy = Dictionaries.colliderEnemyDict[random as CircleCollider2D];
        }

        StartChasing(enemy);

        return true;
    }

    // 트리거시 공격 (비행 전용)
    protected virtual void OnTriggerStay2D(Collider2D other)
    {
        // 추격 중인 적만 공격 가능
        if (other.gameObject.CompareTag("Enemy") && chasingEnemy == Dictionaries.colliderEnemyDict[other as CircleCollider2D])
        {
            // 공격 쿨타임이 끝났다면
            if (!Util.Cooldown(stat.attackSpeed, ref endAttackCooltime))
            {
                StartCoroutine(Attack(stat.damage, stat.power, stat.multi, enemyLayer, stat.crit, stat.critDamage));
                // 공격 후에는 잠시 정지
                StartStop();
            }
        }
    }

    // 추격
    public override void StartChasing(Enemy chasing)
    {
        if (chasing == null) return;
        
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
        state = State.stop;
    }
}
