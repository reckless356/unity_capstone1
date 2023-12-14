using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Dynamic;


public class LVEvent : MonoBehaviour
{
    public GameObject canvas;
    public Button[] button = new Button[6];
    public GameObject[] buttonForCompletedRelic = new GameObject[3];
    private int [] relicIndex = new int[6];
    public SetRelicPanel[] setRelicPanel = new SetRelicPanel[6];
    public Color commonColor, uncommonColor, rareColor, epicColor, legendaryColor;
    public Material commonMaterial, uncommonMaterial, rareMaterial, epicMaterial, legendaryMaterial;
    public GameObject[] allPopUp = new GameObject[6];
    public PlayerData playerData;
    public RelicDropsSpawner relicDropsSpawner;
    public RelicManager relicManager;
    public Data data;
    public GameManager GM;
    

    void Start()
    {
        GM = GameManager.instance;
        playerData = GameManager.instance.playerData;
        relicDropsSpawner = GameManager.instance.relicDropsSpawner;
        data = GameManager.instance.data;
        relicManager = GameManager.instance.relicManager;

        for (int i = 0; i < button.Length; i++){
            int index = i; // 로컬 변수에 인덱스 복사 (클로저 문제 방지)
            button[i].onClick.AddListener(() => OnButtonClick(index));
        }
    }

    public void ActiveLevelUpUI(){
        GM = GameManager.instance;
        canvas.SetActive(!canvas.activeSelf);
        RandomizeEvent();
        GM.gameStopManager.AddStopUI();
        //Time.timeScale = 0.0f;
    }
    public void ActiveCompletedRelicUI(Data.RelicGrade grade){
        GM = GameManager.instance;
        canvas.SetActive(!canvas.activeSelf);
        RandomizeCompletedRelic(grade);
        GM.gameStopManager.AddStopUI();
    }

    public void RandomizeEvent(){
        for(int i = 0; i < 3; i++){
            buttonForCompletedRelic[i].SetActive(false);
        }
        if((playerData.level-1) % 5  == 0){
            var relicList = relicDropsSpawner.GetRandomRelic(Data.RelicGrade.rare, 3);

            for (int i = 0; i< 3; i++){
                relicIndex[i] = relicList[i];
                setRelicPanel[i].SetSelf(relicIndex[i]);
            }
            return;
        }else if((playerData.level-1) % 2 == 0){
            var relicList = relicDropsSpawner.GetRandomRelic(Data.RelicGrade.uncommon, 3);

            for (int i = 0; i< 3; i++){
                relicIndex[i] = relicList[i];
                setRelicPanel[i].SetSelf(relicIndex[i]);
            }
            return;
        }else{
            var relicList = relicDropsSpawner.GetRandomRelic(Data.RelicGrade.common, 3);

            for (int i = 0; i< 3; i++){
                relicIndex[i] = relicList[i];
                setRelicPanel[i].SetSelf(relicIndex[i]);
            }
            return;
        }
    }

    public void RandomizeCompletedRelic(Data.RelicGrade grade){
        for(int i = 0; i < 3; i++){
            buttonForCompletedRelic[i].SetActive(true);
        }
        var relicList = relicDropsSpawner.GetRandomRelic(grade, 6, true);
        for(int i = 0; i < 6; i++){
            relicIndex[i] = relicList[i];
            setRelicPanel[i].SetSelf(relicIndex[i]);
        }
        
    }

    public void OnButtonClick(int buttonIndex){
        relicManager.GetRelic((Data.RelicIndex)relicIndex[buttonIndex]);
        canvas.SetActive(!canvas.activeSelf);
        for(int i = 0; i < 6; i++){
            allPopUp[i].SetActive(false);
        }
        GM.gameStopManager.MinusStopUI();
        //Time.timeScale = 1.0f;
    }
}
