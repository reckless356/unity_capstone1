using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

public class ShopController : MonoBehaviour
{
    private Button buyButton1, buyButton2, buyButton3, rerollButton, levelUpButton;
    public VisualElement buySummon1, buySummon2, buySummon3, expBar, shopRoot, shop, soldOut1, soldOut2, soldOut3;
    public Label labelLevel, labelGold, labelSummonNum, priceSummon1, priceSummon2, priceSummon3, priceLevelUp, priceReroll, percent1, percent2, percent3, percent4;
    private Vector3 rerollButtonScale, buyButtonScale, levelUpButtonScale;
    Dictionary<string, int> summonDictionary = new Dictionary<string, int>();
    public Sprite[] summonPortrait = new Sprite[21];
    public int[] curBuyIndex = new int[3];
    public int[] curPriceIndex = new int[3];
    //public int pCost10=25, pCost30=25, pCost100=25, pCost300=25;
    //float expBarScale = 1.0f;
    public int flagBuy = 0;
    private float targetPosition = 0.0f; // 목표 위치
    private float originalPosition = 300f; // 원래 위치 (아래쪽 방향)
    private float duration = 0.5f; // 애니메이션 지속 시간 (초)
    public int freeReroll = 0;

    // 애니메이션의 시작 위치 및 종료 위치
   

    PlayerData playerData;
    PlayerSummon playerSummon;
    Data data;
    Level level;
    

    void Start()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        playerData = GameManager.instance.playerData;
        playerSummon = GameManager.instance.playerSummon;
        data = GameManager.instance.data;
        level = GameManager.instance.level;

        buyButton1 = root.Q<Button>("buyButton1");
        buyButton2 = root.Q<Button>("buyButton2");
        buyButton3 = root.Q<Button>("buyButton3");

        buySummon1 = root.Q<VisualElement>("buySummon1");
        buySummon2 = root.Q<VisualElement>("buySummon2");
        buySummon3 = root.Q<VisualElement>("buySummon3");
        
        soldOut1 = root.Q<VisualElement>("soldOut1");
        soldOut2 = root.Q<VisualElement>("soldOut2");
        soldOut3 = root.Q<VisualElement>("soldOut3");

        shop = root.Q<VisualElement>("shop");
        shopRoot = root.Q<VisualElement>("shopRoot");
        expBar = root.Q<VisualElement>("expBar");
        
        levelUpButton = root.Q<Button>("levelButton");
        rerollButton = root.Q<Button>("rerollButton");
        labelLevel = root.Q<Label>("labelLevel");
        labelGold = root.Q<Label>("labelGold");
        
        labelSummonNum = root.Q<Label>("labelSummonNum");
        priceSummon1 = root.Q<Label>("priceSummon1");
        priceSummon2 = root.Q<Label>("priceSummon2");
        priceSummon3 = root.Q<Label>("priceSummon3");
        priceLevelUp = root.Q<Label>("priceLevelUp");
        priceReroll = root.Q<Label>("priceReroll");
        percent1 = root.Q<Label>("percent1");
        percent2 = root.Q<Label>("percent2");
        percent3 = root.Q<Label>("percent3");
        percent4 = root.Q<Label>("percent4");

        //label초기화
        labelLevel.text = "Lv." + playerData.level.ToString();
        labelGold.text = playerData.gold.ToString();
        labelSummonNum.text = playerSummon.GetSummonCount().ToString() + "/" + data.levelDatas[playerData.level].maxSummon.ToString();
        
        //버튼 크기 초기값 저장
        levelUpButtonScale = levelUpButton.transform.scale;
        rerollButtonScale = rerollButton.transform.scale;
        buyButtonScale = buyButton1.transform.scale;
        
        //클릭이벤트
        buyButton1.RegisterCallback<ClickEvent>(BuyButtonClicked1);
        buyButton2.RegisterCallback<ClickEvent>(BuyButtonClicked2);
        buyButton3.RegisterCallback<ClickEvent>(BuyButtonClicked3);
        rerollButton.RegisterCallback<ClickEvent>(RerollButtonClicked);
        levelUpButton.RegisterCallback<ClickEvent>(LevelUpButtonClicked);
        shop.style.top = originalPosition; // 아래에서 시작하는 위치 설정

        shopRoot.RegisterCallback<MouseEnterEvent>(e => StartCoroutine(AnimateShop(targetPosition)));
        shopRoot.RegisterCallback<MouseLeaveEvent>(e => StartCoroutine(AnimateShop(originalPosition)));

        MakeSummonAddress();
        Refresh();
        RandomizeShop();
    }


    IEnumerator AnimateShop(float endPosition)
    {
        float time = 0;
        float startPosition = shop.resolvedStyle.top;

        while (time < duration)
        {
            time += Time.deltaTime;
            float newPosition = Mathf.Lerp(startPosition, endPosition, time / duration);
            shop.style.top = newPosition;
            yield return null;
        }

        shop.style.top = endPosition;
    }
    private void MakeSummonAddress(){
        summonPortrait[0] = Resources.Load<Sprite>("UI/summon/Goblin");
        summonPortrait[1] = Resources.Load<Sprite>("UI/summon/Skeleton");
        summonPortrait[2] = Resources.Load<Sprite>("UI/summon/Slime");
        summonPortrait[3] = Resources.Load<Sprite>("UI/summon/Crab");
        summonPortrait[4] = Resources.Load<Sprite>("UI/summon/Mushroom");
        summonPortrait[5] = Resources.Load<Sprite>("UI/summon/Bat");
        summonPortrait[6] = Resources.Load<Sprite>("UI/summon/GhostWolf");
        summonPortrait[7] = Resources.Load<Sprite>("UI/summon/GroundFrog");
        summonPortrait[8] = Resources.Load<Sprite>("UI/summon/Golem");
        summonPortrait[9] = Resources.Load<Sprite>("UI/summon/FireWorm");
        summonPortrait[10] = Resources.Load<Sprite>("UI/summon/Huntress");
        summonPortrait[11] = Resources.Load<Sprite>("UI/summon/Demon");
        summonPortrait[12] = Resources.Load<Sprite>("UI/summon/Arachne");
        summonPortrait[13] = Resources.Load<Sprite>("UI/summon/DarkKnight");
        summonPortrait[14] = Resources.Load<Sprite>("UI/summon/Minotaur");
        summonPortrait[15] = Resources.Load<Sprite>("UI/summon/FireDemon");
        summonPortrait[16] = Resources.Load<Sprite>("UI/summon/DemonMage");
        summonPortrait[17] = Resources.Load<Sprite>("UI/summon/BabyDragon");
        summonPortrait[18] = Resources.Load<Sprite>("UI/summon/RhinoTroll");
        summonPortrait[19] = Resources.Load<Sprite>("UI/summon/Mage");
        summonPortrait[20] = Resources.Load<Sprite>("UI/summon/AncientWeapon");
    }
     public void RandomizeShop(){
        // 랜덤 인덱스 생성
        curBuyIndex[0] = GetRandomIndexByLevel();
        curBuyIndex[1] = GetRandomIndexByLevel();
        curBuyIndex[2] = GetRandomIndexByLevel();
        buyButton1.SetEnabled(true);
        buyButton2.SetEnabled(true);
        buyButton3.SetEnabled(true);
        soldOut1.style.display = DisplayStyle.None;
        soldOut2.style.display = DisplayStyle.None;
        soldOut3.style.display = DisplayStyle.None;
        
        buySummon1.style.backgroundImage = new StyleBackground(summonPortrait[curBuyIndex[0]]);
        buySummon2.style.backgroundImage = new StyleBackground(summonPortrait[curBuyIndex[1]]);
        buySummon3.style.backgroundImage = new StyleBackground(summonPortrait[curBuyIndex[2]]);
        priceSummon1.text = data.summonDatas[curBuyIndex[0]].star[0].price.ToString();
        priceSummon2.text = data.summonDatas[curBuyIndex[1]].star[0].price.ToString();
        priceSummon3.text = data.summonDatas[curBuyIndex[2]].star[0].price.ToString();
        flagBuy = 0;
        
    }

    private int GetRandomIndexByLevel(){
        int tmp = Random.Range(0, 100);
        if(tmp < data.levelDatas[playerData.level].pCost10){
            return Random.Range(0, 6);
        }else if(tmp < data.levelDatas[playerData.level].pCost10 + data.levelDatas[playerData.level].pCost30){
            return Random.Range(6, 12);
        }else if(tmp < data.levelDatas[playerData.level].pCost10 + data.levelDatas[playerData.level].pCost30+ data.levelDatas[playerData.level].pCost100){
            return Random.Range(12, 18);
        }else{
            return Random.Range(18, 21);
        }
    }

    /// <summary> UI의 정보를 갱신 </summary>
    public void Refresh()
    {
        labelGold.text = playerData.gold.ToString();
        labelLevel.text = "Lv." + playerData.level.ToString();
        labelSummonNum.text = playerSummon.GetSummonCount().ToString() + "/" + data.levelDatas[playerData.level].maxSummon.ToString();
        priceLevelUp.text = data.levelDatas[playerData.level].levelUpCost.ToString();
        priceReroll.text = data.levelDatas[playerData.level].rerollCost.ToString();
        percent1.text = data.levelDatas[playerData.level].pCost10.ToString() + "% ";
        percent2.text = data.levelDatas[playerData.level].pCost30.ToString() + "% ";
        percent3.text = data.levelDatas[playerData.level].pCost100.ToString() + "% ";
        percent4.text = data.levelDatas[playerData.level].pCost300.ToString()+ "% ";
        /*
        if(level.curExp == 0){
            expBar.transform.scale = new Vector3(0.0f, 1.0f, 1.0f);
        }else{
            expBarScale = (float)level.curExp / (float)level.maxExp;
            expBar.transform.scale = new Vector3(expBarScale, 1.0f, 1.0f);
        } */
    }


    //버튼 이벤트
    private void BuyButtonClicked1(ClickEvent evt)
    {
        //버튼 크기 줄였다가 다시 키움
        buyButton1.transform.scale = buyButtonScale * 0.95f;
        Invoke("ResetBuyButton1State", 0.05f);

        if(playerData.gold - data.summonDatas[curBuyIndex[0]].star[0].price < 0 || playerSummon.GetSummonCount() == data.levelDatas[playerData.level].maxSummon){
            return;
        }else{
            playerData.gold -= data.summonDatas[curBuyIndex[0]].star[0].price;
            //PlayerSummon temp = GameObject.Find("Player").GetComponent<PlayerSummon>();
            playerSummon.AddSummon((Data.SummonIndex)curBuyIndex[0], 0);
            labelGold.text = playerData.gold.ToString();
            buyButton1.SetEnabled(false);
            buyButton1.style.opacity = 1.0f;
            soldOut1.style.display = DisplayStyle.Flex;

            flagBuy++;

            if(flagBuy == 3){
                flagBuy = 0;
                RandomizeShop();
            }
            Refresh();
        }
    }
    private void BuyButtonClicked2(ClickEvent evt)
    {
        buyButton2.transform.scale = buyButtonScale * 0.95f;
        Invoke("ResetBuyButton2State", 0.05f);

        if(playerData.gold - data.summonDatas[curBuyIndex[1]].star[0].price < 0 || playerSummon.GetSummonCount() == data.levelDatas[playerData.level].maxSummon){
            return;
        }else{
            playerData.gold -= data.summonDatas[curBuyIndex[1]].star[0].price;
            //PlayerSummon temp = GameObject.Find("Player").GetComponent<PlayerSummon>();
            playerSummon.AddSummon((Data.SummonIndex)curBuyIndex[1], 0);
            labelGold.text = playerData.gold.ToString();
            buyButton2.SetEnabled(false);
            buyButton2.style.opacity = 1.0f;
            soldOut2.style.display = DisplayStyle.Flex;
            flagBuy++;
    
            
  
            if(flagBuy == 3){
                flagBuy = 0;
                RandomizeShop();
            }
            Refresh();
        }
    }
    private void BuyButtonClicked3(ClickEvent evt)
    {
        buyButton3.transform.scale = buyButtonScale * 0.95f;
        Invoke("ResetBuyButton3State", 0.05f);

        if(playerData.gold - data.summonDatas[curBuyIndex[2]].star[0].price < 0 || playerSummon.GetSummonCount() == data.levelDatas[playerData.level].maxSummon){
            return;
        }else{
            playerData.gold -= data.summonDatas[curBuyIndex[2]].star[0].price;
            //PlayerSummon temp = GameObject.Find("Player").GetComponent<PlayerSummon>();
            playerSummon.AddSummon((Data.SummonIndex)curBuyIndex[2], 0);
            labelGold.text = playerData.gold.ToString();
            buyButton3.SetEnabled(false);
            buyButton3.style.opacity = 1.0f;
            soldOut3.style.display = DisplayStyle.Flex;
            flagBuy++;
            if(flagBuy == 3){
                flagBuy = 0;
                RandomizeShop();
            }
            Refresh();
        }
    }
    
    private void RerollButtonClicked(ClickEvent evt)
    {
        rerollButton.transform.scale = rerollButtonScale * 0.95f;
        Invoke("ResetRerollButtonState", 0.05f);

        /*
        playerData.gold -= 2;
        if(playerData.gold < 0){
            playerData.gold += 2;
            return;
        }*/
        if(playerData.gold >= data.levelDatas[playerData.level].rerollCost){
            playerData.gold -= data.levelDatas[playerData.level].rerollCost;
            Refresh();
            RandomizeShop();
        }
        
    }

    private void LevelUpButtonClicked(ClickEvent evt)
    {
        levelUpButton.transform.scale = levelUpButtonScale * 0.95f;
        Invoke("ResetLevelUpButtonState", 0.05f);


        if(playerData.gold >= data.levelDatas[playerData.level].levelUpCost){
            playerData.gold -= data.levelDatas[playerData.level].levelUpCost;
            level.LevelUP();
            Refresh();
        }
    }
   

    //버튼 클릭효과 관련(크기를 원래대로)
    void ResetLevelUpButtonState()
    {
        levelUpButton.transform.scale = levelUpButtonScale;
    }
    void ResetBuyButton1State()
    {
        buyButton1.transform.scale = buyButtonScale;
    }
    void ResetBuyButton2State()
    {
        buyButton2.transform.scale = buyButtonScale;
    }
    void ResetBuyButton3State()
    {
        buyButton3.transform.scale = buyButtonScale;
    }
    void ResetRerollButtonState()
    {
        rerollButton.transform.scale = rerollButtonScale;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
