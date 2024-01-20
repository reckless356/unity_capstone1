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

        // 0.1초 딜레이를 줘서 get과 loss가 겹치지 않게
        yield return Util.wait01Sec;

        for (int i = 0; i < formula.Count - 1; i++)
        {
            // 이번 재료가 몇개 필요한지
            List<int> cur = formula.FindAll(item => item == formula[i]);

            // 재료가 충분하지 않으면 실패
            if (ownedRelic[formula[i]] < cur.Count) yield break;
        }

        // 조합 성공
        for (int i = 0; i < formula.Count - 1; i++)
        {
            // 재료를 모두 잃고
            GetRelic((Data.RelicIndex)formula[i], false);
        }

        GM.relicCombiner.CombineRelics(formula);
    }

    /// <summary> 해당 유물의 조합식, 조합결과를 담은 리스트를 반환 </summary>
    public List<int> GetCombineFormula(Data.RelicIndex index)
    {
        List<int> formula = GM.data.relicDatas[(int)index].combines;
        List<int> combineRet = new List<int>();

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
        GetRelic(index, true);
        yield return Util.wait01Sec;
        GetRelic(index, true);
    }

    public void GetRelic(Data.RelicIndex index, bool get, bool dontRemove = false)
    {
        if ((int)index < 0 || (int)index >= Data.relicIndexCount) print($"Get Range Over : {index}");

        if (get)
        {
            // 먹었다면 드랍 풀에서 1개 제거, 파편 제외, 조합으로 얻어진 유물 제외, 축복 제외
            // if (index != Data.RelicIndex.SmallRelicFragments && index != Data.RelicIndex.GreenRelicFragments
            // && index != Data.RelicIndex.BlueRelicsFragments && !dontRemove && !GM.data.relicDatas[(int)index].IsGodsBless())
            //     GM.relicDropsSpawner.RemoveToPool(index);

            if (!dontRemove)
                GM.relicDropsSpawner.RemoveToPool(index);

            ownedRelic[(int)index] += 1;
            GM.endingControl.relicNum++;
        }
        else ownedRelic[(int)index] -= 1;

        StartCoroutine(CheckCombineFormula(index));

        ApplyRelic(index, get);
        if (get)
        {
            var relicData = GM.data.relicDatas[(int)index];

            // 상점에서 구매하는 빼앗긴보물은 상점 정보를 따라야함
            if (dontRemove && index == Data.RelicIndex.StolenTreasure)
            {
                GM.data.relicDatas[(int)index].infoI = stolenShopInfo;
                GM.data.relicDatas[(int)index].isInfoFixed = true;
            }
            // 저축 유물은 n을 고정하지 않아야함
            else if (!(index == Data.RelicIndex.SavingsBank || index == Data.RelicIndex.InvestmentGenius || index == Data.RelicIndex.HermesGodOfCommerce))
                relicData.RefreshInfoN();
        }

        if (get)
        {
            //print($"Get Relic {index}");
            GM.getRelicEffect.AddRelic((int)index);
        }
        //else print($"Loss Relic {index}");

        GM.shopManager.Refresh();
    }

    public void ApplyRelic(Data.RelicIndex index, bool get)
    {
        List<float> param = GM.data.relicDatas[(int)index].param;
        List<float> param2 = GM.data.relicDatas[(int)index].param2;
        List<float> param3 = GM.data.relicDatas[(int)index].param3;
        if (param2 == null)
        {
            GM.data.relicDatas[(int)index].param2 = param.ToList();
            param2 = GM.data.relicDatas[(int)index].param2;
        }
        if (param3 == null)
        {
            GM.data.relicDatas[(int)index].param3 = param.ToList();
            param3 = GM.data.relicDatas[(int)index].param3;
        }

        int ownedNum = ownedRelic[(int)index];

        // 두번째 매개변수가 false라면 유물을 잃는 것
        // ex) 정보를 갱신해야 할때, 조합 재료로 쓰여서 조합되었을때
        float plus = get ? 1 : -1;

        switch (index)
        {
            case Data.RelicIndex.WindBoots: // case 3
                AllSummons(moveSpeedM, param[0], plus);
                break;
            case Data.RelicIndex.WindGloves: // case 4
                AllSummons(attackSpeedM, param[0], plus);
                break;
            case Data.RelicIndex.ProtectionOfWind: // case 5
                AllSummons(attackSpeedM, param[0], plus);
                AllSummons(moveSpeedM, param[1], plus);
                break;
            case Data.RelicIndex.HeartJelly: // case 6
                AllSummons(hpM, param[0], plus);
                break;
            case Data.RelicIndex.HeartDiamond: // case 7
                AllSummons(hpM, param[0], plus);
                if (get)
                {
                    int gold = (int)Math.Round(GM.data.relicDatas[(int)index].n * GM.timeDataManager.goldPerSec);
                    GM.player.StartCoroutine(GM.player.DropCoin(gold, 1));
                }
                break;
            case Data.RelicIndex.BraceletOfLife: // case 8
                AllSummons(regenM, param[0], plus);
                if (get)
                {
                    GM.playerSummon.AddSummon(Data.SummonIndex.slime, 2);
                    GM.shopManager.Refresh();
                }
                break;
            case Data.RelicIndex.ProtectionOfLife: // case 9
                AllSummons(hpM, param[0], plus);
                AllSummons(regenM, param[0], plus);
                break;
            case Data.RelicIndex.WoodenSword: // case 10
                AllSummons(damageM, param[0], plus);
                break;
            case Data.RelicIndex.LongSword: // case 11
                AllSummons(damageM, param[0], plus);
                break;
            case Data.RelicIndex.Excalibur: // case 12
                AllSummons(damageM, param[0], plus);
                break;
            case Data.RelicIndex.Needle: // case 13
                AllSummons(atk6M, param[0], plus);
                break;
            case Data.RelicIndex.Spear: // case 14
                AllSummons(atk6M, param[0], plus);
                break;
            case Data.RelicIndex.SpearOfLonginus: // case 15
                AllSummons(atk6M, param[0], plus);
                break;
            case Data.RelicIndex.WoodenShield: // case 16
                AllSummons(defenseA, param[0], plus);
                break;
            case Data.RelicIndex.SteelShield: // case 17
                AllSummons(defenseA, param[0], plus);
                AllSummons(defenseM, param[1], plus);
                break;
            case Data.RelicIndex.Aegis: // case 18
                AllSummons(defenseA, param[0], plus);
                AllSummons(defenseM, param[1], plus);
                break;
            case Data.RelicIndex.AresGodOfWar: // case 19
                AllSummons(damageM, param[0], plus);
                AllSummons(atk6M, param[1], plus);
                AllSummons(defenseA, param[2], plus);
                AllSummons(defenseM, param[3], plus);

                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.AressLoot, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.AressSword, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.AressNegotiation, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.AressLoot, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.AressSword, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.AressNegotiation, 2);
                break;
            case Data.RelicIndex.RubberHammer: // case 20
                TypeSummons(Data.SummonType.melee, powerM, param[0], plus);
                TypeSummons(Data.SummonType.melee, attackAreaM, param[1], plus);
                break;
            case Data.RelicIndex.RubberArrow: // case 21
                TypeSummons(Data.SummonType.ranger, powerM, param[0], plus);
                TypeSummons(Data.SummonType.ranger, attackAreaM, param[1], plus);
                break;
            case Data.RelicIndex.ElasticEquipment: // case 22
                TypeSummons(Data.SummonType.melee, powerM, param[0], plus);
                TypeSummons(Data.SummonType.ranger, powerM, param[1], plus);
                TypeSummons(Data.SummonType.flight, powerM, param[2], plus);
                AllSummons(attackAreaM, param[3], plus);
                break;
            case Data.RelicIndex.LaserPointer: // case 23
                AllSummons(critA, param[0], plus);
                break;
            case Data.RelicIndex.SniperScope: // case 24
                AllSummons(critDamageA, param[0], plus);
                break;
            case Data.RelicIndex.Sniper: // case 25
                AllSummons(critA, param[0], plus);
                AllSummons(critDamageA, param[0], plus);
                break;
            case Data.RelicIndex.GoldenCollector: // case 26
                GM.listControl.flagThree = true;
                attM = param[0];
                int num3star = GetCurrentThree();
                StarSummons(2, atk5M, attM_three, plus);

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.RefreshEffectPercent(attM_three, num3star);
                }
                else GM.relicEffectManager.RemoveRelicEffect(ownedEffect[(int)index][0]);
                break;
            case Data.RelicIndex.GoldenSword: // case 27
                StarSummons(2, critA, param[0], plus);
                StarSummons(2, critDamageA, param[0], plus);
                break;
            case Data.RelicIndex.GoldenArmor: // case 28
                StarSummons(2, hpM, param[0], plus);
                StarSummons(2, defenseM, param[0], plus);
                break;
            case Data.RelicIndex.GoldenPalace: // case 29
                StarSummons(2, hpM, param[0], plus);
                StarSummons(2, defenseM, param[0], plus);
                StarSummons(2, critA, param[1], plus);
                StarSummons(2, critDamageA, param[1], plus);
                GM.listControl.flagThree = true;
                attM = param[2];
                num3star = GetCurrentThree();
                StarSummons(2, atk5M, attM_three, plus);

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.RefreshEffectPercent(attM_three, num3star);
                }
                break;
            case Data.RelicIndex.Vanguard: // case 30
                TypeSummons(Data.SummonType.melee, hpM, param[0], plus);
                TypeSummons(Data.SummonType.melee, defenseM, param[0], plus);
                break;
            case Data.RelicIndex.Latecomers: // case 31
                TypeSummons(Data.SummonType.ranger, attackSpeedM, param[0], plus);
                break;
            case Data.RelicIndex.Scout: // case 32
                TypeSummons(Data.SummonType.flight, moveSpeedM, param[0], plus);
                TypeSummons(Data.SummonType.flight, critA, param[0] * 100, plus);
                break;
            case Data.RelicIndex.PerfectTeamWork: // case 33
                AllSummons(hpM, param[0], plus);
                AllSummons(defenseM, param[0], plus);
                AllSummons(critA, param[1], plus);
                AllSummons(moveSpeedM, param[0], plus);
                AllSummons(attackSpeedM, param[0], plus);
                break;

            case Data.RelicIndex.NikeGoddessOfVictory:
                TypeSummons(Data.SummonType.melee, powerM, param[0], plus);
                TypeSummons(Data.SummonType.ranger, powerM, param[0], plus);
                TypeSummons(Data.SummonType.flight, powerM, param[0], plus);
                AllSummons(critDamageA, param[1], plus);
                AllSummons(attackAreaM, param[2], plus);

                AllSummons(hpM, param[3], plus);
                AllSummons(defenseM, param[3], plus);
                AllSummons(moveSpeedM, param[3], plus);
                AllSummons(attackSpeedM, param[3], plus);

                AllSummons(critA, param[4], plus);

                isNike = true;

                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.NikesReward, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.NikesTraning, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.NikesCelebration, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.NikesReward, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.NikesTraning, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.NikesCelebration, 2);
                break;

            case Data.RelicIndex.SmallGiant: // case 34
                CostSummons(1, hpM, param[0], plus);
                CostSummons(2, hpM, param[1], plus);
                CostSummons(3, hpM, param[2], plus);
                CostSummons(1, modifierA, param[0], plus);
                CostSummons(2, modifierA, param[1], plus);
                CostSummons(3, modifierA, param[2], plus);
                break;
            case Data.RelicIndex.SmallArmor: // case 35
                CostSummons(1, defenseA, param[0], plus);
                CostSummons(2, defenseA, param[1], plus);
                CostSummons(3, defenseA, param[2], plus);
                break;
            case Data.RelicIndex.SmallFood: // case 36
                if (get)
                {
                    isSmallFood = true;
                    SetSmallFood(1 - param[0], 1 - param[1], 1 - param[2], 1);
                }
                break;

            case Data.RelicIndex.DwarfCountry: // case 37
                CostSummons(1, hpM, param[0], plus);
                CostSummons(2, hpM, param[1], plus);
                CostSummons(3, hpM, param[2], plus);
                CostSummons(1, modifierA, param[0], plus);
                CostSummons(2, modifierA, param[1], plus);
                CostSummons(3, modifierA, param[2], plus);
                CostSummons(1, defenseA, param[3], plus);
                CostSummons(2, defenseA, param[4], plus);
                CostSummons(3, defenseA, param[5], plus);
                if (get)
                {
                    isSmallFood = true;
                    SetSmallFood(1 - param[6], 1 - param[7], 1 - param[8], 1);
                }
                break;

            case Data.RelicIndex.SummoningRitual: // case 38
                if (get)
                {
                    for (int i = 0; i < (int)param[0]; i++)
                    {
                        GM.listControl.KillRandomUnit();
                    }
                    GM.playerData.hpM -= param[1] * plus;
                    GM.playerData.RelicRefreshPlayerStat();

                    GM.listControl.GetRandom3StarUnit((int)param[2] - 1);
                }
                break;

            case Data.RelicIndex.Guv: // case 39
                //GM.listControl.flagMVU = true;
                mvR = param[0];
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
                mvR = param[0];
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
                isZeus = true;
                mvR = param[0];
                IndexSummons(mvUnit, damageM, mvR, plus);
                IndexSummons(mvUnit, attackSpeedM, mvR, plus);
                IndexSummons(mvUnit, hpM, mvR, plus);
                IndexSummons(mvUnit, defenseM, mvR, plus);
                IndexSummons(mvUnit, critA, mvR * 100, plus);
                IndexSummons(mvUnit, moveSpeedM, mvR, plus);
                UpdateMVUnit(mvUnit);

                if (get) GM.playerData.maxLevel = (int)param[1];
                GM.data.levelDataBonus.levelUpCostM -= param[2] * plus;
                foreach (var levelData in GM.data.levelDatas)
                    levelData.RefreshBonus();
                GM.shopManager.Refresh();
                if (get)
                {
                    int gold = (int)Math.Round(GM.data.relicDatas[(int)index].n * GM.timeDataManager.goldPerSec);
                    GM.player.StartCoroutine(GM.player.DropCoin(gold, 1));
                }

                GM.timeDataManager.moreGold += param[3] * plus;
                bountyHunterM += plus * param[4];

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    string mvStr = GM.data.summonDatas[mvUnit / 3].star[0].name;
                    int star = mvUnit % 3 + 1;
                    mvStr += $" {star}성";
                    relicEffect.RefreshEffectString(mvStr.Replace("\r", ""));

                    // 빼앗긴 보물 중지
                    var lastEffect = ownedEffect[(int)Data.RelicIndex.StolenTreasure].FirstOrDefault();
                    if (lastEffect)
                        GM.relicEffectManager.RemoveRelicEffect(lastEffect);
                }
                else GM.relicEffectManager.RemoveRelicEffect(ownedEffect[(int)index][0]);

                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.ZeussMajesty, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.ZeussPower, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.ZeussPeek, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.ZeussMajesty, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.ZeussPower, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.ZeussPeek, 2);
                break;

            case Data.RelicIndex.HalfFreeCoupon:
                if (get)
                {
                    isFreeCoupon = true;
                    freeCouponPercent = param[0];
                }
                break;

            case Data.RelicIndex.FreeChances:
                if (get)
                {
                    GM.shopManager.freeReroll += (int)param[0];
                    GM.shopManager.Refresh();
                }
                break;

            case Data.RelicIndex.Resection:
                if (get)
                {
                    GM.shopManager.isResection = true;
                    GM.shopManager.resectionPercent = param[0];
                }
                break;

            case Data.RelicIndex.LargeShoppingMall:
                if (get)
                {
                    isFreeCoupon = true;
                    freeCouponPercent = param[0];
                    GM.shopManager.isResection = true;
                    GM.shopManager.resectionPercent = param[1];
                    GM.shopManager.freeReroll += (int)param[2];
                    GM.shopManager.Refresh();
                }
                break;

            case Data.RelicIndex.SummonDiscount:
                summonDiscount += param[0] * plus;
                relicDiscount -= param[1] * plus;
                if (get)
                {
                    isDiscount = true;
                    GM.shopManager.Refresh();
                }
                break;

            case Data.RelicIndex.RelicDiscount:
                relicDiscount += param[0] * plus;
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
                    firstDiscount = param[0];
                    GM.shopManager.Refresh();
                }
                break;

            case Data.RelicIndex.SpecialDiscountEvent:
                summonDiscount += param[0] * plus;
                relicDiscount += param[0] * plus;
                if (get)
                {
                    isDiscount = true;
                    firstDiscount = param[1];
                    GM.shopManager.Refresh();
                }
                break;

            case Data.RelicIndex.Thrifty: // case 49
                GM.listControl.sellPercent = param[0];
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
                int interestDelay = (int)param[0];
                if (get)
                {
                    // 이자 코루틴 시작
                    StartCoroutine(GM.playerData.RelicInterest(interestDelay, (int)param[1], 0));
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
                interestDelay = (int)param[0];
                if (get)
                {
                    // 이자 코루틴 시작
                    StartCoroutine(GM.playerData.RelicInterest(interestDelay, (int)param[1], 1));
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
                if (get)
                {
                    isFreeCoupon = true;
                    GM.shopManager.isResection = true;
                    isDiscount = true;
                    freeCouponPercent = param[0];
                    GM.shopManager.resectionPercent = param[1];
                    GM.shopManager.freeReroll += (int)param[2];
                    firstDiscount = param[4];
                }

                summonDiscount += param[3] * plus;
                relicDiscount += param[3] * plus;

                interestDelay = (int)param[5];
                if (get)
                {
                    // 이자 코루틴 시작
                    StartCoroutine(GM.playerData.RelicInterest(interestDelay, (int)param[6], 2));
                }
                GM.listControl.sellPercent = param[7];

                if (get)
                {
                    GM.shopManager.Refresh();
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.StartCoroutine(relicEffect.LoopRelic(interestDelay));
                    relicEffect.RefreshEffectInfo((int)(GM.data.relicDatas[(int)index].n * GM.timeDataManager.goldPerSec));
                }
                else GM.relicEffectManager.RemoveRelicEffect(ownedEffect[(int)index][0]);

                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.HermessMercenaries, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.HermessArmor, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.HermessWeapons, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.HermessTactics, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.HermessMercenaries, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.HermessArmor, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.HermessWeapons, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.HermessTactics, 2);
                break;

            case Data.RelicIndex.Voracity:
                GM.playerData.hpM += param[0] * plus;
                GM.playerData.RelicRefreshPlayerStat();

                if (get) GetRelic(Data.RelicIndex.WellRipenedFruit, true);
                break;

            case Data.RelicIndex.Trot:
                GM.playerData.moveSpeedM += param[0] * plus;
                GM.playerData.RelicRefreshPlayerStat();
                break;

            case Data.RelicIndex.HealthyBody:
                GM.playerData.hpM += param[0] * plus;
                GM.playerData.moveSpeedM += param[0] * plus;
                GM.playerData.RelicRefreshPlayerStat();
                break;

            case Data.RelicIndex.DemterGoddessOfEarth:
                AllSummons(attackSpeedM, param[0], plus);
                AllSummons(moveSpeedM, param[1], plus);
                AllSummons(hpM, param[2], plus);
                AllSummons(regenM, param[2], plus);

                GM.playerData.hpM += param[3] * plus;
                GM.playerData.moveSpeedM += param[4] * plus;
                GM.playerData.RelicRefreshPlayerStat();

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.StartCoroutine(relicEffect.LoopRelic((int)param[5], 99));
                    relicEffect.RefreshEffectInfo(0);

                    demterGrowM = param[6];

                    GM.relicDropsSpawner.AddToPool(Data.RelicIndex.DemtersGrowth, 2);
                    GM.relicDropsSpawner.AddToPool(Data.RelicIndex.DemtersWind, 2);
                    GM.relicDropsSpawner.AddToPool(Data.RelicIndex.DemtersFlow, 2);
                    GM.relicDropsSpawner.AddToPool(Data.RelicIndex.DemtersGrowth, 2);
                    GM.relicDropsSpawner.AddToPool(Data.RelicIndex.DemtersWind, 2);
                }
                break;


            case Data.RelicIndex.SilverMine:
                if (get)
                {
                    if (!isSilverMining) StartCoroutine(SilverMine((int)param[0], (int)param[1]));
                }
                else isSilverMining = false;

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.StartCoroutine(relicEffect.LoopRelic((int)param[0]));
                }
                else GM.relicEffectManager.RemoveRelicEffect(ownedEffect[(int)index][0]);
                break;

            case Data.RelicIndex.GoldenMine:
                if (get)
                {
                    if (!isGoldenMining) StartCoroutine(GoldenMine((int)param[0], (int)param[1]));
                }
                else isGoldenMining = false;

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.StartCoroutine(relicEffect.LoopRelic((int)param[0]));
                }
                else GM.relicEffectManager.RemoveRelicEffect(ownedEffect[(int)index][0]);
                break;

            case Data.RelicIndex.Larger:
                GM.timeDataManager.moreHp += param[0] * plus;
                GM.timeDataManager.moreGold += param[1] * plus;
                break;

            case Data.RelicIndex.More:
                GM.timeDataManager.moreSpawn += param[0] * plus;
                GM.timeDataManager.moreGold += param[1] * plus;
                break;

            case Data.RelicIndex.Stronger:
                GM.timeDataManager.moreDMGDEF += param[0] * plus;
                GM.timeDataManager.moreGold += param[1] * plus;
                break;

            case Data.RelicIndex.EndlessTrials:
                GM.timeDataManager.moreHp += param[0] * plus;
                GM.timeDataManager.moreSpawn += param[1] * plus;
                GM.timeDataManager.moreDMGDEF += param[2] * plus;
                GM.timeDataManager.moreGold += param[3] * plus;
                break;

            case Data.RelicIndex.VampiresTeeth:
                TypeSummons(Data.SummonType.melee, lifeStealA, param[0], plus);
                TypeSummons(Data.SummonType.melee, critDamageA, param[1], plus);
                break;

            case Data.RelicIndex.BloodRage:
                if (get)
                {
                    canBloodRage = true;
                    bloodRageIndex = index;
                    bloodRageDuration = (int)param[0];
                    bloodRageAttackSpeed = param[1];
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
                TypeSummons(Data.SummonType.melee, lifeStealA, param[0], plus);
                TypeSummons(Data.SummonType.melee, critDamageA, param[1], plus);
                if (get)
                {
                    canBloodRage = true;
                    bloodRageIndex = index;
                    bloodRageDuration = (int)param[2];
                    bloodRageAttackSpeed = param[3];
                    bloodRageLifeSteal = (int)param[4];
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
                    legacyPercent = param[0];
                }
                break;

            case Data.RelicIndex.RevengeOfTheSameRace: // case 67
                if (get)
                {
                    isRevenge = true;
                    revengeCritA = (int)param[0];
                    revengeMax = (int)param[1];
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
                    revengeCritA = (int)param[0];
                    revengeMax = (int)param[1];
                    legacyPercent = param[2];
                    isRevenge = true;
                }
                break;

            case Data.RelicIndex.NemesisGodOfRevenge: // case 69
                TypeSummons(Data.SummonType.melee, lifeStealA, param[0], plus);
                TypeSummons(Data.SummonType.melee, critDamageA, param[1], plus);

                if (get)
                {
                    canBloodRage = true;
                    bloodRageIndex = index;
                    bloodRageDuration = (int)param[2];
                    bloodRageAttackSpeed = param[3];
                    bloodRageLifeSteal = (int)param[4];

                    revengeCritA = (int)param[5];
                    revengeMax = (int)param[6];
                    legacyPercent = param[7];
                    isLegacy = true;
                    isRevenge = true;

                    isBloodyCoin = true;
                }

                GM.timeDataManager.moreHp += param[8] * plus;
                GM.timeDataManager.moreSpawn += param[9] * plus;
                GM.timeDataManager.moreDMGDEF += param[10] * plus;
                GM.timeDataManager.moreGold += param[11] * plus;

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

                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.NemesissSacrifice, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.NemesissBerserk, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.NemesissRage, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.NemesissSacrifice, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.NemesissBerserk, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.NemesissRage, 2);
                break;

            case Data.RelicIndex.Hut:
                GM.data.levelDataBonus.maxSummonA += (int)param[0] * (int)plus;
                foreach (var levelData in GM.data.levelDatas)
                    levelData.RefreshBonus();
                GM.shopManager.Refresh();
                break;

            case Data.RelicIndex.House:
                GM.data.levelDataBonus.maxSummonA += (int)param[0] * (int)plus;
                foreach (var levelData in GM.data.levelDatas)
                    levelData.RefreshBonus();
                GM.shopManager.Refresh();
                break;

            case Data.RelicIndex.HighRiseBuilding:
                GM.data.levelDataBonus.maxSummonA += (int)param[0] * (int)plus;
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
                if (get) GM.playerData.maxLevel = (int)param[0];
                break;

            case Data.RelicIndex.EfficientLearning:
                GM.data.levelDataBonus.levelUpCostM -= param[0] * plus;
                foreach (var levelData in GM.data.levelDatas)
                    levelData.RefreshBonus();
                GM.shopManager.Refresh();
                break;

            case Data.RelicIndex.InfinitePotential:
                if (get) GM.playerData.maxLevel = (int)param[0];
                GM.data.levelDataBonus.levelUpCostM -= param[1] * plus;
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
                    relicEffect.RefreshEffectInfo(GM.bossSpawner.eliteIndex + 2);
                }
                break;

            case Data.RelicIndex.GoldenGoblin:
                GM.timeDataManager.moreGold += param[0] * plus;
                if (get)
                {
                    GM.playerSummon.AddSummon(Data.SummonIndex.goblin, 2);
                    GM.shopManager.Refresh();
                }
                break;

            case Data.RelicIndex.BountyHunter:
                bountyHunterM += plus * param[0];
                break;

            case Data.RelicIndex.RichTreasureHunter:
                GM.timeDataManager.moreGold += param[0] * plus;
                bountyHunterM += plus * param[1];
                break;

            case Data.RelicIndex.Payback: // case 81
                GM.listControl.isPayback = true;
                GM.listControl.paybackPercent = param[0];
                break;

            case Data.RelicIndex.Rebirth: // case 82
                if (get) rebirthFlag = 1;
                break;

            case Data.RelicIndex.InfinitePower: // case 83
                GM.listControl.isPayback = true;
                GM.listControl.paybackPercent = param[0];
                if (get) rebirthFlag = 2;
                break;


            case Data.RelicIndex.TeamUniform: // case 84
                GM.listControl.flagMHU = get;
                mhR = param[0];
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
                allR = param[0];
                AllUnit(plus);
                break;

            case Data.RelicIndex.TribalSociety: // case 86
                GM.listControl.flagMHU = get;
                mhR = param[0];
                mhUnit = GM.listControl.MostHavingUnit(out num);
                SpecificSummons(mhUnit, damageM, mhR, plus);
                SpecificSummons(mhUnit, hpM, mhR, plus);

                allR = param[1];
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
                StarSummons(2, hpM, param[0], plus);
                StarSummons(2, defenseM, param[0], plus);
                StarSummons(2, critA, param[1], plus);
                StarSummons(2, critDamageA, param[1], plus);

                attM = param[2];

                CostSummons(1, hpM, param[3], plus);
                CostSummons(2, hpM, param[4], plus);
                CostSummons(3, hpM, param[5], plus);
                CostSummons(4, hpM, param[6], plus);
                CostSummons(1, modifierA, param[3], plus);
                CostSummons(2, modifierA, param[4], plus);
                CostSummons(3, modifierA, param[5], plus);
                CostSummons(4, modifierA, param[6], plus);
                CostSummons(1, defenseA, param[7], plus);
                CostSummons(2, defenseA, param[8], plus);
                CostSummons(3, defenseA, param[9], plus);
                CostSummons(4, defenseA, param[10], plus);

                if (get)
                {
                    isSmallFood = true;
                    SetSmallFood(1 - param[11], 1 - param[12], 1 - param[13], 1 - param[14]);
                }

                allR = param[15];
                AllUnit(plus);

                GM.listControl.flagMHU = get;
                mhR = param[16];
                mhUnit = GM.listControl.MostHavingUnit(out num);
                SpecificSummons(mhUnit, damageM, mhR, plus);
                SpecificSummons(mhUnit, hpM, mhR, plus);

                GM.listControl.flagThree = true;
                num3star = GetCurrentThree();
                StarSummons(2, atk5M, attM_three, plus);

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    string mhName = GM.data.summonDatas[mhUnit].star[0].name;
                    relicEffect.RefreshEffectString(mhName, num);

                    var relicEffect_ = ownedEffect[(int)Data.RelicIndex.GoldenPalace].FirstOrDefault();
                    relicEffect_.RefreshEffectPercent(attM_three, num3star);
                }
                else GM.relicEffectManager.RemoveRelicEffect(ownedEffect[(int)index][0]);

                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.KratossUnderdog, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.KratossMediator, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.KratossMaster, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.KratossUnderdog, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.KratossMediator, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.KratossMaster, 2);
                break;

            case Data.RelicIndex.PiggyBank:
                if (get) StartCoroutine(GM.playerData.RelicPiggyBank((int)param[0], param[1], param[2]));
                else GM.relicDropsSpawner.AddToPool(index);

                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.StartCoroutine(relicEffect.LoopInfinite((int)param[0]));
                    relicEffect.RefreshEffectGold(0);
                }
                else GM.relicEffectManager.RemoveRelicEffect(ownedEffect[(int)index][0]);
                break;

            case Data.RelicIndex.ThinkAboutItLater:
                GM.shopManager.thinkAboutRelicNum = (int)param[0];
                GM.shopManager.thinkDiscount = param[1];
                if (get) GM.shopManager.RelicThinkAboutItLater(false);
                break;

            case Data.RelicIndex.Restart: // case 89
                if (get)
                {
                    restartLevel += (int)param[0];
                    restartFoodM -= param[1];
                    restartDiscount *= param[2];
                    restartSummons *= (int)param[3];
                    if (restartLevel < 10) GM.relicDropsSpawner.AddToPool(Data.RelicIndex.Restart);
                }

                // GM.playerData.level = (int)param[0]; 다시시작이 더이상 레벨을 초기화하지 않음
                // GM.data.levelDataBonus.maxSummonA += (int)param[1] * (int)plus;
                // GM.playerData.hpA = (int)param[2];
                // GM.playerData.hpOrigin = 50;
                // GM.playerData.moveSpeedOrigin = 1.5f * (1 + param[3]);
                // GM.data.levelDataBonus.restartCostM = param[4];
                // GM.data.levelDataBonus.rerollCostM = param[4];
                // restartMax = (int)param[5];

                // foreach (var levelData in GM.data.levelDatas)
                //     levelData.RefreshBonus();
                // GM.playerData.RelicRefreshPlayerStat();
                // GM.shopManager.Refresh();
                break;

            case Data.RelicIndex.EmptyRoom:
                emptyBonus += param[0] * plus;
                if (get)
                {
                    isEmptyRelic = true;
                    UpdateEmptyPopulation();
                }
                break;

            case Data.RelicIndex.AbandonedHouse:
                emptyBonus += param[0] * plus;
                if (get)
                {
                    isEmptyRelic = true;
                    UpdateEmptyPopulation();
                }
                break;

            case Data.RelicIndex.ForgottenRuin:
                emptyBonus += param[0] * plus;
                if (get)
                {
                    isEmptyRelic = true;
                    UpdateEmptyPopulation();
                }
                break;

            case Data.RelicIndex.AbandonedPlanet:
                emptyBonus += param[0] * plus;
                if (get)
                {
                    isEmptyRelic = true;
                    UpdateEmptyPopulation();
                }
                break;

            case Data.RelicIndex.ChaosGodOfVoid:
                GM.data.levelDataBonus.maxSummonA += (int)param[0] * (int)plus;
                foreach (var levelData in GM.data.levelDatas)
                    levelData.RefreshBonus();
                GM.shopManager.Refresh();

                emptyBonus += param[1] * plus;

                GM.listControl.isPayback = true;
                GM.listControl.paybackPercent = param[2];

                if (get)
                {
                    rebirthFlag = 3;
                    isEmptyRelic = true;
                    UpdateEmptyPopulation();
                }

                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.ChaossSpace, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.ChaossIllusion, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.ChaossEternity, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.ChaossSpace, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.ChaossIllusion, 2);
                GM.relicDropsSpawner.AddToPool(Data.RelicIndex.ChaossEternity, 2);
                break;

            case Data.RelicIndex.ExcavatingFragments:
                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.StartCoroutine(relicEffect.LoopRelic((int)param[0], (int)param[1]));
                    relicEffect.RefreshEffectInfo(3);
                }
                break;

            case Data.RelicIndex.BrokenFragments:
                if (get)
                {
                    GM.data.relicDatas[(int)Data.RelicIndex.SmallRelicFragments].dropNum *= (int)param[0];
                    GM.data.relicDatas[(int)Data.RelicIndex.GreenRelicFragments].dropNum *= (int)param[0];
                    GM.data.relicDatas[(int)Data.RelicIndex.BlueRelicsFragments].dropNum *= (int)param[0];
                    fragmentDiscount = param[1];
                }
                break;

            case Data.RelicIndex.RelicShop:
                if (get)
                {
                    GM.shopManager.pRelicM = (int)param[0];
                }
                break;

            case Data.RelicIndex.RelicExpert:
                if (get)
                {
                    ExcavatingRelic();

                    GM.shopManager.pRelicM = (int)param[0];

                    GM.data.relicDatas[(int)Data.RelicIndex.SmallRelicFragments].dropNum *= (int)param[1];
                    GM.data.relicDatas[(int)Data.RelicIndex.GreenRelicFragments].dropNum *= (int)param[1];
                    GM.data.relicDatas[(int)Data.RelicIndex.BlueRelicsFragments].dropNum *= (int)param[1];
                    fragmentDiscount = param[2];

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
                    relicEffect.StartCoroutine(relicEffect.WaitingRelic(Mathf.RoundToInt(param[0] / demterGrowM)));
                    relicEffect.RefreshEffectInfo();
                }
                break;

            case Data.RelicIndex.StrangeSaplings:
                if (get)
                {
                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.StartCoroutine(relicEffect.LoopRelic(Mathf.RoundToInt(param[0] / demterGrowM), (int)param[1]));
                    relicEffect.RefreshEffectInfo((int)param[1]);
                }
                break;

            case Data.RelicIndex.UnripenedFruit:
                if (get)
                {
                    int gold = (int)Math.Round(GM.data.relicDatas[(int)index].n * GM.timeDataManager.goldPerSec);
                    int bonusAmount = UnityEngine.Random.Range(Mathf.RoundToInt(param[0] * 100), Mathf.RoundToInt(param[1] * 100) + 1);
                    int bonus = UnityEngine.Random.Range(0, fruitStats);

                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.StartCoroutine(relicEffect.WaitingRelic(Mathf.RoundToInt(param[2] / demterGrowM)));
                    string str = Util.IntToBonus(bonus) + $" {bonusAmount}%\n";
                    relicEffect.RefreshEffectInfo(str, true, gold);
                    relicEffect.MemorizeFruit(gold, bonusAmount, bonus);
                }
                break;

            case Data.RelicIndex.WellRipenedFruit:
                if (get)
                {
                    int gold = (int)Math.Round(GM.data.relicDatas[(int)index].n * GM.timeDataManager.goldPerSec);
                    int bonusAmount = UnityEngine.Random.Range(Mathf.RoundToInt(param[0] * 100), Mathf.RoundToInt(param[1] * 100) + 1);
                    int bonus = UnityEngine.Random.Range(0, fruitStats);

                    var relicEffect = GM.relicEffectManager.AddRelicEffect(index, ref ownedEffect);
                    relicEffect.StartCoroutine(relicEffect.LoopInfinite(2));
                    string canHarvest = "클릭!";
                    relicEffect.RefreshEffectString(canHarvest);
                    string str = Util.IntToBonus(bonus) + $" {bonusAmount}%\n";
                    relicEffect.RefreshEffectInfo(str, true, gold);
                    relicEffect.MemorizeFruit(gold, bonusAmount, bonus);
                }
                break;

            case Data.RelicIndex.DemtersGrowth:
                if (get)
                {
                    float more = param[1];
                    demterGrowM += more;
                    param2[0] = param3[0];
                    param3[0] = param2[0] + more;

                    GetRelic(Data.RelicIndex.StrangeSeeds, true);
                }
                break;

            case Data.RelicIndex.DemtersWind:
                if (get)
                {
                    float more = param[0] - 1;
                    AllSummons(attackSpeedMM, more, plus);
                    param2[0] = param3[0];
                    param3[0] = param2[0] + more;
                }
                break;

            case Data.RelicIndex.DemtersFlow:
                if (get)
                {
                    float discount = param3[0] * 0.01f; // ex) 0.1f
                    relicDiscount2 = discount;
                    param2[0] = param3[0];
                    param3[0] = CalculateParamM(param[0], param2[0]);

                    GM.lvEvent.ActiveLevelUpUI(5);
                }
                break;

            case Data.RelicIndex.AressLoot:
                if (get)
                {
                    GM.timeDataManager.moreGold += param[0] * 0.01f;
                    param2[0] = param3[0];
                    param3[0] = param2[0] + param[0];
                }
                break;

            case Data.RelicIndex.AressSword:
                if (get)
                {
                    float more = param[0] - 1;
                    AllSummons(damageMM, more, plus);
                    param2[0] = param3[0];
                    param3[0] = param2[0] + more;
                }
                break;

            case Data.RelicIndex.AressNegotiation:
                if (get)
                {
                    float discount = param3[0] * 0.01f; // ex) 0.1f
                    forthDiscount = discount;
                    param2[0] = param3[0];
                    param3[0] = CalculateParamM(param[0], param2[0]);
                }
                break;

            case Data.RelicIndex.NikesReward:
                if (get)
                {
                    bountyHunterM += param[0] * 0.01f;
                    param2[0] = param3[0];
                    param3[0] = param2[0] + param[0];
                }
                break;

            case Data.RelicIndex.NikesTraning:
                if (get)
                {
                    float more = param[0] - 1;
                    AllSummons(critDamageAM, more, plus);
                    param2[0] = param3[0];
                    param3[0] = param2[0] + more;
                }
                break;

            case Data.RelicIndex.NikesCelebration:
                if (get)
                {
                    float discount = param3[0] * 0.01f; // ex) 0.1f
                    secondDiscount = discount;
                    param2[0] = param3[0];
                    param3[0] = CalculateParamM(param[0], param2[0]);

                    GM.shopManager.Refresh();
                }
                break;

            case Data.RelicIndex.KratossUnderdog:
                if (get)
                {
                    float more = param[0] - 1;
                    CostSummons(1, atk1M, more, plus);
                    param2[0] = param3[0];
                    param3[0] = param2[0] + more;
                }
                break;

            case Data.RelicIndex.KratossMediator:
                if (get)
                {
                    float more = param[0] - 1;
                    CostSummons(2, atk1M, more, plus);
                    param2[0] = param3[0];
                    param3[0] = param2[0] + more;
                }
                break;

            case Data.RelicIndex.KratossMaster:
                if (get)
                {
                    float more = param[0] - 1;
                    CostSummons(3, atk1M, more, plus);
                    CostSummons(4, atk1M, more, plus);
                    param2[0] = param3[0];
                    param3[0] = param2[0] + more;
                }
                break;

            case Data.RelicIndex.ZeussMajesty:
                if (get)
                {
                    zeusCritDamageA += (int)param[0];
                    IndexSummons(mvUnit, critDamageA, param[0], plus);
                    param2[0] = param3[0];
                    param3[0] = param2[0] + param[0];

                    zeusModifierA += param[1] * 0.01f;
                    IndexSummons(mvUnit, modifierA, param[1] * 0.01f, plus);
                    param2[1] = param3[1];
                    param3[1] = param2[1] + param[1];

                    GM.shopManager.Refresh();
                }
                break;

            case Data.RelicIndex.ZeussPower:
                if (get)
                {
                    float more = param[0] - 1;
                    zeusAtkM += more;
                    IndexSummons(mvUnit, atk2M, more, plus);
                    param2[0] = param3[0];
                    param3[0] = param2[0] + more;
                }
                break;

            case Data.RelicIndex.ZeussPeek:
                if (get)
                {
                    float attackDelay = 1 / param3[0];
                    attackDelay += 1 / param[0] - 1;
                    param2[0] = param3[0];
                    param3[0] = 1 / attackDelay;
                    AllSummons(attackSpeedBuff, param2[0], plus);

                    if (ownedNum > 1)
                        AllSummons(atk3M, param2[1] - 1, -plus);
                    AllSummons(atk3M, param3[1] - 1, plus);
                    float totalDPSM = (param[2] - 1) * ownedNum + 1; // 총 데미지 상승 기대율
                    float totalDPS2M = (param[2] - 1) * (ownedNum + 1) + 1;
                    param2[1] = totalDPSM / param2[0];
                    param3[1] = totalDPS2M / param3[0];
                }
                break;

            case Data.RelicIndex.HermessMercenaries:
                if (get)
                {
                    AllSummons(damageM, param[0] * 0.01f, plus);
                    AllSummons(attackSpeedM, param[0] * 0.01f, plus);
                    param2[0] = param3[0];
                    param3[0] = param2[0] + param[0];
                }
                break;

            case Data.RelicIndex.HermessArmor:
                if (get)
                {
                    AllSummons(hpM, param[0] * 0.01f, plus);
                    AllSummons(defenseM, param[0] * 0.01f, plus);
                    param2[0] = param3[0];
                    param3[0] = param2[0] + param[0];
                }
                break;

            case Data.RelicIndex.HermessWeapons:
                if (get)
                {
                    AllSummons(critA, param[0], plus);
                    AllSummons(critDamageA, param[0], plus);
                    param2[0] = param3[0];
                    param3[0] = param2[0] + param[0];
                }
                break;

            case Data.RelicIndex.HermessTactics:
                if (get)
                {
                    AllSummons(modifierA, param[0] * 0.01f, plus);
                    AllSummons(moveSpeedM, param[0] * 0.01f, plus);
                    param2[0] = param3[0];
                    param3[0] = param2[0] + param[0];
                }
                break;

            case Data.RelicIndex.NemesissSacrifice:
                if (get)
                {
                    AllSummons(critBuffA, param[0], -plus);
                    AllSummons(damageM, param[1] * 0.01f, plus);
                    param2[0] = param3[0];
                    param3[0] = param2[0] + param[0];
                    param2[1] = param3[1];
                    param3[1] = param2[1] + param[1];
                }
                break;

            case Data.RelicIndex.NemesissBerserk:
                if (get)
                {
                    float discount = param3[0] * 0.01f;
                    AllSummons(hpBuff1, 1 - discount, plus);
                    AllSummons(damageM, param[1] * 0.01f, plus);
                    param2[0] = param3[0];
                    param3[0] = CalculateParamM(param[0], param2[0]);
                    param2[1] = param3[1];
                    param3[1] = param2[1] + param[1];

                }
                break;

            case Data.RelicIndex.NemesissRage:
                if (get)
                {
                    float more = param[0] - 1;
                    AllSummons(critAM, more, plus);
                    param2[0] = param3[0];
                    param3[0] = param2[0] + more;
                }
                break;

            case Data.RelicIndex.ChaossSpace:
                if (get)
                {
                    GM.data.levelDataBonus.maxSummonA += (int)param[0] * (int)plus;
                    foreach (var levelData in GM.data.levelDatas)
                        levelData.RefreshBonus();
                    param2[0] = param3[0];
                    param3[0] = param2[0] + param[0];

                    GM.shopManager.Refresh();
                }
                break;

            case Data.RelicIndex.ChaossIllusion:
                if (get)
                {
                    float more = param[0] - 1;
                    AllSummons(modifierMM, more, plus);
                    param2[0] = param3[0];
                    param3[0] = param2[0] + more;
                }
                break;

            case Data.RelicIndex.ChaossEternity:
                if (get)
                {
                    GM.playerData.hpM += param[0] * 0.01f * plus;
                    GM.playerData.RelicRefreshPlayerStat();

                    param2[0] = param3[0];
                    param3[0] = param2[0] + param[0];

                    GM.shopManager.Refresh();
                }
                break;
        }
    }
    const int fruitStats = 7; // 공격력, 공속, 체력, 방어력, 이속, 치명타, 추가피해

    // 할인 배율 등을 계산하는 함수
    float CalculateParamM(float param, float param2)
    {
        // ex) (1 - 0.9f * 0.9f) * 100 = 19%
        return (1 - (1 - param2 * 0.01f) * (1 - param * 0.01f)) * 100;
    }
}
