using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class SummonMelee : Summon
{
    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        StartCoroutine(FindCorutine());
    }

    protected override void Update()
    {
        base.Update();
    }

    // 충돌시 공격 (근거리 전용)
    private void OnCollisionStay2D(Collision2D other)
    {
        // 적과의 충돌만 감지
        if (!other.gameObject.CompareTag("Enemy")) return;

        // 공격 쿨타임이 끝났다면
        if (!Util.Cooldown(stat.attackSpeed, ref endAttackCooltime))
        {
            StartCoroutine(Attack(stat.damage, stat.power, stat.multi, enemyLayer));
        }
    }

    protected override IEnumerator Attack(int _damage, float _power, int multi, LayerMask opponentLayer)
    {
        StartCoroutine(base.Attack(_damage, _power, multi, opponentLayer));

        yield return new WaitForSeconds(attackAnimTime[0]);
        StartIdle();
    }

    IEnumerator FindCorutine()
    {
        while (gameObject.activeSelf == true)
        {
            yield return new WaitForSeconds(0.2f);

            if (state == State.idle)
                FindClosestAndChasing();
        }
    }

    // // 디버깅용
    // private void OnDrawGizmos()
    // {
    //     // Gizmos.color = Color.blue;
    //     // Gizmos.DrawWireSphere(myOriginPos, originComebackDistance);

    //     // Gizmos.color = Color.blue;
    //     // Gizmos.DrawWireSphere(sightOrigin, sight);

    //     // Gizmos.color = Color.green;
    //     // Gizmos.DrawWireSphere(transform.position, stat.sight);
    // }

    Collider2D[] hitColliders;
    Vector3 sightOrigin;
    float sight;
    /// <summary> 가장 가까운 적을 추격 (Idle 상태에서만 호출) </summary>
    void FindClosestAndChasing()
    {
        float summonPlayerDistance = Vector2.Distance(transform.position, GameManager.instance.playerPos);
        sightOrigin = (transform.position + GameManager.instance.playerPos) * 0.5f;
        sight = (summonPlayerDistance + stat.sight * 2) * 0.5f;
        hitColliders = Physics2D.OverlapCircleAll(sightOrigin, sight * sightUse, enemyLayer);
        // 한번에 3~10마리만 보이게 시야 조정
        Util.SightTuning(hitColliders.Length, ref sightUse, 3, 10);

        // 시야 안에 아무도 없으면 가만히
        if (hitColliders.Length == 0) return;

        float? optimalScore = null;
        Enemy optimalEnemy = null;
        for (int i = 0; i < hitColliders.Length; i++)
        {
            Enemy enemy = Dictionaries.colliderEnemyDict[hitColliders[i] as CircleCollider2D];
            float enemyPlayerDistance = Vector2.Distance(enemy.transform.position, GameManager.instance.playerPos);
            float enemySummonDistance = Vector2.Distance(enemy.transform.position, transform.position);
            int targetNum = enemy.GetTargetNum();
            if(chasingEnemy == enemy) targetNum--;

            float score = (enemyPlayerDistance + enemySummonDistance) * (targetNum + 1) + (targetNum * sight);
            if (optimalScore == null || score < optimalScore)
            {
                optimalScore = score;
                optimalEnemy = enemy;
            }
        }

        StartChasing(optimalEnemy);
    }

    // /// <summary> 가장 가까운 적을 추격 (Idle 상태에서만 호출) </summary>
    // void FindClosestAndChasing()
    // {
    //     Collider2D[] hitColliders = new Collider2D[0];
    //     hitColliders = Physics2D.OverlapCircleAll(transform.position, stat.sight, enemyLayer);

    //     Util.SightTuning(hitColliders.Length, ref sightUse, 3, 10);

    //     // 시야 안에 아무도 없으면 가만히
    //     if (hitColliders.Length == 0) return;

    //     // 근거리는 플레이어와 가까이 있는 적을 우선
    //     hitColliders = hitColliders.OrderBy(collider => (collider.transform.position - GameManager.instance.playerPos).sqrMagnitude).ToArray();

    //     // 가장 가까운 적부터 추격 가능한지 확인
    //     for (int i = 0; i < hitColliders.Length; i++)
    //     {
    //         Enemy closestEnemy = Dictionaries.colliderEnemyDict[hitColliders[i] as CircleCollider2D];

    //         // 근접 소환수 분포 범위를 벗어나서 무적중인 적은 추격하지 않는다
    //         float enemyToPlayer = (closestEnemy.transform.position - GameManager.instance.playerPos).sqrMagnitude;
    //         if (closestEnemy.isImmune && enemyToPlayer > originRadius * originRadius) continue;

    //         // 플레이어 너머에 있는 적은 무시
    //         float playerToThis = (GameManager.instance.playerPos - transform.position).sqrMagnitude;
    //         float enemyToThis = (closestEnemy.transform.position - transform.position).sqrMagnitude;
    //         Vector3 v1 = (GameManager.instance.playerPos - transform.position).normalized;
    //         Vector3 v2 = (closestEnemy.transform.position - transform.position).normalized;
    //         float dot = Vector3.Dot(v1, v2);
    //         if (enemyToThis > playerToThis * 1.05f && dot > 0.9f) continue;

    //         // 최대 추격 수를 넘지 않으면 추격
    //         if (closestEnemy.CanTargeted(this))
    //         {
    //             StartChasing(closestEnemy);
    //             return;
    //         }
    //         else // 넘는다고 해도
    //         {
    //             List<Summon> targetList = closestEnemy.GetTargetList(this);
    //             // 추격중인 소환수들을 플레이어에 먼 순서대로 정렬
    //             targetList.OrderByDescending(summon => (transform.position - GameManager.instance.playerPos).sqrMagnitude);

    //             for (int j = 0; j < targetList.Count; j++)
    //             {
    //                 // 추격중인 소환수가 공격 쿨타임이고, 추격중인 소환수와 적의 거리가 나와 적의 거리보다 크다면 대신 추격
    //                 if (targetList[j] && targetList[j].IsAttackCooldown()
    //                  && (targetList[j].transform.position - closestEnemy.transform.position).sqrMagnitude
    //                  > (transform.position - GameManager.instance.playerPos).sqrMagnitude * 1.2f)
    //                 {
    //                     targetList[j].StartIdle();
    //                     StartChasing(closestEnemy);
    //                     return;
    //                 }
    //             }
    //         }
    //     }
    // }
}
