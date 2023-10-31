using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entity : MonoBehaviour
{
    protected Rigidbody2D rb;
    protected CircleCollider2D circleCollider2D;
    protected Transform childSprite;
    protected Animator anim;

    // protected enum AnimState {Idle, Move, Attack, Die}
    // protected AnimState animState = AnimState.Idle;

    /// <summary> 스턴이 끝나는 시간 </summary>
    float endStunTime = 0;
    /// <summary> 무적이 끝나는 시간 </summary>
    float endImmuneTime = 0;
    public bool isStun = false;
    public bool isImmune = false;
    public bool isLeft = false;

    // 이동과 공격 관련 능력치
    public float moveSpeed = 10f;
    public float attackCooltime = 1f;
    public float knockbackPower = 10f;

    // 이하 능력치
    public float maxHp = 100f;
    public float curHp;
    public float damage = 10f;
    // public float crit = 10f;
    // public float defense = 1f;
    // public float lifesteal = 0f;
    // public float dodge = 0f;

    protected float endAttackCooltime = 0;
    protected GameObject attackTarget = null;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        circleCollider2D = GetComponent<CircleCollider2D>();
        childSprite = transform.Find("Sprite");
        anim = GetComponentInChildren<Animator>();
    }

    protected virtual void OnEnable()
    {
        curHp = maxHp;
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        // 스턴 시간이 지났는지 확인한다
        if (Time.time >= endStunTime)
        {
            EndKnockBack();
        }

        // 무적 시간이 지났는지 확인한다 (Enemy 전용)
        if (Time.time >= endImmuneTime)
        {
            EndImmuneTime();
        }
    }

    protected virtual void FixedUpdate()
    {
        // 스턴 시에는 이동하지 않는다 (즉, 넉백중이라면)
        if (isStun)
        {
            // 넉백 중에는 점점 감속
            rb.velocity *= 0.92f;
        }
        else Move();

        // Sprite 방향 전환은 넉백중이 아닐 때, 공격중이 아닐 때
        if (!isStun && !anim.GetCurrentAnimatorStateInfo(0).IsName("Attack"))
        {
            if (isLeft && rb.velocity.x > 0.01f)
            {
                isLeft = false;
                Vector3 scale = childSprite.localScale;
                scale.x *= -1;
                childSprite.localScale = scale;
            }
            else if (!isLeft && rb.velocity.x < 0.01f)
            {
                isLeft = true;
                Vector3 scale = childSprite.localScale;
                scale.x *= -1;
                childSprite.localScale = scale;
            }
        }

        anim.SetFloat("Speed", rb.velocity.sqrMagnitude);
    }

    protected virtual void Move()
    {
        // 이동 방식
    }

    // 공격 애니메이션이 진행되고 일정 시간 후 공격 적용
    protected virtual void Attack()
    {
        if (attackTarget)
        {
            Entity entity = attackTarget.GetComponent<Entity>();
            entity.Attacked(this);
        }
    }

    public virtual void Attacked(Entity opponent)
    {
        Damaged(opponent.damage);
    }

    // 일단은 적 전용
    public virtual void Shooted(Projectile projectile)
    {
        Damaged(projectile.damage);
        Knockback(GameManager.instance.player.transform, projectile.power);
    }

    // 체력을 깎고, 사망했는지 판단
    public virtual void Damaged(float damage)
    {
        curHp -= damage;
        if (curHp <= 0) Die();
    }

    protected virtual void Die()
    {
        // 사망
    }

    protected void Knockback(Transform opponent, float power)
    {
        // 넉백 시간은 넉백 파워의 20%
        float knockbackTime = power * 0.2f;
        endStunTime = Time.time + knockbackTime;
        endImmuneTime = Time.time + knockbackTime * 0.5f;
        isStun = true;
        isImmune = true;

        // 방향과 힘을 구해서 넉백
        Vector3 forceDirection = (transform.position - opponent.position).normalized;
        Vector3 force = forceDirection * power;
        rb.AddForce(force, ForceMode2D.Impulse);
    }

    protected virtual void EndKnockBack()
    {
        isStun = false;
    }

    protected virtual void EndImmuneTime()
    {
        isImmune = false;
    }
}
