using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

public class Shop_Controller : MonoBehaviour
{
    private Button buyButton1, buyButton2, buyButton3, rerollButton;
    public VisualElement buySummon1, buySummon2, buySummon3;
    public Label labelLevel, labelGold, labelSummonNum;
    private Vector3 rerollButtonScale, buyButtonScale;
    Dictionary<string, int> summonDictionary = new Dictionary<string, int>();
    public int[] curBuyIndex = new int[3];

    PlayerData playerData;

    void Start()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        playerData = GameManager.instance.playerData;

        buyButton1 = root.Q<Button>("buyButton1");
        buyButton2 = root.Q<Button>("buyButton2");
        buyButton3 = root.Q<Button>("buyButton3");

        buySummon1 = root.Q<VisualElement>("buySummon1");
        buySummon2 = root.Q<VisualElement>("buySummon2");
        buySummon3 = root.Q<VisualElement>("buySummon3");
        
        rerollButton = root.Q<Button>("rerollButton");
        labelLevel = root.Q<Label>("labelLevel");
        labelGold = root.Q<Label>("labelGold");
        labelSummonNum = root.Q<Label>("labelSummonNum");

        //label초기화
        playerData.gold = 100;
        playerData.level = 100;
        labelLevel.text = "Lv." + playerData.level.ToString();
        labelGold.text = playerData.gold.ToString();
        labelSummonNum.text = playerData.curSummon.ToString() + "/" + playerData.maxSummon.ToString();
        
        //버튼 크기 초기값 저장
        rerollButtonScale = rerollButton.transform.scale;
        buyButtonScale = buyButton1.transform.scale;
        
        //클릭이벤트
        buyButton1.RegisterCallback<ClickEvent>(BuyButtonClicked1);
        buyButton2.RegisterCallback<ClickEvent>(BuyButtonClicked2);
        buyButton3.RegisterCallback<ClickEvent>(BuyButtonClicked3);
        rerollButton.RegisterCallback<ClickEvent>(RerollButtonClicked);


        MakeSummonDictionary();
        RandomizeShop();
    }

    private void MakeSummonDictionary(){
        summonDictionary.Add("HeavyArmor", 0);
        summonDictionary.Add("Huntress", 1);
        summonDictionary.Add("FlyingEye", 2);
    }

     private void RandomizeShop(){
        string[] keys = new string[summonDictionary.Count];
        summonDictionary.Keys.CopyTo(keys, 0);

        // 랜덤 인덱스 생성
        curBuyIndex[0] = Random.Range(0, summonDictionary.Count);
        curBuyIndex[1] = Random.Range(0, summonDictionary.Count);
        curBuyIndex[2] = Random.Range(0, summonDictionary.Count);
        string randomKey1 = keys[curBuyIndex[0]];
        string randomKey2 = keys[curBuyIndex[1]];
        string randomKey3 = keys[curBuyIndex[2]];

        string temp1 = "UI/" + randomKey1;
        string temp2 = "UI/" + randomKey2;
        string temp3 = "UI/" + randomKey3;
        Sprite newSprite1 = Resources.Load<Sprite>(temp1);
        Sprite newSprite2 = Resources.Load<Sprite>(temp2);
        Sprite newSprite3 = Resources.Load<Sprite>(temp3);
       
        buySummon1.style.backgroundImage = new StyleBackground(newSprite1);
        buySummon2.style.backgroundImage = new StyleBackground(newSprite2);
        buySummon3.style.backgroundImage = new StyleBackground(newSprite3);
    }

    /// <summary> UI의 정보를 갱신 </summary>
    public void Refresh()
    {
        labelGold.text = playerData.gold.ToString();
        labelLevel.text = "Lv." + playerData.level.ToString();
        labelSummonNum.text = playerData.curSummon.ToString() + "/" + playerData.maxSummon.ToString();
    }


    //버튼 이벤트
    private void BuyButtonClicked1(ClickEvent evt)
    {
        //버튼 크기 줄였다가 다시 키움
        buyButton1.transform.scale = buyButtonScale * 0.95f;
        Invoke("ResetBuyButton1State", 0.05f);

        playerData.gold -= 2;
        if(playerData.gold < 0 || playerData.curSummon == playerData.maxSummon){
            playerData.gold += 2;
        }else{
            playerData.curSummon++;
            PlayerSummon temp = GameObject.Find("Player").GetComponent<PlayerSummon>();
            //이름 통일이 안되있어 임시로 구현
            switch(curBuyIndex[0]){
                case 0:
                    temp.AddSummon(PoolManager.PoolIndex.meleeSummon);
                    break;
                case 1:
                    temp.AddSummon(PoolManager.PoolIndex.rangerSummon);
                    break;

                case 2:
                    temp.AddSummon(PoolManager.PoolIndex.flightSummon);
                    break;
            }
            //temp.AddSummon(PoolManager.PoolIndex.meleeSummon);
            labelGold.text = playerData.gold.ToString();
            buyButton1.SetEnabled(false);
            Refresh();
        }
    }
    private void BuyButtonClicked2(ClickEvent evt)
    {
        buyButton2.transform.scale = buyButtonScale * 0.95f;
        Invoke("ResetBuyButton2State", 0.05f);

        playerData.gold -= 2;
        if(playerData.gold < 0 || playerData.curSummon == playerData.maxSummon){
            playerData.gold += 2;
        }else{
            playerData.curSummon++;
            PlayerSummon temp = GameObject.Find("Player").GetComponent<PlayerSummon>();
            //이름 통일이 안되있어 임시로 구현
            switch(curBuyIndex[1]){
                case 0:
                    temp.AddSummon(PoolManager.PoolIndex.meleeSummon);
                    break;
                case 1:
                    temp.AddSummon(PoolManager.PoolIndex.rangerSummon);
                    break;

                case 2:
                    temp.AddSummon(PoolManager.PoolIndex.flightSummon);
                    break;
            }
            //temp.AddSummon(PoolManager.PoolIndex.meleeSummon);
            labelGold.text = playerData.gold.ToString();
            buyButton2.SetEnabled(false);
            Refresh();
        }
    }
    private void BuyButtonClicked3(ClickEvent evt)
    {
        buyButton3.transform.scale = buyButtonScale * 0.95f;
        Invoke("ResetBuyButton3State", 0.05f);

        playerData.gold -= 2;
        if(playerData.gold < 0 || playerData.curSummon == playerData.maxSummon){
            playerData.gold += 2;
        }else{
            playerData.curSummon++;
            PlayerSummon temp = GameObject.Find("Player").GetComponent<PlayerSummon>();
            //이름 통일이 안되있어 임시로 구현
            switch(curBuyIndex[2]){
                case 0:
                    temp.AddSummon(PoolManager.PoolIndex.meleeSummon);
                    break;
                case 1:
                    temp.AddSummon(PoolManager.PoolIndex.rangerSummon);
                    break;

                case 2:
                    temp.AddSummon(PoolManager.PoolIndex.flightSummon);
                    break;
            }
            //temp.AddSummon(PoolManager.PoolIndex.meleeSummon);
            labelGold.text = playerData.gold.ToString();
            buyButton3.SetEnabled(false);
            Refresh();
        }
    }
    
    private void RerollButtonClicked(ClickEvent evt)
    {
        rerollButton.transform.scale = rerollButtonScale * 0.95f;
        Invoke("ResetRerollButtonState", 0.05f);

        playerData.gold -= 2;
        if(playerData.gold < 0){
            playerData.gold += 2;
            return;
        }
        buyButton1.SetEnabled(true);
        buyButton2.SetEnabled(true);
        buyButton3.SetEnabled(true);
        Refresh();
        RandomizeShop();
    }

   

    //버튼 클릭효과 관련(크기를 원래대로)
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
