using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Win32.SafeHandles;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public partial class RelicManager : MonoBehaviour
{
    public int[] ownedRelic;
    public List<RelicEffect>[] ownedEffect;

    // 조합이 지금 가능한지 체크하고, 가능하다면 조합
    IEnumerator CheckCombineFormula(Data.RelicIndex index)
    {
        List<int> formula = GetCombineFormula(index);
        if (formula == null) yield break;

        for (int i = 0; i < formula.Count - 1; i++)
        {
            // 이번 재료가 몇개 필요한지
            List<int> cur = formula.FindAll(item => item == formula[i]);

            // 재료가 충분하지 않으면 실패
            if (ownedRelic[formula[i]] < cur.Count) yield break;
        }

        // 1 프레임 딜레이를 줘서 get과 loss가 겹치지 않게
        yield return null;

        // 조합 성공
        for (int i = 0; i < formula.Count - 1; i++)
        {
            // 재료를 모두 잃고
            GetRelic((Data.RelicIndex)formula[i], false);
        }

        GM.relicCombiner.CombineRelics(formula);
    }

    List<int> combineRet = new List<int>();
    /// <summary> 해당 유물의 조합식, 조합결과를 담은 리스트를 반환 </summary>
    public List<int> GetCombineFormula(Data.RelicIndex index)
    {
        List<int> formula = GM.data.relicDatas[(int)index].combines;

        if (formula.Count == 0) return null;
        else if (formula.Count == 1) return GetCombineFormula((Data.RelicIndex)formula[0]);

        combineRet.Clear();

        // 자기 자신을 먼저 추가
        combineRet.Add((int)index);
        for (int i = 0; i < formula.Count; i++)
        {
            // 나머지 조합식과 마지막으로 조합결과 추가
            combineRet.Add(formula[i]);
        }

        return combineRet;
    }

    IEnumerator GetRelicAlchemy(Data.RelicIndex index)
    {
        GetRelic(index);
        for (int i = 0; i < 5; i++)
            yield return null;
        GetRelic(index);
    }

    public void GetRelic(Data.RelicIndex index, bool get = true)
    {
        if (get)
        {
            // 먹었다면 드랍 풀에서 1개 제거, 파편 제외
            if (index != Data.RelicIndex.SmallRelicFragments && index != Data.RelicIndex.GreenRelicFragments && index != Data.RelicIndex.BlueRelicsFragments)
                GM.relicDropsSpawner.RemoveToPool(index);

            ownedRelic[(int)index] += 1;
            GM.endingControl.relicNum++;
        }
        else ownedRelic[(int)index] -= 1;

        if (get)
        {
            //print($"Get Relic {index}");
            GM.getRelicEffect.AddRelic((int)index);
        }
        //else print($"Loss Relic {index}");

        StartCoroutine(CheckCombineFormula(index));

        ApplyRelic(index, get);
        if (get)
        {
            var relicData = GM.data.relicDatas[(int)index];
            relicData.RefreshInfo();
        }

        GM.shopManager.Refresh();

        // // 일단은 정보 갱신을 위해 반복 호출되면서 여러개가 드랍될 아이템은 없음
        // if (ownedRelic[(int)index] > 1) print("Owned Relic more than 1 !");
        // if (ownedRelic[(int)index] < 0) print("Owned Relic less than 0 !");
    }

    public void ApplyRelic(Data.RelicIndex index, bool get)
    {
        // 두번째 매개변수가 false라면 유물을 잃는 것
        // ex) 정보를 갱신해야 할때, 조합 재료로 쓰여서 조합되었을때
        float plus = get ? 1 : -1;

        switch (index)
        {
            case Data.RelicIndex.WindBoots: // case 3
                AllSummons(moveSpeedM, 0.2f, plus);
                break;
            case Data.RelicIndex.WindGloves: // case 4
                AllSummons(attackSpeedM, 0.1f, plus);
                break;
            case Data.RelicIndex.ProtectionOfWind: // case 5
                AllSummons(moveSpeedM, 0.25f, plus);
                AllSummons(attackSpeedM, 0.25f, plus);
                break;
            case Data.RelicIndex.HeartJelly: // case 6
                AllSummons(hpM, 0.15f, plus);
                break;
            case Data.RelicIndex.HeartDiamond: // case 7
                AllSummons(hpM, 0.4f, plus);
                break;
            case Data.RelicIndex.BraceletOfLife: // case 8
                AllSummons(regenM, 0.4f, plus);
                break;
            case Data.RelicIndex.ProtectionOfLife: // case 9
                AllSummons(hpM, 0.6f, plus);
                AllSummons(regenM, 0.6f, plus);
                break;
            case Data.RelicIndex.WoodenSword: // case 10
                AllSummons(damageM, 0.12f, plus);
                break;
            case Data.RelicIndex.LongSword: // case 11
                AllSummons(damageM, 0.3f, plus);
                break;
            case Data.RelicIndex.Excalibur: // case 12
                AllSummons(damageM, 0.75f, plus);
                break;
            case Data.RelicIndex.Needle: // case 13
                AllSummons(damageA, 10, plus);
                break;
            case Data.RelicIndex.Spear: // case 14
                AllSummons(damageA, 30, plus);
                break;
            case Data.RelicIndex.SpearOfLonginus: // case 15
                AllSummons(damageA, 100, plus);
                break;
            case Data.RelicIndex.WoodenShield: // case 16
                AllSummons(defenseA, 2, plus);
                break;
            case Data.RelicIndex.SteelShield: // case 17
                AllSummons(defenseA, 4, plus);
                TypeSummons(Data.SummonType.melee, defenseA, 1, plus);
                break;
            case Data.RelicIndex.Aegis: // case 18
                AllSummons(defenseA, 9, plus);
                TypeSummons(Data.SummonType.melee, defenseA, 3, plus);
                break;
            case Data.RelicIndex.AresGodOfWar: // case 19
                AllSummons(damageM, 1.25f, plus);
                AllSummons(damageA, 200, plus);
                AllSummons(defenseA, 12, plus);
                TypeSummons(Data.SummonType.melee, defenseA, 5, plus);
                break;
            case Data.RelicIndex.RubberHammer: // case 20
                TypeSummons(Data.SummonType.melee, powerM, 0.25f, plus);
                break;
            case Data.RelicIndex.RubberArrow: // case 21
                TypeSummons(Data.SummonType.ranger, powerM, 0.75f, plus);
                break;
            case Data.RelicIndex.ElasticEquipment: // case 22
                TypeSummons(Data.SummonType.melee, powerM, 0.30f, plus);
                TypeSummons(Data.SummonType.ranger, powerM, 0.90f, plus);
                TypeSummons(Data.SummonType.flight, powerM, 0.30f, plus);
                break;
            case Data.RelicIndex.LaserPointer: // case 23
                AllSummons(critA, 10, plus);
                break;
            case Data.RelicIndex.SniperScope: // case 24
                AllSummons(critDamageA, 60, plus);
                break;
            case Data.RelicIndex.Sniper: // case 25
                AllSummons(critA, 15, plus);
                AllSummons(critDamageA, 75, plus);
                break;
            case Data.RelicIndex.GoldenCollector: // case 26
                GM.listControl.flagThree = true;
                attM = 0.02f;
                int num3star = GetCurrentThree();
                StarSummons(2, damageM, attM_three, plus);

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.RefreshEffectPercent(attM_three, num3star);
                }
                else GM.relicEffectManager.RemoveRelicEffect(ownedEffect[(int)index][0]);
                break;
            case Data.RelicIndex.GoldenSword: // case 27
                StarSummons(2, critA, 15, plus);
                StarSummons(2, critDamageA, 15, plus);
                break;
            case Data.RelicIndex.GoldenArmor: // case 28
                StarSummons(2, hpM, 0.20f, plus);
                StarSummons(2, defenseM, 0.20f, plus);
                break;
            case Data.RelicIndex.GoldenPalace: // case 29
                StarSummons(2, critA, 25, plus);
                StarSummons(2, critDamageA, 25, plus);
                StarSummons(2, hpM, 0.40f, plus);
                StarSummons(2, defenseM, 0.40f, plus);
                GM.listControl.flagThree = true;
                attM = 0.03f;
                num3star = GetCurrentThree();
                StarSummons(2, damageM, attM_three, plus);

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.RefreshEffectPercent(attM_three, num3star);
                }
                break;
            case Data.RelicIndex.Vanguard: // case 30
                TypeSummons(Data.SummonType.melee, hpM, 0.30f, plus);
                TypeSummons(Data.SummonType.melee, defenseM, 0.30f, plus);
                break;
            case Data.RelicIndex.Latecomers: // case 31
                TypeSummons(Data.SummonType.ranger, critA, 30, plus);
                break;
            case Data.RelicIndex.Scout: // case 32
                TypeSummons(Data.SummonType.flight, moveSpeedM, 0.30f, plus);
                TypeSummons(Data.SummonType.flight, attackSpeedM, 0.30f, plus);
                break;
            case Data.RelicIndex.PerfectTeamWork: // case 33
                AllSummons(hpM, 0.30f, plus);
                AllSummons(defenseM, 0.30f, plus);
                AllSummons(critA, 30, plus);
                AllSummons(moveSpeedM, 0.30f, plus);
                AllSummons(attackSpeedM, 0.30f, plus);
                break;

            case Data.RelicIndex.NikeGoddessOfVictory:
                TypeSummons(Data.SummonType.melee, powerM, 1f, plus);
                TypeSummons(Data.SummonType.ranger, powerM, 1f, plus);
                TypeSummons(Data.SummonType.flight, powerM, 1f, plus);

                AllSummons(hpM, 0.40f, plus);
                AllSummons(defenseM, 0.40f, plus);
                AllSummons(moveSpeedM, 0.40f, plus);
                AllSummons(attackSpeedM, 0.40f, plus);

                AllSummons(critA, 60, plus);
                AllSummons(critDamageA, 100, plus);

                isNike = true;
                break;

            case Data.RelicIndex.SmallGiant: // case 34
                CostSummons(1, hpM, 0.40f, plus);
                CostSummons(2, hpM, 0.20f, plus);
                CostSummons(3, hpM, 0.10f, plus);
                CostSummons(1, attackSpeedM, 0.40f, plus);
                CostSummons(2, attackSpeedM, 0.20f, plus);
                CostSummons(3, attackSpeedM, 0.10f, plus);
                break;
            case Data.RelicIndex.SmallArmor: // case 35
                CostSummons(1, defenseA, 4, plus);
                CostSummons(2, defenseA, 2, plus);
                CostSummons(3, defenseA, 1, plus);
                break;
            case Data.RelicIndex.SmallFood: // case 36
                if (get)
                {
                    isSmallFood = true;
                    SetSmallFood(1 - 0.4f, 1 - 0.2f, 1 - 0.1f, 1);
                }
                break;

            case Data.RelicIndex.DwarfCountry: // case 37
                if (get)
                {
                    isSmallFood = true;
                    SetSmallFood(1 - 0.5f, 1 - 0.25f, 1 - 0.15f, 1);
                }
                CostSummons(1, hpM, 0.60f, plus);
                CostSummons(2, hpM, 0.30f, plus);
                CostSummons(3, hpM, 0.15f, plus);
                CostSummons(1, attackSpeedM, 0.60f, plus);
                CostSummons(2, attackSpeedM, 0.30f, plus);
                CostSummons(3, attackSpeedM, 0.15f, plus);
                CostSummons(1, defenseA, 6, plus);
                CostSummons(2, defenseA, 4, plus);
                CostSummons(3, defenseA, 2, plus);
                break;

            case Data.RelicIndex.SummoningRitual: // case 38
                if (get)
                {
                    GM.listControl.KillRandomUnit();
                    GM.listControl.KillRandomUnit();
                    GM.listControl.KillRandomUnit();
                    GM.listControl.GetRandom3StarUnit(1);

                    GM.playerData.hpM -= 0.30f * plus;
                    GM.playerData.RelicRefreshPlayerStat();
                }
                break;

            case Data.RelicIndex.Guv: // case 39
                //GM.listControl.flagMVU = true;
                mvR = 0.15f;
                mvUnit = GM.listControl.FindDpsUnit();
                IndexSummons(mvUnit, damageM, mvR, plus);
                IndexSummons(mvUnit, attackSpeedM, mvR, plus);
                IndexSummons(mvUnit, hpM, mvR, plus);
                IndexSummons(mvUnit, defenseM, mvR, plus);
                IndexSummons(mvUnit, critA, mvR * 100, plus);
                IndexSummons(mvUnit, moveSpeedM, mvR, plus);
                StartCoroutine(GM.listControl.MostDpsUnit());
                //mvUnit = GM.listControl.MostValuableUnit();

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    string mvStr = GM.data.summonDatas[mvUnit / 3].star[0].name;
                    int star = mvUnit % 3 + 1;
                    mvStr += $" {star}성";
                    relicEffect.RefreshEffectString(mvStr.Replace("\r", ""));
                }
                else GM.relicEffectManager.RemoveRelicEffect(ownedEffect[(int)index][0]);
                break;

            case Data.RelicIndex.LegendarySummon: // case 40
                mvR = 0.25f;
                IndexSummons(mvUnit, damageM, mvR, plus);
                IndexSummons(mvUnit, attackSpeedM, mvR, plus);
                IndexSummons(mvUnit, hpM, mvR, plus);
                IndexSummons(mvUnit, defenseM, mvR, plus);
                IndexSummons(mvUnit, critA, mvR * 100, plus);
                IndexSummons(mvUnit, moveSpeedM, mvR, plus);

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    string mvStr = GM.data.summonDatas[mvUnit / 3].star[0].name;
                    int star = mvUnit % 3 + 1;
                    mvStr += $" {star}성";
                    relicEffect.RefreshEffectString(mvStr.Replace("\r", ""));
                }
                else GM.relicEffectManager.RemoveRelicEffect(ownedEffect[(int)index][0]);
                break;

            case Data.RelicIndex.ZeusTheKingOfTheGods:
                if (get) GM.playerData.maxLevel = 20;
                GM.data.levelDataBonus.levelUpCostM -= 0.75f * plus;
                foreach (var levelData in GM.data.levelDatas)
                    levelData.RefreshBonus();
                GM.shopManager.Refresh();
                if (get)
                {
                    int gold = (int)Math.Round(GM.data.relicDatas[(int)index].n * GM.timeDataManager.goldPerSec);
                    GM.player.StartCoroutine(GM.player.DropCoin(gold, 1));
                }

                GM.timeDataManager.moreGold += 0.4d * plus;
                bountyHunterM += plus * 2.00f;

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    string mvStr = GM.data.summonDatas[mvUnit / 3].star[0].name;
                    int star = mvUnit % 3 + 1;
                    mvStr += $" {star}성";
                    relicEffect.RefreshEffectString(mvStr.Replace("\r", ""));
                }
                else GM.relicEffectManager.RemoveRelicEffect(ownedEffect[(int)index][0]);

                isZeus = true;
                mvR = 0.40f;
                IndexSummons(mvUnit, damageM, mvR, plus);
                IndexSummons(mvUnit, attackSpeedM, mvR, plus);
                IndexSummons(mvUnit, hpM, mvR, plus);
                IndexSummons(mvUnit, defenseM, mvR, plus);
                IndexSummons(mvUnit, critA, mvR * 100, plus);
                IndexSummons(mvUnit, moveSpeedM, mvR, plus);
                UpdateMVUnit(mvUnit);
                break;

            case Data.RelicIndex.HalfPriceCoupon:
                GM.data.levelDataBonus.rerollCostM -= 0.5f * plus;
                foreach (var levelData in GM.data.levelDatas)
                    levelData.RefreshBonus();
                GM.shopManager.Refresh();
                break;

            case Data.RelicIndex.FreeCoupon:
                if (get)
                {
                    isFreeCoupon = true;
                    freeCouponPercent = 0.3f;
                }
                break;

            case Data.RelicIndex.Resection:
                if (get)
                {
                    GM.shopManager.isResection = true;
                    GM.shopManager.resectionPercent = 0.7f;
                }
                break;

            case Data.RelicIndex.LargeShoppingMall:
                GM.data.levelDataBonus.rerollCostM -= 0.5f * plus;
                foreach (var levelData in GM.data.levelDatas)
                    levelData.RefreshBonus();
                GM.shopManager.Refresh();
                if (get)
                {
                    isFreeCoupon = true;
                    freeCouponPercent = 0.4f;
                    GM.shopManager.isResection = true;
                    GM.shopManager.resectionPercent = 0.8f;
                }
                break;

            case Data.RelicIndex.SummonDiscount:
                summonDiscount += 0.1f * plus;
                relicDiscount -= 0.1f * plus;
                if (get)
                {
                    isDiscount = true;
                    GM.shopManager.Refresh();
                }
                break;

            case Data.RelicIndex.RelicDiscount:
                relicDiscount += 0.15f * plus;
                if (get)
                {
                    isDiscount = true;
                    GM.shopManager.Refresh();
                }
                break;

            case Data.RelicIndex.NewProduct:
                if (get)
                {
                    isDiscount = true;
                    firstDiscount = 0.25f;
                    GM.shopManager.Refresh();
                }
                break;

            case Data.RelicIndex.SpecialDiscountEvent:
                summonDiscount += 0.15f * plus;
                relicDiscount += 0.15f * plus;
                if (get)
                {
                    isDiscount = true;
                    firstDiscount = 0.30f;
                    GM.shopManager.Refresh();
                }
                break;

            case Data.RelicIndex.Thrifty: // case 49
                GM.listControl.sellPercent = 0.7f;
                break;

            case Data.RelicIndex.LoanShark: // case 50
                int loanCoin = (int)Math.Round(GM.data.relicDatas[(int)index].n * GM.timeDataManager.goldPerSec);
                if (get)
                {
                    GM.player.PaybackCoin(loanCoin);
                    StartCoroutine(GM.playerData.RelicLoan(loanCoin / 10));
                }

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.StartCoroutine(relicEffect.LoopRelic(60, 10));
                    string str = $"\n10번 남았습니다.";
                    relicEffect.RefreshEffectInfo(str, false, loanCoin / 10);
                }
                // else GM.relicEffectManager.RemoveRelicEffect(ownedEffect[(int)index]); 사채 업자의 상환은 이어짐
                break;

            case Data.RelicIndex.SavingsBank:
                int interestDelay = 10;
                if (get)
                {
                    // 이자 코루틴 시작
                    StartCoroutine(GM.playerData.RelicInterest(interestDelay, 0));
                }

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.StartCoroutine(relicEffect.LoopRelic(interestDelay));
                    relicEffect.RefreshEffectInfo((int)(GM.data.relicDatas[(int)index].n * GM.timeDataManager.goldPerSec));
                }
                else GM.relicEffectManager.RemoveRelicEffect(ownedEffect[(int)index][0]);
                break;

            case Data.RelicIndex.InvestmentGenius: // case 52
                interestDelay = 6;
                if (get)
                {
                    // 이자 코루틴 시작
                    StartCoroutine(GM.playerData.RelicInterest(interestDelay, 1));
                }

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.StartCoroutine(relicEffect.LoopRelic(interestDelay));
                    relicEffect.RefreshEffectInfo((int)(GM.data.relicDatas[(int)index].n * GM.timeDataManager.goldPerSec));
                }
                else GM.relicEffectManager.RemoveRelicEffect(ownedEffect[(int)index][0]);
                GM.listControl.sellPercent = 0.8f;
                break;

            case Data.RelicIndex.HermesGodOfCommerce: // case 53
                interestDelay = 4;
                GM.data.levelDataBonus.rerollCostM -= 0.5f * plus;
                foreach (var levelData in GM.data.levelDatas)
                    levelData.RefreshBonus();

                summonDiscount += 0.20f * plus;
                relicDiscount += 0.20f * plus;

                if (get)
                {
                    // 이자 코루틴 시작
                    StartCoroutine(GM.playerData.RelicInterest(interestDelay, 2));
                }

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.StartCoroutine(relicEffect.LoopRelic(interestDelay));
                    relicEffect.RefreshEffectInfo((int)(GM.data.relicDatas[(int)index].n * GM.timeDataManager.goldPerSec));
                }
                else GM.relicEffectManager.RemoveRelicEffect(ownedEffect[(int)index][0]);

                if (get)
                {
                    isDiscount = true;
                    firstDiscount = 0.35f;
                    GM.shopManager.Refresh();

                    isFreeCoupon = true;
                    freeCouponPercent = 0.5f;
                    GM.shopManager.isResection = true;
                    GM.shopManager.resectionPercent = 0.9f;
                }
                GM.listControl.sellPercent = 0.90f;
                break;

            case Data.RelicIndex.Voracity:
                GM.playerData.hpM += 0.30f * plus;
                GM.playerData.moveSpeedM += -0.05f * plus;
                GM.playerData.RelicRefreshPlayerStat();
                break;

            case Data.RelicIndex.Trot:
                GM.playerData.moveSpeedM += 0.15f * plus;
                GM.playerData.RelicRefreshPlayerStat();
                break;

            case Data.RelicIndex.HealthyBody:
                GM.playerData.hpM += 0.4f * plus;
                GM.playerData.moveSpeedM += 0.18f * plus;
                GM.playerData.RelicRefreshPlayerStat();
                break;

            case Data.RelicIndex.DemterGoddessOfEarth:
                AllSummons(moveSpeedM, 0.50f, plus);
                AllSummons(attackSpeedM, 0.50f, plus);

                GM.playerData.hpM += 0.5f * plus;
                GM.playerData.moveSpeedM += 0.25f * plus;
                GM.playerData.RelicRefreshPlayerStat();

                if (get)
                {
                    demterGrowM = 0.5f;

                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.StartCoroutine(relicEffect.LoopRelic(60, 99));
                    relicEffect.RefreshEffectInfo(0);
                }
                break;


            case Data.RelicIndex.SilverMine:
                if (get)
                {
                    if (!isSilverMining) StartCoroutine(SilverMine(40, 2));
                }
                else isSilverMining = false;

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.StartCoroutine(relicEffect.LoopRelic(30));
                }
                else GM.relicEffectManager.RemoveRelicEffect(ownedEffect[(int)index][0]);
                break;

            case Data.RelicIndex.GoldenMine:
                if (get)
                {
                    if (!isGoldenMining) StartCoroutine(GoldenMine(40, 3));
                }
                else isGoldenMining = false;

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.StartCoroutine(relicEffect.LoopRelic(30));
                }
                else GM.relicEffectManager.RemoveRelicEffect(ownedEffect[(int)index][0]);
                break;

            case Data.RelicIndex.Larger:
                GM.timeDataManager.moreHp += 0.15d * plus;
                GM.timeDataManager.moreGold += 0.15d * plus;
                break;

            case Data.RelicIndex.More:
                GM.timeDataManager.moreSpawn += 0.25d * plus;
                break;

            case Data.RelicIndex.Stronger:
                GM.timeDataManager.moreDMGDEF += 0.5d * plus;
                GM.timeDataManager.moreGold += 0.5d * plus;
                break;

            case Data.RelicIndex.EndlessTrials:
                GM.timeDataManager.moreHp += 0.20d * plus;
                GM.timeDataManager.moreSpawn += 0.3d * plus;
                GM.timeDataManager.moreDMGDEF += 0.6d * plus;
                GM.timeDataManager.moreGold += 1.0d * plus;
                break;

            case Data.RelicIndex.VampiresTeeth:
                TypeSummons(Data.SummonType.melee, lifeStealA, 3, plus);
                TypeSummons(Data.SummonType.melee, critDamageA, 25, plus);
                break;

            case Data.RelicIndex.BloodRage:
                if (get)
                {
                    canBloodRage = true;
                    bloodRageIndex = index;
                    bloodRageDuration = 10;
                    bloodRageAttackSpeed = 0.35f;
                }

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.gameObject.SetActive(false);
                }
                else
                {
                    ownedEffect[(int)index][0].gameObject.SetActive(true);
                    GM.relicEffectManager.RemoveRelicEffect(ownedEffect[(int)index][0]);
                    FinishBloodRage();
                }
                break;

            case Data.RelicIndex.EndlessAnger:
                TypeSummons(Data.SummonType.melee, lifeStealA, 4, plus);
                TypeSummons(Data.SummonType.melee, critDamageA, 40, plus);
                if (get)
                {
                    canBloodRage = true;
                    bloodRageIndex = index;
                    bloodRageDuration = 15;
                    bloodRageAttackSpeed = 0.45f;
                    bloodRageLifeSteal = 2;
                }

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.gameObject.SetActive(false);
                }
                else
                {
                    GM.relicEffectManager.RemoveRelicEffect(ownedEffect[(int)index][0]);
                    FinishBloodRage();
                }
                break;

            case Data.RelicIndex.Legacy: // case 66
                if (get)
                {
                    isLegacy = true;
                    legacyPercent = 0.5f;
                }
                break;

            case Data.RelicIndex.RevengeOfTheSameRace: // case 67
                if (get)
                {
                    isRevenge = true;
                    revengeCritA = 1;
                    revengeMax = 60;
                }

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.RefreshEffectPercent(0, 0);
                }
                break;

            case Data.RelicIndex.EndlessRevenge: // case 68
                if (get)
                {
                    isLegacy = true;
                    legacyPercent = 0.8f;
                    isRevenge = true;
                    revengeCritA = 2;
                    revengeMax = 80;
                }
                break;

            case Data.RelicIndex.NemesisGodOfRevenge: // case 69
                GM.timeDataManager.moreHp += 0.25d * plus;
                GM.timeDataManager.moreSpawn += 0.5d * plus;
                GM.timeDataManager.moreDMGDEF += 0.8d * plus;
                // GM.enemyDataManager.moreGold += 1d * plus; 대신 피묻은 동전
                TypeSummons(Data.SummonType.melee, lifeStealA, 5, plus);
                TypeSummons(Data.SummonType.melee, critDamageA, 75, plus);

                if (get)
                {
                    canBloodRage = true;
                    bloodRageIndex = index;
                    bloodRageDuration = 20;
                    bloodRageAttackSpeed = 0.7f;
                    bloodRageLifeSteal = 3;

                    isLegacy = true;
                    legacyPercent = 1.0f;
                    isRevenge = true;
                    revengeCritA = 5;
                    revengeMax = 100;

                    isBloodyCoin = true;
                }

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.gameObject.SetActive(false);
                }
                else
                {
                    GM.relicEffectManager.RemoveRelicEffect(ownedEffect[(int)index][0]);
                    FinishBloodRage();
                }
                break;

            case Data.RelicIndex.Hut:
                GM.data.levelDataBonus.maxSummonA += 3 * (int)plus;
                foreach (var levelData in GM.data.levelDatas)
                    levelData.RefreshBonus();
                GM.shopManager.Refresh();
                break;

            case Data.RelicIndex.House:
                GM.data.levelDataBonus.maxSummonA += 7 * (int)plus;
                foreach (var levelData in GM.data.levelDatas)
                    levelData.RefreshBonus();
                GM.shopManager.Refresh();
                break;

            case Data.RelicIndex.HighRiseBuilding:
                GM.data.levelDataBonus.maxSummonA += 16 * (int)plus;
                foreach (var levelData in GM.data.levelDatas)
                    levelData.RefreshBonus();
                GM.shopManager.Refresh();
                break;

            case Data.RelicIndex.Subsidy:
                if (get)
                {
                    int gold = (int)Math.Round(GM.data.relicDatas[(int)index].n * GM.timeDataManager.goldPerSec);
                    GM.player.StartCoroutine(GM.player.DropCoin(gold, 1));
                }
                break;

            case Data.RelicIndex.Breakthrough:
                if (get) GM.playerData.maxLevel = 18;
                break;

            case Data.RelicIndex.EfficientLearning:
                GM.data.levelDataBonus.levelUpCostM -= 0.4f * plus;
                foreach (var levelData in GM.data.levelDatas)
                    levelData.RefreshBonus();
                GM.shopManager.Refresh();
                break;

            case Data.RelicIndex.InfinitePotential:
                if (get) GM.playerData.maxLevel = 20;
                GM.data.levelDataBonus.levelUpCostM -= 0.5f * plus;
                foreach (var levelData in GM.data.levelDatas)
                    levelData.RefreshBonus();
                GM.shopManager.Refresh();
                if (get)
                {
                    int gold = (int)Math.Round(GM.data.relicDatas[(int)index].n * GM.timeDataManager.goldPerSec);
                    GM.player.StartCoroutine(GM.player.DropCoin(gold, 1));
                }
                break;

            case Data.RelicIndex.StolenTreasure:
                if (get)
                {
                    isStolen = true;
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.RefreshEffectGold(0);
                }
                break;

            case Data.RelicIndex.GoldenGoblin:
                GM.timeDataManager.moreGold += 0.15d * plus;
                if (get)
                {
                    GM.playerSummon.AddSummon(Data.SummonIndex.goblin, 2);
                    GM.shopManager.Refresh();
                }
                break;

            case Data.RelicIndex.BountyHunter:
                bountyHunterM += plus * 0.50f;
                break;

            case Data.RelicIndex.RichTreasureHunter:
                GM.timeDataManager.moreGold += 0.25d * plus;
                bountyHunterM += plus * 1.0f;
                break;

            case Data.RelicIndex.Payback: // case 81
                GM.listControl.flagUpgrade = true;
                break;

            case Data.RelicIndex.Rebirth: // case 82
                if (get) rebirthFlag = 1;
                break;

            case Data.RelicIndex.InfinitePower: // case 83
                GM.listControl.flagUpgrade = true;
                if (get) rebirthFlag = 2;
                break;


            case Data.RelicIndex.TeamUniform: // case 84
                GM.listControl.flagMHU = get;
                mhR = 1.2f;
                mhUnit = GM.listControl.MostHavingUnit(out int num);
                SpecificSummons(mhUnit, damageM, mhR, plus);
                SpecificSummons(mhUnit, hpM, mhR, plus);

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    string mhName = GM.data.summonDatas[mhUnit].star[0].name;
                    relicEffect.RefreshEffectString(mhName, num);
                }
                else GM.relicEffectManager.RemoveRelicEffect(ownedEffect[(int)index][0]);
                break;

            case Data.RelicIndex.LargeFamily: // case 85
                allR = 0.35f;
                AllUnit(plus);
                break;

            case Data.RelicIndex.TribalSociety: // case 86
                GM.listControl.flagMHU = get;
                mhR = 2.0f;
                mhUnit = GM.listControl.MostHavingUnit(out num);
                SpecificSummons(mhUnit, damageM, mhR, plus);
                SpecificSummons(mhUnit, hpM, mhR, plus);

                allR = 0.5f;
                AllUnit(plus);

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    string mhName = GM.data.summonDatas[mhUnit].star[0].name;
                    relicEffect.RefreshEffectString(mhName, num);
                }
                else GM.relicEffectManager.RemoveRelicEffect(ownedEffect[(int)index][0]);
                break;


            case Data.RelicIndex.KratosGodOfPower: // case 86
                GM.listControl.flagMHU = get;
                mhR = 3f;
                mhUnit = GM.listControl.MostHavingUnit(out num);
                SpecificSummons(mhUnit, damageM, mhR, plus);
                SpecificSummons(mhUnit, hpM, mhR, plus);

                allR = 0.7f;
                AllUnit(plus);

                CostSummons(1, hpM, 1.00f, plus);
                CostSummons(2, hpM, 0.75f, plus);
                CostSummons(3, hpM, 0.50f, plus);
                CostSummons(4, hpM, 0.25f, plus);
                CostSummons(1, attackSpeedM, 1.00f, plus);
                CostSummons(2, attackSpeedM, 0.75f, plus);
                CostSummons(3, attackSpeedM, 0.50f, plus);
                CostSummons(4, attackSpeedM, 0.25f, plus);
                CostSummons(1, defenseA, 8, plus);
                CostSummons(2, defenseA, 6, plus);
                CostSummons(3, defenseA, 4, plus);
                CostSummons(4, defenseA, 2, plus);

                StarSummons(2, critA, 40, plus);
                StarSummons(2, critDamageA, 40, plus);
                StarSummons(2, hpM, 0.60f, plus);
                StarSummons(2, defenseM, 0.60f, plus);
                GM.listControl.flagThree = true;
                attM = 0.04f;
                num3star = GetCurrentThree();
                StarSummons(2, damageM, attM_three, plus);

                if (get)
                {
                    isSmallFood = true;
                    SetSmallFood(1 - 0.6f, 1 - 0.4f, 1 - 0.2f, 1 - 0.1f);
                }

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    string mhName = GM.data.summonDatas[mhUnit].star[0].name;
                    relicEffect.RefreshEffectString(mhName, num);

                    var relicEffect_ = ownedEffect[(int)Data.RelicIndex.GoldenPalace].FirstOrDefault();
                    relicEffect_.RefreshEffectPercent(attM_three, num3star);
                }
                else GM.relicEffectManager.RemoveRelicEffect(ownedEffect[(int)index][0]);
                break;

            case Data.RelicIndex.PiggyBank:
                if (get) StartCoroutine(GM.playerData.RelicPiggyBank(3, 0.05f));
                else GM.relicDropsSpawner.AddToPool(index);

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.StartCoroutine(relicEffect.LoopInfinite(3));
                    relicEffect.RefreshEffectGold(0);
                }
                else GM.relicEffectManager.RemoveRelicEffect(ownedEffect[(int)index][0]);
                break;

            case Data.RelicIndex.ThinkAboutItLater:
                GM.shopManager.thinkDiscount = 0.2f;
                if (get) GM.shopManager.RelicThinkAboutItLater(false);
                break;

            case Data.RelicIndex.Restart: // case 89
                //if (get) GM.listControl.SellAllUnit(1.5f); 다시시작은 더이상 모든유닛을 팔지 않는다
                GM.data.levelDataBonus.restartCostM = 2.5f;
                GM.data.levelDataBonus.maxSummonA += 15 * (int)plus;
                isRestart = true;

                foreach (var levelData in GM.data.levelDatas)
                    levelData.RefreshBonus();
                GM.playerData.level = 1;
                GM.playerData.hpOrigin = 50;
                GM.playerData.moveSpeedOrigin = 1.5f * 1.20f;
                GM.playerData.hpA = 200;

                GM.playerData.RelicRefreshPlayerStat();

                GM.shopManager.Refresh();
                break;

            case Data.RelicIndex.EmptyRoom:
                emptyBonus += 0.0125f * plus;
                if (get)
                {
                    isEmptyRelic = true;
                    UpdateEmptyPopulation();
                }
                break;

            case Data.RelicIndex.AbandonedHouse:
                emptyBonus += 0.025f * plus;
                if (get)
                {
                    isEmptyRelic = true;
                    UpdateEmptyPopulation();
                }
                break;

            case Data.RelicIndex.ForgottenRuin:
                emptyBonus += 0.05f * plus;
                if (get)
                {
                    isEmptyRelic = true;
                    UpdateEmptyPopulation();
                }
                break;

            case Data.RelicIndex.AbandonedPlanet:
                emptyBonus += 0.10f * plus;
                if (get)
                {
                    isEmptyRelic = true;
                    UpdateEmptyPopulation();
                }
                break;

            case Data.RelicIndex.ChaosGodOfVoid:
                GM.data.levelDataBonus.maxSummonA += 24 * (int)plus;
                foreach (var levelData in GM.data.levelDatas)
                    levelData.RefreshBonus();
                GM.shopManager.Refresh();

                emptyBonus += 0.15f * plus;

                GM.listControl.flagUpgrade = true;
                if (get)
                {
                    rebirthFlag = 3;
                    isEmptyRelic = true;
                    UpdateEmptyPopulation();
                }
                break;

            case Data.RelicIndex.ExcavatingRelics:
                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.StartCoroutine(relicEffect.LoopRelic(180, 3));
                    relicEffect.RefreshEffectInfo(3);
                }
                break;

            case Data.RelicIndex.FragmentDiscount:
                if (get)
                {
                    fragmentDiscount = 0.2f;
                    GM.data.relicDatas[(int)Data.RelicIndex.SmallRelicFragments].dropNum *= 3;
                    GM.data.relicDatas[(int)Data.RelicIndex.GreenRelicFragments].dropNum *= 3;
                    GM.data.relicDatas[(int)Data.RelicIndex.BlueRelicsFragments].dropNum *= 3;
                }
                break;

            case Data.RelicIndex.FragmentShop:
                if (get)
                {
                    GM.shopManager.pRelicM = 2;
                }
                break;

            case Data.RelicIndex.RelicExpert:
                if (get)
                {
                    ExcavatingRelic();

                    GM.shopManager.pRelicM = 3;

                    fragmentDiscount = 0.3f;
                    GM.data.relicDatas[(int)Data.RelicIndex.SmallRelicFragments].dropNum *= 4;
                    GM.data.relicDatas[(int)Data.RelicIndex.GreenRelicFragments].dropNum *= 4;
                    GM.data.relicDatas[(int)Data.RelicIndex.BlueRelicsFragments].dropNum *= 4;

                    GM.data.relicDatas[(int)Data.RelicIndex.SmallRelicFragments].dropNum /= 3;
                    GM.data.relicDatas[(int)Data.RelicIndex.GreenRelicFragments].dropNum /= 3;
                    GM.data.relicDatas[(int)Data.RelicIndex.BlueRelicsFragments].dropNum /= 3;
                }
                break;

            case Data.RelicIndex.GreenAlchemy:
                if (get)
                {
                    StartCoroutine(GetRelicAlchemy(Data.RelicIndex.SmallRelicFragments));
                    GetRelic(index, false);
                }
                break;

            case Data.RelicIndex.BlueAlchemy:
                if (get)
                {
                    StartCoroutine(GetRelicAlchemy(Data.RelicIndex.GreenRelicFragments));
                    GetRelic(index, false);
                }
                break;

            case Data.RelicIndex.StrangeSeeds:
                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.StartCoroutine(relicEffect.WaitingRelic((int)(180 * demterGrowM)));
                    relicEffect.RefreshEffectInfo();
                }
                break;

            case Data.RelicIndex.StrangeSaplings:
                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.StartCoroutine(relicEffect.LoopRelic((int)(60 * demterGrowM), 4));
                    relicEffect.RefreshEffectInfo(4);
                }
                break;

            case Data.RelicIndex.UnripenedFruit:
                if (get)
                {
                    int gold = (int)Math.Round(GM.data.relicDatas[(int)index].n * GM.timeDataManager.goldPerSec);
                    int bonusAmount = UnityEngine.Random.Range(10, 20 + 1);
                    int bonus = UnityEngine.Random.Range(0, 6); // 공격력, 공속, 체력, 방어력, 이속, 치명타

                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.StartCoroutine(relicEffect.WaitingRelic((int)(240 * demterGrowM)));
                    string str = Util.IntToBonus(bonus) + $" {bonusAmount}%\n";
                    relicEffect.RefreshEffectInfo(str, true, gold);
                    relicEffect.MemorizeFruit(gold, bonusAmount, bonus);
                }
                break;

            case Data.RelicIndex.WellRipenedFruit:
                if (get)
                {
                    int gold = (int)Math.Round(GM.data.relicDatas[(int)index].n * GM.timeDataManager.goldPerSec);
                    int bonusAmount = UnityEngine.Random.Range(20, 30 + 1);
                    int bonus = UnityEngine.Random.Range(0, 6); // 공격력, 공속, 체력, 방어력, 이속, 치명타

                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.StartCoroutine(relicEffect.LoopInfinite(2));
                    string canHarvest = "클릭!";
                    relicEffect.RefreshEffectString(canHarvest);
                    string str = Util.IntToBonus(bonus) + $" {bonusAmount}%\n";
                    relicEffect.RefreshEffectInfo(str, true, gold);
                    relicEffect.MemorizeFruit(gold, bonusAmount, bonus);
                }
                break;
        }
    }
}
