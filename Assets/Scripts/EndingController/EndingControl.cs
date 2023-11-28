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
    public int [] enemyNum = new int [6]; // Enemy.cs 코드 추가
    public int [] eliteNum = new int [11]; // Boss.cs 코드 추가
    public int [] bossNum = new int [3]; // Boss.cs 코드 추가
    public int relicNum = 0; // RelicManager 코드 추가
    public int goldNum = 0; // 상점? 코드 추가
    public int [,] summonList = new int [21, 8]; // 코드 추가
}