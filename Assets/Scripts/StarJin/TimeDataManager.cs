using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using Unity.Mathematics;
using UnityEngine;

public class TimeDataManager : MonoBehaviour
{
    GameManager GM;
    Data data;

    // 구글 시트 연동 데이터
    public int initGold = 20;
    public double gold0m = 2;
    public double gold30m = 25;
    public double goldToDPS0m = 0.7d;
    public double goldToDPS30m = 3d;
    public double spDelay0m = 1;
    public double spDelay30m = 0.1d;
    public double damage0m = 0.8d;
    public double hpBouns0m = 0.8d;
    public double hpBouns30m = 1.6d;
    public double attackMult0m = 1;
    public double attackMult30m = 6;
    public double difficult = 0.6f;
    public double meleeRatio = 0.4d;
    public int earningSec = 10;
    public double baseDamage = 0.25;
    public double relicDivide = 30;
    public double toDPSRatio0m = 1;
    public double toDPSRatio30m = 1.2;
    public double attackSpdelayPow = 0.6;
    public float bossBerserk;
    public float eliteBerserk;
    public float enemyBerserk;
    public int bossCombatTime;
    public int eliteCombatTime;
    public double bossPOW;

    // 구글 시트 미연동 변수

    public double goldPerSec;
    public double goldTotal;
    public double goldToDPS;

    double dpsTotal;
    double dpsPerOne;
    double attackMult;
    public double goldPerOne;
    public double summonHpPerOne;
    public double summonHptotal;
    public double hpBonus;
    double toDPSRatio;

    public double spDelay = 5;
    public int hp;
    public double damage;
    public double dropGold;
    public double defense;
    public int relicPrice;

    public float scale;
    public float weight;
    public float moveSpeed;
    public float boostOrigin;

    public double moreHp = 1;
    public double moreSpawn = 1;
    public double moreGold = 1;
    public double moreDMGDEF = 1;



    public int sec = 0;

    private void Start()
    {
        GM = GameManager.instance;
        data = GameManager.instance.data;
    }

    void CalculateValue(int _sec, bool isSet = true)
    {
        if (_sec < 0) _sec = 0;
        int min = _sec / 60;
        int relicSec = (_sec * 3 + 1800 * 2) / 5;

        // level은 0~119초에 1, 120~239초에 2, ...
        int level = _sec / 120 + 1;
        int maxSummon = data.levelDatas[level].maxSummon;

        double A = Math.Pow(gold30m / gold0m, _sec / 1800d);
        double A_ = Math.Pow(gold30m / gold0m, Math.Max(_sec - earningSec - _sec / 60, 0) / 1800d);
        double Ar_ = Math.Pow(gold30m / gold0m, Math.Max(relicSec - earningSec - relicSec / 60, 0) / 1800d);
        double B = Math.Pow(hpBouns30m / hpBouns0m, _sec / 1800d);
        double C = Math.Pow(attackMult30m / attackMult0m, _sec / 1800d);
        double D = Math.Pow(toDPSRatio30m / toDPSRatio0m, _sec / 1800d);
        attackMult = attackMult0m * C;
        toDPSRatio = toDPSRatio0m * D;
        hpBonus = hpBouns0m * B;
        goldPerSec = gold0m * A;
        goldTotal = gold0m * (A_ - 1) / Math.Log(Math.Pow(gold30m / gold0m, 1 / 1800d)) + initGold;

        double relicGoldTotal = gold0m * (Ar_ - 1) / Math.Log(Math.Pow(gold30m / gold0m, 1 / 1800d)) + initGold;
        relicPrice = (int)(relicGoldTotal / relicDivide);

        goldPerOne = goldTotal / maxSummon;
        summonHpPerOne = Math.Pow(goldPerOne, Mathf.Log(2) / Mathf.Log(3)) * hpBonus * 23.39225d;
        summonHptotal = summonHpPerOne * maxSummon * meleeRatio;

        goldToDPS = goldToDPS0m * Math.Pow(goldToDPS30m / goldToDPS0m, _sec * toDPSRatio / 1800d);
        dpsTotal = goldTotal * goldToDPS * difficult;
        dpsPerOne = dpsTotal / maxSummon;

        // 적 생성 간격
        spDelay = spDelay0m * Math.Pow(spDelay30m / spDelay0m, _sec / 1800d);
        // 최종 적 공격력
        damage = (summonHptotal * Math.Pow(spDelay, attackSpdelayPow) * damage0m / 250.205d + baseDamage) * moreDMGDEF * ascDmg;
        // 최종 적 체력
        hp = (int)(spDelay * dpsTotal * moreHp * ascHp);
        // 최종 적 골드
        dropGold = goldPerSec * spDelay * moreGold;
        // 최종 적 방어력
        defense = dpsPerOne * 0.1d * ascHp;
        // 최종 적 이동속도
        moveSpeed = (float)(_sec / 1800d * 1.3d + 1);
        // 최종 적 크기
        scale = (float)(_sec / 1800d * 0.7d + 1);
        // 최종 적 무게
        weight = (float)(_sec / 1800d * 0.5d + 1);
        // 부스터는 3분까지만
        boostOrigin = (float)Math.Max(0, 3 - _sec / 60);

        spDelay /= moreSpawn;

        if (isSet) SetValue(_sec);
    }

    void SetValue(int _sec)
    {
        // Enemy Data 연동 (일반 적만)
        for (int i = 0; i < 6; i++)
        {
            data.enemyStats[i].hp = (int)(data.enemyStats[i].originHp * hp / 50f * data.enemyStats[i].hpM);
            data.enemyStats[i].defense = (int)Math.Round(defense * moreDMGDEF * data.enemyStats[i].defenseM);
            data.enemyStats[i].damage = (int)Math.Round(damage * data.enemyStats[i].damageM);
            if (data.enemyStats[i].damage < 1) data.enemyStats[i].damage = 1;
            data.enemyStats[i].gold = (float)dropGold;

            data.enemyStats[i].scale = scale;
            // 공격속도는 1배 ~ 최대 3배 (30분)
            data.enemyStats[i].attackSpeed = data.enemyStats[i].attackSpeedO / (1 + _sec / 1800f * 2);
        }

        for (int i = 0; i < Data.enemyIndexCount; i++)
        {
            data.enemyStats[i].moveSpeed = data.enemyStats[i].moveSpeedOrigin * moveSpeed;
            data.enemyStats[i].weight = data.enemyStats[i].weightM * weight;
        }
    }


    // 난이도는 적과 보스의 체력, 방어력, 공격력, 무게, 그리고 후반 난이도에 영향을 끼침
    void SetBossDifficulty()
    {
        int i = 6;
        int min = 0;
        for (; i < 6 + Data.bossIndexCount; i++)
        {
            min += 10;
            CalculateValue(min * 60, false);
            data.enemyStats[i].originHp = (int)Math.Round(dpsTotal * data.enemyStats[i].hpM * bossCombatTime / Math.Pow(attackMult, bossPOW) * ascHp * ascNamedHp);
            data.enemyStats[i].defense = (int)Math.Round(defense * ascHp * ascNamedHp);
            data.enemyStats[i].weightM = data.enemyStats[i].weightM * ascWeight;
            data.enemyStats[i].moveSpeedOrigin *= ascNamedSpeed;
            data.enemyStats[i].damage = data.enemyStats[i].damage * ascDmg;

        }

        min = 2;
        for (; i < Data.enemyIndexCount; i++)
        {
            if (i == Data.enemyIndexCount - 1) min--; // 11엘리트는 너무 강해서 1분 전의 스탯으로 설정

            CalculateValue(min * 60, false);
            data.enemyStats[i].originHp = (int)Math.Round(dpsTotal * data.enemyStats[i].hpM * eliteCombatTime / Math.Pow(attackMult, bossPOW) * ascHp * ascNamedHp);
            data.enemyStats[i].defense = (int)Math.Round(defense * ascHp * ascNamedHp);
            data.enemyStats[i].weightM = data.enemyStats[i].weightM * ascWeight;
            data.enemyStats[i].moveSpeedOrigin *= ascNamedSpeed;
            data.enemyStats[i].damage = data.enemyStats[i].damage * ascDmg;

            min += 3;
        }
    }

    // 적의 공격력은 그대로지만 플레이어, 소환수의 체력이 줄어들음
    void SetHpDifficulty()
    {
        GM.playerData.RelicRefreshPlayerStat();
        for (int i = 0; i < Data.summonIndexCount; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                data.summonDatas[i].star[j].statOrigin.hp = Mathf.RoundToInt(data.summonDatas[i].star[j].statOrigin.hp * ascSummonHp);
                data.summonDatas[i].star[j].ReFreshStat();
            }
        }
    }

    public float ascHp = 1, ascDmg = 1, ascPlayerHp = 1, ascWeight = 1, asc30DPS = 1, ascToDPS = 1, ascSummonHp = 1, 
    ascNamedHp = 1, ascNamedSpeed = 1, ascReroll = 0;
    public void SetAscension(int ascension)
    {
        float param = GM.data.acsensionDatas[ascension].param;

        switch (ascension)
        {
            case 10:
                ascToDPS += param;
                break;
            case 9:
                ascToDPS += param;
                break;
            case 8:
                ascToDPS += param;
                break;
            case 7: 
                ascToDPS += param;
                break;
            case 6:
                ascToDPS += param; 
                break;
            case 5:
                ascReroll = param * 0.01f; 
                break;
            case 4:
                ascSummonHp -= param; 
                ascDmg += param;
                break;
            case 3:
                ascHp += param; 
                GM.spawnSeedManager.isSpecial = true;
                break;
            case 2:
                ascPlayerHp -= param;
                ascWeight += param;
                ascNamedHp += param;
                ascNamedSpeed += param * 0.5f;
                break;
            case 1:
                ascHp += param; 
                asc30DPS += param;
                ascToDPS += param;
                break;
            case 0:
                break;
        }

        // 하위 승천 내용도 적용
        if (ascension > 0) SetAscension(ascension - 1);

        // 최종 적용
        else
        {
            toDPSRatio30m *= ascToDPS;
            goldToDPS30m *= asc30DPS;
            SetBossDifficulty();
            SetHpDifficulty();
        }
    }

    public IEnumerator DataCaluateTimer()
    {
        GM.playerData.gold = initGold;
        GM.shopManager.Refresh();

        // 최대 40분까지
        while (sec < 2400)
        {
            CalculateValue(sec);
            yield return Util.wait1sec;
            sec++;
        }
    }
}
