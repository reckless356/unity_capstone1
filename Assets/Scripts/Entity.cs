using System.Collections;
using System.Collections.Generic;
using UnityEditor.Search;
using UnityEngine;

public class Entity : MonoBehaviour
{
    protected Rigidbody2D rb;
    protected CircleCollider2D circleCollider2D;
    protected Transform childTF;
    protected SpriteRenderer childSR;
    protected Animator anim;
    protected Animator animShadow;
    protected AttackArea attackArea;

    protected Data data;
    public Data.SummonStat stat;

    /// <summary> 스턴이 끝나는 시간 </summary>
    float endStunTime = 0;
    /// <summary> 무적이 끝나는 시간 </summary>
    float endImmuneTime = 0;
    public bool isStun = false;
    public bool isImmune = false;
    public bool isLeft = false;
    public bool isAttacking = false;
    public bool isDied = false;

    // 이하 능력치
    public int curHp;
    // public int maxHp = 100;
    // public int damage = 10;
    // public float regen = 1f;
    // public float crit = 10f;
    // public float defense = 1f;
    // public float lifesteal = 0f;
    // public float dodge = 0f;

    public float animSpeed = 1f;

    public bool isDummy = false;

    protected float endAttackCooltime = 0;
    protected Entity attackTarget = null;

    public float realAttackTime = 0.5f;

    // 유닛이 겹쳐 보이는걸 막기 위해 0~1 사이의 랜덤한 float값을 적용
    protected float randomLayer;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        circleCollider2D = GetComponent<CircleCollider2D>();
        childTF = transform.Find("Sprite");
        childSR = childTF.GetComponent<SpriteRenderer>();
        anim = childTF.GetComponent<Animator>();
        animShadow = childTF.Find("Shadow").GetComponent<Animator>();
        attackArea = GetComponentInChildren<AttackArea>();

        randomLayer = Random.Range(0f, 1f);
    }

    private void Start()
    {

    }

    protected virtual void OnEnable()
    {
        isDied = false;
        circleCollider2D.enabled = true;

        Color originColor = childSR.color;
        originColor.a = 1.0f;
        childSR.color = originColor;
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
        anim.SetFloat("AnimSpeed", animSpeed);
    }

    private void LateUpdate()
    {
    }

    protected virtual void FixedUpdate()
    {
        if (isDummy) return;

        // 스턴 시에는 이동하지 않는다 (즉, 넉백중이라면)
        if (isStun || isDied)
        {
            // 넉백 중에는 점점 감속
            rb.velocity *= 0.92f;
        }
        else Move();

        // 자식 Sprite의 z posiiton을 y diff값과 일치시켜 동일 Layer상에서 Order를 명확히 정렬
        float playerDiffY = transform.position.y - GameManager.instance.player.transform.position.y;
        childTF.localPosition = new Vector3(childTF.localPosition.x, childTF.localPosition.y, playerDiffY);

        // Sprite 방향 전환은 넉백중이 아닐 때, 공격중이 아닐 때
        if (!isStun && !anim.GetCurrentAnimatorStateInfo(0).IsName("Attack"))
        {
            if (isLeft && rb.velocity.x > 0.1f)
            {
                FlipSprite(false);
            }
            else if (!isLeft && rb.velocity.x < -0.1f)
            {
                FlipSprite(true);
            }
        }

        anim.SetFloat("Speed", rb.velocity.sqrMagnitude);
        animShadow.SetFloat("Speed", rb.velocity.sqrMagnitude);
    }

    protected void FlipSprite(bool _isLeft)
    {
        isLeft = _isLeft;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    protected virtual void Move()
    {
        // 이동 방식
    }

    // 공격 애니메이션이 진행되고 일정 시간 후 공격 적용
    protected virtual IEnumerator Attack(int _damage, float _power, int multi, LayerMask opponentLayer)
    {
        yield return new WaitForSeconds(realAttackTime);
        // if (attackTarget)
        // {
        //     attackTarget.Attacked(this, _damage, _power);
        // }
        Entity[] opponents = attackArea.AttackedEntities(this.transform, multi, opponentLayer);
        if (opponents != null)
        {
            foreach (Entity opponent in opponents)
            {
                opponent.Attacked(this, _damage, _power);
            }
        }

        isAttacking = false;
        int i = anim.GetInteger("AttackIndex");
        i = (i + 1) % 3;
        anim.SetInteger("AttackIndex", i);
    }

    public virtual void Attacked(Entity opponent, int _damage, float _power)
    {
        Damaged(_damage);
    }

    // 일단은 적 전용
    public virtual void Shooted(Projectile projectile)
    {
        Damaged(projectile.damage);
        Knockback(GameManager.instance.player.transform, projectile.power);
    }

    // 체력을 깎고, 사망했는지 판단
    public virtual void Damaged(int damage)
    {
        curHp -= damage;
        if (curHp <= 0) Die();
    }

    protected virtual void Die()
    {
        anim.SetTrigger("Die");
        animShadow.SetTrigger("Die");
        isDied = true;
        StartCoroutine(Dying());
    }

    protected virtual IEnumerator Dying()
    {
        circleCollider2D.enabled = false;
        for (float f = 1.0f; f > 0; f -= 0.01f)
        {
            Color fadeColor = childSR.color;
            fadeColor.a = f;
            childSR.color = fadeColor;
            yield return new WaitForSeconds(0.01f);
        }
        gameObject.SetActive(false);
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
