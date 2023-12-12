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
    private int [] relicIndex = new int[3];
    public SetRelicPanel[] setRelicPanel = new SetRelicPanel[6];
    public Color commonColor, uncommonColor, rareColor, epicColor, legendaryColor;
    public Material commonMaterial, uncommonMaterial, rareMaterial, epicMaterial, legendaryMaterial;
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

    public void RandomizeEvent(){
        if((playerData.level-1) % 5  == 0){
            for(int i = 0; i< 3; i++){
                relicIndex[i] = relicDropsSpawner.GetRandomRelic(Data.RelicGrade.rare);
                setRelicPanel[i].SetSelf(relicIndex[i]);
            }
            return;
        }else if((playerData.level-1) % 2 == 0){
            for(int i = 0; i< 3; i++){
                relicIndex[i] = relicDropsSpawner.GetRandomRelic(Data.RelicGrade.uncommon);
                setRelicPanel[i].SetSelf(relicIndex[i]);
            }
            return;
        }else{
            for(int i = 0; i< 3; i++){
                relicIndex[i] = relicDropsSpawner.GetRandomRelic(Data.RelicGrade.common);
                setRelicPanel[i].SetSelf(relicIndex[i]);
            }
            return;
        }
    }

    public void OnButtonClick(int buttonIndex){
        relicManager.GetRelic((Data.RelicIndex)relicIndex[buttonIndex]);
        canvas.SetActive(!canvas.activeSelf);
        GM.gameStopManager.MinusStopUI();
        //Time.timeScale = 1.0f;
    }
}
