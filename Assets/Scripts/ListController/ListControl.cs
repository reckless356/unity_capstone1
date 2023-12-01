using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using JetBrains.Annotations;
using System.Linq;
using System.Text.RegularExpressions;
using System;
using UnityEditor.SceneManagement;
using TMPro;
using System.Dynamic;

public class ListControl : MonoBehaviour
{
    public bool[] unitFlag = new bool[21];
    public List<Summon>[,] summonList = new List<Summon>[21, 3];
    private GameObject scrollViewContent;
    private GameObject listPanel;
    private Sprite[] summonPortrait = new Sprite[21];

    public GameObject ifPanel;
    public GameObject panelObj;
    RectTransform panelRect;

    GameManager GM;
    PlayerData playerData;
    PlayerSummon playerSummon;
    Data data;
    ShopManager shopManager;
    RelicManager relicManager;
    Player player;

    public float sellPercent = 0.5f;
    public bool flagUpgrade = false;
    public int flagReroll = 0;
    public bool flagThree = false;
    //public bool flagMVU = false;
    public int unitNum = -1;
    public int mostUnit = -1;
    public int mostPrice = -1;
    public bool flagMHU = false;

    private RectTransform content;
    private Vector2 scrollPos;
    private int listNum;
    private int buttonX = -1;
    private int buttonY = -1;

    // Start is called before the first frame update
    void Start()
    {
        GM = GameManager.instance;
        playerData = GameManager.instance.playerData;
        playerSummon = GameManager.instance.playerSummon;
        shopManager = GameManager.instance.shopManager;
        data = GameManager.instance.data;
        relicManager = GameManager.instance.relicManager;
        shopManager = GameManager.instance.shopManager;
        player = GameManager.instance.player;

        int i, j;
        for (i = 0; i < 21; i++)
        {
            for (j = 0; j < 3; j++)
            {
                summonList[i, j] = new List<Summon>();
            }
            unitFlag[i] = false;
            summonPortrait[i] = GM.endingControl.summonPortrait[i];
        }

        scrollViewContent = GameObject.Find("scrollViewContent");
        content = scrollViewContent.GetComponent<RectTransform>();

        listPanel = GameObject.Find("listPanel");
        panelObj = Resources.Load<GameObject>("listViewPanel");
        panelRect = panelObj.GetComponent<RectTransform>();
    }

    public void UpdateThree()
    {
        relicManager.StarSummons(2, relicManager.damageM, relicManager.attM_three, -1);
        int num3star = relicManager.GetCurrentThree();
        relicManager.StarSummons(2, relicManager.damageM, relicManager.attM_three, 1);

        var relicEffect = relicManager.ownedEffect[(int)Data.RelicIndex.GoldenCollector].FirstOrDefault();
        if (relicEffect) relicEffect.RefreshEffectPercent(relicManager.attM_three, num3star);
        relicEffect = relicManager.ownedEffect[(int)Data.RelicIndex.GoldenPalace].FirstOrDefault();
        if (relicEffect) relicEffect.RefreshEffectPercent(relicManager.attM_three, num3star);
    }

    public int GetThreeStarNum()
    {
        int i, unitNum = 0;
        for (i = 0; i < 21; i++)
        {
            unitNum += summonList[i, 2].Count;
        }

        return unitNum;
    }

    public int GetTwoStarNum()
    {
        int i, unitNum = 0;
        for (i = 0; i < 21; i++)
        {
            unitNum += summonList[i, 1].Count;
        }

        return unitNum;
    }

    public void SellRandomUnit()
    {
        if (playerSummon.summons.Count == 0)
        {
            return;
        }
        int i, j, k, randomValue;
        Summon summon;
        randomValue = UnityEngine.Random.Range(0, playerSummon.summons.Count - 1);
        summon = playerSummon.summons[randomValue];

        for (i = 0; i < 21; i++)
        {
            for (j = 0; j < 3; j++)
            {
                if (summonList[i, j] != null)
                {
                    for (k = 0; k < summonList[i, j].Count; k++)
                    {
                        if (summonList[i, j][k] == summon)
                        {
                            Summon cur = summonList[i, j][k];
                            cur.Sell((int)(cur.boughtPrice * sellPercent));
                            shopManager.Refresh();
                        }
                    }
                }
            }
        }
    }

    public void GetRandom3StarUnit()
    {
        int randomValue;

        randomValue = UnityEngine.Random.Range(18, 20);
        playerSummon.AddSummon((Data.SummonIndex)randomValue, 0, GM.playerPos, data.summonDatas[randomValue].star[0].price);
    }

    public void SellAllUnit(float _sellPercent)
    {
        int i, j, k;

        for (i = 0; i < 21; i++)
        {
            for (j = 0; j < 3; j++)
            {
                if (summonList[i, j] != null)
                {
                    for (k = summonList[i, j].Count - 1; k >= 0; k--)
                    {
                        Summon cur = summonList[i, j][k];
                        cur.Sell((int)(cur.boughtPrice * _sellPercent));
                    }
                }
            }
        }
        shopManager.Refresh();
    }

    public int MostHavingUnit()
    {
        int i, j;
        int mostUnit = -1;
        int mostNum = 0;
        int tempNum = 0;

        for (i = 0; i < 21; i++)
        {
            for (j = 0; j < 3; j++)
            {
                tempNum += summonList[i, j].Count;
            }
            if (mostNum < tempNum)
            {
                mostUnit = i;
                mostNum = tempNum;
            }
            else if (mostNum == tempNum)
            {
                if (i % 6 > mostUnit % 6)
                {
                    mostUnit = i;
                }
                else if (i % 6 == mostUnit % 6)
                {
                    if (summonList[i, 2].Count > summonList[mostUnit, 2].Count)
                    {
                        mostUnit = i;
                    }
                    else if (summonList[i, 2].Count == summonList[mostUnit, 2].Count && summonList[i, 1].Count > summonList[mostUnit, 1].Count)
                    {
                        mostUnit = i;
                    }
                }
            }
            tempNum = 0;
        }
        return mostUnit;
    }

    public int MostValuableUnit()
    {
        int i, j;
        unitNum = -1;
        mostUnit = -1;
        mostPrice = -1;
        for (i = 0; i < 21; i++)
        {
            for (j = 0; j < 3; j++)
            {
                if (summonList[i, j].Count > 0)
                {
                    if (data.summonDatas[i].star[j].price > mostPrice)
                    {
                        unitNum = summonList[i, j].Count;
                        mostUnit = i * 3 + j;
                        mostPrice = data.summonDatas[i].star[j].price;
                    }
                    else if (data.summonDatas[i].star[j].price == mostPrice)
                    {
                        if (summonList[i, j].Count > unitNum)
                        {
                            unitNum = summonList[i, j].Count;
                            mostUnit = i * 3 + j;
                        }
                        else if (summonList[i, j].Count == unitNum && j < mostUnit % 3)
                        {
                            unitNum = summonList[i, j].Count;
                            mostUnit = i * 3 + j;
                        }
                    }
                }
            }
        }

        return mostUnit;
    }

    public int FindDpsUnit()
    {
        List<Summon> sortedSummons = GM.playerSummon.summons;
        float curTime = Time.time;
        for (int i = 0; i < sortedSummons.Count; i++)
        {
            float summonTime = curTime - sortedSummons[i].summonedTime;
            float dps = (summonTime > 0) ? sortedSummons[i].totalDamage / summonTime : 0;
        }

        sortedSummons = sortedSummons.OrderByDescending(s => s.dps).ToList();

        return (int)sortedSummons[0].stat.index;
    }

    public IEnumerator MostDpsUnit()
    {
        while (true)
        {
            yield return new WaitForSeconds(10);
            /*List<Summon> sortedSummons = GM.playerSummon.summons;
            float curTime = Time.time;
            for (int i = 0; i < sortedSummons.Count; i++){
                float summonTime = curTime - sortedSummons[i].summonedTime;
                float dps = (summonTime > 0) ? sortedSummons[i].totalDamage / summonTime : 0;
            }

            sortedSummons = sortedSummons.OrderByDescending(s => s.dps).ToList();

            if (GM.relicManager.mvUnit != (int)sortedSummons[0].stat.index)
            {
                GM.relicManager.UpdateMVUnit((int)sortedSummons[0].stat.index);
            }
            Debug.Log((int)sortedSummons[0].stat.index);*/
            List<Summon> sortedSummons = GM.playerSummon.summons;
            float curTime = Time.time;
            for (int i = 0; i < sortedSummons.Count; i++)
            {
                float summonTime = curTime - sortedSummons[i].summonedTime; // Calculate the time the summon has been active
                float dps = (summonTime > 0) ? sortedSummons[i].totalDamage / summonTime : 0; // Calculate DPS
            }

            sortedSummons = sortedSummons.OrderByDescending(s => s.dps).ToList();

            for (int i = 0; i < sortedSummons.Count; i++)
            {
                float summonTime = curTime - sortedSummons[i].summonedTime; // Calculate the time the summon has been active
                float dps = (summonTime > 0) ? sortedSummons[i].totalDamage / summonTime : 0; // Calculate DPS
                sortedSummons[i].dps = dps;
            }

            if (GM.relicManager.mvUnit != (int)sortedSummons[0].stat.index)
            {
                GM.relicManager.UpdateMVUnit((int)sortedSummons[0].stat.index);
            }
        }

    }

    public void SellTillPayback(int loanCoin)
    {
        while (playerData.gold < loanCoin)
        {
            if (playerSummon.summons.Count == 0)
            {
                break;
            }
            SellRandomUnit();
        }
        GM.player.GainGold(-loanCoin, 1);
    }

    public void UpgradeUnit(int i, int j)
    {
        if (buttonX == i && buttonY == j && summonList[i, j].Count == 3)
        {
            Debug.Log("1");
            buttonX = -1;
            buttonY = -1;
            ifPanel = GameObject.Find("InfoPanel(Clone)");
            Destroy(ifPanel);
        }

        var upgradeSummon = summonList[i, j][0];
        // 샀던 가격을 다음 성에게 전달
        upgradeSummon.boughtPrice += summonList[i, j][2].boughtPrice + summonList[i, j][1].boughtPrice;

        summonList[i, j][2].Upgrade(upgradeSummon.transform);
        summonList[i, j][1].Upgrade(upgradeSummon.transform);

        StartCoroutine(playerSummon.UpgradeSummon(upgradeSummon, j));
        GM.endingControl.upgradeNum++;

        if (flagUpgrade && j == 1)
        {
            player.PaybackCoin(data.summonDatas[i].star[1].price);
            if (flagReroll == 0)
            {
                shopManager.Refresh();
            }
        }

        if (flagReroll > 0)
        {
            shopManager.freeReroll += flagReroll;
            shopManager.Refresh();
        }

        if (flagThree && j == 1)
        {
            UpdateThree();
        }
    }

    public void SellUnit(int i, int j)
    {
        Summon cur = summonList[i, j][0];
        cur.Sell((int)(cur.boughtPrice * sellPercent));
        shopManager.Refresh();
    }

    public void AddUnit(Summon summon, int i, int j)
    {
        summonList[i, j].Add(summon);
        GM.endingControl.summonList[i, j]++;
        if (summonList[i, j].Count == 3 && j == 0)
        {
            UpgradeUnit(i, j);
        }
        if (summonList[i, 0].Count * summonList[i, 1].Count * summonList[i, 2].Count != 0 && unitFlag[i] == false)
        {
            unitFlag[i] = true;
            relicManager.UpdateSpecificUnit(i, 1);
        }
        /*if (flagMVU)
        {
            int unitPrice = data.summonDatas[i].star[j].price;
            if (unitPrice > mostPrice)
            {
                relicManager.UpdateMVUnit(i * 3 + j);
            }
            else if (unitPrice == mostPrice)
            {
                if (summonList[i, j].Count > unitNum)
                {
                    relicManager.UpdateMVUnit(i * 3 + j);
                }
                else if (summonList[i, j].Count == unitNum && j < mostUnit % 3)
                {
                    relicManager.UpdateMVUnit(i * 3 + j);
                }
            }
        }*/
        if (flagMHU)
        {
            int unitNum = MostHavingUnit();
            if (unitNum != relicManager.mhUnit)
            {
                relicManager.UpdateMHUnit(unitNum);
            }
        }

        Refresh();
    }

    public void DeathUnit(Summon summon)
    {
        int i, j, k;
        for (i = 0; i < 21; i++)
        {
            for (j = 0; j < 3; j++)
            {
                if (summonList[i, j] != null)
                {
                    for (k = 0; k < summonList[i, j].Count; k++)
                    {
                        if (summonList[i, j][k] == summon)
                        {
                            if (summon.liststate == 1 & summonList[i, j].Count > k + 1)
                            {
                                summonList[i, j][k + 1].liststate = 1;
                            }
                            summonList[i, j].RemoveAt(k);
                            if (summonList[i, 0].Count * summonList[i, 1].Count * summonList[i, 2].Count == 0 && unitFlag[i])
                            {
                                unitFlag[i] = false;
                                relicManager.UpdateSpecificUnit(i, -1);
                            }
                            if (buttonX == i && buttonY == j)
                            {
                                buttonX = -1;
                                buttonY = -1;
                                ifPanel = GameObject.Find("InfoPanel(Clone)");
                                Destroy(ifPanel);
                            }
                            if (flagThree && j == 2)
                            {
                                UpdateThree();
                            }
                            /*if (flagMVU)
                            {
                                int mvUnit = MostValuableUnit();
                                if (mvUnit != relicManager.mvUnit)
                                {
                                    relicManager.UpdateMVUnit(mvUnit);
                                }
                            }*/
                            if (flagMHU)
                            {
                                int unitNum = MostHavingUnit();
                                if (unitNum != relicManager.mhUnit)
                                {
                                    relicManager.UpdateMHUnit(unitNum);
                                }
                            }
                        }
                    }
                }
            }
        }

        Refresh();
    }

    public void ButtonOver(int i, int j)
    {
        if (summonList[i, j].Count > 0)
        {
            for (int k = summonList[i, j].Count - 1; k >= 0; k--)
            {
                summonList[i, j][k].ShowHpSlider();
            }

            summonList[i, j][0].liststate = 1;

            buttonX = i;
            buttonY = j;
        }
    }

    public void ButtonOut(int i, int j)
    {
        if (summonList[i, j].Count > 0)
        {
            for (int k = summonList[i, j].Count - 1; k >= 0; k--)
            {
                summonList[i, j][k].HideHpSlider();
            }

            summonList[i, j][0].liststate = 0;

            buttonX = -1;
            buttonY = -1;
        }
    }

    public void Refresh()
    {
        Vector2 previousPos = scrollPos;
        foreach (Transform child in scrollViewContent.transform)
        {
            Destroy(child.gameObject);
        }
        int i, j;
        GameObject panelViewObj;
        Button[] button;
        Image buttonImage;
        Color color;
        TextMeshProUGUI[] textInChild;
        listNum = 0;

        for (i = 0; i < 21; i++)
        {
            if (summonList[i, 0].Count + summonList[i, 1].Count + summonList[i, 2].Count != 0)
            {
                panelViewObj = Instantiate(panelObj, scrollViewContent.transform);
                button = panelViewObj.GetComponentsInChildren<Button>();
                listNum++;
                for (j = 0; j < 3; j++)
                {
                    buttonImage = button[j].GetComponent<Image>();
                    buttonImage.sprite = summonPortrait[i];
                    textInChild = button[j].GetComponentsInChildren<TextMeshProUGUI>();
                    textInChild[0].text = (i * 3 + j).ToString();
                    textInChild[1].text = summonList[i, j].Count.ToString();
                    if (summonList[i, j].Count == 0)
                    {
                        color = buttonImage.color;
                        color.a = 0.01f;
                        buttonImage.color = color;
                    }
                }
            }
        }
        content.anchoredPosition = previousPos;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 wheelInput = Input.mouseScrollDelta;
        Vector3 mousePos = Input.mousePosition;
        scrollPos = content.anchoredPosition;

        if (mousePos.x <= Screen.width * 0.18)
        {
            if (listNum < 9)
            {
                content.anchoredPosition = scrollPos;
            }
            else if (wheelInput.y < 0)
            {
                if (scrollPos.y + Screen.height < panelRect.rect.height * listNum)
                {
                    scrollPos.y += 15;
                    content.anchoredPosition = scrollPos;
                }
            }
            else if (wheelInput.y > 0)
            {
                if (scrollPos.y > 0)
                {
                    scrollPos.y -= 15;
                    content.anchoredPosition = scrollPos;
                }
            }
            else if (scrollPos.y + Screen.height > panelRect.rect.height * listNum)
            {
                scrollPos.y = panelRect.rect.height * listNum;
                content.anchoredPosition = scrollPos;
            }
        }
        else
        {
            ifPanel = GameObject.Find("InfoPanel(Clone)");
            if (ifPanel != null)
            {
                Destroy(ifPanel);
            }
        }
    }
}