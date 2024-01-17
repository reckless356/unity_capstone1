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
        if (!bodyCollider.isTrigger) bodyCollider.isTrigger = true;
    }

    protected override void Update()
    {
        base.Update();
    }

    // 충돌시 공격 (근거리 전용)
    private void OnTriggerStay2D(Collider2D other)
    {
        // 적과의 충돌만 감지
        if (!other.gameObject.CompareTag("Enemy")) return;

        // 공격이 가능할 때 충돌로 전환
        if (bodyCollider.isTrigger && Time.time > endAttackCooltime) bodyCollider.isTrigger = false;
    }

    private void OnCollisionStay2D(Collision2D other)
    {
        // 적과의 충돌만 감지
        if (!other.gameObject.CompareTag("Enemy")) return;

        // 공격 쿨타임이 끝났다면
        if (!Util.Cooldown(stat.attackSpeed, ref endAttackCooltime))
        {
            // 적이 오른쪽에 있는데 왼쪽을 보고있으면 or
            // 적이 왼쪽에 있는데 오른쪽을 보고있으면 Flip
            float enemyX = other.gameObject.transform.position.x;
            if (enemyX > transform.position.x && isLeft) FlipSprite(false);
            else if (enemyX < transform.position.x && !isLeft) FlipSprite(true);

            StartCoroutine(Attack(stat.damage, stat.power, stat.multi, enemyLayer, stat.crit, stat.critDamage));
        }

        Enemy enemy = Dictionaries.colliderEnemyDict[other.collider as CircleCollider2D];
        enemy.StartAttack();
    }

    protected override IEnumerator Attack(int _damage, float _power, int multi, LayerMask opponentLayer, int crit = 0, int critDamage = 200)
    {
        StartCoroutine(base.Attack(_damage, _power, multi, opponentLayer, crit, critDamage));

        yield return new WaitForSeconds(attackEndTime * animTimeM);
        if (!bodyCollider.isTrigger) bodyCollider.isTrigger = true;
        StartIdle();
    }

    IEnumerator FindCorutine()
    {
        while (!isDied)
        {
            yield return new WaitForSeconds(0.2f);

            if (state == State.idle || GM.playerSummon.combatBoss)
                FindEnemy();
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

    const int targetMult = 3;
    Collider2D[] hitColliders;
    /// <summary> 가장 가까운 적을 추격 (Idle 상태에서만 호출) </summary>
    protected override bool FindEnemy()
    {
        SetSightAndOrigin();

        hitColliders = Physics2D.OverlapCircleAll(sightOrigin, sight * sightUse, enemyLayer);
        // 한번에 3~10마리만 보이게 시야 조정
        Util.SightTuning(hitColliders.Length, ref sightUse, 3, 10);

        // 시야 안에 아무도 없으면 가만히
        if (hitColliders.Length == 0) return false;

        float? optimalScore = null;
        Enemy optimalEnemy = null;
        for (int i = 0; i < hitColliders.Length; i++)
        {
            Enemy enemy = Dictionaries.colliderEnemyDict[hitColliders[i] as CircleCollider2D];
            float enemyPlayerDistance = Vector2.Distance(enemy.transform.position, GameManager.instance.playerPos);
            float enemySummonDistance = Vector2.Distance(enemy.transform.position, transform.position);
            int targetNum = enemy.GetTargetNum();

            // 보스는 무조건 타겟 우선
            if (enemy.isNamed) targetNum = -99;

            // 적과 플레이어 거리(가중치2배) + 적과 소환수 거리, 그리고 적을 노리는 소환수가 적을수록 우선
            float score = (enemyPlayerDistance * 2 + enemySummonDistance) * (targetNum + 1 + targetMult);

            // 시야 밖을 쫒으려 하지말자
            float playerOriginSightDist = Vector3.Distance(myOriginPos, GM.playerPos) + stat.sight;
            if (enemyPlayerDistance > playerOriginSightDist)
            {
                score += 999999;
            }

            if (optimalScore == null || score < optimalScore)
            {
                optimalScore = score;
                optimalEnemy = enemy;
            }
        }

        StartChasing(optimalEnemy);
        return true;
    }
}
