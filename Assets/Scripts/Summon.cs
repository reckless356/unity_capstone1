using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class Summon : Entity
{
    /// <summary> 나의 원래 위치 </summary>
    protected Vector3 myOriginPos;
    /// <summary> Idle 위치 범위(반지름), 움직임을 멈추는 공간 </summary>
    protected float originRange = 1f;
    /// <summary> Idle 위치에서 거리만큼 멀어졌을때 복귀 </summary>
    protected float originComebackDistance;
    /// <summary> 플레이어에서 Idle 위치까지의 반지름 </summary>
    protected float originRadius;

    /// <summary> 시야 거리 </summary>
    public float sightRange = 5f;
    /// <summary> 시야를 사용하는 정도 (최소 1 ~ 최대 10) </summary>
    public float sightUse = 10;

    /// <summary> 적이 플레이어에 더 가까울때 빨라지는 배율 </summary>
    float protectBoost = 1.5f;

    /// <summary> 복귀 거리의 랜덤성 </summary>
    float randomComback;
    /// <summary> 복귀 위치의 랜덤성 </summary>
    float randomOriginX, randomOriginY;

    float randomRange = 0.5f;

    protected Vector3 direction;
    public Enemy chasingEnemy = null;

    public enum State { init, idle, chasing, shooting, stop, comeback }
    public enum SummonType { melee, ranger, flight }
    public State state;
    public SummonType summonType;

    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        state = State.init;
        randomComback = Random.Range(0f, 0.6f);
        randomOriginX = Random.Range(-randomRange, randomRange);
        randomOriginY = Random.Range(-randomRange, randomRange);

        // 잠시동안 유닛 통과
        circleCollider2D.isTrigger = true;

        // 적 사망 이벤트 구독
        Enemy.EnemyDied += ChasingEnemyDied;
    }

    private void OnDisable()
    {
        Enemy.EnemyDied -= ChasingEnemyDied;
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        
        // // 디버깅용 코드
        // if (chasingEnemy)
        // {
        //     DrawDebugRay(Color.red);
        // }
    }

    /// <summary> 디버깅용 추적 적 확인 </summary>
    void DrawDebugRay(Color color)
    {
        Debug.DrawRay(transform.position, chasingEnemy.transform.position - transform.position, color);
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
        Knockback(opponent.transform, opponent.knockbackPower);

        // 사망하면 위의 코드가 실행되지 않으므로 순서 중요
        base.Attacked(opponent);
    }

    protected override void Move()
    {
        float originSummonDistance = Vector3.Distance(myOriginPos, transform.position);

        // 복귀 거리를 벗어나면 복귀
        if (state != State.init && originSummonDistance > originComebackDistance)
        {
            StartComeback();
        }

        switch (state)
        {
            case State.idle:
                rb.velocity = Vector3.zero;
                break;

            case State.chasing:
                // 쫒던 적이 죽었다면 다시 위치 사수
                if (!chasingEnemy.gameObject.activeSelf)
                {
                    StartIdle();
                    break;
                }

                // 적을 추격하는 방향
                direction = (chasingEnemy.transform.position - transform.position).normalized;
                rb.velocity = direction * moveSpeed;

                float enemyPlayerDistance = (chasingEnemy.transform.position - GameManager.instance.player.transform.position).sqrMagnitude;
                float summonPlayerDistance = (transform.position - GameManager.instance.player.transform.position).sqrMagnitude;

                // 따라잡히면 지키기 위해 플레이어와 적 사이로 부스트
                if (chasingEnemy && (enemyPlayerDistance < summonPlayerDistance))
                {
                    Vector3 protectDirection = (GameManager.instance.player.transform.position - transform.position
                    + chasingEnemy.transform.position - transform.position).normalized;
                    rb.velocity = protectDirection * moveSpeed * protectBoost;
                }
                break;

            case State.comeback:
                // 원래 자리를 향하는 방향
                direction = (myOriginPos - transform.position).normalized;
                if (originSummonDistance < originRange)
                {
                    StartIdle();
                }
                else rb.velocity = direction * moveSpeed;
                break;

            // 원거리 전용
            case State.shooting:
                rb.velocity = Vector3.zero;
                break;

            case State.init:
                float playerSummonDistance = Vector3.Distance(GameManager.instance.player.transform.position, transform.position);

                // 일정 거리까지는 대시해서 이동
                if (playerSummonDistance > originRadius * 0.9f)
                {
                    circleCollider2D.isTrigger = false;
                    StartIdle();
                }
                break;
        }
    }


    public void SetMyOriginPos(Vector3 pos, float radius)
    {
        myOriginPos = new Vector3(pos.x + randomOriginX, pos.y + randomOriginY, pos.z);
        originRadius = radius;
        originComebackDistance = radius * 0.7f + radius * randomComback;
    }

    // 소환수가 생성됐을 때 자기 위치로 대시
    public void DashToOriginPos()
    {
        Vector3 direction = (myOriginPos - transform.position).normalized;
        rb.AddForce(direction * 3f, ForceMode2D.Impulse);
    }

    // 위치 사수
    public virtual void StartIdle()
    {
        if (chasingEnemy)
        {
            chasingEnemy.Untargeted(this);
            chasingEnemy = null;
        }
        state = State.idle;
        anim.Play("Idle");
    }

    // 추격
    public virtual void StartChasing(Enemy chasing)
    {
        // 현재 추격중인 적이 아닌 새로운 적이라면
        if (chasingEnemy != chasing)
        {
            // 추격중인 적이 있었다면 이전 타겟을 해제
            if (chasingEnemy) chasingEnemy.Untargeted(this);
            chasingEnemy = chasing;
            chasingEnemy.Targeted(this);

            state = State.chasing;
            anim.Play("Move");
        }
    }

    // 강제 복귀
    public virtual void StartComeback()
    {
        if (chasingEnemy)
        {
            chasingEnemy.Untargeted(this);
            chasingEnemy = null;
        }
        state = State.comeback;
    }


    /// <summary> 추격중인 적이 죽었을 때 호출 </summary>
    void ChasingEnemyDied(Enemy enemy)
    {
        if (chasingEnemy == enemy)
            StartIdle();
    }
}
