using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Dynamic;


public class LVEvent : MonoBehaviour
{
    public GameObject canvas, buttonCanvas;
    public Button[] button = new Button[6];
    public Button hideButton;
    public GameObject[] buttonForCompletedRelic = new GameObject[3];
    private int[] relicIndex = new int[6];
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

        for (int i = 0; i < button.Length; i++)
        {
            int index = i; // 로컬 변수에 인덱스 복사 (클로저 문제 방지)
            button[i].onClick.AddListener(() => OnButtonClick(index));
        }
        hideButton.onClick.AddListener(() => OnHideButtonClick());
    }

    // 0에서 일반, 1에서 고급, 2에서 레어, 3에서 고급, 4에서 레어
    // 0은 1분, 1은 15분, 2는 25분
    public int timeFlag = 0;
    public void ActiveLevelUpUI(int customLevel = 0)
    {
        GM = GameManager.instance;
        canvas.SetActive(!canvas.activeSelf);
        RandomizeEvent(customLevel);
        GM.gameStopManager.AddStopUI();
        //Time.timeScale = 0.0f;
    }
    public void ActiveCompletedRelicUI(Data.RelicGrade grade)
    {
        GM = GameManager.instance;
        canvas.SetActive(!canvas.activeSelf);
        RandomizeCompletedRelic(grade);
        GM.gameStopManager.AddStopUI();
    }

    public void RandomizeEvent(int customLevel = 0)
    {
        for (int i = 0; i < 3; i++)
        {
            buttonForCompletedRelic[i].SetActive(false);
        }

        int level = 1;

        // 일반 레벨업 이벤트
        if (customLevel == 0) level = playerData.level;

        // 유물을 드랍하는 적 처치
        else if(customLevel == -1)
        {
            switch (timeFlag)
            {
                case 0:
                    level = 2; break;
                case 1:
                    level = 1; break;
                case 2:
                    level = 5; break;
                case 3:
                    level = 1; break;
                case 4:
                    level = 5; break;
            }
        }

        // 그것도 아니면 매개변수를 레벨로 설정
        else level = customLevel;

        if (level % 5 == 0) // 도착레벨이 5의 배수
        {
            var relicList = relicDropsSpawner.GetRandomRelic(Data.RelicGrade.rare, 3);

            for (int i = 0; i < 3; i++)
            {
                relicIndex[i] = relicList[i];
                setRelicPanel[i].SetSelf(relicIndex[i]);
            }
            return;
        }
        else if (level % 2 == 1) // 홀수
        {
            var relicList = relicDropsSpawner.GetRandomRelic(Data.RelicGrade.uncommon, 3);

            for (int i = 0; i < 3; i++)
            {
                relicIndex[i] = relicList[i];
                setRelicPanel[i].SetSelf(relicIndex[i]);
            }
            return;
        }
        else // 짝수
        {
            var relicList = relicDropsSpawner.GetRandomRelic(Data.RelicGrade.common, 3);

            for (int i = 0; i < 3; i++)
            {
                relicIndex[i] = relicList[i];
                setRelicPanel[i].SetSelf(relicIndex[i]);
            }
            return;
        }
    }

    public void RandomizeCompletedRelic(Data.RelicGrade grade)
    {
        for (int i = 0; i < 3; i++)
        {
            buttonForCompletedRelic[i].SetActive(true);
        }
        var relicList = relicDropsSpawner.GetRandomRelic(grade, 6, 1);
        for (int i = 0; i < 6; i++)
        {
            relicIndex[i] = relicList[i];
            setRelicPanel[i].SetSelf(relicIndex[i]);
        }

    }

    public void OnButtonClick(int buttonIndex)
    {
        relicManager.GetRelic((Data.RelicIndex)relicIndex[buttonIndex], true);
        canvas.SetActive(!canvas.activeSelf);
        for (int i = 0; i < 6; i++)
        {
            allPopUp[i].SetActive(false);
        }
        GM.gameStopManager.MinusStopUI();
        //Time.timeScale = 1.0f;
    }
    public void OnHideButtonClick()
    {   
        buttonCanvas.SetActive(!buttonCanvas.activeSelf);
        if(buttonCanvas.activeSelf == true){
            GM.shopManager.SetAllButtonInteractable();
        }else{
            GM.shopManager.SetAllButtonDefault();
        }
    }
}
