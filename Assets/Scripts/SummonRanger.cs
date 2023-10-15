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

        // 쫒던 적이 살아있다면 공격
        if (chasingEnemy && chasingEnemy.gameObject.activeSelf)
            CheckingDistanceAndShooting();
        else
            StartIdle();

        if (state == State.idle || state == State.shooting)
            FindClosestAndChasing();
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

    /// <summary> 가장 가까운 적을 추격 (Idle, Shooting 상태에서만 호출) </summary>
    void FindClosestAndChasing()
    {
        LayerMask enemyLayer = LayerMask.GetMask("Enemy");
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, sightRange, enemyLayer);

        // 시야 안에 아무도 없으면 가만히
        if (hitColliders.Length == 0) return;

        // 원거리는 소환수 자신과 가장 가까운 적을 우선
        hitColliders = hitColliders.OrderBy(collider => (collider.transform.position - transform.position).sqrMagnitude).ToArray();

        // 가장 가까운 적을 추격
        Enemy closestEnemy = EnemySpawner.colliderEnemyDict[hitColliders[0] as CircleCollider2D];

        StartChasing(closestEnemy);
        return;
    }
}
