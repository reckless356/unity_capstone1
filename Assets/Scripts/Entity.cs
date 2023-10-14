using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entity : MonoBehaviour
{
    /// <summary> 스턴이 끝나는 시간 </summary>
    float endStunTime = 0;
    /// <summary> 무적이 끝나는 시간 </summary>
    float endImmuneTime = 0;
    public bool isStun = false;
    public bool isImmune = false;

    // 이동과 공격 관련 능력치
    public float moveSpeed = 10f;
    public float attackCooltime = 1f;
    public float attackRange = 2f;
    public float attackForce = 10f;

    protected float endAttackCooltime = 0;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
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

    protected virtual void Move()
    {
        // 이동 방식
    }

    public virtual void Attacked(Entity opponent)
    {
        // 피격 효과
    }

    protected void Knockback(Transform opponent, float power, Rigidbody2D rb)
    {
        // 넉백 시간은 넉백 파워의 20%
        float knockbackTime = power * 0.2f;
        endStunTime = Time.time + knockbackTime;
        endImmuneTime = Time.time + knockbackTime * 0.5f;
        isStun = true;
        isImmune = true;
        // rb.velocity = Vector3.zero;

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
