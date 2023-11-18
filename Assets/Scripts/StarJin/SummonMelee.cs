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
            StartCoroutine(Attack(stat.damage, stat.power, stat.multi, enemyLayer, stat.crit));
        }
    }

    protected override IEnumerator Attack(int _damage, float _power, int multi, LayerMask opponentLayer, int crit = 0)
    {
        StartCoroutine(base.Attack(_damage, _power, multi, opponentLayer, crit));

        yield return new WaitForSeconds(attackEndTime);
        StartIdle();
    }

    IEnumerator FindCorutine()
    {
        while (gameObject.activeSelf == true)
        {
            yield return new WaitForSeconds(0.2f);

            if (state == State.idle || GM.playerSummon.combatBoss)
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

            // 적과 플레이어 거리 + 적과 소환수 거리, 그리고 적을 노리는 소환수가 적을수록 우선
            float score = (enemyPlayerDistance + enemySummonDistance) * (targetNum + 1) + (targetNum * sight);
            if (optimalScore == null || score < optimalScore)
            {
                optimalScore = score;
                optimalEnemy = enemy;
            }
        }

        StartChasing(optimalEnemy);
    }
}
