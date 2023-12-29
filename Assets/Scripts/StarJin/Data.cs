using System;
using System.Collections;
using System.Collections.Generic;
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

    public const int relicIndexCount = 113;

    public GameObject[] summonPrefabs = new GameObject[summonIndexCount];

    public enum SummonType { melee, ranger, flight }

    /// <summary>
    /// 외부에서 이 소환수 배열을 통해 소환수 정보를 얻는다
    /// </summary>
    public SummonData[] summonDatas = new SummonData[summonIndexCount];
    public EnemyStat[] enemyStats = new EnemyStat[enemyIndexCount];
    public LevelData[] levelDatas = new LevelData[21];
    public RelicData[] relicDatas;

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

        public void ReFreshStat()
        {
            multi = statOrigin.multi;
            moveSpeed = statOrigin.moveSpeed * statBonus.moveSpeedM;
            sight = statOrigin.sight * statBonus.sightM;
            range = statOrigin.range * statBonus.rangeM;
            weight = statOrigin.weight * statBonus.weightM;
            hp = Mathf.RoundToInt((statOrigin.hp + statBonus.hpA) * statBonus.hpM);
            regen = statOrigin.regen * statBonus.regenM;
            defense = Mathf.RoundToInt((statOrigin.defense + statBonus.defenseA) * statBonus.defenseM);
            float _damageM = (statBonus.damageM - 1) * statBonus.damageMM + 1;
            damage = Mathf.RoundToInt((statOrigin.damage * _damageM + statBonus.damageA) * (statBonus.modifierS + statBonus.modifierA));
            attackSpeed = statOrigin.attackSpeed / statBonus.attackSpeedM;
            power = statOrigin.power * statBonus.powerM;
            crit = statOrigin.crit + statBonus.critA;
            critDamage = 200 + statBonus.critDamageA;
            lifesteal = statOrigin.lifesteal + statBonus.lifestealA;
            range = statOrigin.range * statBonus.rangeM;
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
        public float damageMM = 1;
        public int damageA = 0;
        public float attackSpeedM = 1;
        public float powerM = 1;
        public int critA = 0;
        public int critDamageA = 0;
        public int lifestealA = 0;
        public float modifierS = 1; // 추가피해, 빈방시리즈에 의해 값이 설정됨
        public float modifierA = 0; // 추가피해보너스, S와 더해져서 계산됨
        public float attackAreaM = 1; // 공격범위
        public int projectileA = 0; // 추가투사체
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
        public float moveSpeedM;
        public float weightM;
        public float scale = 1;

        public int damage;
        public float attackSpeed;
        public float power;
        public int multi;

        public float moveSpeed;
        public float weight;
        public float gold; // 처치 보상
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
            if(GM.relicManager.isEmptyRelic) GM.relicManager.UpdateEmptyPopulation();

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
    public class RelicData
    {
        public int index;
        public string name;
        public string info;
        public string effectInfo;
        public RelicGrade grade;
        public List<int> combines = new List<int>();
        public int dropNum;
        public int n;
        public List<float> param;

        public bool isInfoFixed = false;

        /// <summary> {n} 으로 된 정보를 실제 값으로 치환해서 결정지음, 유물을 획득했을 때 </summary>
        public void RefreshInfo()
        {
            if (n == 0) return;
            int gold = (int)Math.Round(n * GameManager.instance.timeDataManager.goldPerSec);
            info = info.Replace("{n}", gold.ToString());
            isInfoFixed = true;
        }

        /// <summary> {n} 으로 된 정보를 매개변수로 치환한 정보를 반환, 실제로 치환해서 결정짓지 않음 </summary>
        public string GetInfo()
        {
            if (n == 0 || isInfoFixed) return info;
            int gold = (int)Math.Round(n * GameManager.instance.timeDataManager.goldPerSec);
            return info.Replace("{n}", gold.ToString());
        }

        /// <summary> {m} 으로 된 이펙트 정보를 매개변수로 치환한 정보를 반환 </summary>
        public string GetEffectInfo(int m)
        {
            return effectInfo.Replace("{m}", m.ToString());
        }
    }
}
