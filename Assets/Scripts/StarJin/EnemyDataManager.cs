using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class EnemyDataManager : MonoBehaviour
{
    GameManager GM;
    Data data;

    int initGold = 20;
    const double gold0m = 2;
    const double gold30m = 25;
    const double goldToDPS0m = 0.7d;
    const double goldToDPS30m = 3d;
    const double spDelay0m = 1;
    const double spDelay30m = 0.1d;
    const double damage0m = 0.8d;
    const double hpBouns0m = 1d;
    const double hpBouns30m = 2d;
    const double attackMult0m = 1;
    const double attackMult30m = 6;
    double difficult = 0.6f;
    const double meleeRatio = 0.5d;
    int earningSec = 10;
    const double expectDefenseCoe = 0.2857142857d;

    public double goldPerSec;
    public double goldTotal;
    double goldToDPS;
    double dpsTotal;
    double dpsPerOne;
    double attackMult;
    double goldPerOne;
    double summonHpPerOne;
    double summonHptotal;
    double hpBonus;
    double expectDefense;

    public double spDelay = 5;
    public int hp;
    public double damage;
    public double dropGold;
    public double defense;

    public float scale;
    public float moveSpeed;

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

    void CalculateValue(int _sec)
    {
        if (_sec < 0) _sec = 0;
        int min = _sec / 60;

        // level은 0~119초에 1, 120~239초에 2, ...
        int level = _sec / 120 + 1;
        int maxSummon = data.levelDatas[level].maxSummon;

        double A = Math.Pow(gold30m / gold0m, _sec / 1800d);
        double A_ = Math.Pow(gold30m / gold0m, Math.Max(_sec - earningSec - _sec / 60, 0) / 1800d);
        double B = Math.Pow(hpBouns30m / hpBouns0m, _sec / 1800d);
        double C = Math.Pow(attackMult30m / attackMult0m, _sec / 1800d);
        attackMult = attackMult0m * C;
        hpBonus = hpBouns0m * B;
        goldPerSec = gold0m * A;
        goldTotal = gold0m * (A_ - 1) / Math.Log(Math.Pow(gold30m / gold0m, 1 / 1800d)) + initGold;
        goldPerOne = goldTotal / maxSummon;
        summonHpPerOne = Math.Pow(goldPerOne, Mathf.Log(2) / Mathf.Log(3)) * hpBonus * 23.39225d;
        summonHptotal = summonHpPerOne * maxSummon * meleeRatio;

        goldToDPS = goldToDPS0m * Math.Pow(goldToDPS30m / goldToDPS0m, _sec / 1800d);
        dpsTotal = goldTotal * goldToDPS;
        dpsPerOne = dpsTotal / maxSummon;
        expectDefense = min * expectDefenseCoe;

        // 적 생성 간격
        spDelay = spDelay0m * Math.Pow(spDelay30m / spDelay0m, _sec / 1800d);
        // 최종 적 공격력
        damage = (summonHptotal * spDelay * damage0m / 250.205d + expectDefense) * moreDMGDEF;
        // 최종 적 체력
        hp = (int)(spDelay * dpsTotal * difficult * moreHp);
        // 최종 적 골드
        dropGold = goldPerSec * spDelay * moreGold;
        // 최종 적 방어력
        defense = dpsPerOne * 0.1d / attackMult * moreDMGDEF;
        // 최종 적 이동속도
        moveSpeed = (float)(_sec / 1800d + 1);
        // 최종 적 크기
        scale = (float)(moveSpeed * moreHp);

        spDelay /= moreSpawn;

        // Enemy Data 연동 (일반 적만)
        for (int i = 0; i < 6; i++)
        {
            data.enemyStats[i].hp = (int)(data.enemyStats[i].originHp * hp / 50f * data.enemyStats[i].hpM);
            data.enemyStats[i].defense = (int)Math.Round(defense * data.enemyStats[i].defenseM);
            data.enemyStats[i].damage = (int)Math.Round(damage * data.enemyStats[i].damageM);
            data.enemyStats[i].gold = (float)dropGold;

            data.enemyStats[i].scale = scale;
        }

        for (int i = 0; i < Data.enemyIndexCount; i++)
        {
            data.enemyStats[i].moveSpeed = data.enemyStats[i].moveSpeedM * moveSpeed;
        }
    }

    public IEnumerator DataCaluateTimer()
    {
        while (sec < 1800)
        {
            CalculateValue(sec);
            yield return Util.wait1sec;
            sec++;

            // TimerManager.cs 로 이동
            //if (sec == 60) GM.bossSpawner.StartCoroutine(GM.bossSpawner.StartEliteRoutine());
        }
    }
}
