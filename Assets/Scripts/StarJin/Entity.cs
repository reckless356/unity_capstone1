using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entity : MonoBehaviour
{
    public Transform childTF;
    public CircleCollider2D bodyCollider;
    public SpriteRenderer childSR;
    protected Rigidbody2D rb;
    protected Animator anim;
    protected Animator animShadow;
    protected AttackArea attackArea;

    [SerializeField]
    public TextureOutline textureOutline;
    [SerializeField]
    protected GameObject hpCanvas;

    public GameManager GM;

    /// <summary> 스턴이 끝나는 시간 </summary>
    float endStunTime = 0;
    /// <summary> 무적이 끝나는 시간 </summary>
    float endImmuneTime = 0;
    float endFlipTime = 0;
    const float flipCoolTime = 0.5f;

    public bool isStun = false;
    public bool isImmune = false;
    public bool isLeft = false;
    public bool isAttacking = false;
    public bool isDied = false;
    public bool isTargetable = true;

    // 이하 능력치
    public int curHp;
    public int defense;
    public float resistance = 1; // 받는 피해 배율
    public int liststate;

    public Data.SummonStat stat = null;

    protected float attackAnimSpeed = 1f;
    protected float moveAnimSpeed = 1f;

    [SerializeField]
    [Tooltip("실제 공격 적용 시간")]
    protected float[] attackAnimTime = new float[3];
    public float attackEndTime;

    public bool isDummy = false;
    public bool isNamed = false;
    public bool isEnemy = false;
    public bool isPlayer = false;

    public Color hitColor;
    protected Color originColor;
    protected WaitForSeconds hitColorTime = new WaitForSeconds(0.1f);

    protected float endAttackCooltime = 0;
    protected float knockbackMult; // = 0.2f / mass

    // 유닛이 겹쳐 보이는걸 막기 위해 0~1 사이의 랜덤한 float값을 적용
    protected float randomLayer;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<CircleCollider2D>();
        childTF = transform.Find("Sprite");
        if (childTF == null) childTF = transform.Find("SpriteParent").transform.Find("Sprite"); // 플레이어 전용 
        childSR = childTF.GetComponent<SpriteRenderer>();
        anim = childTF.GetComponent<Animator>();
        animShadow = childTF.Find("Shadow").GetComponent<Animator>();
        attackArea = GetComponentInChildren<AttackArea>();
        originColor = childSR.color;

        randomLayer = UnityEngine.Random.Range(0f, 1f);
    }

    protected virtual void Start()
    {
        GM = GameManager.instance;

        // attack 애니메이션 길이 구하기
        RuntimeAnimatorController ac = anim.runtimeAnimatorController;
        foreach (var clip in ac.animationClips)
        {
            if (clip.name == "Attack")
                attackEndTime = clip.length;
        }
    }

    protected virtual void OnEnable()
    {
        isDied = false;
        if (bodyCollider)
        {
            bodyCollider.enabled = true;
            bodyCollider.isTrigger = false;
        }
        isAttacking = false;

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
    }

    protected bool isMoving = false;
    protected virtual void FixedUpdate()
    {
        if (isDummy) return;

        // 스턴 시에는 이동하지 않는다 (즉, 넉백중이라면)
        if (isStun || isDied)
        {
            if (isMoving && !isNamed)
                SetIsMoving(false);
            // 넉백 중에는 점점 감속
            rb.velocity *= 0.92f;
        }
        else
        {
            Move();
        }

        if (!isPlayer)
        {
            // 자식 Sprite의 z posiiton을 y diff값과 일치시켜 동일 Layer상에서 Order를 명확히 정렬
            float playerDiffY = transform.position.y - GM.playerPos.y;
            int diffToInt = (int)(-playerDiffY * 2000);
            if (diffToInt > 32767) diffToInt = 32767;
            else if (diffToInt < -32768) diffToInt = -32768;
            childSR.sortingOrder = diffToInt;
        }

        // Sprite 방향 전환은 넉백중이 아닐 때, 공격중이 아닐 때, 플레이어는 알아서 Flip 하고 있음
        if (!isStun && !isAttacking && !isPlayer)
        {
            if (isLeft && rb.velocity.x > 0.1f)
            {
                if (!Util.Cooldown(flipCoolTime, ref endFlipTime))
                    FlipSprite(false);
            }
            else if (!isLeft && rb.velocity.x < -0.1f)
            {
                if (!Util.Cooldown(flipCoolTime, ref endFlipTime))
                    FlipSprite(true);
            }
        }
    }

    protected void SetIsMoving(bool _isMoving)
    {
        isMoving = _isMoving;
        float speed = isMoving ? 1 : 0;
        anim.SetFloat("Speed", speed);
        animShadow.SetFloat("Speed", speed);
    }

    protected virtual void FlipSprite(bool _isLeft)
    {
        if (!isDied)
        {
            isLeft = _isLeft;
            Vector3 scale = transform.localScale;
            scale.x = isLeft ? -Mathf.Abs(scale.x) : Mathf.Abs(scale.x);
            transform.localScale = scale;

            if (hpCanvas)
            {
                Vector3 one = Vector3.one;
                one.x = isLeft ? -1 : 1;
                hpCanvas.transform.localScale = one;
            }
        }
    }

    protected virtual void Move()
    {
        // 이동 방식
    }

    protected float berserkSpeed = 1;
    protected float prevAttackSpeedM = 1;
    protected float animTimeM = 1;
    protected float attackAreaM = 1;
    const float warningRatio = 0.8f;
    // 공격 애니메이션이 진행되고 일정 시간 후 공격 적용
    protected virtual IEnumerator Attack(int _damage, float _power, int multi, LayerMask opponentLayer, int crit = 0, int critDamage = 200)
    {
        // 소환수는 stat의 공격속도를 참조
        if (!isEnemy)
        {
            // 아직 AnimSpeed에 반영이 안되었다면
            if (stat.statBonus.attackSpeedM != prevAttackSpeedM)
            {
                anim.SetFloat("AttackAnimSpeed", stat.statBonus.attackSpeedM);
                animShadow.SetFloat("AttackAnimSpeed", stat.statBonus.attackSpeedM);
                prevAttackSpeedM = stat.statBonus.attackSpeedM;
                animTimeM = 1 / stat.statBonus.attackSpeedM;
            }
        }
        // 적(네임드)는 berserkSpeed를 참조
        else if (isNamed)
        {
            // 아직 AnimSpeed에 반영이 안되었다면
            if (berserkSpeed != prevAttackSpeedM)
            {
                anim.SetFloat("AttackAnimSpeed", berserkSpeed);
                animShadow.SetFloat("AttackAnimSpeed", berserkSpeed);
                prevAttackSpeedM = berserkSpeed;
                animTimeM = 1 / berserkSpeed;
            }
        }


        float attackFinish = attackEndTime * animTimeM;

        isAttacking = true;
        anim.SetTrigger("Attack");
        animShadow.SetTrigger("Attack");

        for (int ac = 0; ac < 3; ac++)
        {
            if (attackAnimTime[ac] == 0) break;
            if (isNamed) StartCoroutine(attackArea.AreaWarning(attackAnimTime[ac] * animTimeM * warningRatio, attackAreaM));
            yield return new WaitForSeconds(attackAnimTime[ac] * animTimeM);

            // 공격 도중 죽었다면 break
            if (isDied) yield break;

            attackFinish -= attackAnimTime[ac] * animTimeM;

            // 소환수는 공격범위 보너스 가능
            if (!isEnemy) attackAreaM = stat.statBonus.attackAreaM;
            List<Entity> opponents = attackArea.AttackedEntities(this.transform, multi, opponentLayer, attackAreaM);
            if (opponents != null)
            {
                foreach (Entity opponent in opponents)
                {
                    opponent.Attacked(this, _damage, _power, crit, critDamage);
                }
            }
        }

        yield return new WaitForSeconds(attackFinish);
        isAttacking = false;
    }

    /// <summary> 소환수 개인이 자신의 딜량을 저장할 변수 </summary>
    public int totalDamage = 0;
    public virtual void Attacked(Entity opponent, int _damage, float _power, int crit = 0, int critDamage = 200)
    {
        int realDamage = Damaged(_damage, crit, critDamage);
        if (isEnemy)
        {
            opponent.LifeStealing();
            opponent.totalDamage += realDamage;
            opponent.RecordDamage(realDamage);
        }
        if (gameObject.activeSelf) StartCoroutine(HitColorChange());
    }

    // 일단은 적 전용
    public virtual void Shooted(Projectile projectile)
    {
        int realDamage = Damaged(projectile.damage, projectile.crit, projectile.critDamage);
        if (isEnemy)
        {
            projectile.summon.LifeStealing();
            projectile.summon.totalDamage += realDamage;
            projectile.summon.RecordDamage(realDamage);
        }
        Knockback(GM.playerPos, projectile.power);
        if (gameObject.activeSelf) StartCoroutine(HitColorChange());
    }

    public void LifeStealing()
    {
        int heal = stat.lifesteal;
        if (heal > 0)
            Heal(heal);
    }

    public int maxHp = 100; // 적 전용
    public void Heal(int heal)
    {
        Color color = GM.healedColor;
        string effect = $"+{heal}";

        float pY = transform.position.y + bodyCollider.radius * 2 * UnityEngine.Random.Range(0f, 1f);
        float pX = transform.position.x + bodyCollider.radius * 2 * UnityEngine.Random.Range(-0.5f, 0.5f);
        Vector3 textPos = new Vector3(pX, pY, transform.position.z);

        var damageEffect = GM.pool.Get(PoolManager.PoolIndex.damageEffect, textPos);
        float size = GM.numberEffectSizing.GetDamageSize(heal * 5, false);
        damageEffect.GetComponent<NumberEffect>().Initiate(effect, color, size);

        int _maxHp = isEnemy ? maxHp : stat.hp;
        curHp += heal;
        if (curHp > _maxHp) curHp = _maxHp;
    }


    protected IEnumerator HitColorChange()
    {
        childSR.color = hitColor;
        yield return hitColorTime;
        childSR.color = originColor;
    }

    // 체력을 깎고, 사망했는지 판단
    public virtual int Damaged(int damage, int crit = 0, int critDamage = 200)
    {
        bool isSummon = false;
        bool isCrit = UnityEngine.Random.Range(0, 100) < crit;
        bool isVictoryAttack = false;
        if (GM.relicManager.isNike && crit > 100)
            isVictoryAttack = UnityEngine.Random.Range(0, 100) < (crit - 100);

        if (gameObject.CompareTag("Summon") || gameObject.CompareTag("FlightSummon"))
            isSummon = true;
        else if (gameObject.CompareTag("Enemy"))
            isSummon = false;

        int _defense = isSummon ? stat.defense : defense;

        if (isVictoryAttack) damage *= 2;
        int realDamage = isCrit ? (int)(damage * (critDamage * 0.01f)) : damage;
        int noDefenseDamage = realDamage;
        bool isDefensed = false;

        realDamage = Mathf.RoundToInt(realDamage * resistance);
        realDamage -= _defense;
        // 데미지가 20% 미만만 적용된다면 방어된 텍스트 출력
        if (noDefenseDamage >= realDamage * 5) isDefensed = true;

        Color color;

        // 방어 후 최소 데미지는 1
        realDamage = realDamage < 1 ? 1 : realDamage;

        // 플레이어는 체력이 적을수록 받는 데미지 감소 (최대 50% 감소)
        if (isPlayer)
        {
            int expectHp = curHp - realDamage;
            if (expectHp < 0) expectHp = 0;

            float x = (float)expectHp / maxHp;
            float resist = -0.5f * (x - 1) * (x - 1) + 1;
            realDamage = Mathf.RoundToInt(realDamage * resist);
            if (realDamage < 1) realDamage = 1;

            // 실제 데미지가 플레이어의 체력 50%보다 강한 적에게 한방 컷 방지, 단 체력이 40% 이하면 발동하지 않고 사망
            if (realDamage > maxHp * 0.5f && realDamage >= curHp && ((float)curHp / maxHp) > 0.4f)
            {
                // 체력이 최소 10%가 남게
                realDamage = (int)Mathf.Round(curHp * 0.9f);
            }
        }

        curHp -= realDamage;

        if (GM.isDisplayDamage)
        {
            float pY;
            float pX;
            if (isNamed)
            {
                pY = transform.position.y + bodyCollider.radius * UnityEngine.Random.Range(0f, 1.8f);
                pX = transform.position.x + bodyCollider.radius * UnityEngine.Random.Range(-1.2f, 1.2f);
            }
            else if (isSummon)
            {
                pY = transform.position.y + bodyCollider.radius * 2 * UnityEngine.Random.Range(1.6f, 3.2f);
                pX = transform.position.x + bodyCollider.radius * 2 * UnityEngine.Random.Range(-0.8f, 0.8f);
            }
            else
            {
                pY = transform.position.y + bodyCollider.radius * 2 * UnityEngine.Random.Range(0f, 1f);
                pX = transform.position.x + bodyCollider.radius * 1 * UnityEngine.Random.Range(-1f, 1f);
            }

            Vector3 textPos = new Vector3(pX, pY, transform.position.z);
            var damageEffect = GM.pool.Get(PoolManager.PoolIndex.damageEffect, textPos);

            string effect;

            if (isSummon || isPlayer)
            {
                color = (realDamage <= 1 && _defense > 0) ? GM.defensedColor : GM.attackedColor;
                effect = $"-{realDamage}";
            }
            else
            {
                if (isVictoryAttack)
                {
                    color = GM.victoryAttackColor;
                    effect = $"{realDamage}!!!";
                }
                else if (isCrit)
                {
                    color = GM.criticalColor;
                    effect = $"{realDamage}!";
                }
                else if (isDefensed)
                {
                    color = GM.enemyDefensedColor;
                    effect = $"{realDamage}";
                }
                else
                {
                    color = GM.normalColor;
                    effect = $"{realDamage}";
                }
            }

            float size = GM.numberEffectSizing.GetDamageSize(realDamage);
            damageEffect.GetComponent<NumberEffect>().Initiate(effect, color, size);
        }

        // 일반몹
        if (!isSummon && !isNamed)
        {
            anim.SetTrigger("TakeHit");
            animShadow.SetTrigger("TakeHit");
            GM.audioManager.PlaySfx(AudioManager.Sfx.enemyHit);
        }

        if (curHp <= 0)
        {
            if (!isDied)
                Die();
            // 초과된 데미지 보정
            realDamage += curHp;
            curHp = 0;
        }

        // 실제로 깎은 데미지 리턴
        return realDamage;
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
        bodyCollider.enabled = false;
        for (float f = 1.0f; f > 0; f -= 0.01f)
        {
            Color fadeColor = childSR.color;
            fadeColor.a = f;
            childSR.color = fadeColor;
            yield return new WaitForSeconds(0.02f);
        }
        gameObject.SetActive(false);
    }

    protected void Knockback(Vector3 opponentPos, float power)
    {
        // 넉백 시간은 넉백 파워의 20% / 자신의 무게
        float knockbackTime = power * knockbackMult;
        // 넉백 시간은 최대 2초
        if (knockbackTime > 2) knockbackTime = 2;

        endStunTime = Time.time + knockbackTime;
        endImmuneTime = Time.time + knockbackTime * 0.5f;
        isStun = true;
        isImmune = true;

        // 방향과 힘을 구해서 넉백
        Vector3 forceDirection = (transform.position - opponentPos).normalized;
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

    // 보스는 한 프레임에 여러 코인 생성 허용
    const int bossFrameCoin = 3;
    /// <summary> type 0 = 일반몹, 1 = 유물능력, 2 = 네임드 </summary>
    public IEnumerator DropCoin(float goldTotal, int type, int coinValue = -1, bool bloody = false)
    {
        float power = 0, groundDistance = 0;
        int maxValue = 0;
        int coinGold;
        int frameCoin = 0;

        switch (type)
        {
            // 일반몹
            case 0:
                maxValue = coinValue == -1 ? 2 : coinValue;
                power = 0.3f;
                break;
            // 유물능력
            case 1:
                maxValue = coinValue == -1 ? 3 : coinValue;
                power = 0.8f;
                break;
            // 네임드
            case 2:
                maxValue = coinValue == -1 ? 5 : coinValue;
                power = Mathf.Sqrt(goldTotal / maxValue) * 0.18f;
                break;
        }

        while (goldTotal > 0)
        {
            Vector3 pos = transform.position;
            float bodyRadius = bodyCollider.radius;
            switch (type)
            {
                // 일반몹
                case 0:
                    pos.y += bodyRadius * 1;
                    groundDistance = bodyRadius * (2 + UnityEngine.Random.Range(-0.5f, 0.5f));
                    break;
                // 유물능력
                case 1:
                    pos.y += bodyRadius * 2;
                    groundDistance = bodyRadius * (3 + UnityEngine.Random.Range(-1f, 1f));
                    break;
                // 네임드
                case 2:
                    groundDistance = bodyRadius * (0.6f + UnityEngine.Random.Range(-2.2f, 2.2f));
                    break;
            }

            // 600개가 넘는 코인을 생성하려 한다면 코인 1개의 가치를 늘리자, 보스는 제외
            if (type != 2 && goldTotal / maxValue > 600) maxValue = Mathf.RoundToInt(maxValue * 1.5f);

            // 남은 골드가 코인 1개보다 많으면 코인 1개 생성
            if (goldTotal > maxValue)
            {
                goldTotal -= maxValue;
                coinGold = maxValue;
            }
            // 남은 골드가 코인 1개보다 적으면 작은 코인을 생성할지, 여분을 플레이어에 저장할지
            else
            {
                int coinInt = (int)goldTotal;
                // goldTotal이 1원을 넘는다
                if (coinInt > 0)
                {
                    coinGold = coinInt;
                    if (GM.player.AddGold(goldTotal - coinInt)) coinGold++;
                    goldTotal = 0;
                }
                // goldTotal이 소수점이다
                else
                {
                    if (GM.player.AddGold(goldTotal))
                    {
                        coinGold = 1;
                        goldTotal = 0;
                    }
                    else break;

                }
            }
            var poolIndex = bloody ? PoolManager.PoolIndex.bloodyCoin : PoolManager.PoolIndex.coin;
            var coin = GM.pool.Get(poolIndex, pos);
            Dictionaries.gameobjectDropsDict[coin].InitiateCoin(groundDistance, (int)coinGold, power * 1.8f, power * 3);


            if (type != 2)
                yield return new WaitForSeconds(Time.deltaTime);
            else if (frameCoin >= bossFrameCoin)
            {
                frameCoin = 0;
                yield return new WaitForSeconds(Time.deltaTime);
            }
            else frameCoin++;

        }
    }

    protected Queue<(float totalDamage, float endTime)> damageIntervals = new Queue<(float, float)>();
    protected float intervalDuration = 1f; // 1초마다 데미지 저장
    protected float currentIntervalDamage = 0f;
    protected float nextIntervalTime;
    protected const float dpsCalculateTime = 30;

    // 데미지를 입힐때마다 호출되어야함
    public void RecordDamage(float damageAmount)
    {
        if (Time.time >= nextIntervalTime)
        {
            damageIntervals.Enqueue((currentIntervalDamage, nextIntervalTime));
            currentIntervalDamage = 0f;
            nextIntervalTime += intervalDuration;

            // 30초가 넘는 데이터를 Dequeue
            while (damageIntervals.Count > 0 && damageIntervals.Peek().endTime < Time.time - dpsCalculateTime)
            {
                damageIntervals.Dequeue();
            }
        }

        currentIntervalDamage += damageAmount;
    }

    /// <summary> dps 시간 (ex:30초) 동안의 DPS를 반환하는 함수 </summary>
    public float CalculateDPS()
    {
        float totalDamage = currentIntervalDamage;
        float oldestIntervalEndTime = Time.time - dpsCalculateTime; // Adjust this to your dpsCalculateTime
        float firstIntervalStartTime = Time.time;

        // Sum damage and find the start time of the oldest interval within the last 30 seconds
        foreach (var interval in damageIntervals)
        {
            if (interval.endTime > oldestIntervalEndTime)
            {
                totalDamage += interval.totalDamage;
                firstIntervalStartTime = Mathf.Min(firstIntervalStartTime, interval.endTime - intervalDuration);
            }
        }

        float activeTime = Time.time - firstIntervalStartTime;
        activeTime = Mathf.Max(activeTime, 5f); // Ensure active time is at least 5 seconds
        activeTime = Mathf.Min(activeTime, dpsCalculateTime); // Ensure active time does not exceed 30 seconds

        return totalDamage / activeTime; // Divide by adjusted active time
    }
}
