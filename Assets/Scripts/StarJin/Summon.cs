using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.Rendering;
using System;
using UnityEngine.UI;

public class Summon : Entity
{
    [SerializeField]
    ParticleSystem sellParticle;
    [SerializeField]
    Slider hpSlider;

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

    ListControl listControl;

    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();

        CircleCollider2D circleCollider2D = GetComponent<CircleCollider2D>();
        Dictionaries.colliderSummonDict[circleCollider2D] = this;
        enemyLayer = LayerMask.GetMask("Enemy");
        listControl = GameManager.instance.listControl;
        Vector2 originPos = sellParticle.transform.position;
        originPos.y += circleCollider2D.radius * 1.5f;
        sellParticle.transform.position = originPos;

        originPos.y -= circleCollider2D.radius * 3.5f;
        hpCanvas.transform.position = originPos;
    }

    // 새로 태어났을때마다 호출
    protected override void OnEnable()
    {
        base.OnEnable();
        state = State.comeback;
        randomComback = UnityEngine.Random.Range(-randomRange, randomRange);
        randomOriginX = UnityEngine.Random.Range(-randomRange, randomRange);
        randomOriginY = UnityEngine.Random.Range(-randomRange, randomRange);
        comebackSpeed = 1.5f + UnityEngine.Random.Range(0f, 0.2f);
        HideHpSlider();

        StartCoroutine(RegenerateHP());
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        if (liststate == 1)
        {
            float startColor = 0.5f, endColor = 0.9f;
            float colorGB = Mathf.Lerp(startColor, endColor, curHp / stat.hp * 0.5f);
            childSR.color = new Color(1, colorGB, colorGB);
        }
        // 체력이 50% 이하라면 빨개지자
        else if (curHp * 2 <= stat.hp)
        {
            float startColor = 0.3f, endColor = 0.99f;
            float colorGB = Mathf.Lerp(startColor, endColor, (float)curHp / stat.hp * 2);
            childSR.color = new Color(1, colorGB, colorGB, childSR.color.a);
        }
        else if (childSR.color != Color.white) childSR.color = new Color(1, 1, 1, childSR.color.a);

        // 데미지 레코드는 업데이트에서 계속 최신화 해야함
        RecordDamage(0);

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

    public float summonedTime = 0;
    public int boughtPrice = 0; // 구매 했던 그 가격
    public float dps;
    public Data.SummonIndex curIndex;
    public float[] starSize = { 1f, 1.2f, 1.45f };
    // 소환수 index와 star 등급으로 Stat 초기화
    public void InitiateStat(Data.SummonIndex index, int s)
    {
        if (!GM) GM = GameManager.instance;

        stat = GM.data.summonDatas[(int)index].star[s];
        curHp = stat.hp;
        rb.mass = stat.weight;
        knockbackMult = 0.2f / rb.mass;
        isLeft = false;
        transform.localScale = Vector3.one * starSize[s];

        childSR.SetPropertyBlock(textureOutline.SetMyMPB(index, s));
        childSR.color = originColor;

        totalDamage = 0;
        summonedTime = Time.time;
        nextIntervalTime = Time.time + intervalDuration;
        damageIntervals.Clear();

        curIndex = index;
        RefreshHpSlider();
    }

    const float changingDuration = 0.5f;
    public IEnumerator ChangingSize(float sizeM)
    {
        Vector3 initialSize = transform.localScale;
        Vector3 endSize = initialSize * sizeM;
        float elapsedTime = 0;

        while (elapsedTime < changingDuration)
        {
            float proportionCompleted = elapsedTime / changingDuration;

            transform.localScale = Vector3.Lerp(initialSize, endSize, proportionCompleted);

            elapsedTime += Time.deltaTime;

            yield return new WaitForSeconds(Time.deltaTime);
        }

        transform.localScale = endSize;
    }

    public IEnumerator RevertSize(int star)
    {
        Vector3 initialSize = transform.localScale;
        Vector3 endSize = Vector3.one * starSize[star];
        if (initialSize == endSize) yield break;

        float elapsedTime = 0;

        while (elapsedTime < changingDuration)
        {
            float proportionCompleted = elapsedTime / changingDuration;

            transform.localScale = Vector3.Lerp(initialSize, endSize, proportionCompleted);

            elapsedTime += Time.deltaTime;

            yield return new WaitForSeconds(Time.deltaTime);
        }

        transform.localScale = endSize;
    }

    // 디버깅용
    private void OnDrawGizmos()
    {
        // Gizmos.color = Color.blue;
        // Gizmos.DrawWireSphere(GM.playerPos, (originRadius + stat.sight) * 1.1f);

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

    bool isHpSliderShow = false;
    [ContextMenu("ShowHpSlider")]
    public void ShowHpSlider()
    {
        hpCanvas.SetActive(true);
        isHpSliderShow = true;
        RefreshHpSlider();
    }

    [ContextMenu("HideHpSlider")]
    public void HideHpSlider()
    {
        hpCanvas.SetActive(false);
        isHpSliderShow = false;
    }

    protected void RefreshHpSlider()
    {
        if (curHp <= 0) hpSlider.value = 0;
        else hpSlider.value = curHp / (float)stat.hp;
    }

    float remainRegen;
    // 1초마다 체력 1% 회복
    IEnumerator RegenerateHP()
    {
        while (!isDied)
        {
            yield return Util.wait1sec;

            float regen = stat.hp * (0.01f * stat.regen);
            remainRegen += regen % 1;
            if (remainRegen >= 1)
            {
                remainRegen--;
                regen++;
            }
            curHp += (int)regen;
            if (curHp > stat.hp) curHp = stat.hp;
            if (isHpSliderShow) RefreshHpSlider();
        }
    }

    // 피격 (외부에서 호출)
    public override void Attacked(Entity opponent, int _damage, float _power, int crit = 0, int critDamage = 200)
    {
        Knockback(opponent.transform.position, _power);
        if (isHpSliderShow) RefreshHpSlider();

        // 사망하면 위의 코드가 실행되지 않으므로 순서 중요
        base.Attacked(opponent, _damage, _power, crit, critDamage);
    }

    protected void CheckingOutside(float OSSqrD, float PSSqrD)
    {
        float comeBackRadaius = stat.type == Data.SummonType.ranger ?
        originComebackDistance * originComebackDistance * 1.69f : (originRadius + stat.sight) * (originRadius + stat.sight) * 1.21f;

        // 내 위치가 복귀 거리보다 멀다면, 즉 복귀 거리 밖에 존재한다면
        // 그리고 플레이어의 가까이서 추격중이 아니라면
        if (OSSqrD > originComebackDistance * originComebackDistance
        && !(chasingEnemy && PSSqrD < comeBackRadaius))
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

    const float slowComeback = 0.3f;
    const float bossComback = 0.5f; // 보스 전투중에 다른 적을 추격하지 않게 복귀 거리를 좁히자
    float comebackSpeed = 1.5f;
    float wallX = 9f;
    float wallY = 5f;
    protected override void Move()
    {
        float originSummonSqrD = (myOriginPos - transform.position).sqrMagnitude;
        float playerSummonSqrD = (GM.playerPos - transform.position).sqrMagnitude;

        // 보스 전투중이 아니거나 쫒고있는 적이 보스가 아닐때 복귀가능
        if (!GM.playerSummon.combatBoss || !chasingEnemy || !chasingEnemy.isNamed)
        {
            CheckingOutside(originSummonSqrD, playerSummonSqrD);

            if (stat.type == Data.SummonType.ranger)
            {
                // 복귀 거리를 벗어나면 복귀
                if (originSummonSqrD > originComebackDistance * originComebackDistance * 1.69f)
                {
                    StartComeback();
                }
            }
            else if (stat.type == Data.SummonType.flight)
            {
                // 화면 밖을 나가려 하면 복귀
                if (Math.Abs(transform.position.x - GM.playerPos.x) > wallX * GM.camMultiplier
                || Math.Abs(transform.position.y - GM.playerPos.y) > wallY * GM.camMultiplier)
                {
                    StartComeback();
                }

                float comebackM = 1;
                if (GM.playerSummon.combatBoss) comebackM *= bossComback * bossComback;

                // (자신의 원점+시야)의 1.1배를 벗어나면 복귀
                if (playerSummonSqrD > (originRadius + stat.sight) * (originRadius + stat.sight) * 1.21f * comebackM)
                {
                    StartComeback();
                }
            }
            else
            {
                float comebackM = 1;
                if (GM.playerSummon.combatBoss) comebackM *= bossComback * bossComback;

                // (자신의 원점+시야)의 1.1배를 벗어나면 복귀
                if (playerSummonSqrD > (originRadius + stat.sight) * (originRadius + stat.sight) * 1.21f * comebackM)
                {
                    StartComeback();
                }
            }
        }

        // 공격 중에는 움직이지 않음
        if (isAttacking)
        {
            if (isMoving)
                SetIsMoving(false);
            rb.velocity = Vector3.zero;
            return;
        }

        // 근거리는 공격 쿨타임 동안 멈추거나, 쫒는다 (적이 플레이어에 더 가깝다면)
        if (stat.type == Data.SummonType.melee && chasingEnemy && Time.time < endAttackCooltime)
        {
            float enemyPlayerSqrD = (chasingEnemy.transform.position - GM.playerPos).sqrMagnitude;
            if (playerSummonSqrD > enemyPlayerSqrD)
            {
                // 적을 추격하는 방향
                direction = (chasingEnemy.transform.position - transform.position).normalized;

                Util.MoveToDirection(rb, direction, stat.moveSpeed);
                if (!isMoving)
                    SetIsMoving(true);
            }
            else
            {
                if (isMoving)
                    SetIsMoving(false);
                rb.velocity = Vector3.zero;
            }
            return;
        }

        // 쫒던 적이 죽었다면 주변 탐색
        if (chasingEnemy && (!chasingEnemy.gameObject.activeSelf || chasingEnemy.isDied))
        {
            if (!FindEnemy()) StartComeback();
        }

        // 지금 적을 타겟할 수 없는 상황이라면 복귀
        if (chasingEnemy && !chasingEnemy.isTargetable)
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
                float enemyPlayerSqrD = (chasingEnemy.transform.position - GM.playerPos).sqrMagnitude;
                float playerOriginSightDist = Vector3.Distance(myOriginPos, GM.playerPos) + stat.sight;
                if (enemyPlayerSqrD > playerOriginSightDist * playerOriginSightDist)
                {
                    if (!FindEnemy()) StartComeback();
                }
                // 따라잡히면 지키기 위해 플레이어와 적 사이로 부스트
                else if (chasingEnemy && (enemyPlayerSqrD < playerSummonSqrD))
                {
                    Vector3 protectDirection = (GM.playerPos - transform.position
                    + chasingEnemy.transform.position - transform.position).normalized;

                    Util.MoveToDirection(rb, protectDirection, stat.moveSpeed * protectBoost);
                    if (!isMoving)
                        SetIsMoving(true);
                }
                else
                {
                    // 적을 추격하는 방향
                    direction = (chasingEnemy.transform.position - transform.position).normalized;

                    Util.MoveToDirection(rb, direction, stat.moveSpeed);
                    if (!isMoving)
                        SetIsMoving(true);
                }
                break;

            case State.comeback:
                // 원래 자리를 향하는 방향
                direction = (myOriginPos - transform.position).normalized;
                if (originSummonSqrD < originIdleRange * originIdleRange)
                {
                    StartIdle();
                }
                else
                {
                    Util.MoveToDirection(rb, direction, stat.moveSpeed * comebackSpeed);

                    if (!isMoving)
                        SetIsMoving(true);
                }
                break;

            // 원거리 전용
            case State.shooting:
                if (isMoving)
                    SetIsMoving(false);
                rb.velocity = Vector3.zero;
                break;

            // 비행 전용
            case State.stop:
                if (isMoving)
                    SetIsMoving(false);
                rb.velocity = Vector3.zero;
                break;
        }
    }

    protected virtual bool FindEnemy()
    {
        // 원거리는 가장 가까운적
        // 근거리는 플레이어와 자신과 동시에 가까운적
        // 비행은 시야 안의 랜덤 적
        return false;
    }

    public void SetMyOriginPos(Vector3 pos, float radius)
    {
        myOriginPos = new Vector3(pos.x + radius * randomOriginX, pos.y + radius * randomOriginY, pos.z);
        originRadius = radius;
        originComebackDistance = 0.3f + radius * (0.3f + 0.3f * randomComback);
        originIdleRange = originComebackDistance * 0.5f;
    }

    public void RePosition(Data.SummonType summonType)
    {
        if (stat.type == summonType && state == State.idle)
        {
            StartComeback();
        }
    }

    protected Vector3 sightOrigin;
    protected float sight;
    // 비행은 자신의 원점에서, 나머지는 자신과 플레이어 기준으로
    // 자신에서 시야만큼, 플레이어에서 시야만큼까지가 범위
    protected void SetSightAndOrigin()
    {
        float summonPlayerDistance = Vector2.Distance(transform.position, GameManager.instance.playerPos);
        if (stat.type == Data.SummonType.flight)
            sightOrigin = (myOriginPos + GameManager.instance.playerPos) * 0.5f;
        else
            sightOrigin = (transform.position + GameManager.instance.playerPos) * 0.5f;
        sight = summonPlayerDistance * 0.5f + stat.sight;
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
            if (chasingEnemy != GM.playerSummon.combatBoss)
            {
                chasingEnemy.Untargeted(this);
                chasingEnemy = null;
            }
        }
        state = State.comeback;
    }

    protected override void Die()
    {
        base.Die();
        if (stat.index == Data.SummonIndex.slime) SlimeDie();

        if (GM.relicManager.canBloodRage) GM.relicManager.BloodRage();
        if (GM.relicManager.isLegacy) RelicLegacy();
        if (GM.relicManager.isRevenge) GM.relicManager.Revenge();
        GM.endingControl.deadNum++;
        GM.endingControl.summonList[(int)stat.index, stat.star + 3] += totalDamage;

        GM.playerSummon.DeleteSummon(this, true);
        GM.listControl.DisplayDeadIcon((int)stat.index, stat.star);
    }

    // 슬라임은 죽으면 낮은 성 2마리로 분열
    void SlimeDie()
    {
        // 2성 이상만
        if (stat.star > 0)
        {
            int childPrice = boughtPrice / 3;
            GM.playerSummon.AddSummon(stat.index, stat.star - 1, transform.position, childPrice);
            GM.playerSummon.AddSummon(stat.index, stat.star - 1, transform.position, childPrice);
            GM.shopManager.Refresh();
        }
    }

    void RelicLegacy()
    {
        StartCoroutine(DropCoin((int)(boughtPrice * GM.relicManager.legacyPercent), 1));
    }

    public void Kill()
    {
        Die();
    }

    public virtual void Sell(int sellPrice, bool isParticle = true)
    {
        liststate = 0;
        isDied = true;

        GainGold(sellPrice, 1f);
        if (isParticle)
        {
            sellParticle.Clear();
            sellParticle.Play();
        }

        GM.endingControl.sellNum++;
        GM.endingControl.summonList[(int)stat.index, stat.star + 3] += totalDamage;

        GM.audioManager.PlaySfx(AudioManager.Sfx.sellSummon);
        StartCoroutine(Selling(isParticle));
        GM.playerSummon.DeleteSummon(this);
    }


    protected virtual IEnumerator Selling(bool isParticle = true)
    {
        bodyCollider.enabled = false;
        for (float f = 1.0f; f > 0; f -= 0.02f)
        {
            Color fadeColor = childSR.color;
            fadeColor.a = f;
            childSR.color = fadeColor;
            yield return new WaitForSeconds(0.01f);
        }
        if (isParticle)
            sellParticle.Stop();
        gameObject.SetActive(false);
    }

    public virtual void Upgrade(Transform target)
    {
        liststate = 0;
        anim.SetTrigger("Die");
        animShadow.SetTrigger("Die");
        isDied = true;

        var soul = GM.pool.Get(PoolManager.PoolIndex.upgradeSoul, transform.position);
        soul.GetComponent<UpgradeSoul>().SetTarget(target);
        GM.endingControl.summonList[(int)stat.index, stat.star + 3] += totalDamage;

        GM.audioManager.PlaySfx(AudioManager.Sfx.upgradeSummon);
        StartCoroutine(Upgrading());
        GM.playerSummon.DeleteSummon(this);
    }

    protected virtual IEnumerator Upgrading()
    {
        bodyCollider.enabled = false;
        for (float f = 1.0f; f > 0; f -= 0.01f)
        {
            Color fadeColor = childSR.color;
            fadeColor.a = f;
            childSR.color = fadeColor;
            yield return new WaitForSeconds(0.01f);
        }
        gameObject.SetActive(false);
    }

    // 골드 습득 후 텍스트 띄우기 (소환수 판매 버전), 0 = 판매, 1 = 슬라임 효과
    public void GainGold(int gold, float textSize, int flag = 0)
    {
        Color color = GM.goldColor;
        string effect = $"+{gold}G";

        float pY = transform.position.y + bodyCollider.radius * UnityEngine.Random.Range(0f, 1f);
        float pX = transform.position.x + bodyCollider.radius * UnityEngine.Random.Range(-0.5f, 0.5f);
        Vector3 textPos = new Vector3(pX, pY, transform.position.z);

        var damageEffect = GM.pool.Get(PoolManager.PoolIndex.damageEffect, textPos);
        damageEffect.GetComponent<NumberEffect>().Initiate(effect, color, textSize);

        GM.playerData.gold += gold;
        if (flag == 1)
            GM.endingControl.goldNum += gold; //판매할땐 획득골드 누적하면 안되지
    }
}
