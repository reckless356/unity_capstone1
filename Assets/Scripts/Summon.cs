using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Summon : Entity
{
    Rigidbody2D rb;

    /// <summary> 나의 원래 위치 </summary>
    Vector3 myOriginPos;
    float originRange = 0.25f;
    //float decelerationStartDistance = 2f;
    float protectBoost = 1.5f;
    public float originRadius;

    Vector3 direction;
    Enemy chasingEnemy = null;
    //Rigidbody2D chasingRb = null;
    public enum State
    {
        idle, chasing, comeback
    }
    public State state;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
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

        // 원거리 전용?
        // // 추격중인 적이 존재하고
        // if (chasingEnemy != null)
        // {
        //     float distance = Vector3.Distance(chasingEnemy.transform.position, transform.position);
        //     // 사거리 안에 있다면
        //     if (distance < attackRange)
        //     {
        //         // 공격 쿨타임이 끝났다면
        //         if (!Util.Cooldown(attackCooltime, ref endAttackCooltime))
        //         {
        //             chasingEnemy.Attacked(this);
        //             // 공격 후에는 원래 자리로 돌아가자
        //             StartIdle();
        //         }
        //     }
        // }

        // 디버깅용 코드
        if (chasingEnemy) DrawDebugRay(Color.red);
    }

    /// <summary> 디버깅용 추적 적 확인 </summary>
    void DrawDebugRay(Color color)
    {
        Debug.DrawRay(transform.position, chasingEnemy.transform.position - transform.position, color);
    }

    // 충돌시 공격
    private void OnCollisionStay2D(Collision2D other)
    {
        // 적과의 충돌만 감지
        if (!other.gameObject.CompareTag("Enemy")) return;

        // 내가 추격중인 적이 아니라면 무시
        //if (other.gameObject.GetComponent<Enemy>() != chasingEnemy) return;

        // 공격 쿨타임이 끝났다면
        if (!Util.Cooldown(attackCooltime, ref endAttackCooltime))
        {
            other.gameObject.GetComponent<Entity>().Attacked(this);
            // 공격 후에는 원래 자리로 돌아가자
            StartIdle();
        }
    }

    /// <returns> 공격 쿨타임 중인가? </returns>
    public bool IsAttackCooldown()
    {
        if (Time.time < endAttackCooltime) return true;
        return false;
    }

    // 피격 (외부에서 호출)
    public override void Attacked(Entity opponent)
    {
        Knockback(opponent.transform, opponent.attackForce, rb);
    }

    protected override void Move()
    {
        float playerSummonDistance = Vector3.Distance(Player.instance.transform.position, transform.position);

        if (playerSummonDistance > originRadius * 1.5f)
        {
            StartComeback();
        }

        switch (state)
        {
            case State.idle:
                // 원래 자리를 향하는 방향
                direction = (myOriginPos - transform.position).normalized;
                float originDistance = Vector3.Distance(myOriginPos, transform.position);
                if (originDistance < originRange)
                {
                    rb.velocity = Vector3.zero;
                }
                else rb.velocity = direction * moveSpeed;
                break;

            case State.chasing:
                // 적을 추격하는 방향
                direction = (chasingEnemy.transform.position - transform.position).normalized;
                rb.velocity = direction * moveSpeed;

                float enemyPlayerDistance = (chasingEnemy.transform.position - Player.instance.transform.position).sqrMagnitude;
                float summonPlayerDistance = (transform.position - Player.instance.transform.position).sqrMagnitude;

                // 따라잡히면 지키기 위해 플레이어와 적 사이로 부스트
                if (chasingEnemy && (enemyPlayerDistance < summonPlayerDistance))
                {
                    Vector3 protectDirection = (Player.instance.transform.position - transform.position
                    + chasingEnemy.transform.position - transform.position).normalized;
                    rb.velocity = protectDirection * moveSpeed * protectBoost;
                }
                break;

            case State.comeback:
                // 원래 자리를 향하는 방향
                direction = (myOriginPos - transform.position).normalized;
                if (playerSummonDistance < originRadius * 1.1f)
                {
                    StartIdle();
                }
                else rb.velocity = direction * moveSpeed;
                break;
        }
    }


    public void SetMyOriginPos(Vector3 pos, float radius)
    {
        myOriginPos = pos;
        originRadius = radius;
    }

    // 추격
    public void StartChasing(Enemy chasing)
    {
        // 현재 추격중인 적이 아닌 새로운 적이라면
        if (chasingEnemy != chasing)
        {
            // 추격중인 적이 있었다면 이전 타겟을 해제
            if (chasingEnemy) chasingEnemy.Untargeted(this);
            chasingEnemy = chasing;
            chasingEnemy.Targeted(this);

            state = State.chasing;
        }
    }

    // 위치 사수
    public void StartIdle()
    {
        if (chasingEnemy)
        {
            chasingEnemy.Untargeted(this);
            chasingEnemy = null;
        }
        state = State.idle;
    }

    // 강제 복귀
    public void StartComeback()
    {
        if (chasingEnemy)
        {
            chasingEnemy.Untargeted(this);
            chasingEnemy = null;
        }
        state = State.comeback;
    }
}
