using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class Summon : Entity
{
    /// <summary> 나의 원래 위치 </summary>
    protected Vector3 myOriginPos = Vector3.zero;
    /// <summary> Idle 위치 범위(반지름), 움직임을 멈추는 공간 </summary>
    protected float originRange = 0.6f;
    /// <summary> Idle 위치에서 거리만큼 멀어졌을때 복귀 </summary>
    protected float originComebackDistance = 5f;
    /// <summary> 플레이어에서 Idle 위치까지의 반지름 </summary>
    protected float originRadius = 5f;

    /// <summary> 시야를 사용하는 정도 (최소 1 ~ 최대 10) </summary>
    protected float sightUse = 10;

    /// <summary> 적이 플레이어에 더 가까울때 빨라지는 배율 </summary>
    float protectBoost = 1.5f;

    /// <summary> 복귀 거리의 랜덤성 </summary>
    float randomComback;
    /// <summary> 복귀 위치의 랜덤성 </summary>
    float randomOriginX, randomOriginY;

    // n초간 범위 밖이면 복귀
    float comebackTime = 3f;
    float endComebackTime;
    bool isOutside = false;

    // 랜덤성의 범위
    float randomRange = 0.3f;

    protected Vector3 direction;
    public Enemy chasingEnemy = null;
    protected LayerMask enemyLayer;

    public enum State { init, idle, chasing, shooting, stop, comeback }
    public State state;

    // /// <summary> 0성, 1성, 2성 </summary>
    // int star = 0;

    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();

        CircleCollider2D circleCollider2D = GetComponent<CircleCollider2D>();
        Dictionaries.colliderSummonDict[circleCollider2D] = this;
        enemyLayer = LayerMask.GetMask("Enemy");
    }

    // 새로 태어났을때마다 호출
    protected override void OnEnable()
    {
        base.OnEnable();
        state = State.init;
        randomComback = Random.Range(0f, 0.2f);
        randomOriginX = Random.Range(-randomRange, randomRange);
        randomOriginY = Random.Range(-randomRange, randomRange);

        // 잠시동안 유닛 통과
        circleCollider2D.isTrigger = true;
    }

    private void OnDisable()
    {
        circleCollider2D.enabled = false;
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();


        // 디버깅용 코드
        if (chasingEnemy)
        {
            DrawDebugRay(Color.red);
        }
    }

    /// <summary> 디버깅용 추적 적 확인 </summary>
    void DrawDebugRay(Color color)
    {
        Debug.DrawRay(transform.position, chasingEnemy.transform.position - transform.position, color);
    }

    // 소환수 index와 star 등급으로 Stat 초기화
    public void InitiateStat(Data.SummonIndex index, int s)
    {
        if(!data)
            data = GameManager.instance.data;
        stat = data.summonDatas[(int)index].star[s];
        curHp = stat.hp;
        rb.mass = stat.weight;
    }

    // // 디버깅용
    // private void OnDrawGizmos()
    // {
    //     Gizmos.color = Color.red;
    //     Gizmos.DrawWireSphere(transform.position, sightRange);
    // }

    /// <returns> 공격 쿨타임 중인가? </returns>
    public bool IsAttackCooldown()
    {
        if (Time.time < endAttackCooltime) return true;
        return false;
    }

    // 피격 (외부에서 호출)
    public override void Attacked(Entity opponent, int _damage, float _power)
    {
        Knockback(opponent.transform, _power);

        // 사망하면 위의 코드가 실행되지 않으므로 순서 중요
        base.Attacked(opponent, _damage, _power);
    }

    protected override void Move()
    {
        float originSummonDistance = Vector3.Distance(myOriginPos, transform.position);

        if (originSummonDistance > originComebackDistance)
        {
            if (!isOutside)
            {
                endComebackTime = Time.time + comebackTime;
                isOutside = true;
            }

            if (Time.time > endComebackTime)
            {
                StartComeback();
                isOutside = false;
            }
        }
        else
            isOutside = false;

        // 복귀 거리를 벗어나면 복귀
        if (state != State.init && originSummonDistance > originComebackDistance * 2)
        {
            StartComeback();
        }

        // 공격 중에는 움직이지 않음
        if (isAttacking || IsAttackCooldown())
        {
            rb.velocity = Vector3.zero;
            return;
        }

        switch (state)
        {
            case State.idle:
                rb.velocity = Vector3.zero;
                break;

            case State.chasing:
                // 쫒던 적이 죽었다면 다시 위치 사수
                if (chasingEnemy.isDied)
                {
                    StartComeback();
                    break;
                }

                // 적을 추격하는 방향
                direction = (chasingEnemy.transform.position - transform.position).normalized;
                rb.velocity = direction * stat.moveSpeed;
                if (isAttacking) rb.velocity *= 0.1f;

                float enemyPlayerDistance = (chasingEnemy.transform.position - GameManager.instance.player.transform.position).sqrMagnitude;
                float summonPlayerDistance = (transform.position - GameManager.instance.player.transform.position).sqrMagnitude;

                // 따라잡히면 지키기 위해 플레이어와 적 사이로 부스트
                if (chasingEnemy && (enemyPlayerDistance < summonPlayerDistance))
                {
                    Vector3 protectDirection = (GameManager.instance.player.transform.position - transform.position
                    + chasingEnemy.transform.position - transform.position).normalized;
                    rb.velocity = protectDirection * stat.moveSpeed * protectBoost;
                }
                break;

            case State.comeback:
                // 원래 자리를 향하는 방향
                direction = (myOriginPos - transform.position).normalized;
                if (originSummonDistance < originRange)
                {
                    StartIdle();
                }
                else rb.velocity = direction * stat.moveSpeed;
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
        originComebackDistance = radius * 0.9f + radius * randomComback;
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

    protected override void Die()
    {
        base.Die();
        GameManager.instance.playerSummon.DeleteSummon(this);
    }
}
