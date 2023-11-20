using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class EnemyDataManager : MonoBehaviour
{
    Data data;

    int initGold = 20;
    const double gold0m = 2;
    const double gold30m = 25;
    const double goldToDPS0m = 0.7f;
    const double goldToDPS30m = 3f;
    const double spDelay0m = 1;
    const double spDelay30m = 0.1f;
    const double damage0m = 0.8f;
    const double hpBouns0m = 1f;
    const double hpBouns30m = 2f;
    double difficult = 0.6f;

    public double goldPerSec;
    public double goldTotal;
    double goldToDPS;
    double dpsTotal;
    double goldPerOne;
    double summonHpPerOne;
    double summonHptotal;
    double hpBonus;

    public double spDelay = 5;
    public int hp;
    public double damage;
    public double dropGold;

    public int sec = 0;

    private void Start()
    {
        data = GameManager.instance.data;
        StartCoroutine(SecondTimer());
    }

    void CalculateValue(int _sec)
    {
        if (_sec < 0) _sec = 0;
        // level은 0~119초에 1, 120~239초에 2, ...
        int level = _sec / 120 + 1;
        int maxSummon = data.levelDatas[level].maxSummon;

        double A = Math.Pow(gold30m / gold0m, _sec / 1800d);
        double B = Math.Pow(hpBouns30m / hpBouns0m, _sec / 1800d);
        hpBonus = hpBouns0m * B;
        goldPerSec = gold0m * A;
        goldTotal = gold0m * (A - 1) / Math.Log(Math.Pow(gold30m / gold0m, 1 / 1800d)) + initGold;
        goldPerOne = goldTotal / maxSummon;
        summonHpPerOne = Math.Pow(goldPerOne, Mathf.Log(2) / Mathf.Log(3)) * 23.39225d;
        summonHptotal = summonHpPerOne * maxSummon * hpBonus;

        goldToDPS = goldToDPS0m * Math.Pow(goldToDPS30m / goldToDPS0m, _sec / 1800d);
        spDelay = spDelay0m * Math.Pow(spDelay30m / spDelay0m, _sec / 1800d);
        dpsTotal = goldTotal * goldToDPS;

        damage = summonHptotal * spDelay * damage0m / 250.205d;
        hp = (int)(spDelay * dpsTotal * difficult);
        dropGold = goldPerSec * spDelay;

        // Enemy Data 연동 (일반 적만)
        for (int i = 0; i < 6; i++)
        {
            data.enemyStats[i].hp = data.enemyStats[i].originHp * hp / 50;
            data.enemyStats[i].damage = (int)Math.Round(damage);
            data.enemyStats[i].gold = (float)dropGold;
        }
    }

    IEnumerator SecondTimer()
    {
        yield return new WaitForSeconds(3);

        while (sec < 1800)
        {
            CalculateValue(sec);
            yield return Util.wait1sec;
            sec++;
        }
    }
}
