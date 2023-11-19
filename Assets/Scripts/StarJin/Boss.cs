using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss : Enemy
{
    public Vector3 bossOriginPos;
    public BossCircle bossCircle;
    public float bossRadius = 15f;
    [SerializeField]
    bool isElite = false;

    [SerializeField]
    float[] attackAnimTimeArray = new float[4];
    [SerializeField]
    float[] attackEndTimeArray = new float[4];

    protected override void Awake()
    {
        base.Awake();
        isBoss = true;
    }

    protected override void Update()
    {
        base.Update();
    }

    protected override IEnumerator GetPlayerDirection()
    {
        if (!GM) GM = GameManager.instance;

        while (!isDied)
        {
            // 보스 범위 안에선 플레이어 추격, 밖에선 제자리로
            direction = GM.playerSummon.combatBoss == this ? (GM.playerPos - transform.position).normalized
                : (bossOriginPos - transform.position).normalized;
            yield return wait1Sec;
        }
    }

    int attackIndex = 0;
    protected override IEnumerator Attack(int _damage, float _power, int multi, LayerMask opponentLayer, int crit = 0)
    {
        // 다양한 공격은 보스만
        if (!isElite)
        {
            attackIndex = (attackIndex + 1) % 4;
            anim.SetInteger("AttackIndex", attackIndex);
            attackAnimTime[0] = attackAnimTimeArray[attackIndex];
            attackEndTime = attackEndTimeArray[attackIndex];
        }
        return base.Attack(_damage, _power, multi, opponentLayer, crit);
    }

    protected override void Die()
    {
        bossCircle.StartCoroutine(bossCircle.Appear(false));
        base.Die();

        // 보상 드랍
        for (int i = 0; i < 20; i++)
        {
            var coin = GM.pool.Get(PoolManager.PoolIndex.coin, transform.position);
            float groundDistance = 0.3f + Random.Range(-0.4f, 0.7f);
            Dictionaries.gameobjectDropsDict[coin].SpawnBoucing(groundDistance, -1, 1, 1f, 4f);
        }
    }
}
