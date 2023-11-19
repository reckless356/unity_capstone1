using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDataManager : MonoBehaviour
{
    Data data;

    int initGold = 10;
    const double gold0m = 1;
    const double gold30m = 20;
    const double spDelay0m = 5;
    const double spDelay30m = 0.25f;
    const double goldToDPS0m = 0.7f;
    const double goldToDPS30m = 5f;

    public double goldPerSec;
    public double goldTotal;
    double goldToDPS;
    double dpsTotal;

    public double spDelay = 5;
    public int hp;

    public int sec = 0;

    private void Start()
    {
        data = GameManager.instance.data;
        StartCoroutine(SecondTimer());
    }

    void CalculateValue(int _sec)
    {
        if (_sec < 0) _sec = 0;
        double A = Math.Pow(gold30m / gold0m, _sec / 1800d);
        goldPerSec = gold0m * A;
        goldTotal = gold0m * (A - 1) / Math.Log(Math.Pow(gold30m / gold0m, 1 / 1800d)) + initGold;
        goldToDPS = goldToDPS0m * Math.Pow(goldToDPS30m / goldToDPS0m, _sec / 1800d);
        spDelay = spDelay0m * Math.Pow(spDelay30m / spDelay0m, _sec / 1800d);

        dpsTotal = goldTotal * goldToDPS;

        hp = (int)(spDelay * dpsTotal);

        // Data의 Enemy Hp 연동 (일반 적만)
        for (int i = 0; i < 6; i++)
        {
            data.enemyStats[i].hp = data.enemyStats[i].originHp * hp / 50;
        }
    }

    IEnumerator SecondTimer()
    {
        while (sec < 1800)
        {
            CalculateValue(sec);
            yield return Util.wait1sec;
            sec++;
        }
    }
}
