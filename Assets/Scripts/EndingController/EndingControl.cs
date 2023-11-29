using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using TMPro;

public class EndingControl : MonoBehaviour
{
    public bool isWin = true;
    public int summonNum = 0;
    public int upgradeNum = 0;
    public int sellNum = 0;
    public int deadNum = 0;
    public int[] enemyNum = new int[6];
    public int[] eliteNum = new int[11];
    public int bossNum = 0;
    public int relicNum = 0;
    public int goldNum = 20;
    public int[,] summonList = new int[21, 8];
    public List<int> normalRelic;
    public List<int> rearRelic;
    public List<int> advancedRelic;
    public List<int> heroRelic;
    public List<int> legendRelic;
    public int[] relicList = new int[5];

    GameManager GM;
    public GameObject canvas;
    private GameObject canvasContent;

    void Start()
    {
        GM = GameManager.instance;

        int i, j;
        for (i = 0; i < 6; i++)
        {
            enemyNum[i] = 0;
        }
        for (i = 0; i < 11; i++)
        {
            eliteNum[i] = 0;
        }
        for (i = 0; i < 21; i++)
        {
            for (j = 0; j < 7; j++)
            {
                summonList[i, j] = 0;
            }
            summonList[i, 7] = i;
        }
        for (i=0;i<5;i++) {
            relicList[0] = 0;
        }

        normalRelic.Add(3);normalRelic.Add(4);normalRelic.Add(6);normalRelic.Add(10);
        normalRelic.Add(13);normalRelic.Add(16);normalRelic.Add(20);normalRelic.Add(21);
        normalRelic.Add(23);normalRelic.Add(31);normalRelic.Add(32);normalRelic.Add(38);
        normalRelic.Add(42);normalRelic.Add(45);normalRelic.Add(46);normalRelic.Add(49);
        normalRelic.Add(54);normalRelic.Add(59);normalRelic.Add(66);normalRelic.Add(70);
        normalRelic.Add(73);normalRelic.Add(82);normalRelic.Add(87);
        rearRelic.Add(5);rearRelic.Add(22);rearRelic.Add(25);rearRelic.Add(26);
        rearRelic.Add(36);rearRelic.Add(40);rearRelic.Add(47);rearRelic.Add(56);
        rearRelic.Add(58);rearRelic.Add(61);rearRelic.Add(63);rearRelic.Add(67);
        rearRelic.Add(81);rearRelic.Add(84);rearRelic.Add(88);rearRelic.Add(89);
        advancedRelic.Add(7);advancedRelic.Add(8);advancedRelic.Add(11);
        advancedRelic.Add(14);advancedRelic.Add(17);advancedRelic.Add(24);
        advancedRelic.Add(27);advancedRelic.Add(28);advancedRelic.Add(30);
        advancedRelic.Add(34);advancedRelic.Add(35);advancedRelic.Add(39);
        advancedRelic.Add(41);advancedRelic.Add(43);advancedRelic.Add(50);
        advancedRelic.Add(51);advancedRelic.Add(55);advancedRelic.Add(57);
        advancedRelic.Add(60);advancedRelic.Add(64);advancedRelic.Add(71);
        advancedRelic.Add(74);advancedRelic.Add(75);advancedRelic.Add(77);
        advancedRelic.Add(78);advancedRelic.Add(79);advancedRelic.Add(85);
        heroRelic.Add(9);heroRelic.Add(12);heroRelic.Add(15);heroRelic.Add(18);
        heroRelic.Add(29);heroRelic.Add(33);heroRelic.Add(37);heroRelic.Add(44);
        heroRelic.Add(48);heroRelic.Add(52);heroRelic.Add(62);heroRelic.Add(65);
        heroRelic.Add(68);heroRelic.Add(72);heroRelic.Add(76);heroRelic.Add(80);
        heroRelic.Add(83);heroRelic.Add(86);
        legendRelic.Add(19);legendRelic.Add(53);legendRelic.Add(69);
    }

    public void PrintEnding()
    {
        if (canvas != null)
        {
            canvas.SetActive(!canvas.activeSelf);
        }
        if (canvas.activeSelf == true)
        {
            Time.timeScale = 0.0f;
            SetEnding();
        }
        else
        {
            Time.timeScale = 1.0f;
        }
    }

    public void SetEnding()
    {
        canvasContent = GameObject.Find("WinningEnding");
        TextMeshProUGUI[] textInChild;
        textInChild = canvasContent.GetComponentsInChildren<TextMeshProUGUI>();
        textInChild[1].text = "LV" + GM.playerData.level;
        textInChild[2].text = GM.timerManager.minute.ToString("00") + ":" + GM.timerManager.second.ToString("00");
        if (summonNum > 999)
        {
            textInChild[4].text = (summonNum/1000).ToString() + "," + (summonNum%1000).ToString();
        }
        else
        {
            textInChild[4].text = summonNum.ToString();
        }
        if (upgradeNum > 999)
        {
            textInChild[6].text = (upgradeNum/1000).ToString() + "," + (upgradeNum%1000).ToString();
        }
        else
        {
            textInChild[6].text = upgradeNum.ToString();
        }
        if (sellNum > 999)
        {
            textInChild[8].text = (sellNum/1000).ToString() + "," + (sellNum%1000).ToString();
        }
        else
        {
            textInChild[8].text = sellNum.ToString();
        }
        if (deadNum > 999)
        {
            textInChild[10].text = (deadNum/1000).ToString() + "," + (deadNum%1000).ToString();
        }
        else
        {
            textInChild[10].text = deadNum.ToString();
        }
        textInChild[15].text = relicNum.ToString();
        if (goldNum > 999)
        {
            textInChild[17].text = (goldNum/1000).ToString() + "," + (goldNum%1000).ToString();
        }
        else
        {
            textInChild[17].text = goldNum.ToString();
        }
        int i;
        for (i=0;i<normalRelic.Count;i++) {
            if (GM.relicManager.ownedRelic[normalRelic[i]] != 0) {
                relicList[0]++;
            }
        }
        for (i=0;i<rearRelic.Count;i++) {
            if (GM.relicManager.ownedRelic[rearRelic[i]] != 0) {
                relicList[1]++;
            }
        }
        for (i=0;i<advancedRelic.Count;i++) {
            if (GM.relicManager.ownedRelic[advancedRelic[i]] != 0) {
                relicList[2]++;
            }
        }
        for (i=0;i<heroRelic.Count;i++) {
            if (GM.relicManager.ownedRelic[heroRelic[i]] != 0) {
                relicList[3]++;
            }
        }
        for (i=0;i<legendRelic.Count;i++) {
            if (GM.relicManager.ownedRelic[legendRelic[i]] != 0) {
                relicList[4]++;
            }
        }
        textInChild[21].text = "일반 " + relicList[0].ToString();
        textInChild[22].text = "레어 " + relicList[1].ToString();
        textInChild[23].text = "고급 " + relicList[2].ToString();
        textInChild[24].text = "영웅 " + relicList[3].ToString();
        textInChild[25].text = "전설 " + relicList[4].ToString();
        for(i=0;i<5;i++) {
            relicList[i] = 0;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            PrintEnding();
        }
    }
}