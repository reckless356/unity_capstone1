using System;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Linq.Expressions;
using UnityEngine;

public class Data : MonoBehaviour
{
    public enum SummonIndex
    {
        goblin, skeleton, slime, crab, mushroom, bat,
        ghostWolf, groundFrog, golem, fireWorm, huntress, demon,
        arachne, darkKnight, minotaur, fireDemon, demonMage, babyDragon,
        rhinoTroll, mage, ancientWeapon
    }

    public enum EnemyIndex
    {
        adventurer, hunter, knight, officer, samurai, soldier,
        swordWarrior, lampSkeleton, lightningGod,
        eliteKnight, eliteSkeleton, eliteHunter, eliteGolem, eliteSamurai, eliteArachne, eliteOfficer, eliteMhinoTroll, eliteAcientWeapon,
        eliteSwordWarrior, eliteLampSkeleton
    }

    public enum RelicIndex
    {
        none0,
        none1,
        none2,

        WindBoots,
        WindGloves,
        ProtectionOfWind,
        HeartJelly,
        HeartDiamond,
        BraceletOfLife,
        ProtectionOfLife,
        Voracity,
        Trot,
        HealthyBody,
        DemterGoddessOfEarth,

        WoodenSword,
        LongSword,
        Excalibur,
        Needle,
        Spear,
        SpearOfLonginus,
        WoodenShield,
        SteelShield,
        Aegis,
        AresGodOfWar,

        RubberHammer,
        RubberArrow,
        ElasticEquipment,
        LaserPointer,
        SniperScope,
        Sniper,
        Vanguard,
        Latecomers,
        Scout,
        PerfectTeamWork,
        NikeGoddessOfVictory,

        GoldenCollector,
        GoldenSword,
        GoldenArmor,
        GoldenPalace,
        SmallGiant,
        SmallArmor,
        SmallFood,
        DwarfCountry,
        TeamUniform,
        LargeFamily,
        TribalSociety,
        KratosGodOfPower,

        SummoningRitual,
        Guv,
        LegendarySummon,
        Subsidy,
        Breakthrough,
        EfficientLearning,
        InfinitePotential,
        StolenTreasure,
        GoldenGoblin,
        BountyHunter,
        RichTreasureHunter,
        ZeusTheKingOfTheGods,

        HalfFreeCoupon,
        FreeChances,
        Resection,
        LargeShoppingMall,
        SummonDiscount,
        RelicDiscount,
        NewProduct,
        SpecialDiscountEvent,
        Thrifty,
        LoanShark,
        SavingsBank,
        InvestmentGenius,
        HermesGodOfCommerce,

        Larger,
        More,
        Stronger,
        EndlessTrials,
        VampiresTeeth,
        BloodRage,
        EndlessAnger,
        Legacy,
        RevengeOfTheSameRace,
        EndlessRevenge,
        NemesisGodOfRevenge,

        Hut,
        House,
        HighRiseBuilding,
        Payback,
        Rebirth,
        InfinitePower,
        EmptyRoom,
        AbandonedHouse,
        ForgottenRuin,
        AbandonedPlanet,
        ChaosGodOfVoid,

        SilverMine,
        GoldenMine,
        ExcavatingFragments,
        BrokenFragments,
        RelicShop,
        RelicExpert,

        PiggyBank,
        ThinkAboutItLater,
        Restart,

        SmallRelicFragments,
        GreenRelicFragments,
        BlueRelicsFragments,
        GreenAlchemy,
        BlueAlchemy,
        StrangeSeeds,
        StrangeSaplings,
        UnripenedFruit,
        WellRipenedFruit,
        CompletedRelic,

        DemtersGrowth,
        DemtersWind,
        DemtersFlow,
        AressLoot,
        AressSword,
        AressNegotiation,
        NikesReward,
        NikesTraning,
        NikesCelebration,
        KratossUnderdog,
        KratossMediator,
        KratossMaster,
        ZeussMajesty,
        ZeussPower,
        ZeussPeek,
        HermessMercenaries,
        HermessArmor,
        HermessWeapons,
        HermessTactics,
        NemesissSacrifice,
        NemesissBerserk,
        NemesissRage,
        ChaossSpace,
        ChaossIllusion,
        ChaossEternity

    }

    public enum RelicGrade
    {
        common, uncommon, rare, epic, legendary
    }

    /// <summary> 소한수 종류의 총 개수 </summary>
    public const int summonIndexCount = 21;
    /// <summary> 적 종류의 총 개수 </summary>
    public const int enemyIndexCount = 20;

    public const int normalEnemyCount = 6;
    public const int bossIndexCount = 3;
    public const int eliteIndexCount = 11;
    public const int maxAscension = 10;
    // Actual playable range comes from the successfully loaded local table.
    public int LoadedAscensionMax { get; internal set; }

    // 마지막 인덱스 + 1
    /// <summary> 113 ~ 137은 신의 축복 </summary>
    public const int relicIndexCount = 138;
    /// <summary> 축복을 제외한 인덱스의 끝 </summary>
    //public const int dropRelicIndex = 113;

    public GameObject[] summonPrefabs = new GameObject[summonIndexCount];

    public enum SummonType { melee, ranger, flight }

    /// <summary>
    /// 외부에서 이 소환수 배열을 통해 소환수 정보를 얻는다
    /// </summary>
    public SummonData[] summonDatas = new SummonData[summonIndexCount];
    public EnemyStat[] enemyStats = new EnemyStat[enemyIndexCount];
    public LevelData[] levelDatas = new LevelData[21];
    public RelicData[] relicDatas;
    public AcsensionData[] acsensionDatas = new AcsensionData[maxAscension + 1];

    private void Awake()
    {
        for (int i = 0; i < summonIndexCount; i++)
        {
            summonDatas[i] = new SummonData(i, summonPrefabs[i]);
        }

        for (int i = 0; i < enemyIndexCount; i++)
        {
            enemyStats[i] = new EnemyStat();
        }

        relicDatas = new RelicData[relicIndexCount];
        for (int i = 0; i < relicIndexCount; i++)
        {
            relicDatas[i] = new RelicData();
        }
    }

    [System.Serializable]
    /// <summary>
    /// 소환수의 모든 능력치 정보를 담은 데이터
    /// </summary>
    public class SummonStat
    {
        public SummonIndex index;
        public int cost; // 1, 2, 3, 4코스트
        public SummonType type;
        public int price; // 10, 30, 100, 300골드
        public int star;
        public string name;
        public string info;
        public string starBonus;
        public string starBonus2;
        public List<float> param;

        // 스탯 보너스 적용 가능한 목록
        public int multi;
        public float moveSpeed;
        public float sight;
        public float weight;
        public int hp;
        public float regen;
        public int defense;
        public int damage;
        public float attackSpeed;
        public float power;
        public int crit;
        public int critDamage;
        public int lifesteal;
        public float range;

        public int projectileNum;
        public float projectileSpeed;
        public float projectileExplosion;

        public StatBonus statBonus = new StatBonus();
        public StatOrigin statOrigin = new StatOrigin();

        float damagef, _damageM, _modifierM, _attackSpeedM;
        public void ReFreshStat()
        {
            multi = statOrigin.multi;
            moveSpeed = statOrigin.moveSpeed * statBonus.moveSpeedM;
            sight = statOrigin.sight * statBonus.sightM;
            range = statOrigin.range * statBonus.rangeM;
            weight = statOrigin.weight * statBonus.weightM;
            hp = Mathf.RoundToInt((statOrigin.hp + statBonus.hpA) * statBonus.hpM * statBonus.hpBuff1 * statBonus.hpBuff2);
            regen = statOrigin.regen * statBonus.regenM;
            defense = Mathf.RoundToInt((statOrigin.defense + statBonus.defenseA) * statBonus.defenseM);
            _damageM = (statBonus.damageM - 1) * statBonus.damageMM + 1;
            _modifierM = (statBonus.modifierS + statBonus.modifierA - 1) * statBonus.modifierMM + 1;
            damagef = (statOrigin.damage * _damageM + statBonus.damageA)
            * _modifierM * statBonus.atkM[0] * statBonus.atkM[1] * statBonus.atkM[2] * statBonus.atkM[3] * statBonus.atkM[4] * statBonus.atkM[5];
            damage = Mathf.RoundToInt(damagef);
            _attackSpeedM = (statBonus.attackSpeedM - 1) * statBonus.attackSpeedMM + 1;
            attackSpeed = statOrigin.attackSpeed / _attackSpeedM / statBonus.attackSpeedBuff;
            power = statOrigin.power * statBonus.powerM;
            crit = statOrigin.crit + Mathf.RoundToInt(statBonus.critA * statBonus.critAM) + statBonus.critBuffA;
            critDamage = 200 + Mathf.RoundToInt(statBonus.critDamageA * statBonus.critDamageAM);
            lifesteal = statOrigin.lifesteal + statBonus.lifestealA;
            range = statOrigin.range * statBonus.rangeM;

            ListControl lc = GameManager.instance.listControl;
            // 추가 정보 창이 열려있을때, 현재 열려있는 소환수가 나라면 실시간 갱신 (3성 기준)
            if (star == 2 && lc.index == (int)index && lc.moreInfo.activeSelf)
                RefreshMoreStat();
        }

        public void RefreshMoreStat()
        {
            ListControl lc = GameManager.instance.listControl;
            int crit100 = crit > 100 ? 100 : crit;
            if (crit100 < 0) crit100 = 0;

            // 승리의 타격 발동 확률
            int crit200 = GameManager.instance.relicManager.isNike ? crit - 100 : 0;
            if (crit200 > 100) crit200 = 100;
            else if (crit200 < 0) crit200 = 0;

            float origin = statOrigin.damage / statOrigin.attackSpeed * (statOrigin.crit * 0.02f + (1 - statOrigin.crit * 0.01f));
            float total = damagef / attackSpeed * (crit100 * critDamage * 0.0001f + (1 - crit100 * 0.01f));
            total *= crit200 * 0.02f + (1 - crit200 * 0.01f);

            lc.RefreshMoreInfo(_damageM, _attackSpeedM * statBonus.attackSpeedBuff,
            Mathf.RoundToInt(statBonus.critA * statBonus.critAM) + statBonus.critBuffA, Mathf.RoundToInt(statBonus.critDamageA * statBonus.critDamageAM),
            _modifierM, statBonus.atkM[0] * statBonus.atkM[1] * statBonus.atkM[2] * statBonus.atkM[3] * statBonus.atkM[4] * statBonus.atkM[5], total / origin);
        }
    }

    [Serializable]
    // M은 multipiler, A는 adder, MM은 증가 효과 배율
    public class StatBonus
    {
        public float moveSpeedM = 1;
        public float sightM = 1;
        public float rangeM = 1;
        public float weightM = 1;
        public int hpA = 0;
        public float hpM = 1;
        public float regenM = 1;
        public float defenseM = 1;
        public int defenseA = 0;

        public float damageM = 1;
        public int damageA = 0;
        public float damageMM = 1;

        public float attackSpeedM = 1;
        public float attackSpeedMM = 1;

        public float powerM = 1;
        public int critA = 0;
        public float critAM = 1;

        public int critDamageA = 0;
        public float critDamageAM = 1;

        public int lifestealA = 0;
        public float modifierS = 1; // 추가피해, 빈방시리즈에 의해 값이 설정됨
        public float modifierA = 0; // 추가피해보너스, S와 더해져서 계산됨
        public float modifierMM = 1;

        public float attackAreaM = 1; // 공격범위
        public int projectileA = 0; // 추가투사체

        /// <summary> 가하는 피해량 배율 (크라토스 1,2,3,4코) (제우스 신) (제우스 정점) (아라크네 효과) (황금수집가) (바늘시리즈) </summary>
        public float[] atkM = { 1, 1, 1, 1, 1, 1 };

        public float attackSpeedBuff = 1; // 최종 공격속도 배율
        public float hpBuff1 = 1; // 최종 체력 배율, Setter로 조절
        public float hpBuff2 = 1; // 최종 체력 배율, M으로 조절
        public int critBuffA = 0; // 최종 치명타 추가량
    }

    // 본래의 스탯 값
    public struct StatOrigin
    {
        public int multi;
        public float moveSpeed;
        public float sight;
        public float weight;
        public int hp;
        public float regen;
        public int defense;
        public int damage;
        public float attackSpeed;
        public float power;
        public int crit;
        public int lifesteal;
        public float range;
    }

    [System.Serializable]
    public class EnemyStat
    {
        /// <summary> 0 ~ 5는 일반, 6 ~ 8는 보스, 9 ~ 19는 엘리트 </summary>
        public int index;

        public int hp; // 시간에 따라 달라지는 체력
        public int originHp; // 0분 시점의 체력
        public int defense;

        public float damageM;
        public float hpM;
        public float defenseM; // 일반 적의 방어 배율
        public float moveSpeedOrigin; // 일반 적의 이속
        public float weightM = 1;
        public float scale = 1;

        public float damage;
        public float attackSpeedO; // 0분 시점 공격속도
        public float attackSpeed = 0; // 실제 적용 공격속도 (일반 적 전용)
        public float power;
        public int multi;

        public float moveSpeed;
        public float weight;
        public float gold; // 처치 보상
        public List<string> reward; // 처치 보상 유물 알파벳 (c,u,r, s,g,b)
    }

    [System.Serializable]
    /// <summary>
    /// 1/2/3성의 정보, Prefab을 담은 소환수 데이터
    /// </summary>
    public struct SummonData
    {
        public SummonIndex index;
        public GameObject prefab;
        public SummonStat[] star;

        public SummonData(int _index, GameObject _prefab)
        {
            index = (SummonIndex)_index;
            star = new SummonStat[3];
            for (int i = 0; i < 3; i++)
            {
                star[i] = new SummonStat();
                star[i].index = index;
            }
            prefab = _prefab;
        }
    }
    [System.Serializable]
    public class LevelData
    {
        public int maxSummon; // 최대소환수
        public int levelUpCost; // 레벨업 비용
        public int rerollCost; //리롤 비용

        // Origin 값
        public int maxSummonO;
        public int levelUpCostO;
        public int rerollCostO;

        public int pCost10; // 1코 확률
        public int pCost30; // 2코 확률
        public int pCost100; // 3코 확률
        public int pCost300; // 4코 확률
        public int pRelic; // 유물 확률
        public int sumOfPercent; //확률 합계

        public void RefreshBonus()
        {
            GameManager GM = GameManager.instance;

            maxSummon = maxSummonO + GM.data.levelDataBonus.maxSummonA;
            if (GM.relicManager.isEmptyRelic) GM.relicManager.UpdateEmptyPopulation();

            levelUpCost = Mathf.RoundToInt(levelUpCostO * GM.data.levelDataBonus.levelUpCostM * GM.data.levelDataBonus.restartCostM);
            rerollCost = Mathf.RoundToInt(rerollCostO * GM.data.levelDataBonus.rerollCostM);
        }
    }

    public LevelDataBonus levelDataBonus = new LevelDataBonus();
    public class LevelDataBonus
    {
        // Bouns 값
        public int maxSummonA = 0;
        public float levelUpCostM = 1;
        public float rerollCostM = 1;

        public float restartCostM = 1;
    }

    [System.Serializable]
    public class AcsensionData
    {
        public float param;
        public string info;
    }

    [System.Serializable]
    public class RelicData
    {
        public int index;
        public string name;

        public string Name
        {
            get
            {
                if (IsGodsBless())
                {
                    var RM = GameManager.instance.relicManager;
                    int ownedNum = RM.ownedRelic[index];

                    string _name = name + $" {ownedNum + 1}"; // 다음 개수
                    return _name;
                }
                else return name;
            }

            set { name = value; }
        }

        public string info;
        public string effectInfo;
        public RelicGrade grade;
        public List<int> combines = new List<int>();
        public int dropNum;
        public int n;
        public int infoI; // i의 값을 설정
        public List<float> param;
        public List<float> param2; // 보유중인 효과 (ex 1레벨 효과)
        public List<float> param3; // 다음 효과 (ex 2레벨 효과)

        public bool isInfoFixed = false;

        public bool IsGodsBless()
        {
            return index > (int)RelicIndex.CompletedRelic;
        }

        public string OwnedName()
        {
            if (IsGodsBless())
            {
                var RM = GameManager.instance.relicManager;
                int ownedNum = RM.ownedRelic[index];

                string _name = name + $" {ownedNum}"; // 보유중인 개수
                return _name;
            }
            else return name;
        }

        public string GetNextBlessInfo()
        {
            if (param3 == null)
            {
                param3 = param.ToList();
            }
            float p3 = param3[0] * 10;
            string temp = info.Replace("{a}", param3[0].ToString("0.##"));

            if (param3.Count > 1)
                temp = temp.Replace("{b}", param3[1].ToString("0.##"));
            return temp;
        }

        public string GetOwnedBlessInfo()
        {
            if (param2 == null)
            {
                param2 = param.ToList();
            }
            string temp = info.Replace("{a}", param2[0].ToString("0.##"));

            if (param2.Count > 1)
                temp = temp.Replace("{b}", param2[1].ToString("0.##"));
            return temp;
        }


        /// <summary> {n} 으로 된 정보를 실제 값으로 치환해서 결정지음, 유물을 획득했을 때 </summary>
        public void RefreshInfoN()
        {
            if (index == (int)RelicIndex.StolenTreasure) RefreshInfoI();
            else
            {
                if (n == 0) return;
                int gold = (int)Math.Round(n * GameManager.instance.timeDataManager.goldPerSec);
                info = info.Replace("{n}", gold.ToString());
                isInfoFixed = true;
            }
        }

        /// <summary> {n} 으로 된 정보를 매개변수로 치환한 정보를 반환, 실제로 치환해서 결정짓지 않음, owned가 1이면 ownedInfo </summary>
        public string GetInfoN(int owned = 0)
        {
            if (index == (int)RelicIndex.StolenTreasure) return GetInfoI();

            if (IsGodsBless())
            {
                if (owned == 0) return GetNextBlessInfo();
                else if (owned == 1) return GetOwnedBlessInfo();
            }
            else if (n == 0 || isInfoFixed) return info;

            int gold = (int)Math.Round(n * GameManager.instance.timeDataManager.goldPerSec);
            return info.Replace("{n}", gold.ToString());
        }

        public void RefreshInfoI()
        {
            if (index == (int)RelicIndex.StolenTreasure)
            {
                int stolenElite = GameManager.instance.endingControl.eliteNum + 2;
                if (stolenElite > eliteIndexCount) stolenElite = eliteIndexCount;
                info = info.Replace("{i}", stolenElite.ToString());
                infoI = stolenElite;
            }
            isInfoFixed = true;
        }

        public string GetInfoI()
        {
            if (isInfoFixed) return info;

            if (index == (int)RelicIndex.StolenTreasure)
            // 다다음 엘리트 번호
            {
                int stolenElite = GameManager.instance.endingControl.eliteNum + 2;
                if (stolenElite > eliteIndexCount) stolenElite = eliteIndexCount;
                GameManager.instance.relicManager.stolenShopInfo = stolenElite;
                return info.Replace("{i}", stolenElite.ToString());
            }
            else return null;
        }

        /// <summary> {m} 으로 된 이펙트 정보를 매개변수로 치환한 정보를 반환 </summary>
        public string GetEffectInfo(int m)
        {
            return effectInfo.Replace("{m}", m.ToString());
        }
    }
}
