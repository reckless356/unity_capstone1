using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Enemy : Entity
{
    /// <summary> 최대 몇 명의 소환수에게 타겟이 될 수 있는지 </summary>
    public int targetedMax = 1;

    public List<Summon> targetList = new List<Summon>();

    public int damage = 10;
    public float attackSpeed = 1f;
    public float power = 1f;
    public float moveSpeed = 1f;
    public int multi = 1;
    public float gold;

    protected Vector3 direction;
    Level level;
    LayerMask summonLayer;
    public Color relicColor;
    public Color originOriginColor;

    float speedMultiplier = 1;

    protected override void Awake()
    {
        base.Awake();
        this.bodyCollider = GetComponent<CircleCollider2D>();
        summonLayer = LayerMask.GetMask("Summon", "Player");
        isEnemy = true;
        originOriginColor = childSR.color;

        // 콜라이더 사전을 만든다 (Summon의 시야 감지에서 사용)
        Enemy enemyScript = this;
        Dictionaries.colliderEnemyDict[bodyCollider] = enemyScript;
    }

    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        base.Update();

        // 플레이어에 붙어서 멈춰있을때는 Collision을 감지 못하므로 여기서 공격 실행
        if (isPlayerTouching && !Util.Cooldown(attackSpeed / berserkSpeed, ref endAttackCooltime))
        {
            StartCoroutine(Attack(damage, power, multi, summonLayer));
        }
    }

    // Update is called once per frame
    protected override void FixedUpdate()
    {
        base.FixedUpdate();

#if UNITY_EDITOR
        // Z와 P를 동시에 누르면 적 사망
        if (Input.GetKey(KeyCode.Z) && Input.GetKeyDown(KeyCode.P))
        {
            Die();
        }
#endif
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        childSR.color = originColor;
        StartCoroutine(SetDirection());
    }

    public Data.EnemyStat enemyStat;
    public bool isGiant;
    const float giantAttackArea = 0.8f;
    bool haveRelic = false;
    // Stat 초기화
    public void InitiateStat(Data.EnemyIndex index, SpawnSeedManager.Special special, int _isGiant = 0)
    {
        if (!GM) GM = GameManager.instance;
        enemyStat = GM.data.enemyStats[(int)index];
        maxHp = enemyStat.hp;
        if (maxHp == 0) maxHp = enemyStat.originHp;
        defense = enemyStat.defense;
        damage = Mathf.RoundToInt(enemyStat.damage);

        if (enemyStat.attackSpeed == 0) enemyStat.attackSpeed = enemyStat.attackSpeedO;
        attackSpeed = enemyStat.attackSpeed;

        power = enemyStat.power;
        moveSpeed = enemyStat.moveSpeed;
        multi = enemyStat.multi;
        rb.mass = enemyStat.weight * enemyStat.weightM;
        knockbackMult = 0.3f / enemyStat.weight;
        gold = enemyStat.gold;
        Vector3 scale = Vector3.one * enemyStat.scale;

        boostDuration = GM.timeDataManager.boostOrigin;
        isLeft = false;
        isPlayerTouching = false;
        haveRelic = false;

        transform.localScale = scale;
        originColor = originOriginColor;

        if (!isNamed)
        {
            switch (special)
            {
                case SpawnSeedManager.Special.normal:
                    break;
                case SpawnSeedManager.Special.armor:
                    defense *= 4;
                    defense += 2;
                    rb.mass *= 2;
                    resistance = 0.7f;
                    maxHp = Mathf.RoundToInt(maxHp * 1.1f);
                    break;
                case SpawnSeedManager.Special.boots:
                    moveSpeed *= 2.2f;
                    boostDuration = GM.timeDataManager.boostOrigin * 0.5f;
                    maxHp = Mathf.RoundToInt(maxHp * 1.1f);
                    break;
                case SpawnSeedManager.Special.anger:
                    damage = (int)(damage * 2f);
                    power *= 3f;
                    maxHp = Mathf.RoundToInt(maxHp * 1.1f);
                    break;
                case SpawnSeedManager.Special.relic:
                    maxHp = maxHp * 2 + 20;
                    transform.localScale = scale * 2f;
                    moveSpeed *= 0.7f;
                    float goldM = GM.timerManager.minute + 1;

                    maxHp = (int)(maxHp * Mathf.Sqrt(goldM * 0.05f) * 4f);
                    rb.mass = rb.mass * Mathf.Sqrt(goldM * 0.05f) * 8f;

                    gold *= goldM;
                    haveRelic = true;
                    originColor = relicColor;
                    break;
            }
            childSR.SetPropertyBlock(textureOutline.SetMyMPB(index, (int)special));
        }
        childSR.color = originColor;

        if (_isGiant > 0)
        {
            isGiant = true;
            attackAreaM = giantAttackArea; // 거인은 사거리 감소
            attackSpeed = enemyStat.attackSpeedO; // 거인은 원래의 공격속도로

            int n = _isGiant;
            float sqrt = Mathf.Sqrt(_isGiant);
            maxHp *= n;
            defense += 2;
            gold *= n;
            damage *= 2;
            power *= sqrt;
            rb.mass *= n;
            transform.localScale = scale * sqrt;
        }
        else
        {
            isGiant = false;
            attackAreaM = 1;
        }

        curHp = maxHp;
        StartCoroutine(InitBoost());
        if (!isNamed) StartCoroutine(StartBerserkTimer());
    }

    protected const int berserkTime = 50;
    protected int startBerserkTime;
    public virtual IEnumerator StartBerserkTimer()
    {
        int sec = 0;
        TimeDataManager TM = GM.timeDataManager;
        //startBerserkTime = GM.timerManager.curTime;
        float myBerserk;
        if (!isNamed) myBerserk = TM.enemyBerserk;
        else yield break;

        while (!isDied)
        {
            // 거인은 광폭화 필요시간 3배
            if (isGiant)
                berserkSpeed = Mathf.Pow(myBerserk, Mathf.Pow(sec / 3, 2) / berserkTime);
            else
                berserkSpeed = Mathf.Pow(myBerserk, Mathf.Pow(sec, 2) / berserkTime);

            yield return Util.wait1sec;

            // 네임드 전투, 혹은 끝난 후 복귀 부스터중에는 광폭 일시정지
            if (GM.playerSummon.combatBoss == null && !isAwayBoost)
                sec++;
        }

        // 사망시 초기화
        berserkSpeed = 1;
    }

    protected override void Move()
    {
        if (isAttacking) rb.velocity = Vector2.zero;

        // 플레이어가 보스와 전투 중일때는 추격 중단
        else if (GM.playerSummon.combatBoss)
        {
            // 보스 전투중에는 카메라 밖으로 나가자
            if (isCamAwayMove)
            {
                if (!isMoving)
                    SetIsMoving(true);
                Util.MoveToDirection(rb, direction, moveSpeed * speedMultiplier * berserkSpeed);
            }

            else
            {
                if (isMoving)
                    SetIsMoving(false);
                rb.velocity = Vector2.zero;
            }
        }
        else
        {
            if (!isMoving)
                SetIsMoving(true);
            Util.MoveToDirection(rb, direction, moveSpeed * speedMultiplier * berserkSpeed);
        }
    }

    bool isCamAwayMove = false;
    bool isAwayChecked = false;
    protected virtual IEnumerator SetDirection()
    {
        if (!GM) GM = GameManager.instance;

        while (!isDied)
        {
            if (GM.playerSummon.combatBoss)
            {
                // 나가야 하는지 검사는 한번만
                if (!isAwayChecked)
                {
                    float playerSqrD = (transform.position - GM.playerPosPredict).sqrMagnitude;
                    float camAway = GM.enemySpawner.spawnRadius * GM.camMultiplier;
                    if (playerSqrD < camAway * camAway)
                    {
                        direction = -(GM.playerPosPredict - transform.position).normalized;
                        isCamAwayMove = true;
                    }
                    else
                    {
                        isCamAwayMove = false;
                        isAwayChecked = true;
                    }
                }
            }
            else
            {
                direction = (GM.playerPosPredict - transform.position).normalized;

                // 네임드 전투가 끝나면 부스트
                if (isAwayChecked)
                {
                    isAwayChecked = false;
                    StartCoroutine(AwayBoost());
                }
            }
            yield return Util.wait05Sec;
        }
    }

    float awayBoostDuration = 5f;
    bool isAwayBoost = false;
    IEnumerator AwayBoost()
    {
        isAwayBoost = true;
        float randomBoost = Random.Range(1, 2f);
        moveSpeed *= randomBoost;

        yield return new WaitForSeconds(awayBoostDuration);

        moveSpeed /= randomBoost;
        isAwayBoost = false;
    }

    float boostDuration = 3f;
    IEnumerator InitBoost()
    {
        speedMultiplier = boostDuration + 1;
        for (float sec = 0; sec <= boostDuration; sec += 0.1f)
        {
            speedMultiplier = boostDuration - sec + 1;
            yield return new WaitForSeconds(0.1f);
        }
    }

    public bool isPlayerTouching = false;

    // 플레이어나 소환수가 호출하게
    public void StartAttack()
    {
        // 공격 쿨타임이 끝났다면
        if (!Util.Cooldown(attackSpeed / berserkSpeed, ref endAttackCooltime))
        {
            int berserkDamage = damage;
            if (!isNamed) berserkDamage = Mathf.RoundToInt(damage * berserkSpeed);
            StartCoroutine(Attack(berserkDamage, power, multi, summonLayer));
        }
    }

    // 피격 (외부에서 호출)
    public override void Attacked(Entity opponent, int _damage, float _power, int crit = 0, int critDamage = 200)
    {
        if (!isNamed) bodyCollider.isTrigger = true;
        Knockback(GM.playerPos, _power);

        // 사망하면 위의 코드가 실행되지 않으므로 순서 중요
        base.Attacked(opponent, _damage, _power, crit, critDamage);
    }

    protected override void EndImmuneTime()
    {
        isImmune = false;
        bodyCollider.isTrigger = false;
    }

    /// <returns> 타겟으로 지정할 수 있는지 </returns>
    public bool CanTargeted(Summon summon)
    {
        if (targetList.Count < targetedMax) return true;
        else return false;
    }

    public List<Summon> GetTargetList(Summon summon)
    {
        return targetList;
    }

    public int GetTargetNum()
    {
        return targetList.Count;
    }

    public void Targeted(Summon summon)
    {
        targetList.Add(summon);
    }

    public void Untargeted(Summon summon)
    {
        targetList.Remove(summon);
    }

    protected override void Die()
    {
        base.Die();

        // 일반적 보상 드랍
        if (!isNamed)
        {
            GM.endingControl.enemyNum++;
            // Stolen Treasure
            if (GM.relicManager.isStolen && !GM.relicManager.isZeus)
            {
                GM.relicManager.stolenGold += gold;
                GM.relicManager.ownedEffect[(int)Data.RelicIndex.StolenTreasure].FirstOrDefault().RefreshEffectGold((int)GM.relicManager.stolenGold);
            }
            // 일반 적
            else
            {
                if (GM.relicManager.isBloodyCoin) StartCoroutine(DropCoin(gold, 0, 4, true));
                else StartCoroutine(DropCoin(gold, 0));
            }
            if (haveRelic)
            {
                StartCoroutine(DropRelic());
            }
        }
    }

    IEnumerator DropRelic()
    {
        yield return new WaitForSeconds(1.5f);
        GM.lvEvent.ActiveLevelUpUI(-1);
        GM.lvEvent.timeFlag++;
    }


}
