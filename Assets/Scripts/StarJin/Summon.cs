using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.Rendering;

public class Summon : Entity
{
    [SerializeField]
    TextureOutline textureOutline;

    /// <summary> 나의 원래 위치 </summary>
    protected Vector3 myOriginPos = Vector3.zero;
    /// <summary> Idle 위치 범위(반지름), 움직임을 멈추는 공간 </summary>
    protected float originIdleRange;
    /// <summary> Idle 위치에서 거리만큼 멀어졌을때 복귀 </summary>
    protected float originComebackDistance;
    /// <summary> 플레이어에서 Idle 위치까지의 반지름 </summary>
    protected float originRadius = 5f;

    /// <summary> 시야를 사용하는 정도 (최소 0.1 ~ 최대 1) </summary>
    protected float sightUse = 1;

    /// <summary> 적이 플레이어에 더 가까울때 빨라지는 배율 </summary>
    float protectBoost = 1.5f;

    /// <summary> 복귀 거리의 랜덤성 </summary>
    float randomComback;
    /// <summary> 복귀 위치의 랜덤성 </summary>
    float randomOriginX, randomOriginY;

    // n초간 범위 밖이면 복귀
    protected float comebackTime = 3f;
    protected float endComebackTime;
    protected bool isOutside = false;

    // 랜덤성의 범위
    float randomRange = 0.1f;

    protected Vector3 direction;
    public Enemy chasingEnemy = null;
    protected LayerMask enemyLayer;

    public enum State { idle, chasing, shooting, stop, comeback }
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
        state = State.comeback;
        randomComback = Random.Range(-randomRange, randomRange);
        randomOriginX = Random.Range(-randomRange, randomRange);
        randomOriginY = Random.Range(-randomRange, randomRange);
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
        if (!data)
            data = GameManager.instance.data;
        stat = data.summonDatas[(int)index].star[s];
        curHp = stat.hp;
        rb.mass = stat.weight;
        isLeft = false;
        switch(s){
            case 0:
                transform.localScale = Vector3.one;
                break;
            case 1:
                transform.localScale = Vector3.one * 1.1f;
                break;
            case 2:
                transform.localScale = Vector3.one * 1.25f;
                break;
        }

        childSR.SetPropertyBlock(textureOutline.SetMyMPB(index, s));
    }

    // 디버깅용
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(myOriginPos, originRadius + stat.sight);

        // Gizmos.color = Color.blue;
        // Gizmos.DrawWireSphere(transform.position, stat.sight * sightUse);

        // Gizmos.color = Color.green;
        // Gizmos.DrawWireSphere(transform.position, stat.sight);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(myOriginPos, originIdleRange);
    }

    /// <returns> 공격 쿨타임 중인가? </returns>
    public bool IsAttackCooldown()
    {
        if (Time.time < endAttackCooltime) return true;
        return false;
    }

    // 피격 (외부에서 호출)
    public override void Attacked(Entity opponent, int _damage, float _power, int crit = 0)
    {
        Knockback(opponent.transform.position, _power);

        // 사망하면 위의 코드가 실행되지 않으므로 순서 중요
        base.Attacked(opponent, _damage, _power, crit);
    }

    protected void CheckingOutside(float OSD, float PSD)
    {
        float safeRadius = stat.type == Data.SummonType.flight ? GameManager.instance.playerSummon.flightRadius
        : GameManager.instance.playerSummon.meleeRadius;
        // 내 위치가 복귀 거리보다 멀다면, 즉 복귀 거리 밖에 존재한다면
        // 그리고 플레이어의 가까이서 추격중이 아니라면
        if (OSD > originComebackDistance
        && !(chasingEnemy && PSD < safeRadius * safeRadius))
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
    }

    float comebackSpeed = 1.4f;
    protected override void Move()
    {
        float originSummonDistance = Vector3.Distance(myOriginPos, transform.position);
        float playerSummonDistance = (GameManager.instance.playerPos - transform.position).sqrMagnitude;

        CheckingOutside(originSummonDistance, playerSummonDistance);

        if (stat.type == Data.SummonType.ranger)
        {
            // 복귀 거리를 벗어나면 복귀
            if (originSummonDistance > originComebackDistance)
            {
                StartComeback();
            }
        }
        else
        {
            // 복귀 거리를 벗어나면 복귀
            if (playerSummonDistance > (originRadius + stat.sight) * (originRadius + stat.sight))
            {
                StartComeback();
            }
        }

        // 공격 중에는 움직이지 않음
        if (isAttacking)
        {
            rb.velocity = Vector3.zero;
            return;
        }

        // 쫒던 적이 죽었다면 다시 위치 사수
        if (chasingEnemy && chasingEnemy.isDied)
        {
            StartComeback();
        }

        switch (state)
        {
            case State.idle:
                if (isMoving)
                    SetIsMoving(false);
                rb.velocity = Vector3.zero;
                break;

            case State.chasing:
                if (!isMoving)
                    SetIsMoving(true);

                // 적을 추격하는 방향
                direction = (chasingEnemy.transform.position - transform.position).normalized;
                rb.velocity = direction * stat.moveSpeed;

                float enemyPlayerDistance = (chasingEnemy.transform.position - GameManager.instance.playerPos).sqrMagnitude;

                // 따라잡히면 지키기 위해 플레이어와 적 사이로 부스트
                if (chasingEnemy && (enemyPlayerDistance < playerSummonDistance))
                {
                    Vector3 protectDirection = (GameManager.instance.playerPos - transform.position
                    + chasingEnemy.transform.position - transform.position).normalized;
                    rb.velocity = protectDirection * stat.moveSpeed * protectBoost;
                }
                break;

            case State.comeback:
                if (!isMoving)
                    SetIsMoving(true);
                // 원래 자리를 향하는 방향
                direction = (myOriginPos - transform.position).normalized;
                if (originSummonDistance < originIdleRange)
                {
                    StartIdle();
                }
                else rb.velocity = direction * stat.moveSpeed * comebackSpeed;
                break;

            // 원거리 전용
            case State.shooting:
                if (isMoving)
                    SetIsMoving(false);
                rb.velocity = Vector3.zero;
                break;
        }
    }

    public void SetMyOriginPos(Vector3 pos, float radius)
    {
        myOriginPos = new Vector3(pos.x + radius * randomOriginX, pos.y + radius * randomOriginY, pos.z);
        originRadius = radius;
        originComebackDistance = 0.1f + radius * (0.3f + 0.3f * randomComback);
        originIdleRange = originComebackDistance * 0.5f;
    }

    public void RePosition(Data.SummonType summonType)
    {
        if (stat.type == summonType && state == State.idle)
        {
            StartComeback();
        }
    }

    // 위치 사수
    public virtual void StartIdle()
    {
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
        }
        state = State.chasing;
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
