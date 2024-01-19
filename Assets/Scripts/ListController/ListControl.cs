using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using JetBrains.Annotations;
using System.Linq;
using System.Text.RegularExpressions;
using System;
using TMPro;
using System.Dynamic;

public class ListControl : MonoBehaviour
{
    public bool[] unitFlag = new bool[21];
    public List<Summon>[,] summonList = new List<Summon>[21, 3];
    private Sprite[] summonPortrait = new Sprite[21];

    public GameObject[] listPanel = new GameObject[21];
    public TextMeshProUGUI[] listOneStarText = new TextMeshProUGUI[21];
    public TextMeshProUGUI[] listTwoStarText = new TextMeshProUGUI[21];
    public TextMeshProUGUI[] listThreeStarText = new TextMeshProUGUI[21];
    public TextMeshProUGUI[,] listPanelText = new TextMeshProUGUI[3, 21];
    public Image[] listOneStarImage = new Image[21];
    public Image[] listTwoStarImage = new Image[21];
    public Image[] listThreeStarImage = new Image[21];
    public Image[,] listImage = new Image[3, 21];

    public GameObject ifPanel;
    public RectTransform listPanelRect;
    public CanvasGroup canvasPanel;
    public TextMeshProUGUI[] textInChild = new TextMeshProUGUI[8];
    public TextMeshProUGUI[] moreInfoText = new TextMeshProUGUI[7];
    public GameObject moreInfo;

    public Image summonImage;
    public Image typeImage;
    public Sprite typeMelee, typeRanger, typeFlight;

    public StarBonusDisplay[] starBonusDisplay;
    public DeadIconDisplay[] deadIconDisplays;

    GameManager GM;
    PlayerData playerData;
    PlayerSummon playerSummon;
    Data data;
    ShopManager shopManager;
    RelicManager relicManager;
    Player player;

    public float sellPercent = 0.3f;
    public bool isPayback = false;
    public float paybackPercent = 0;
    public bool flagThree = false;
    //public bool flagMVU = false;
    public int unitNum = -1;
    public int mostUnit = -1;
    public int mostPrice = -1;
    public bool flagMHU = false;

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

        for (i = 0; i < 21; i++)
        {
            listPanelText[0, i] = listOneStarText[i];
            listPanelText[1, i] = listTwoStarText[i];
            listPanelText[2, i] = listThreeStarText[i];
            listImage[0, i] = listOneStarImage[i];
            listImage[1, i] = listTwoStarImage[i];
            listImage[2, i] = listThreeStarImage[i];
        }

        // 추가 수치 정보 토글설정 불러오기
        if (PlayerPrefs.GetInt("IsMoreInfo") == 1)
        {
            moreInfo.SetActive(true);
            GM.data.summonDatas[0].star[2].RefreshMoreStat();
        }
    }

    public void UpdateThree()
    {
        relicManager.StarSummons(2, relicManager.atk5M, relicManager.attM_three, -1);
        relicManager.GetCurrentThree();
        int num3star = relicManager.GetCurrentThree();
        relicManager.StarSummons(2, relicManager.atk5M, relicManager.attM_three, 1);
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
                            cur.Sell(Mathf.RoundToInt(cur.boughtPrice * sellPercent));
                            shopManager.Refresh();
                        }
                    }
                }
            }
        }
    }

    public void KillRandomUnit()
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
                            cur.Kill();
                        }
                    }
                }
            }
        }
    }

    public void GetRandom3StarUnit(int _star)
    {
        int randomValue;

        randomValue = UnityEngine.Random.Range(18, 21);
        playerSummon.AddSummon((Data.SummonIndex)randomValue, _star, GM.playerPos, data.summonDatas[randomValue].star[_star].price);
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
                        cur.Sell((int)(cur.boughtPrice * _sellPercent), false);
                    }
                }
            }
        }
        shopManager.Refresh();
    }

    // MH유닛의 인덱스를 반환, out으로는 개수를 반환
    public int MostHavingUnit(out int num)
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
        num = mostNum;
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
        if (GM.playerSummon.summons.Count == 0) return 0;
        List<Summon> sortedSummons = GM.playerSummon.summons;

        float curTime = Time.time;
        for (int i = 0; i < sortedSummons.Count; i++)
        {
            float summonTime = curTime - sortedSummons[i].summonedTime;
            float dps = (summonTime > 0) ? sortedSummons[i].totalDamage / summonTime : 0;
        }

        sortedSummons = sortedSummons.OrderByDescending(s => s.dps).ToList();

        int mvIndex = (int)sortedSummons[0].stat.index * 3 + sortedSummons[0].stat.star;
        return mvIndex;
    }

    public IEnumerator MostDpsUnit()
    {
        while (true)
        {
            yield return new WaitForSeconds(2);

            if (GM.playerSummon.summons.Count == 0) continue;
            List<Summon> sortedSummons = GM.playerSummon.summons;

            float curTime = Time.time;
            for (int i = 0; i < sortedSummons.Count; i++)
            {
                sortedSummons[i].dps = sortedSummons[i].CalculateDPS();
            }

            sortedSummons = sortedSummons.OrderByDescending(s => s.dps).ToList();

            int mvIndex = (int)sortedSummons[0].stat.index * 3 + sortedSummons[0].stat.star;
            if (GM.relicManager.mvUnit != mvIndex)
            {
                GM.relicManager.UpdateMVUnit(mvIndex);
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
        if (buttonX == i && buttonY == j && summonList[i, j].Count >= 3)
        {
            buttonX = -1;
            buttonY = -1;
            canvasPanel.alpha = 0.0f;
        }

        var upgradeSummon = summonList[i, j][0];
        upgradeSummon.liststate = 0;
        upgradeSummon.HideHpSlider();
        // 샀던 가격을 다음 성에게 전달
        upgradeSummon.boughtPrice += summonList[i, j][2].boughtPrice + summonList[i, j][1].boughtPrice;

        summonList[i, j][2].Upgrade(upgradeSummon.transform);
        summonList[i, j][1].Upgrade(upgradeSummon.transform);

        StartCoroutine(playerSummon.UpgradeSummon(upgradeSummon, j));
        GM.endingControl.upgradeNum++;
        GM.endingControl.summonList[i, j + 1]++;

        if (GM.relicManager.rebirthFlag != 0) GM.relicManager.Rebirth((Data.SummonIndex)i, j);

        // 3성이 조합 되었다면
        if (j == 1)
        {
            if (flagThree) UpdateThree();

            if (isPayback) player.PaybackCoin(Mathf.RoundToInt(upgradeSummon.boughtPrice * paybackPercent));

            DisplayStarBonus(i);
        }
    }

    public void DisplayStarBonus(int index)
    {
        Vector3 buttonWorldPos = listPanel[index].transform.position;
        if (starBonusDisplay[index].isDisplaying)
        {
            starBonusDisplay[index].StopAllCoroutines();
        }
        starBonusDisplay[index].StartCoroutine(starBonusDisplay[index].DisplayStarBonus(buttonWorldPos, index, summonList[index, 2].Count));
    }

    // 최대 10개의 사망 아이콘 표시 가능
    const int deadIconNum = 10;
    public void DisplayDeadIcon(int index, int star)
    {
        for (int i = 0; i < deadIconNum; i++)
        {
            // 재생중인 아이콘은 넘어가고
            if (deadIconDisplays[i].isDisplaying) continue;

            deadIconDisplays[i].StartCoroutine(deadIconDisplays[i].DisplayDeadIcon(listImage[star, index].transform));
            break;
        }
    }

    public void SellUnit(int i, int j)
    {
        Summon cur = summonList[i, j][0];
        cur.Sell(Mathf.RoundToInt(cur.boughtPrice * sellPercent));
        shopManager.Refresh();
    }

    public void AddUnit(Summon summon, int i, int j)
    {
        summonList[i, j].Add(summon);
        GM.endingControl.summonList[i, j]++;
        if (summonList[i, j].Count >= 3 && (j == 0 || j == 1))
        {
            UpgradeUnit(i, j);
        }
        if (summonList[i, 0].Count * summonList[i, 1].Count * summonList[i, 2].Count != 0 && unitFlag[i] == false)
        {
            unitFlag[i] = true;
            relicManager.UpdateSpecificUnit(i, 1);
        }

        if (flagMHU)
        {
            int unitNum = MostHavingUnit(out int num);
            if (unitNum != relicManager.mhUnit)
            {
                relicManager.UpdateMHUnit(unitNum, num);
            }
        }

        AddButton(i);
    }

    public void DeathUnit(Summon summon, bool isDead = false)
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
                            RemoveButton(i, j, isDead);
                            if (summonList[i, 0].Count * summonList[i, 1].Count * summonList[i, 2].Count == 0 && unitFlag[i])
                            {
                                unitFlag[i] = false;
                                relicManager.UpdateSpecificUnit(i, -1);
                            }
                            if (buttonX == i && buttonY == j)
                            {
                                buttonX = -1;
                                buttonY = -1;
                                canvasPanel.alpha = 0.0f;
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
                                int unitNum = MostHavingUnit(out int num);
                                if (unitNum != relicManager.mhUnit)
                                {
                                    relicManager.UpdateMHUnit(unitNum, num);
                                }
                            }
                        }
                    }
                }
            }
        }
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

    const float zeroAlpha = 0.03f;
    public void AddButton(int index)
    {
        if (!listPanel[index].activeSelf)
        {
            listPanel[index].SetActive(true);
        }
        Color color;
        for (int i = 0; i < 3; i++)
        {
            listPanelText[i, index].text = summonList[index, i].Count.ToString();
            if (summonList[index, i].Count == 0)
            {
                color = listImage[i, index].color;
                color.a = i == 2 ? zeroAlpha * 0.5f : zeroAlpha;
                listImage[i, index].color = color;
            }
            else
            {
                color = listImage[i, index].color;
                color.a = 1;
                listImage[i, index].color = color;
            }
        }
    }

    public void RemoveButton(int index, int star, bool isDead = false)
    {
        Color color;
        listPanelText[star, index].text = summonList[index, star].Count.ToString();
        if (summonList[index, star].Count == 0)
        {
            color = listImage[star, index].color;
            color.a = star == 2 ? zeroAlpha * 0.5f : zeroAlpha;
            listImage[star, index].color = color;
        }
        if (summonList[index, 0].Count + summonList[index, 1].Count + summonList[index, 2].Count == 0)
        {
            if (isDead) StartCoroutine(DelayedDeadList(index));
            else listPanel[index].SetActive(false);
        }
    }

    IEnumerator DelayedDeadList(int index)
    {
        float delay = (DeadIconDisplay.displayDuration + DeadIconDisplay.fadeDuration) * 1.1f;
        yield return new WaitForSecondsRealtime(delay);

        if (summonList[index, 0].Count + summonList[index, 1].Count + summonList[index, 2].Count == 0)
            listPanel[index].SetActive(false);
    }

    public TextMeshProUGUI[] starBonusText = new TextMeshProUGUI[3];
    public Image starBonusStar;
    public Color activeText;
    public Color disableStar, disableText;
    public void SetStarBonus(bool isSet)
    {
        if (isSet)
        {
            starBonusStar.color = Color.white;
            starBonusText[0].color = activeText;
            starBonusText[1].color = activeText;
            starBonusText[2].color = Color.white;
        }
        else
        {
            starBonusStar.color = disableStar;
            starBonusText[0].color = disableText;
            starBonusText[1].color = disableText;
            starBonusText[2].color = disableText;
        }
    }

    public bool isInfo = false;
    public int index, star;
    public void RefreshMoreInfo(float damage, float atkspd, float crit, float critD, float modifier, float final, float totalDPS)
    {
        moreInfoText[0].text = MoreInfoFtoS(damage);
        moreInfoText[1].text = MoreInfoFtoS(atkspd);
        moreInfoText[2].text = MoreInfoItoS(crit);
        moreInfoText[3].text = MoreInfoItoS(critD);
        moreInfoText[4].text = MoreInfoFtoS(modifier);
        moreInfoText[5].text = final.ToString("0.##") + "배";
        moreInfoText[6].text = totalDPS.ToString("F2") + "배";
    }

    // 1일때 0%
    string MoreInfoFtoS(float value)
    {
        if (value == 1) return "0%";
        else if (value < 1) return Mathf.RoundToInt((value - 1) * 100).ToString() + "%";
        else return "+" + Mathf.RoundToInt((value - 1) * 100).ToString() + "%";
    }

    // 0일때 0%
    string MoreInfoItoS(float value)
    {
        if (value == 0) return "0%";
        else if (value < 0) return Mathf.RoundToInt((value - 1) * 100).ToString() + "%";
        else return "+" + Mathf.RoundToInt(value).ToString() + "%";
    }

    public GameObject sellIcon;
    public RectTransform sellRect;
    public TextMeshProUGUI sellText;
    public void DisplaySellIcon(bool isDisplay, int sellPrice = 0, Vector3? position = null)
    {
        if (isDisplay)
        {
            sellIcon.SetActive(true);
            sellIcon.transform.position = (Vector3)position;
            sellText.text = $"{sellPrice}G";
        }
        else
        {
            sellIcon.SetActive(false);
        }
    }

    private void Update()
    {
        // 프레스 방식
        // if (Input.GetKey(KeyCode.LeftShift) && isInfo)
        // {
        //     if (!moreInfo.activeSelf)
        //     {
        //         moreInfo.SetActive(true);
        //         GM.data.summonDatas[index].star[2].RefreshMoreStat();
        //     }
        // }
        // else if (Input.GetKeyUp(KeyCode.LeftShift))
        // {
        //     moreInfo.SetActive(false);
        // }

        // 토글 방식
        if (Input.GetKeyDown(KeyCode.LeftShift) && isInfo)
        {
            if (!moreInfo.activeSelf)
            {
                moreInfo.SetActive(true);
                PlayerPrefs.SetInt("IsMoreInfo", 1);
                GM.data.summonDatas[index].star[2].RefreshMoreStat();
            }
            else
            {
                moreInfo.SetActive(false);
                PlayerPrefs.SetInt("IsMoreInfo", 0);
            }
        }
    }
}