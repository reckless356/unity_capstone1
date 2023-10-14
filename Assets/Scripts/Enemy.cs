using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : Entity
{
    public delegate void EnemyDiedEventHandler(Enemy enemy);
    /// <summary> 적이 사망하면 발생하는 이벤트 </summary>
    public static event EnemyDiedEventHandler EnemyDied;

    CircleCollider2D cCollider;
    SpriteRenderer sr;

    public Color hitColor;
    Color originColor;
    WaitForSeconds hitColorTime = new WaitForSeconds(0.1f);

    Vector3 direction;
    float playerRange = 0.5f;

    /// <summary> 최대 몇 명의 소환수에게 타겟이 될 수 있는지 </summary>
    public int targetedMax = 1;
    public List<Summon> targetList = new List<Summon>();

    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
        cCollider = GetComponent<CircleCollider2D>();
        sr = GetComponent<SpriteRenderer>();
        originColor = sr.color;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        // 스턴 시에는 이동하지 않는다 (즉, 넉백중이라면)
        if (isStun)
        {
            // 넉백 중에는 점점 감속
            rb.velocity *= 0.92f;
        }
        else Move();

        // 플레이어와 닿으면 적은 사라짐
        if (Vector3.Distance(transform.position, Player.instance.transform.position) < playerRange)
        {
            //Die();
        }
    }

    protected override void Move()
    {
        direction = (Player.instance.transform.position - transform.position).normalized;
        rb.velocity = direction * moveSpeed;
    }

    // 충돌시 공격
    private void OnCollisionEnter2D(Collision2D other)
    {
        // 소환수와의 충돌만 감지
        if (!other.gameObject.CompareTag("Summon")) return;

        // 공격 쿨타임이 끝났다면
        if (!Util.Cooldown(attackCooltime, ref endAttackCooltime))
        {
            other.gameObject.GetComponent<Entity>().Attacked(this);
        }
    }

    // 피격 (외부에서 호출)
    public override void Attacked(Entity opponent)
    {
        Knockback(Player.instance.transform, opponent.knockbackPower);
        if (gameObject.activeSelf) StartCoroutine(HitColorChange());
        cCollider.isTrigger = true;

        // 사망하면 위의 코드가 실행되지 않으므로 순서 중요
        base.Attacked(opponent);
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
        cCollider.isTrigger = false;
    }

    /// <returns> 타겟으로 지정할 수 있는지 </returns>
    public bool CanTargeted()
    {
        if (targetList.Count < targetedMax) return true;
        else return false;
    }

    public List<Summon> GetTargetList()
    {
        return targetList;
    }

    public void Targeted(Summon summon)
    {
        targetList.Add(summon);
    }

    public void Untargeted(Summon summon)
    {
        targetList.Remove(summon);
    }

    /// <summary>
    /// 적이 사망할때 호출, 구독중인 클래스에 이벤트 전달
    /// </summary>
    protected override void Die()
    {
        if (EnemyDied != null)
        {
            EnemyDied(this); // 이벤트 발생 
        }

        gameObject.SetActive(false);
    }
}
