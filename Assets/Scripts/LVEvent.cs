using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LVEvent : MonoBehaviour
{
    public GameObject canvas;
    public Button[] button = new Button[3];
    public Image[] portrait = new Image[3];
    public TextMeshPro[] relicName = new TextMeshPro[3];
    public TextMeshPro[] relicGrade = new TextMeshPro[3];
    private int [] relicIndex = new int[3];


    
    public TextMeshPro[] relicInfo = new TextMeshPro[3];
    public PlayerData playerData;
    public RelicDropsSpawner relicDropsSpawner;
    public RelicManager relicManager;
    public Data data;

    void Start()
    {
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
        canvas.SetActive(!canvas.activeSelf);
        RandomizeEvent();
        Time.timeScale = 0.0f;
    }

    public void RandomizeEvent(){
        if((playerData.level-1) % 5  == 0){
            for(int i = 0; i< 3; i++){
                relicIndex[i] = relicDropsSpawner.GetRandomRelic(Data.RelicGrade.rare);
                SetRelic(i);
            }
            return;
        }else if((playerData.level-1) % 2 == 0){
            for(int i = 0; i< 3; i++){
                relicIndex[i] = relicDropsSpawner.GetRandomRelic(Data.RelicGrade.uncommon);
                SetRelic(i);
            }
            return;
        }else{
            for(int i = 0; i< 3; i++){
                relicIndex[i] = relicDropsSpawner.GetRandomRelic(Data.RelicGrade.common);
                SetRelic(i);
            }
            return;
        }
    }

    public void SetRelic(int buttonIndex){
        portrait[buttonIndex].sprite = relicDropsSpawner.sprites[relicIndex[buttonIndex]];
    }

    public void OnButtonClick(int buttonIndex){
        relicManager.GetRelic(relicIndex[buttonIndex]);
        canvas.SetActive(!canvas.activeSelf);
        Time.timeScale = 1.0f;
    }
}
