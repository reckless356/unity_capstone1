using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ShopManager : MonoBehaviour
{
    public CanvasGroup root;
    public Button[] buyButton = new Button[3];
    public Button rerollButton, levelUpButton;
    public Image[] portrait = new Image[3];
    public Sprite[] summonSprite = new Sprite[21];
    public TextMeshProUGUI[] summonName = new TextMeshProUGUI[3];
    public TextMeshProUGUI[] price = new TextMeshProUGUI[3];
    public TextMeshProUGUI currentGold, numberOfSummon, currentLevel;
    public TextMeshProUGUI rerollPrice, levelUpPrice;
    public TextMeshProUGUI[] percent = new TextMeshProUGUI[5];

    public int[] summonIndex = new int[3];

    public Material cost10Material, cost30Material, cost100Material, cost300Material, rerlicMaterial;
    private int buyFlag = 0;
    public int freeReroll = 0;

    GameManager GM;
    Data data;
    PlayerData playerData;
    Level level;
    PlayerSummon playerSummon;

    void Start()
    {
        GM = GameManager.instance;
        playerData = GM.playerData;
        playerSummon = GM.playerSummon;
        data = GM.data;
        level = GM.level;

        for (int i = 0; i < buyButton.Length; i++)
        {
            int index = i; // 로컬 변수에 인덱스 복사 (클로저 문제 방지)
            buyButton[i].onClick.AddListener(() => OnBuyButtonClick(index));
        }
        rerollButton.onClick.AddListener(() => OnRerollButtonClick());
        levelUpButton.onClick.AddListener(() => OnLevelUpButtonClick());
    }

    public void Refresh()
    {
        currentGold.text = playerData.gold.ToString();
        currentLevel.text = "Lv. " + playerData.level.ToString();
        numberOfSummon.text = playerSummon.GetSummonCount().ToString() + " / " + data.levelDatas[playerData.level].maxSummon.ToString();
        rerollPrice.text = data.levelDatas[playerData.level].rerollCost.ToString();
        levelUpPrice.text = data.levelDatas[playerData.level].levelUpCost.ToString();
        percent[0].text = data.levelDatas[playerData.level].pCost10.ToString() + "%";
        percent[1].text = data.levelDatas[playerData.level].pCost30.ToString() + "%";
        percent[2].text = data.levelDatas[playerData.level].pCost100.ToString() + "%";
        percent[3].text = data.levelDatas[playerData.level].pCost300.ToString() + "%";


        for (int i = 0; i < 3; i++)
        {
            portrait[i].sprite = summonSprite[summonIndex[i]];
            price[i].text = data.summonDatas[summonIndex[i]].star[0].price.ToString();
            summonName[i].text = data.summonDatas[summonIndex[i]].star[0].name;
            switch (data.summonDatas[summonIndex[i]].star[0].price)
            {
                case 10:
                    buyButton[i].image.material = null;
                    break;
                case 30:
                    buyButton[i].image.material = cost30Material;
                    break;
                case 100:
                    buyButton[i].image.material = cost100Material;
                    break;
                case 300:
                    buyButton[i].image.material = cost300Material;
                    break;
                default:
                    break;
            }
        }
    }
    public void RandomizeShop()
    {
        for (int i = 0; i < 3; i++)
        {
            summonIndex[i] = GetRandomIndexByLevel();
            buyButton[i].interactable = true;
        }
        buyFlag = 0;
        Refresh();
    }
    private int GetRandomIndexByLevel()
    {
        int tmp = Random.Range(0, 100);
        if (tmp < data.levelDatas[playerData.level].pCost10)
        {
            return Random.Range(0, 6);
        }
        else if (tmp < data.levelDatas[playerData.level].pCost10 + data.levelDatas[playerData.level].pCost30)
        {
            return Random.Range(6, 12);
        }
        else if (tmp < data.levelDatas[playerData.level].pCost10 + data.levelDatas[playerData.level].pCost30 + data.levelDatas[playerData.level].pCost100)
        {
            return Random.Range(12, 18);
        }
        else
        {
            return Random.Range(18, 21);
        }
    }

    public void OnBuyButtonClick(int buttonIndex)
    {
        // 최대 소환수 검사
        if (playerSummon.GetSummonCount() < data.levelDatas[playerData.level].maxSummon)
        {
            // 보유 골드 검사 or 뒷 일은 나중에
            if (playerData.gold >= data.summonDatas[summonIndex[buttonIndex]].star[0].price
            || GM.relicManager.isThinkAboutItLater)
            {
                playerData.gold -= data.summonDatas[summonIndex[buttonIndex]].star[0].price;
                playerSummon.AddSummon((Data.SummonIndex)summonIndex[buttonIndex], 0);
                buyButton[buttonIndex].interactable = false;
                buyFlag++;
                if (buyFlag == 3)
                {
                    RandomizeShop();
                }
            }
        }
        Refresh();
    }
    public void OnRerollButtonClick()
    {
        // 보유 골드 검사 or 뒷 일은 나중에
        if (playerData.gold >= data.levelDatas[playerData.level].rerollCost
        || GM.relicManager.isThinkAboutItLater)
        {
            playerData.gold -= data.levelDatas[playerData.level].rerollCost;
            RandomizeShop();
        }
    }
    public void OnLevelUpButtonClick()
    {
        if (playerData.gold >= data.levelDatas[playerData.level].levelUpCost && playerData.level < playerData.maxLevel)
        {
            playerData.gold -= data.levelDatas[playerData.level].levelUpCost;
            level.LevelUP();
            Refresh();
        }
    }
}
