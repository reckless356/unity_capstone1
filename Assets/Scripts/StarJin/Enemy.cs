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
    public int gold;

    SpriteRenderer sr;

    public Color hitColor;
    Color originColor;
    WaitForSeconds hitColorTime = new WaitForSeconds(0.1f);

    protected Vector3 direction;
    Level level;
    LayerMask summonLayer;

    float speedMultiplier = 1;

    protected override void Awake()
    {
        base.Awake();
        this.bodyCollider = GetComponent<CircleCollider2D>();
        sr = childTF.GetComponent<SpriteRenderer>();
        originColor = sr.color;
        summonLayer = LayerMask.GetMask("Summon");
        isEnemy = true;

        // 콜라이더 사전을 만든다 (Summon의 시야 감지에서 사용)
        Enemy enemyScript = this;
        Dictionaries.colliderEnemyDict[bodyCollider] = enemyScript;
    }

    // Update is called once per frame
    protected override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        sr.color = originColor;
        StartCoroutine(GetPlayerDirection());
        StartCoroutine(InitBoost());
    }

    // Stat 초기화
    public void InitiateStat(Data.EnemyIndex index)
    {
        if (!GM) GM = GameManager.instance;
        var stat = GM.data.enemyStats[(int)index];
        maxHp = stat.hp;
        if (maxHp == 0) maxHp = stat.originHp;
        curHp = maxHp;
        defense = stat.defense;
        damage = stat.damage;
        attackSpeed = stat.attackSpeed;
        power = stat.power;
        moveSpeed = stat.moveSpeed;
        multi = stat.multi;
        rb.mass = stat.weight;
        knockbackMult = 0.3f / rb.mass;
        gold = stat.gold;
    }

    protected override void Move()
    {
        if (isAttacking) rb.velocity = Vector2.zero;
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
            yield return Util.wait1sec;
        }
    }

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
    private void OnCollisionEnter2D(Collision2D other)
    {
        // 소환수와의 충돌만 감지
        if (!other.gameObject.CompareTag("Summon")) return;

        // 공격 쿨타임이 끝났다면
        if (!Util.Cooldown(attackSpeed, ref endAttackCooltime))
        {
            StartCoroutine(Attack(damage, power, multi, summonLayer));
        }
    }

    // 피격 (외부에서 호출)
    public override void Attacked(Entity opponent, int _damage, float _power, int crit = 0)
    {
        if (!isBoss) bodyCollider.isTrigger = true;
        Knockback(GM.playerPos, _power);
        if (gameObject.activeSelf) StartCoroutine(HitColorChange());

        // 사망하면 위의 코드가 실행되지 않으므로 순서 중요
        base.Attacked(opponent, _damage, _power, crit);
    }

    public override void Shooted(Projectile projectile)
    {
        if (gameObject.activeSelf) StartCoroutine(HitColorChange());

        base.Shooted(projectile);
    }

    protected IEnumerator HitColorChange()
    {
        sr.color = hitColor;
        yield return hitColorTime;
        sr.color = originColor;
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

    protected override void Die(int flag)
    {
        base.Die(flag);

        // 일반적 보상 드랍
        if (!isBoss)
        {
            var coin = GM.pool.Get(PoolManager.PoolIndex.coin, transform.position);
            float groundDistance = 0.3f + Random.Range(0, 0.15f);
            Dictionaries.gameobjectDropsDict[coin].InitiateCoin(groundDistance, gold);
        }
    }
}
