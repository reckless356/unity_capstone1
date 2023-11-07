using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : Entity
{
    // public delegate void EnemyDiedEventHandler(Enemy enemy);
    // /// <summary> 적이 사망하면 발생하는 이벤트 </summary>
    // public static event EnemyDiedEventHandler EnemyDied;

    SpriteRenderer sr;

    public Color hitColor;
    Color originColor;
    WaitForSeconds hitColorTime = new WaitForSeconds(0.1f);

    Vector3 direction;
    Level level;

    /// <summary> 최대 몇 명의 소환수에게 타겟이 될 수 있는지 </summary>
    public int targetedMax = 1;
    /// <summary> 0은 근접 리스트, 1은 비행 리스트</summary>
    public List<Summon>[] targetList = new List<Summon>[2];

    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        this.circleCollider2D = GetComponent<CircleCollider2D>();
        sr = childTF.GetComponent<SpriteRenderer>();
        originColor = sr.color;

        targetList[0] = new List<Summon>();
        targetList[1] = new List<Summon>();

        // 콜라이더 사전을 만든다 (Summon의 시야 감지에서 사용)
        Enemy enemyScript = this;
        Dictionaries.colliderEnemyDict[circleCollider2D] = enemyScript;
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
    }

    protected override void Move()
    {
        direction = (GameManager.instance.player.transform.position - transform.position).normalized;
        rb.velocity = direction * moveSpeed;
        if(isAttacking) rb.velocity *= 0.1f;
    }

    // 충돌시 공격
    private void OnCollisionEnter2D(Collision2D other)
    {
        // 소환수와의 충돌만 감지
        if (!other.gameObject.CompareTag("Summon")) return;

        // 공격 쿨타임이 끝났다면
        if (!Util.Cooldown(attackCooltime, ref endAttackCooltime))
        {
            anim.SetTrigger("Attack");
            animShadow.SetTrigger("Attack");
            attackTarget = Dictionaries.colliderSummonDict[other.collider as CircleCollider2D];
            Invoke("Attack", 0.5f);
            isAttacking = true;
        }
    }

    // 피격 (외부에서 호출)
    public override void Attacked(Entity opponent)
    {
        Knockback(GameManager.instance.player.transform, opponent.knockbackPower);
        if (gameObject.activeSelf) StartCoroutine(HitColorChange());
        circleCollider2D.isTrigger = true;

        // 사망하면 위의 코드가 실행되지 않으므로 순서 중요
        base.Attacked(opponent);
    }

    public override void Shooted(Projectile projectile)
    {
        if (gameObject.activeSelf) StartCoroutine(HitColorChange());

        base.Shooted(projectile);
    }

    IEnumerator HitColorChange()
    {
        sr.color = hitColor;
        yield return hitColorTime;
        sr.color = originColor;
    }

    // protected override void EndKnockBack()
    // {
    //     isStun = false;
    // }

    protected override void EndImmuneTime()
    {
        isImmune = false;
        circleCollider2D.isTrigger = false;
    }

    /// <returns> 타겟으로 지정할 수 있는지 </returns>
    public bool CanTargeted(Summon summon)
    {
        switch (summon.summonType)
        {
            case Data.SummonType.melee:
                if (targetList[0].Count < targetedMax) return true;
                else return false;

            case Data.SummonType.flight:
                if (targetList[1].Count < targetedMax) return true;
                else return false;

            default:
                return false;
        }
    }

    public List<Summon> GetTargetList(Summon summon)
    {
        switch (summon.summonType)
        {
            case Data.SummonType.melee:
                return targetList[0];

            case Data.SummonType.flight:
                return targetList[1];

            default:
                return null;
        }
    }

    public void Targeted(Summon summon)
    {
        switch (summon.summonType)
        {
            case Data.SummonType.melee:
                targetList[0].Add(summon);
                break;

            case Data.SummonType.flight:
                targetList[1].Add(summon);
                break;

            default:
                return;
        }
    }

    public void Untargeted(Summon summon)
    {
        switch (summon.summonType)
        {
            case Data.SummonType.melee:
                targetList[0].Remove(summon);
                break;

            case Data.SummonType.flight:
                targetList[1].Remove(summon);
                break;

            default:
                return;
        }
    }

    protected override void Die()
    {
        base.Die();

        // 보상 드랍
        GameManager.instance.pool.Get(PoolManager.PoolIndex.coin, transform.position);
        GameManager.instance.level.GetExp();
        
    }
}
