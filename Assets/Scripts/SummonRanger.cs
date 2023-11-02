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

    public Vector3 attackDir;

    protected override void Awake()
    {
        base.Awake();
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        // 쫒던 적이 살아있다면 공격
        if (state == State.chasing || state == State.shooting)
        {
            if (chasingEnemy && chasingEnemy.gameObject.activeSelf)
                CheckingDistanceAndShooting();
            else
                StartIdle();
        }
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        StartCoroutine(FindCorutine());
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
                anim.SetTrigger("Attack");
                animShadow.SetTrigger("Attack");
                attackDir = (chasingEnemy.transform.position - transform.position).normalized;
                if (isLeft && attackDir.x > 0.1f)
                {
                    FlipSprite(false);
                }
                else if (!isLeft && attackDir.x < - 0.1f)
                {
                    FlipSprite(true);
                }

                Invoke("Shooting", 0.5f);
                isAttacking = true;
            }
        }
    }

    /// <summary> 투사체 생성 후 초기화 </summary>
    void Shooting()
    {
        GameObject projectile = GameManager.instance.pool.Get((int)PoolManager.PoolIndex.bullet, transform.position);
        projectile.GetComponent<Projectile>().InitiateNormal(attackDir, projectileSpeed, damage, knockbackPower);
        isAttacking = false;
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

    IEnumerator FindCorutine()
    {
        while (gameObject.activeSelf == true)
        {
            yield return new WaitForSeconds(0.5f);

            if (state == State.idle || state == State.shooting)
                FindClosestAndChasing();
        }
    }


    /// <summary> 가장 가까운 적을 추격 (Idle, Shooting 상태에서만 호출) </summary>
    void FindClosestAndChasing()
    {
        Collider2D[] hitColliders = new Collider2D[0];
        hitColliders = Physics2D.OverlapCircleAll(myOriginPos, sightRange, enemyLayer);
        
        Util.SightTuning(hitColliders.Length, ref sightUse, 2, 8);

        // 시야 안에 아무도 없으면 가만히
        if (hitColliders.Length == 0) return;

        // 원거리는 소환수 자신과 가장 가까운 적을 우선
        float closestDistanceSqr = float.MaxValue;
        Collider2D closestCollider = null;

        foreach (var collider in hitColliders)
        {
            float distanceSqr = (collider.transform.position - transform.position).sqrMagnitude;
            if (distanceSqr < closestDistanceSqr)
            {
                closestDistanceSqr = distanceSqr;
                closestCollider = collider;
            }
        }

        // 가장 가까운 적을 추격
        Enemy closestEnemy = Dictionaries.colliderEnemyDict[closestCollider as CircleCollider2D];

        StartChasing(closestEnemy);
        return;
    }
}
