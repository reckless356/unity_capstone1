using System;
using System.Collections;
using System.Collections.Generic;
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
        bodyCollider = childTF.GetComponent<CircleCollider2D>();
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
        while (gameObject.activeSelf == true)
        {
            yield return new WaitForSeconds(0.2f);

            if (state == State.idle || GM.playerSummon.combatBoss)
                FindRandomAndChasing();
        }
    }

    Collider2D[] hitColliders;
    /// <summary> 시야 안의 랜덤한 적을 추격 (Idle 상태에서만 호출) </summary>
    void FindRandomAndChasing()
    {
        float summonPlayerDistance = Vector2.Distance(transform.position, GameManager.instance.playerPos);
        Vector3 sightOrigin = (transform.position + GameManager.instance.playerPos) * 0.5f;
        float sight = (summonPlayerDistance + stat.sight * 2) * 0.5f;

        hitColliders = Physics2D.OverlapCircleAll(sightOrigin, sight, enemyLayer);


        // 시야 안에 아무도 없으면 가만히
        if (hitColliders.Length == 0) return;

        // 비행 소환수는 랜덤한 적을 타겟
        Collider2D random = hitColliders[Random.Range(0, hitColliders.Length)];
        Enemy enemy = Dictionaries.colliderEnemyDict[random as CircleCollider2D];
        StartChasing(enemy);

        return;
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
                StartCoroutine(Attack(stat.damage, stat.power, stat.multi, enemyLayer, stat.crit));
                // 공격 후에는 잠시 정지
                StartStop();
            }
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
