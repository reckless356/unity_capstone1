using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Diagnostics;
using UnityEngine.UI;

public class Boss : Enemy
{
    public Vector3 bossOriginPos;
    public BossCircle bossCircle;
    public float bossRadius = 15f;
    [SerializeField]
    bool isMultiAttackAnim = false;
    [SerializeField]
    public bool isElite;
    [SerializeField]
    Slider hpSlider;

    [SerializeField]
    Indicator indicator;

    [SerializeField]
    float[] attackAnimTimeArray = new float[4];
    [SerializeField]
    float[] attackEndTimeArray = new float[4];
    [SerializeField]
    float[] attackAreaMArray = new float[4];

    protected override void Awake()
    {
        base.Awake();
        isNamed = true;
    }

    protected override void Start()
    {
        base.Start();
        bodyCollider.enabled = false;
        isTargetable = false;
    }

    float endHealTime = 0;
    float healDelay = 0.5f;
    protected override void Update()
    {
        base.Update();

        // 전투 중이 아니고 피가 적으면
        if (GM.playerSummon.combatBoss != this && curHp < maxHp && !isDied)
        {
            if (!Util.Cooldown(healDelay, ref endHealTime))
            {
                Heal(maxHp / 10);
                if (isElite) RefreshHpSlider();
            }
        }

        // 플레이어를 공격하지 못하면 화가 난다
        if (GM.playerSummon.combatBoss == this && angerTime < angerTimeMax) angerTime += Time.deltaTime;
    }

    public override IEnumerator StartBerserkTimer()
    {
        int sec = 0;
        TimeDataManager TM = GM.timeDataManager;
        startBerserkTime = GM.timerManager.curTime;
        float myBerserk = isElite ? TM.eliteBerserk : TM.bossBerserk;

        if (GM.audioManager.isPlaying != (int)AudioManager.BGM.eliteBGM)
        {
            GM.audioManager.PlayBgm(AudioManager.BGM.eliteBGM);
        }

        while (GM.playerSummon.combatBoss == this)
        {
            berserkSpeed = Mathf.Pow(myBerserk, Mathf.Pow(sec, 2) / berserkTime);

            yield return Util.wait1sec;
            sec++;
        }

        // 전투가 취소되면 초기화
        berserkSpeed = 1;
        if (GM.audioManager.isPlaying != (int)AudioManager.BGM.ingameBGM)
        {
            GM.audioManager.PlayBgm(AudioManager.BGM.ingameBGM);
        }
    }

    public float combatStartedTime = 0;
    public bool IsCombatWithMe()
    {
        return GM.playerSummon.combatBoss == this;
    }

    float comebackM = 2;
    public float angerTime = 0;
    const float angerTimeMax = 10;
    const float angerMult = 0.05f;

    protected override void Move()
    {
        if (isAttacking) rb.velocity = Vector2.zero;
        else if (!IsCombatWithMe() && (bossOriginPos - transform.position).sqrMagnitude < 1f)
        {
            if (isMoving)
                SetIsMoving(false);
            rb.velocity = Vector2.zero;
        }
        else
        {
            if (!isMoving)
                SetIsMoving(true);

            if (IsCombatWithMe())
                if (isPlayerTouching)
                    rb.velocity = Vector2.zero;
                else
                    Util.MoveToDirection(rb, direction, moveSpeed * (1 + angerTime * angerMult) * berserkSpeed);

            else
                Util.MoveToDirection(rb, direction, moveSpeed * comebackM);
        }
    }

    protected override IEnumerator SetDirection()
    {
        if (!GM) GM = GameManager.instance;

        while (!isDied)
        {
            // 보스 범위 안에선 플레이어 추격, 밖에선 제자리로
            direction = IsCombatWithMe() ? (GM.playerPos - transform.position).normalized
                : (bossOriginPos - transform.position).normalized;
            yield return Util.wait01Sec;
        }
    }


    int attackIndex = 0;
    protected override IEnumerator Attack(int _damage, float _power, int multi, LayerMask opponentLayer, int crit = 0, int critDamage = 200)
    {
        // 다양한 공격인지
        if (isMultiAttackAnim)
        {
            attackIndex = (attackIndex + 1) % 4;
            anim.SetInteger("AttackIndex", attackIndex);
            attackAnimTime[0] = attackAnimTimeArray[attackIndex];
            attackEndTime = attackEndTimeArray[attackIndex];
            attackAreaM = attackAreaMArray[attackIndex];
        }
        return base.Attack(_damage, _power, multi, opponentLayer, crit, critDamage);
    }

    protected void RefreshHpSlider()
    {
        if (curHp <= 0) hpSlider.value = 0;
        else hpSlider.value = curHp / (float)maxHp;
    }

    public override void Attacked(Entity opponent, int _damage, float _power, int crit = 0, int critDamage = 200)
    {
        if (isNamed && !isElite) GM.timerManager.RefreshBossHp(curHp, maxHp);
        if (isElite) RefreshHpSlider();

        // 사망하면 위의 코드가 실행되지 않으므로 순서 중요
        base.Attacked(opponent, _damage, _power, crit, critDamage);
    }

    protected override void Die()
    {
        int killedTime = GM.timerManager.curTime;
        int combatTime = killedTime - startBerserkTime;

        int namedIndex;
        if (isElite) namedIndex = enemyStat.index - 9; // 9~19는 엘리트
        else namedIndex = 11 + GM.endingControl.bossNum;

        int playerHpRatio = (int)(GM.player.curHp / (float)GM.player.maxHp * 100);
        if (playerHpRatio > 99) playerHpRatio = 99;

        GM.googleSheetPlayLog.namedLog[namedIndex] = killedTime * 10000 + combatTime * 100 + playerHpRatio;

        bossCircle.StartCoroutine(bossCircle.Appear(false));
        if (isElite) hpSlider.gameObject.SetActive(false);
        base.Die();

        int randomRelic;
        float dropGold = gold * GM.relicManager.bountyHunterM;

        if (isElite)
        {
            StartCoroutine(DropCoin(dropGold, 2));

            Data.RelicGrade relicGrade = Data.RelicGrade.common;
            if (enemyStat.index >= 9 && enemyStat.index <= 13) relicGrade = Data.RelicGrade.common; // 1,2,3,4,5엘
            else if (enemyStat.index >= 14 && enemyStat.index <= 17) relicGrade = Data.RelicGrade.uncommon; // 6,7,8,9엘
            else if (enemyStat.index >= 18) relicGrade = Data.RelicGrade.rare; // 10, 11엘


            GM.endingControl.eliteNum++;

            randomRelic = GM.relicDropsSpawner.GetRandomRelic(relicGrade, 1, 2).FirstOrDefault();
            GM.relicDropsSpawner.SpawnRelic((Data.RelicIndex)randomRelic, transform.position);

            if (enemyStat.index == 11) GM.relicDropsSpawner.SpawnRelic(Data.RelicIndex.SmallRelicFragments, transform.position); // 3엘 헌터
            if (enemyStat.index == 13) GM.relicDropsSpawner.SpawnRelic(Data.RelicIndex.GreenRelicFragments, transform.position); // 5엘 사무라이
            if (enemyStat.index == 15) GM.relicDropsSpawner.SpawnRelic(Data.RelicIndex.BlueRelicsFragments, transform.position); // 7엘 오피서
            if (enemyStat.index == 17) GM.relicDropsSpawner.SpawnRelic(Data.RelicIndex.SmallRelicFragments, transform.position); // 9엘 고대병기
            if (enemyStat.index == 18) GM.relicDropsSpawner.SpawnRelic(Data.RelicIndex.GreenRelicFragments, transform.position); // 10엘 1보스
            if (enemyStat.index == 19) GM.relicDropsSpawner.SpawnRelic(Data.RelicIndex.SmallRelicFragments, transform.position); // 11엘 2보스
            if (enemyStat.index == 19) GM.relicDropsSpawner.SpawnRelic(Data.RelicIndex.GreenRelicFragments, transform.position); // 11엘 2보스
            if (enemyStat.index == 19) GM.relicDropsSpawner.SpawnRelic(Data.RelicIndex.BlueRelicsFragments, transform.position); // 11엘 2보스


            if (enemyStat.index == 12)
            {
                randomRelic = GM.relicDropsSpawner.GetRandomRelic(Data.RelicGrade.uncommon, 1, 2).FirstOrDefault();
                GM.relicDropsSpawner.SpawnRelic((Data.RelicIndex)randomRelic, transform.position);
            } // 4엘 골렘
            if (enemyStat.index == 14)
            {
                randomRelic = GM.relicDropsSpawner.GetRandomRelic(Data.RelicGrade.common, 1, 2).FirstOrDefault();
                GM.relicDropsSpawner.SpawnRelic((Data.RelicIndex)randomRelic, transform.position);
            } // 6엘 아라크네
            if (enemyStat.index == 16)
            {
                randomRelic = GM.relicDropsSpawner.GetRandomRelic(Data.RelicGrade.common, 1, 2).FirstOrDefault();
                GM.relicDropsSpawner.SpawnRelic((Data.RelicIndex)randomRelic, transform.position);
            } // 8엘 트롤
            if (enemyStat.index == 18)
            {
                randomRelic = GM.relicDropsSpawner.GetRandomRelic(Data.RelicGrade.common, 1, 2).FirstOrDefault();
                GM.relicDropsSpawner.SpawnRelic((Data.RelicIndex)randomRelic, transform.position);
            } // 10엘 1보스
            if (enemyStat.index == 19)
            {
                randomRelic = GM.relicDropsSpawner.GetRandomRelic(Data.RelicGrade.uncommon, 1, 2).FirstOrDefault();
                GM.relicDropsSpawner.SpawnRelic((Data.RelicIndex)randomRelic, transform.position);
            } // 11엘 2보스

            print(GM.data.relicDatas[(int)Data.RelicIndex.StolenTreasure].infoI);
            print(namedIndex + 1);
            // 빼앗긴보물 엘리트 처치시
            if (GM.relicManager.isStolen && GM.data.relicDatas[(int)Data.RelicIndex.StolenTreasure].infoI == namedIndex + 1)
            {
                GM.relicManager.isStolen = false;
                StartCoroutine(DropCoin(GM.relicManager.stolenGold * 2, 2));
                GM.relicEffectManager.RemoveRelicEffect(GM.relicManager.ownedEffect[(int)Data.RelicIndex.StolenTreasure].FirstOrDefault());

                StartCoroutine(StolenRelic(Data.RelicGrade.rare, true));
            }


            // Indicator 파괴해주기
            Destroy(indicator.indicator.gameObject);
            GM.bossSpawner.EliteKilled();

        }
        else
        {
            bool isSelect;
            // 2번째 보스는 선택 레어
            if (enemyStat.index == 7)
            {
                isSelect = true;
                StartCoroutine(RelicDelay());
            }
            else
            {
                isSelect = false;
                randomRelic = GM.relicDropsSpawner.GetRandomRelic(Data.RelicGrade.rare, 1, 2).FirstOrDefault();
                GM.relicDropsSpawner.SpawnRelic((Data.RelicIndex)randomRelic, transform.position);
            }

            // 골드 보상 드랍
            StartCoroutine(DropCoin(dropGold, 2));
            if (GM.relicManager.isStolen)
            {
                GM.relicManager.isStolen = false;
                StartCoroutine(DropCoin(GM.relicManager.stolenGold * 2, 2));
                GM.relicEffectManager.RemoveRelicEffect(GM.relicManager.ownedEffect[(int)Data.RelicIndex.StolenTreasure].FirstOrDefault());

                StartCoroutine(StolenRelic(Data.RelicGrade.rare, true));
            }

            GM.bossSpawner.BossKilled();
            GM.playerSummon.combatBoss = null;

            GM.endingControl.bossNum++;
            if (GM.endingControl.bossNum == 3)
            {
                GM.endingControl.isWin = true;
                GM.endingControl.StartCoroutine(EndingDelay(5));
            }
        }
    }

    const float relicDelay = 1;
    IEnumerator RelicDelay()
    {
        yield return new WaitForSeconds(relicDelay);
        GM.lvEvent.ActiveLevelUpUI(5);
    }

    const float stolenDelay = 1;
    public IEnumerator StolenRelic(Data.RelicGrade grade, bool isSelect)
    {
        if (isSelect)
        {
            yield return new WaitForSeconds(stolenDelay);
            // 레어 유물 선택창 띄우기
            StartCoroutine(RelicDelay());
        }
        else
        {
            var randomRelic = GM.relicDropsSpawner.GetRandomRelic(grade, 1, 2).FirstOrDefault();
            GM.relicDropsSpawner.SpawnRelic((Data.RelicIndex)randomRelic, transform.position);
        }
    }

    IEnumerator EndingDelay(int sec)
    {
        yield return new WaitForSeconds(sec);
        GM.endingControl.PrintEnding();
    }
}
