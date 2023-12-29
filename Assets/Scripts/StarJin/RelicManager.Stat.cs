using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

public partial class RelicManager : MonoBehaviour
{
    GameManager GM;
    public StatBonusDelegate moveSpeedM, hpM, hpA, regenM, defenseM, defenseA, attackAreaM,
        damageM, damageMM, damageA, attackSpeedM, powerM, critA, critDamageA, lifeStealA, modifierS, modifierA, prjoectileA;

    void Start()
    {
        GM = GameManager.instance;

        moveSpeedM = new StatBonusDelegate(MoveSpeedMBonus);
        hpM = new StatBonusDelegate(HPMBonus);
        hpA = new StatBonusDelegate(HPABonus);
        regenM = new StatBonusDelegate(RegenMBonus);
        defenseM = new StatBonusDelegate(DefenseMBonus);
        defenseA = new StatBonusDelegate(DefenseABonus);
        damageM = new StatBonusDelegate(DamageMBonus);
        damageMM = new StatBonusDelegate(DamageMMBonus);
        damageA = new StatBonusDelegate(DamageABonus);
        attackSpeedM = new StatBonusDelegate(AttackSpeedMBonus);
        powerM = new StatBonusDelegate(PowerMBonus);
        critA = new StatBonusDelegate(CritABonus);
        critDamageA = new StatBonusDelegate(CritDamageABonus);
        lifeStealA = new StatBonusDelegate(LifeStealABonus);
        modifierS = new StatBonusDelegate(ModifierSBonus);
        modifierA = new StatBonusDelegate(ModifierABonus);
        attackAreaM = new StatBonusDelegate(AttackAreaMBonus);
        prjoectileA = new StatBonusDelegate(ProjectileABonus);

        ownedRelic = new int[Data.relicIndexCount];
        ownedEffect = new List<RelicEffect>[Data.relicIndexCount];

        for (int i = 0; i < Data.relicIndexCount; i++)
        {
            ownedEffect[i] = new List<RelicEffect>();
        }
    }

    // [조건들]
    // 모든 소환수, 근접/원거리/비행 소환수, 3성 소환수
    // 1/2/3/4코 소환수, 가장 비싼 소환수, 가장 많은 소환수
    // 리롤 가격, 리롤 할때마다, 상점 가격 (소환수/유물)
    // 플레이어가, 일반 적, 최대 인구, 보스/엘리트

    // 모든 소환수
    public void AllSummons(StatBonusDelegate sbDelegate, float bonus, float plus)
    {
        var summonDatas = GM.data.summonDatas;

        // 21가지의 소환수
        for (int i = 0; i < Data.summonIndexCount; i++)
        {
            // 1, 2, 3성
            for (int s = 0; s < 3; s++)
            {
                var stat = summonDatas[i].star[s];
                sbDelegate(stat, plus * bonus);
                stat.ReFreshStat();
            }
        }
    }

    // 근접/원거리/비행 소환수
    public void TypeSummons(Data.SummonType summonType, StatBonusDelegate sbDelegate, float bonus, float plus)
    {
        var summonDatas = GM.data.summonDatas;

        // 21가지의 소환수
        for (int i = 0; i < Data.summonIndexCount; i++)
        {
            // 1, 2, 3성
            for (int s = 0; s < 3; s++)
            {
                var stat = summonDatas[i].star[s];
                if (stat.type == summonType)
                {
                    sbDelegate(stat, plus * bonus);
                    stat.ReFreshStat();
                }
            }
        }
    }

    // 1/2/3성 소환수 (_star 는 0/1/2)
    public void StarSummons(int _star, StatBonusDelegate sbDelegate, float bonus, float plus)
    {
        var summonDatas = GM.data.summonDatas;

        // 21가지의 소환수
        for (int i = 0; i < Data.summonIndexCount; i++)
        {
            var stat = summonDatas[i].star[_star];
            sbDelegate(stat, plus * bonus);
            stat.ReFreshStat();
        }
    }

    // 1/2/3/4코 소환수
    public void CostSummons(int _cost, StatBonusDelegate sbDelegate, float bonus, float plus)
    {
        var summonDatas = GM.data.summonDatas;

        // 21가지의 소환수
        for (int i = 0; i < Data.summonIndexCount; i++)
        {
            // 1, 2, 3성
            for (int s = 0; s < 3; s++)
            {
                var stat = summonDatas[i].star[s];
                if (stat.cost == _cost)
                {
                    sbDelegate(stat, plus * bonus);
                    stat.ReFreshStat();
                }
            }
        }
    }

    // N코 N성 소환수
    public void IndexSummons(int _index, StatBonusDelegate sbDelegate, float bonus, float plus)
    {
        var summonDatas = GM.data.summonDatas;

        var stat = summonDatas[_index / 3].star[_index % 3];
        sbDelegate(stat, plus * bonus);
        stat.ReFreshStat();
    }

    // N코 소환수
    public void SpecificSummons(int _index, StatBonusDelegate sbDelegate, float bonus, float plus)
    {
        var summonDatas = GM.data.summonDatas;

        for (int s = 0; s < 3; s++)
        {
            var stat = summonDatas[_index].star[s];
            sbDelegate(stat, plus * bonus);
            stat.ReFreshStat();
        }
    }

    public delegate void StatBonusDelegate(Data.SummonStat stat, float bonus);

    public void MoveSpeedMBonus(Data.SummonStat stat, float bonus)
    {
        stat.statBonus.moveSpeedM += bonus;
    }

    // Sight, Range, Weight은 아직 보너스 없음

    public void HPMBonus(Data.SummonStat stat, float bonus)
    {
        stat.statBonus.hpM += bonus;
    }

    public void HPABonus(Data.SummonStat stat, float bonus)
    {
        stat.statBonus.hpA += (int)bonus;
    }

    public void RegenMBonus(Data.SummonStat stat, float bonus)
    {
        stat.statBonus.regenM += bonus;
    }

    public void DefenseMBonus(Data.SummonStat stat, float bonus)
    {
        stat.statBonus.defenseM += bonus;
    }

    public void DefenseABonus(Data.SummonStat stat, float bonus)
    {
        stat.statBonus.defenseA += (int)bonus;
    }

    public void DamageMBonus(Data.SummonStat stat, float bonus)
    {
        stat.statBonus.damageM += bonus;
    }

    public void DamageMMBonus(Data.SummonStat stat, float bonus)
    {
        stat.statBonus.damageMM += bonus;
    }

    public void DamageABonus(Data.SummonStat stat, float bonus)
    {
        stat.statBonus.damageA += (int)bonus;
    }

    public void AttackSpeedMBonus(Data.SummonStat stat, float bonus)
    {
        stat.statBonus.attackSpeedM += bonus;
    }

    public void PowerMBonus(Data.SummonStat stat, float bonus)
    {
        stat.statBonus.powerM += bonus;
    }

    public void CritABonus(Data.SummonStat stat, float bonus)
    {
        stat.statBonus.critA += (int)bonus;
    }

    public void CritDamageABonus(Data.SummonStat stat, float bonus)
    {
        stat.statBonus.critDamageA += (int)bonus;
    }

    public void LifeStealABonus(Data.SummonStat stat, float bonus)
    {
        stat.statBonus.lifestealA += (int)bonus;
    }

    // 빈 방 시리즈 전용
    public void ModifierSBonus(Data.SummonStat stat, float bonus)
    {
        stat.statBonus.modifierS = 1 + bonus;
    }

    public void ModifierABonus(Data.SummonStat stat, float bonus)
    {
        stat.statBonus.modifierA += bonus;
    }

    public void AttackAreaMBonus(Data.SummonStat stat, float bonus)
    {
        stat.statBonus.attackAreaM += bonus;
    }

    public void ProjectileABonus(Data.SummonStat stat, float bonus)
    {
        stat.statBonus.projectileA += (int)bonus;
    }
}
