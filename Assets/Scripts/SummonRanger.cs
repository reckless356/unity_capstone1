using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class SummonRanger : Summon
{
    [SerializeField]
    GameObject projectilePrefab;

    public float projectileSpeed = 10f;
    public float attackRange = 5f;

    protected override void Start()
    {
        base.Start();
        summonType = SummonType.ranger;
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        FindClosestAndChasing();
        if (chasingEnemy) CheckingDistanceAndShooting();
    }

    /// <summary> 사거리 내에 있다면 발사 </summary>
    void CheckingDistanceAndShooting()
    {
        float distance = (chasingEnemy.transform.position - transform.position).sqrMagnitude;
        if (distance < attackRange * attackRange)
        {
            if (state != State.shooting) StartShooting();

            // 공격 쿨타임이 끝났다면
            if (!Util.Cooldown(attackCooltime, ref endAttackCooltime))
            {
                Shooting((chasingEnemy.transform.position - transform.position).normalized);
            }
        }
    }

    /// <summary> 투사체 생성 후 초기화 </summary>
    void Shooting(Vector3 direction)
    {
        GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.Euler(direction.x, direction.y, 0f));
        projectile.GetComponent<Projectile>().InitiateNormal(direction, projectileSpeed, damage, knockbackPower);
    }

    void StartShooting()
    {
        state = State.shooting;
    }

    // 위치 사수
    public override void StartIdle()
    {
        if (chasingEnemy)
        {
            chasingEnemy = null;
        }
        state = State.idle;
    }

    // 추격
    public override void StartChasing(Enemy chasing)
    {
        // 현재 추격중인 적이 아닌 새로운 적이라면
        if (chasingEnemy != chasing)
        {
            chasingEnemy = chasing;

            state = State.chasing;
        }
    }

    // 강제 복귀
    public override void StartComeback()
    {
        if (chasingEnemy)
        {
            chasingEnemy = null;
        }
        state = State.comeback;
    }

    /// <summary>
    /// 가장 가까운 적을 추격 
    /// </summary>
    void FindClosestAndChasing()
    {
        // // 지금 추격이 끝날 때까지 기다리자
        // if (state == Summon.State.chasing) return;

        if (InMySight.Count > 0)
        {
            // 시야 안의 적들을 플레이어에 가장 가까운 순서대로 정렬
            InMySight = InMySight.OrderBy(enemy => (enemy.transform.position - Player.instance.transform.position).sqrMagnitude).ToList();

            // 가장 가까운 적부터 추격 가능한지 확인
            for (int i = 0; i < InMySight.Count; i++)
            {
                Enemy closestEnemy = InMySight[i];

                // 복귀 중에는 추격하지 않는다
                if (state == Summon.State.comeback) continue;

                // 소환수 분포 범위를 벗어나서 무적중인 적은 추격하지 않는다
                if (closestEnemy.isImmune &&
                (closestEnemy.transform.position - Player.instance.transform.position).sqrMagnitude
                > originRadius * originRadius) continue;

                StartChasing(closestEnemy);
                return;
            }
        }
        // 시야 안에 적이 없다면 위치 사수
        else StartIdle();
    }
}
