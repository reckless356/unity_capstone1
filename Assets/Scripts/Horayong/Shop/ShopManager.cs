using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Linq;

public class ShopManager : MonoBehaviour
{
    public CanvasGroup root;
    public Button[] buyButton = new Button[3];
    public Button rerollButton, levelUpButton;
    public Image[] portrait = new Image[3];
    public Image[] upgradeShaderImage = new Image[3];
    public Image goldPanel, numOfSummonPanel;
    public Sprite[] summonSprite = new Sprite[21];
    public TextMeshProUGUI[] summonName = new TextMeshProUGUI[3];
    public TextMeshProUGUI[] price = new TextMeshProUGUI[3];
    public TextMeshProUGUI currentGold, numberOfSummon, currentLevel;
    public TextMeshProUGUI rerollPrice, levelUpPrice;
    public GameObject remainFreeRerollObject;
    public TextMeshProUGUI remainFreeReroll;
    public TextMeshProUGUI[] percent = new TextMeshProUGUI[5];
    public CanvasGroup[] buyButtonCanvas = new CanvasGroup[3];
    public ParticleSystem sellParticle;
    public bool doingAnimation1 = false;
    public bool doingAnimation2 = false;

    public int[] summonIndex = new int[3];
    public int[] summonPrices = new int[3];
    int[] originPrices = new int[3];
    public int currentRelicPrice = 0;

    public Material cost10Material, cost30Material, cost100Material, cost300Material, rerlicMaterial;
    public Material silver, gold, silverWeak, goldWeak;
    int buyFlag = 0;
    int forthBuyCount = 1;
    public int freeReroll = 0;
    public bool flagPurchase = false;
    public CanvasGroup summonPopUp, relicPopUp;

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

    // 무료 리롤을 하나 추가
    public void GetFreeReroll()
    {
        freeReroll++;
        rerollPrice.text = "0";
        Refresh();
    }

    public void RefreshPopulation()
    {
        float summonCount = playerSummon.GetSummonCount();
        string summonCountStr = summonCount.ToString(summonCount % 1 == 0 ? "F0" : "F1");

        currentGold.text = playerData.gold.ToString();
        currentLevel.text = "LV. " + playerData.level.ToString();
        numberOfSummon.text = summonCountStr + " / " + data.levelDatas[playerData.level].maxSummon.ToString();
        if (data.levelDatas[playerData.level].maxSummon <= summonCount)
        {
            numberOfSummon.color = Color.red;
        }
        else
        {
            numberOfSummon.color = Color.white;
        }
    }

    float[] relicBuyCount = { 0, 0, 0 };
    public float relicCountM = 1.05f; // 한번 살수록 비싸지는 배율
    int[] sameSummon = new int[3]; // 상점에 똑같은 소환수가 여러개 떴을때
    public void Refresh()
    {
        RefreshPopulation();

        // 무료 리롤 체크
        if (freeReroll > 0)
        {
            rerollPrice.text = "0";
            rerollButton.image.material = cost300Material;
            remainFreeRerollObject.SetActive(true);
            remainFreeReroll.text = freeReroll.ToString();

        }
        else
        {
            remainFreeRerollObject.SetActive(false);
            rerollPrice.text = Mathf.RoundToInt(data.levelDatas[playerData.level].rerollCost * rerollM).ToString();
            rerollButton.image.material = null;
        }
        int maxLevel = playerData.maxLevel;

        if (playerData.level < maxLevel)
            levelUpPrice.text = data.levelDatas[playerData.level].levelUpCost.ToString();
        else
            levelUpPrice.text = "Max";

        int level = playerData.level;
        if (GM.relicManager.restartLevel != 0) level -= GM.relicManager.restartLevel;
        if (level < 1) level = 1;
        var L = data.levelDatas[level];
        percent[0].text = L.pCost10.ToString() + "%";
        percent[1].text = L.pCost30.ToString() + "%";
        percent[2].text = L.pCost100.ToString() + "%";
        percent[3].text = L.pCost300.ToString() + "%";
        percent[4].text = (data.levelDatas[playerData.level].pRelic * pRelicM).ToString() + "%";


        float currentPrice;
        int originPrice;

        for (int i = 0; i < 3; i++)
        {
            if (summonIndex[i] < 21)
            {
                portrait[i].sprite = summonSprite[summonIndex[i]];
                portrait[i].material = null;
                currentPrice = data.summonDatas[summonIndex[i]].star[0].price;
                originPrice = (int)currentPrice;

                // 퇴화로 3마리씩 살때
                if (GM.relicManager.restartSummons == 3)
                {
                    if (GM.listControl.summonList[summonIndex[i], 1].Count == 2)
                        buyButton[i].image.material = gold; // 3성 조합
                    else
                        buyButton[i].image.material = silver; // 2성 조합
                }
                // 퇴화로 9마리씩 살때
                else if (GM.relicManager.restartSummons == 9)
                {
                    buyButton[i].image.material = gold; // 3성 조합
                }

                // 구매시 바로 조합될때 버튼 테두리 색 표시
                else if (GM.listControl.summonList[summonIndex[i], 0].Count >= 3 - sameSummon[i])
                {
                    if (GM.listControl.summonList[summonIndex[i], 1].Count >= 2)
                    {
                        if (GM.listControl.summonList[summonIndex[i], 0].Count == 2)
                            buyButton[i].image.material = gold; // 3성 조합
                        else
                            buyButton[i].image.material = goldWeak; // 2~3개사면 3성 조합 
                    }
                    else
                    {
                        if (GM.listControl.summonList[summonIndex[i], 0].Count == 2)
                            buyButton[i].image.material = silver; // 2성 조합
                        else
                            buyButton[i].image.material = silverWeak; // 2~3개사면 2성 조합 
                    }
                }
                else
                {
                    buyButton[i].image.material = null;
                }
            }
            else
            {
                upgradeShaderImage[i].material = null;
                buyButton[i].image.material = null;
                portrait[i].sprite = GM.relicDropsSpawner.sprites[summonIndex[i] - 21];
                currentPrice = currentRelicPrice;
                summonName[i].text = GM.data.relicDatas[summonIndex[i] - 21].Name;
                if (GM.data.relicDatas[summonIndex[i] - 21].grade == Data.RelicGrade.common)
                {
                    portrait[i].material = GM.lvEvent.commonMaterial;
                    currentPrice *= Mathf.Pow(relicCountM, relicBuyCount[0]);
                }
                else if (GM.data.relicDatas[summonIndex[i] - 21].grade == Data.RelicGrade.uncommon)
                {
                    currentPrice *= 1.9f;
                    currentPrice *= Mathf.Pow(relicCountM, relicBuyCount[1]);
                    portrait[i].material = GM.lvEvent.uncommonMaterial;
                }
                else if (GM.data.relicDatas[summonIndex[i] - 21].grade == Data.RelicGrade.rare)
                {
                    currentPrice *= 3.6f;
                    currentPrice *= Mathf.Pow(relicCountM, relicBuyCount[2]);
                    portrait[i].material = GM.lvEvent.rareMaterial;
                }
                originPrice = (int)currentPrice;

                Data.RelicIndex relicIndex = (Data.RelicIndex)summonIndex[i] - 21;

                // 파편 할인
                if (relicIndex == Data.RelicIndex.SmallRelicFragments
                || relicIndex == Data.RelicIndex.GreenRelicFragments || relicIndex == Data.RelicIndex.BlueRelicsFragments)
                {
                    currentPrice *= 1 - GM.relicManager.fragmentDiscount;
                    // 파편은 30% 저렴
                    currentPrice *= 0.7f;
                }
            }

            currentPrice *= curResection;

            var RM = GM.relicManager;
            if (summonIndex[i] < 21)
            {
                currentPrice *= 1 - RM.summonDiscount;
                currentPrice *= 1 - RM.summonDiscount2;
                currentPrice *= RM.restartDiscount;
            }
            else
            {
                currentPrice *= 1 - RM.relicDiscount;
                currentPrice *= 1 - RM.relicDiscount2;
                if (currentPrice < 0) currentPrice = 0;
            }

            if (buyFlag == 0)
                currentPrice *= 1 - RM.firstDiscount;
            else if (buyFlag == 1)
                currentPrice *= 1 - RM.secondDiscount;

            if (forthBuyCount == 0)
                currentPrice *= 1 - RM.forthDiscount;

            // 최종 정수 반올림
            currentPrice = Mathf.RoundToInt(currentPrice);

            summonPrices[i] = (int)currentPrice;
            originPrices[i] = originPrice;
            price[i].text = currentPrice.ToString();
            if (playerData.gold < currentPrice)
            {
                portrait[i].color = Color.gray;
            }
            else
            {
                portrait[i].color = Color.white;
            }
            if (summonIndex[i] < 21)
            {
                summonName[i].text = data.summonDatas[summonIndex[i]].star[0].name;
                switch (data.summonDatas[summonIndex[i]].star[0].price)
                {
                    case 10:
                        upgradeShaderImage[i].material = null;
                        //buyButton[i].image.material = null;
                        break;
                    case 30:
                        upgradeShaderImage[i].material = cost30Material;
                        //buyButton[i].image.material = cost30Material;
                        break;
                    case 100:
                        upgradeShaderImage[i].material = cost100Material;
                        //buyButton[i].image.material = cost100Material;
                        break;
                    case 300:
                        upgradeShaderImage[i].material = cost300Material;
                        //buyButton[i].image.material = cost300Material;
                        break;
                    default:
                        break;
                }
            }
        }
    }

    public void RandomizeShop()
    {
        // 절제력 검사
        if (isResection && buyFlag == 0) curResection = 1 - resectionPercent;
        else curResection = 1;

        for (int i = 0; i < 3; i++)
        {
            // 유물을 구매하지 않고 리롤했다면 다시 풀에 넣자
            if (summonIndex[i] >= 21 && buyButton[i].interactable == true)
                GM.relicDropsSpawner.AddToPool((Data.RelicIndex)(summonIndex[i] - 21));

            summonIndex[i] = GetRandomIndexByLevel();
            currentRelicPrice = GM.timeDataManager.relicPrice;
            buyButton[i].interactable = true;
            buyButtonCanvas[i].alpha = 1.0f;
        }
        buyFlag = 0;

        SetSameSummon();
        Refresh();
    }

    // 각 버튼에 존재하는 소환수가 각각 몇개 겹쳤는지 확인
    void SetSameSummon()
    {
        for (int i = 0; i < 3; i++)
            sameSummon[i] = 1;
        if (buyButton[0].interactable && buyButton[1].interactable && summonIndex[0] == summonIndex[1])
        {
            sameSummon[0]++; sameSummon[1]++;
        }
        if (buyButton[1].interactable && buyButton[2].interactable && summonIndex[1] == summonIndex[2])
        {
            sameSummon[1]++; sameSummon[2]++;
        }
        if (buyButton[2].interactable && buyButton[0].interactable && summonIndex[2] == summonIndex[0])
        {
            sameSummon[2]++; sameSummon[0]++;
        }
    }

    public int thinkAboutRelicNum = 0;
    int thinkAboutNum = 0;
    int isThinkAboutItLater = 0; // 1에서 첫 3개의 유물을 보여주고, 2에서 다음 3개의 유물, 3에서 유물효과 종료
    public float thinkDiscount = 0.2f;
    List<int>[] relics = new List<int>[3];
    public void RelicThinkAboutItLater(bool isStarted) // 두번째 3개의 유물을 볼때는 isStarted = true
    {
        if (!isStarted)
        {
            thinkAboutNum = thinkAboutRelicNum / 3;
            isThinkAboutItLater = 1;
            freeReroll += thinkAboutNum - 1;
            relics[0] = GM.relicDropsSpawner.GetRandomRelic(Data.RelicGrade.common, thinkAboutNum, 3).ToList();
            relics[1] = GM.relicDropsSpawner.GetRandomRelic(Data.RelicGrade.uncommon, thinkAboutNum, 3).ToList();
            relics[2] = GM.relicDropsSpawner.GetRandomRelic(Data.RelicGrade.rare, thinkAboutNum, 3).ToList();
        }
        else isThinkAboutItLater++;

        // 유물효과 종료
        if (isThinkAboutItLater == thinkAboutNum + 1)
        {
            isThinkAboutItLater = 0;
            RandomizeShop();
            return;
        }
        else if (isThinkAboutItLater >= 2)
        {
            for (int i = 0; i < 3; i++)
            {
                // 유물을 구매하지 않고 리롤했다면 다시 풀에 넣자
                if (summonIndex[i] >= 21 && buyButton[i].interactable == true)
                    GM.relicDropsSpawner.AddToPool((Data.RelicIndex)(summonIndex[i] - 21));
            }
        }

        for (int i = 0; i < 3; i++)
        {
            summonIndex[i] = relics[i][isThinkAboutItLater - 1] + 21;

            currentRelicPrice = (int)(GM.timeDataManager.relicPrice * (1 - thinkDiscount));
            buyButton[i].interactable = true;
            buyButtonCanvas[i].alpha = 1.0f;
        }
        buyFlag = 0;

        Refresh();
    }

    public float pRelicM = 1;
    private int GetRandomIndexByLevel()
    {
        int tmp = Random.Range(0, 100);

        int level = playerData.level;
        if (GM.relicManager.restartLevel != 0) level -= GM.relicManager.restartLevel;
        if (level < 1) level = 1;
        var L = data.levelDatas[level];
        int select = Util.RandomSelect5(L.pCost10, L.pCost30, L.pCost100, L.pCost300, data.levelDatas[playerData.level].pRelic * pRelicM);

        switch (select)
        {
            case 0:
                return Random.Range(0, 6);
            case 1:
                return Random.Range(6, 12);
            case 2:
                return Random.Range(12, 18);
            case 3:
                return Random.Range(18, 21);
            case 4:
                return GM.relicDropsSpawner.GetRandomRelic((Data.RelicGrade)Util.RandomSelect3(34, 27, 16), 1, 3).FirstOrDefault() + 21;
        }

        return 0;
    }

    public int GetEmptyNum()
    {
        return data.levelDatas[playerData.level].maxSummon - (int)playerSummon.GetSummonCount();
    }

    public void OnBuyButtonClick(int buttonIndex)
    {
        // 구매 후의 소환수 개수가 최대 개수를 넘지 않는지
        float afterBuy;
        int upgradeFlag = 0;
        if (GM.relicManager.isSmallFood && summonIndex[buttonIndex] < 21)
        {
            int c = data.summonDatas[summonIndex[buttonIndex]].star[0].cost;
            float smallSummon = GM.relicManager.smallFoods[c - 1];
            afterBuy = playerSummon.GetSummonCount() + smallSummon;
        }
        else afterBuy = playerSummon.GetSummonCount() + 1 * GM.relicManager.restartFoodM;

        // 구매했을 때 업그레이드 되는지 체크
        if (summonIndex[buttonIndex] < 21)
        {
            // 퇴화로 3마리씩 사질때는 3성을 만들 수 있는지만 체크
            if (GM.relicManager.restartSummons == 3)
            {
                if (GM.listControl.summonList[summonIndex[buttonIndex], 1].Count >= 3 - sameSummon[buttonIndex])
                    upgradeFlag = sameSummon[buttonIndex];
            }
            else if (GM.relicManager.restartSummons == 9) upgradeFlag = 0;

            // 보유 1성개수 + 상점 1성개수가 3일때
            else if (GM.listControl.summonList[summonIndex[buttonIndex], 0].Count >= 3 - sameSummon[buttonIndex])
            {
                upgradeFlag = sameSummon[buttonIndex];
            }
        }

        // 최대 소환수 검사 또는 유물 구매일 경우 또는 구매했을때 업그레이드 되는경우
        if (afterBuy <= data.levelDatas[playerData.level].maxSummon || summonIndex[buttonIndex] >= 21 || upgradeFlag != 0)
        {
            // 보유 골드 검사 or 뒷 일은 나중에
            if (playerData.gold >= summonPrices[buttonIndex] || isThinkAboutItLater != 0)
            {
                buyButtonCanvas[buttonIndex].alpha = 0.0f;
                playerData.gold -= summonPrices[buttonIndex];

                if (summonIndex[buttonIndex] < 21)
                {
                    for (int i = 0; i < GM.relicManager.restartSummons; i++)
                        playerSummon.AddSummon((Data.SummonIndex)summonIndex[buttonIndex], 0, GM.playerPos, Mathf.RoundToInt((float)summonPrices[buttonIndex] / GM.relicManager.restartSummons));

                    GM.googleSheetPlayLog.summonBuyNum[summonIndex[buttonIndex]]++;
                    GM.googleSheetPlayLog.summonGoldTotal += originPrices[buttonIndex];
                }
                else
                {
                    GM.relicManager.GetRelic((Data.RelicIndex)(summonIndex[buttonIndex] - 21), true, true);
                    float buyCountAdd = 1;

                    // 파편은 유물을 40%만 비싸지게 함
                    if (Util.IsFragment((Data.RelicIndex)summonIndex[buttonIndex] - 21)) buyCountAdd = 0.4f;

                    // 다른 등급의 유물도 비싸지게 함 (일반10%, 고급20%, 레어30%)
                    if (GM.data.relicDatas[summonIndex[buttonIndex] - 21].grade == Data.RelicGrade.common)
                    {
                        relicBuyCount[0] += buyCountAdd;
                        relicBuyCount[1] += buyCountAdd * 0.2f;
                        relicBuyCount[2] += buyCountAdd * 0.3f;
                    }

                    if (GM.data.relicDatas[summonIndex[buttonIndex] - 21].grade == Data.RelicGrade.uncommon)
                    {
                        relicBuyCount[0] += buyCountAdd * 0.1f;
                        relicBuyCount[1] += buyCountAdd;
                        relicBuyCount[2] += buyCountAdd * 0.3f;
                    }

                    if (GM.data.relicDatas[summonIndex[buttonIndex] - 21].grade == Data.RelicGrade.rare)
                    {
                        relicBuyCount[0] += buyCountAdd * 0.1f;
                        relicBuyCount[1] += buyCountAdd * 0.2f;
                        relicBuyCount[2] += buyCountAdd;
                    }

                    GM.googleSheetPlayLog.relicGoldTotal += originPrices[buttonIndex];
                }
                buyButton[buttonIndex].interactable = false;
                SetSameSummon();
                //summonPopUp.SetActive(false);
                //relicPopUp.SetActive(false);
                summonPopUp.alpha = 0;
                relicPopUp.alpha = 0;

                GM.audioManager.PlaySfx(AudioManager.Sfx.purchaseSummon);
                buyFlag++;
                if (GM.relicManager.forthDiscount != 0)
                    forthBuyCount = (forthBuyCount + 1) % 4;
                if (buyFlag == 3)
                {
                    if (isThinkAboutItLater == 0)
                        RandomizeShop();
                    else
                        RelicThinkAboutItLater(true);
                }
            }
            else
            {
                if (playerData.gold < summonPrices[buttonIndex] && doingAnimation1 == false)
                {
                    doingAnimation1 = true;
                    StartCoroutine(FailClickButton(goldPanel, currentGold, 1));
                }
            }
        }
        else
        {
            if (afterBuy > data.levelDatas[playerData.level].maxSummon && doingAnimation2 == false)
            {
                doingAnimation2 = true;
                StartCoroutine(FailClickButton(numOfSummonPanel, numberOfSummon, 2));
            }
        }
        Refresh();
    }

    public float rerollM = 1f;
    public void OnRerollButtonClick()
    {
        // 보유 골드 검사 or 뒷 일은 나중에 or 무료 리롤
        if (playerData.gold >= Mathf.RoundToInt(data.levelDatas[playerData.level].rerollCost * rerollM)
        || isThinkAboutItLater != 0 || freeReroll > 0)
        {
            if (freeReroll > 0)
                freeReroll--;
            else
                playerData.gold -= Mathf.RoundToInt(data.levelDatas[playerData.level].rerollCost * rerollM);

            GM.googleSheetPlayLog.rerollGoldTotal += data.levelDatas[playerData.level].rerollCostO;

            if (isThinkAboutItLater == 0)
                RandomizeShop();
            else
                RelicThinkAboutItLater(true);

            // 무료 쿠폰 검사
            if (GM.relicManager.isFreeCoupon && freeReroll == 0) GM.relicManager.FreeCoupon();

            sellParticle.Clear();
            sellParticle.Play();
            GM.audioManager.PlaySfx(AudioManager.Sfx.rerollShop);
            StartCoroutine(RerollEffect());
            rerollM += GM.timeDataManager.ascReroll;
        }
        else
        {
            if (playerData.gold < Mathf.RoundToInt(data.levelDatas[playerData.level].rerollCost * rerollM) && doingAnimation1 == false)
            {
                doingAnimation1 = true;
                StartCoroutine(FailClickButton(goldPanel, currentGold, 1));
            }
        }
    }
    protected virtual IEnumerator RerollEffect()
    {
        yield return new WaitForSeconds(1.0f);
        sellParticle.Stop();
    }
    public void OnLevelUpButtonClick()
    {
        int maxLevel = playerData.maxLevel;
        if (playerData.gold >= data.levelDatas[playerData.level].levelUpCost && playerData.level < maxLevel)
        {
            playerData.gold -= data.levelDatas[playerData.level].levelUpCost;
            GM.googleSheetPlayLog.rerollGoldTotal += data.levelDatas[playerData.level].levelUpCostO;

            level.LevelUP();
            GM.audioManager.PlaySfx(AudioManager.Sfx.levelupShop);
            Refresh();
        }
        else
        {
            if (playerData.gold < data.levelDatas[playerData.level].levelUpCost && doingAnimation1 == false)
            {
                doingAnimation1 = true;
                StartCoroutine(FailClickButton(goldPanel, currentGold, 1));
            }
        }
    }

    IEnumerator FailClickButton(Image curImage, TextMeshProUGUI curText, int idx)
    {
        int flag = 0;

        GM.audioManager.PlaySfx(AudioManager.Sfx.failToBuyReroll);
        curText.color = Color.red;
        while (flag < 40)
        {
            yield return new WaitForSeconds(0.01f);
            if (flag < 5)
            {
                curImage.rectTransform.Rotate(Vector3.forward, 1f);
            }
            else if (flag < 15)
            {
                curImage.rectTransform.Rotate(Vector3.back, 1f);
            }
            else if (flag < 25)
            {
                curImage.rectTransform.Rotate(Vector3.forward, 1f);
            }
            else if (flag < 35)
            {
                curImage.rectTransform.Rotate(Vector3.back, 1f);
            }
            else
            {
                curImage.rectTransform.Rotate(Vector3.forward, 1f);
            }
            flag++;
        }
        curImage.rectTransform.rotation = new Quaternion(0.0f, 0.0f, 0.0f, 0.0f);
        curText.color = Color.white;
        Refresh();
        if (idx == 1)
        {
            doingAnimation1 = false;
        }
        else if (idx == 2)
        {
            doingAnimation2 = false;
        }
    }

    bool[] buyButtonSave = new bool[3];
    public void SetAllButtonDefault()
    {
        rerollButton.interactable = false;
        levelUpButton.interactable = false;
        for (int i = 0; i < 3; i++)
        {
            buyButtonSave[i] = buyButton[i].interactable;
            buyButton[i].interactable = false;
        }
    }

    public void SetAllButtonInteractable()
    {
        rerollButton.interactable = true;
        levelUpButton.interactable = true;
        for (int i = 0; i < 3; i++)
        {
            buyButton[i].interactable = buyButtonSave[i];
        }
    }

    public bool isResection = false;
    public float resectionPercent = 0;
    public float curResection = 1;

    void Update()
    {
        if (Time.timeScale != 0f)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                OnRerollButtonClick();
            }
            if (Input.GetKeyDown(KeyCode.F))
            {
                OnLevelUpButtonClick();
            }
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                if (buyButton[0].interactable == true)
                {
                    OnBuyButtonClick(0);
                }
            }
            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                if (buyButton[1].interactable == true)
                {
                    OnBuyButtonClick(1);
                }
            }
            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                if (buyButton[2].interactable == true)
                {
                    OnBuyButtonClick(2);
                }
            }
        }
    }
}
