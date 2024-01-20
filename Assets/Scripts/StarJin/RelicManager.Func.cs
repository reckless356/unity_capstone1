using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class RelicManager : MonoBehaviour
{
    bool isSilverMining = false;
    IEnumerator SilverMine(int delay, int coinValue)
    {
        isSilverMining = true;
        for (int i = 0; i < delay; i++)
            yield return Util.wait1sec;

        while (isSilverMining)
        {
            foreach (var summon in GM.playerSummon.summons)
            {
                if (summon.stat.star == 1)
                {
                    summon.StartCoroutine(summon.DropCoin(coinValue, 1, 1));
                }
            }

            for (int i = 0; i < delay; i++)
                yield return Util.wait1sec;
        }
    }

    bool isGoldenMining = false;
    IEnumerator GoldenMine(int delay, int coinValue)
    {
        isGoldenMining = true;
        for (int i = 0; i < delay; i++)
            yield return Util.wait1sec;

        while (isGoldenMining)
        {
            foreach (var summon in GM.playerSummon.summons)
            {
                if (summon.stat.star == 2)
                {
                    summon.StartCoroutine(summon.DropCoin(coinValue, 1, 1));
                }
            }

            for (int i = 0; i < delay; i++)
                yield return Util.wait1sec;
        }
    }

    public bool canBloodRage = false;
    public Data.RelicIndex bloodRageIndex;
    int bloodRageDuration = 10;
    float bloodRageAttackSpeed = 0.3f;
    int bloodRageLifeSteal = 0;
    public bool isBloodRage = false;
    public void BloodRage()
    {
        if (!isBloodRage)
        {
            isBloodRage = true;
            AllSummons(attackSpeedM, bloodRageAttackSpeed, 1);
            AllSummons(lifeStealA, bloodRageLifeSteal, 1);
            GM.relicEffectManager.ActivateRelicEffect(bloodRageIndex, bloodRageDuration);
        }
        else
        {
            GM.relicEffectManager.ReActivateRelicEffect(bloodRageIndex, bloodRageDuration);
        }
    }

    public void FinishBloodRage()
    {
        if (isBloodRage)
        {
            isBloodRage = false;
            AllSummons(attackSpeedM, bloodRageAttackSpeed, -1);
            AllSummons(lifeStealA, bloodRageLifeSteal, -1);
        }
    }


    public float stolenGold = 0;
    public bool isStolen = false;
    public int stolenShopInfo = 0;

    public float bountyHunterM = 1;

    public bool isSmallFood = false;
    public float[] smallFoods = new float[4];
    void SetSmallFood(float a, float b, float c, float d)
    {
        smallFoods[0] = a;
        smallFoods[1] = b;
        smallFoods[2] = c;
        smallFoods[3] = d;
        GM.playerSummon.RefreshSummonPopulation();
        GM.shopManager.Refresh();
    }

    public bool isFreeCoupon = false;
    public float freeCouponPercent = 0.3f;
    public void FreeCoupon()
    {
        float random = Random.Range(0, 1f);
        if (random < freeCouponPercent) GM.shopManager.GetFreeReroll();
    }

    public bool isLegacy = false;
    public float legacyPercent = 0.5f;

    public bool isRevenge = false;
    public int revengeCritA = 2;
    public int revengeTotal = 0;
    public int revengeNum = 0;
    public int revengeMax = 60;
    public void Revenge()
    {
        revengeTotal += revengeCritA;
        revengeNum++;
        if (revengeTotal > revengeMax)
        {
            revengeTotal = revengeMax;
            return;
        }
        AllSummons(critA, revengeCritA, 1);
        var relicEffect = ownedEffect[(int)Data.RelicIndex.RevengeOfTheSameRace].FirstOrDefault();
        relicEffect.RefreshEffectPercent(revengeTotal * 0.01f, revengeNum);
        relicEffect.Activate();
    }

    public bool isBloodyCoin = false;

    public float attM = 0.0f;
    public float attM_three = 0.0f;
    public int GetCurrentThree()
    {
        int num = GM.listControl.GetThreeStarNum();
        attM_three = attM * num;
        return num;
    }

    public int mvUnit = -1;
    public float mvR = 0.0f;
    public int zeusCritDamageA = 0;
    public float zeusModifierA = 0;
    public float zeusAtkM = 0;
    public bool isZeus = false;
    const float godSizeM = 1.3f;
    void SetZeusStats(int plus)
    {
        IndexSummons(mvUnit, damageM, mvR, plus);
        IndexSummons(mvUnit, attackSpeedM, mvR, plus);
        IndexSummons(mvUnit, hpM, mvR, plus);
        IndexSummons(mvUnit, defenseM, mvR, plus);
        IndexSummons(mvUnit, critA, mvR * 100, plus);
        IndexSummons(mvUnit, moveSpeedM, mvR, plus);

        IndexSummons(mvUnit, critDamageA, zeusCritDamageA, plus);
        IndexSummons(mvUnit, modifierA, zeusModifierA, plus);
        IndexSummons(mvUnit, atk2M, zeusAtkM, plus);
    }

    public void UpdateMVUnit(int unitIndex)
    {
        SetZeusStats(-1);
        if (isZeus)
        {
            int index = mvUnit / 3;
            int s = mvUnit % 3;
            GM.materialManager.RevertFromGod((Data.SummonIndex)index, s);

            var summons = GM.listControl.summonList[index, s];
            for (int i = 0; i < summons.Count; i++)
            {
                summons[i].childSR.SetPropertyBlock(summons[i].textureOutline.SetMyMPB((Data.SummonIndex)index, s));
                //summons[i].StartCoroutine(summons[i].RevertSize(s));
            }
        }

        mvUnit = unitIndex;
        SetZeusStats(1);

        if (isZeus)
        {
            int index = mvUnit / 3;
            int s = mvUnit % 3;
            GM.materialManager.ChangeToGod((Data.SummonIndex)index, s);

            var summons = GM.listControl.summonList[index, s];
            for (int i = 0; i < summons.Count; i++)
            {
                summons[i].childSR.SetPropertyBlock(summons[i].textureOutline.SetMyMPB((Data.SummonIndex)index, s));
                //summons[i].StartCoroutine(summons[i].ChangingSize(godSizeM));
            }
        }

        var relicEffect = ownedEffect[(int)Data.RelicIndex.Guv].FirstOrDefault();
        if (!relicEffect) relicEffect = ownedEffect[(int)Data.RelicIndex.LegendarySummon].FirstOrDefault();
        if (!relicEffect) relicEffect = ownedEffect[(int)Data.RelicIndex.ZeusTheKingOfTheGods].FirstOrDefault();
        if (!relicEffect) return;

        string mvStr = GM.data.summonDatas[mvUnit / 3].star[0].name;
        int star = mvUnit % 3 + 1;
        mvStr += $" {star}성";
        relicEffect.RefreshEffectString(mvStr.Replace("\r", ""));
        relicEffect.Activate();
    }

    public int mhUnit = -1;
    public int mhUnitNum = 0;
    public float mhR = 0.0f;
    public void UpdateMHUnit(int unitIndex, int num)
    {
        SpecificSummons(mhUnit, damageM, mhR, -1);
        SpecificSummons(mhUnit, hpM, mhR, -1);
        mhUnit = unitIndex;
        mhUnitNum = num;
        SpecificSummons(mhUnit, damageM, mhR, 1);
        SpecificSummons(mhUnit, hpM, mhR, 1);

        var relicEffect = ownedEffect[(int)Data.RelicIndex.TeamUniform].FirstOrDefault();
        if (!relicEffect) relicEffect = ownedEffect[(int)Data.RelicIndex.TribalSociety].FirstOrDefault();
        if (!relicEffect) relicEffect = ownedEffect[(int)Data.RelicIndex.KratosGodOfPower].FirstOrDefault();

        string mhName = GM.data.summonDatas[mhUnit].star[0].name;
        relicEffect.RefreshEffectString(mhName, num);
        relicEffect.Activate();
    }

    public float allR = 0.0f;
    public void AllUnit(float plus)
    {
        int i;
        for (i = 0; i < 21; i++)
        {
            if (GM.listControl.unitFlag[i])
            {
                SpecificSummons(i, attackSpeedM, allR, plus);
            }
        }
    }
    public void UpdateSpecificUnit(int _index, float plus)
    {
        SpecificSummons(_index, attackSpeedM, allR, plus);
    }

    public float summonDiscount = 0;
    public float relicDiscount = 0;
    public float firstDiscount = 0;
    public bool isDiscount = false;

    public float emptyBonus = 0f;
    public bool isEmptyRelic = false;
    public void UpdateEmptyPopulation()
    {
        int emptyNum = GM.shopManager.GetEmptyNum();

        AllSummons(modifierS, emptyNum * emptyBonus, 1);
    }

    List<int> excavateList = new List<int>();
    public void ExcavatingRelic()
    {
        if (excavateList.Count == 0)
        {
            excavateList.Add(0);
            excavateList.Add(1);
            excavateList.Add(2);
            Util.Shuffle(excavateList);
        }

        // 랜덤 파편 얻기
        int randomFragment = excavateList[0];
        excavateList.RemoveAt(0);

        GM.relicDropsSpawner.SpawnRelic(Data.RelicIndex.SmallRelicFragments + randomFragment, GM.playerPos);
    }

    public int rebirthFlag = 0; // 1은 랜덤1성, 2는 해당1성, 3은 2/3성업글 전부 해당1성
    // star가 0이면 2성업글, 1이면 3성업글
    public void Rebirth(Data.SummonIndex summonIndex, int star)
    {
        var summonData = GM.data.summonDatas[(int)summonIndex];
        int cost = summonData.star[0].cost;
        Data.SummonIndex rebirthIndex = 0;

        switch (rebirthFlag)
        {
            case 1:
                if (star == 0)
                {
                    rebirthIndex = GetRandomSameCost(cost);
                    GM.playerSummon.AddSummon(rebirthIndex, 0, GM.playerPos, (int)(summonData.star[0].price * (1 - summonDiscount)));
                }
                break;
            case 2:
                if (star == 0)
                {
                    rebirthIndex = summonIndex;
                    GM.playerSummon.AddSummon(rebirthIndex, 0, GM.playerPos, (int)(summonData.star[0].price * (1 - summonDiscount)));
                }
                break;
            case 3:
                rebirthIndex = summonIndex;
                GM.playerSummon.AddSummon(rebirthIndex, 0, GM.playerPos, (int)(summonData.star[0].price * (1 - summonDiscount)));
                break;
        }
        GM.shopManager.Refresh();
    }

    // 동일 코스트의 랜덤 소환수 인덱스 반환
    public Data.SummonIndex GetRandomSameCost(int cost)
    {
        Data.SummonIndex randomIndex = 0;
        switch (cost)
        {
            case 1:
                randomIndex = (Data.SummonIndex)Random.Range(0, 6);
                break;
            case 2:
                randomIndex = (Data.SummonIndex)Random.Range(6, 12);
                break;
            case 3:
                randomIndex = (Data.SummonIndex)Random.Range(12, 18);
                break;
            case 4:
                randomIndex = (Data.SummonIndex)Random.Range(18, 21);
                break;
        }

        return randomIndex;
    }

    public float fragmentDiscount = 0;

    public float demterGrowM = 1f;

    public bool isNike = false;

    public int restartLevel = 0;
    public int restartSummons = 1;
    public float restartFoodM = 1;

    public float relicDiscount2 = 0;
    public float summonDiscount2 = 0;
    public float restartDiscount = 1;

    public float forthDiscount = 0;
    public float secondDiscount = 0;
}
