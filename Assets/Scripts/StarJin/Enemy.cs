using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : Entity
{
    /// <summary> 최대 몇 명의 소환수에게 타겟이 될 수 있는지 </summary>
    public int targetedMax = 1;

    public List<Summon> targetList = new List<Summon>();

    public int maxHp = 100;
    public int damage = 10;
    public float attackSpeed = 1f;
    public float power = 1f;
    public float moveSpeed = 1f;
    public int multi = 1;
    public float gold;

    protected Vector3 direction;
    Level level;
    LayerMask summonLayer;

    float speedMultiplier = 1;

    protected override void Awake()
    {
        base.Awake();
        this.bodyCollider = GetComponent<CircleCollider2D>();
        summonLayer = LayerMask.GetMask("Summon", "Player");
        isEnemy = true;

        // 콜라이더 사전을 만든다 (Summon의 시야 감지에서 사용)
        Enemy enemyScript = this;
        Dictionaries.colliderEnemyDict[bodyCollider] = enemyScript;
    }

    protected override void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    protected override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        childSR.color = originColor;
        StartCoroutine(GetPlayerDirection());
    }

    Data.EnemyStat enemyStat;
    // Stat 초기화
    public void InitiateStat(Data.EnemyIndex index, SpawnSeedManager.Special special, int isGiant = 0)
    {
        if (!GM) GM = GameManager.instance;
        enemyStat = GM.data.enemyStats[(int)index];
        maxHp = enemyStat.hp;
        if (maxHp == 0) maxHp = enemyStat.originHp;
        curHp = maxHp;
        defense = enemyStat.defense;
        damage = enemyStat.damage;
        attackSpeed = enemyStat.attackSpeed;
        power = enemyStat.power;
        moveSpeed = enemyStat.moveSpeed;
        multi = enemyStat.multi;
        rb.mass = enemyStat.weight;
        knockbackMult = 0.3f / rb.mass;
        gold = enemyStat.gold;
        boostDuration = boostOrigin;
        isLeft = false;

        if (!isBoss)
            switch (special)
            {
                case SpawnSeedManager.Special.normal:
                    childSR.SetPropertyBlock(textureOutline.SetMyMPB(index, (int)special));
                    break;
                case SpawnSeedManager.Special.armor:
                    defense *= 2;
                    defense += 2;
                    childSR.SetPropertyBlock(textureOutline.SetMyMPB(index, (int)special));
                    break;
                case SpawnSeedManager.Special.boots:
                    moveSpeed *= 2f;
                    boostDuration = boostOrigin * 0.5f;
                    childSR.SetPropertyBlock(textureOutline.SetMyMPB(index, (int)special));
                    break;
                case SpawnSeedManager.Special.anger:
                    damage = (int)(damage * 1.5f);
                    attackSpeed *= 1.5f;
                    power *= 1.5f;
                    childSR.SetPropertyBlock(textureOutline.SetMyMPB(index, (int)special));
                    break;
            }

        if (isGiant > 0)
        {
            int n = isGiant;
            float sqrt = Mathf.Sqrt(isGiant);
            maxHp *= n;
            curHp = maxHp;
            defense += 2;
            gold *= n;
            damage = (int)Mathf.Round(damage * sqrt);
            power *= sqrt;
            rb.mass *= sqrt;
            transform.localScale = Vector3.one * sqrt;
        }
        else transform.localScale = Vector3.one;

        StartCoroutine(InitBoost());
    }

    protected override void Move()
    {
        if (isAttacking) rb.velocity = Vector2.zero;

        // 플레이어가 보스와 전투 중일때는 추격 중단
        else if (GM.playerSummon.combatBoss)
        {
            if (isMoving)
                SetIsMoving(false);
            rb.velocity = Vector2.zero;
        }
        else
        {
            if (!isMoving)
                SetIsMoving(true);
            Util.MoveToDirection(rb, direction, moveSpeed * speedMultiplier);
        }
    }

    protected virtual IEnumerator GetPlayerDirection()
    {
        if (!GM) GM = GameManager.instance;

        while (!isDied)
        {
            direction = (GM.playerPos - transform.position).normalized;
            yield return Util.wait05Sec;
        }
    }

    float boostOrigin = 3f;
    float boostDuration = 3f;
    IEnumerator InitBoost()
    {
        speedMultiplier = boostDuration + 1;
        for (float sec = 0; sec <= boostDuration; sec += 0.1f)
        {
            speedMultiplier = boostDuration - sec + 1;
            yield return new WaitForSeconds(0.1f);
        }
    }

    // 충돌시 공격
    private void OnCollisionStay2D(Collision2D other)
    {
        // 소환수와의 충돌만 감지
        if (!(other.gameObject.CompareTag("Summon") || other.gameObject.CompareTag("Player"))) return;

        // 공격 쿨타임이 끝났다면
        if (!Util.Cooldown(attackSpeed, ref endAttackCooltime))
        {
            StartCoroutine(Attack(damage, power, multi, summonLayer));
        }
    }

    // 피격 (외부에서 호출)
    public override void Attacked(Entity opponent, int _damage, float _power, int crit = 0, int critDamage = 200)
    {
        if (!isBoss) bodyCollider.isTrigger = true;
        Knockback(GM.playerPos, _power);

        // 사망하면 위의 코드가 실행되지 않으므로 순서 중요
        base.Attacked(opponent, _damage, _power, crit, critDamage);
    }

    protected override void EndImmuneTime()
    {
        isImmune = false;
        bodyCollider.isTrigger = false;
    }

    /// <returns> 타겟으로 지정할 수 있는지 </returns>
    public bool CanTargeted(Summon summon)
    {
        if (targetList.Count < targetedMax) return true;
        else return false;
    }

    public List<Summon> GetTargetList(Summon summon)
    {
        return targetList;
    }

    public int GetTargetNum()
    {
        return targetList.Count;
    }

    public void Targeted(Summon summon)
    {
        targetList.Add(summon);
    }

    public void Untargeted(Summon summon)
    {
        targetList.Remove(summon);
    }

    protected override void Die()
    {
        base.Die();

        // 일반적 보상 드랍
        if (!isBoss)
        {
            float groundDistance = 0.3f + UnityEngine.Random.Range(0, 0.15f);
            int coinValue = 2;
            int coinNum = GM.player.AddGold(gold, coinValue);

            for (; coinNum > 0; coinNum--)
            {
                var coin = GM.pool.Get(PoolManager.PoolIndex.coin, transform.position);
                Dictionaries.gameobjectDropsDict[coin].InitiateCoin(groundDistance, coinValue);
            }
        }
    }
}
