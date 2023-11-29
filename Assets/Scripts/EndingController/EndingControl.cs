using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using TMPro;

public class EndingControl : MonoBehaviour
{
    public bool isWin = false;
    public int summonNum = 0;
    public int upgradeNum = 0;
    public int sellNum = 0;
    public int deadNum = 0;
    public int [] enemyNum = new int [6];
    public int [] eliteNum = new int [11];
    public int bossNum = 0;
    public int relicNum = 0;
    public int goldNum = 20;
    public int [,] summonList = new int [21, 8];

    void Start()
    {
        int i, j;
        for (i=0;i<6;i++)
        {
            enemyNum[i] = 0;
        }
        for (i=0;i<11;i++)
        {
            eliteNum[i] = 0;
        }
        for (i=0;i<21;i++) {
            for(j=0;j<7;j++) {
                summonList[i,j] = 0;
            }
            summonList[i,7] = i;
        }
    }
}