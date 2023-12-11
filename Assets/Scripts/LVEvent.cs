using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Dynamic;


public class LVEvent : MonoBehaviour
{
    public GameObject canvas;
    public Button[] button = new Button[3];
    public Image[] portrait = new Image[3];
    public TextMeshProUGUI[] relicName = new TextMeshProUGUI[3];
    public TextMeshProUGUI[] relicGrade = new TextMeshProUGUI[3];
    private int [] relicIndex = new int[3];
    public TextMeshProUGUI[] relicInfo = new TextMeshProUGUI[3];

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
            var relicList = relicDropsSpawner.GetRandomRelic(Data.RelicGrade.rare, 3);

            for (int i = 0; i< 3; i++){
                relicIndex[i] = relicList[i];
                SetRelic(i);
            }
            return;
        }else if((playerData.level-1) % 2 == 0){
            var relicList = relicDropsSpawner.GetRandomRelic(Data.RelicGrade.uncommon, 3);

            for (int i = 0; i< 3; i++){
                relicIndex[i] = relicList[i];
                SetRelic(i);
            }
            return;
        }else{
            var relicList = relicDropsSpawner.GetRandomRelic(Data.RelicGrade.common, 3);

            for (int i = 0; i< 3; i++){
                relicIndex[i] = relicList[i];
                SetRelic(i);
            }
            return;
        }
    }

    public void SetRelic(int buttonIndex){
        portrait[buttonIndex].sprite = relicDropsSpawner.sprites[relicIndex[buttonIndex]];
        relicName[buttonIndex].text = data.relicDatas[relicIndex[buttonIndex]].name;
        if(data.relicDatas[relicIndex[buttonIndex]].grade == Data.RelicGrade.common){
            relicGrade[buttonIndex].text = "Common";
            relicGrade[buttonIndex].color = commonColor;
            portrait[buttonIndex].material = commonMaterial;
        }else if(data.relicDatas[relicIndex[buttonIndex]].grade == Data.RelicGrade.uncommon){
            relicGrade[buttonIndex].text = "Uncommon";
            relicGrade[buttonIndex].color = uncommonColor;
            portrait[buttonIndex].material = uncommonMaterial;
        }else if(data.relicDatas[relicIndex[buttonIndex]].grade == Data.RelicGrade.rare){
            relicGrade[buttonIndex].text = "Rare";
            relicGrade[buttonIndex].color = rareColor;
            portrait[buttonIndex].material = rareMaterial;
        }else if(data.relicDatas[relicIndex[buttonIndex]].grade == Data.RelicGrade.epic){
            relicGrade[buttonIndex].text = "Epic";
            relicGrade[buttonIndex].color = epicColor;
            portrait[buttonIndex].material = epicMaterial;
        }else if(data.relicDatas[relicIndex[buttonIndex]].grade == Data.RelicGrade.legendary){
            relicGrade[buttonIndex].text = "Legendary";
            relicGrade[buttonIndex].color = legendaryColor;
            portrait[buttonIndex].material = legendaryMaterial;
        }

        relicInfo[buttonIndex].text = data.relicDatas[relicIndex[buttonIndex]].GetInfo();
    }

    public void OnButtonClick(int buttonIndex){
        relicManager.GetRelic((Data.RelicIndex)relicIndex[buttonIndex]);
        canvas.SetActive(!canvas.activeSelf);
        GM.gameStopManager.MinusStopUI();
        //Time.timeScale = 1.0f;
    }
}
