using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class LevelUpEvent : MonoBehaviour
{
    private Button eventButton1, eventButton2, eventButton3;
    
    private VisualElement eventRoot, portraitRelic1, portraitRelic2, portraitRelic3;
    private Label infoLabel1, infoLabel2, infoLabel3, nameLabel1, nameLabel2, nameLabel3, gradeLabel1, gradeLabel2, gradeLabel3;
    private int [] relicIndex = new int[3];
    RelicDropsSpawner relicDropsSpawner;
    PlayerData playerData;
    Information information;
    Data data;
    // Start is called before the first frame update
    void Start()
    {
        data = GameManager.instance.data;
        relicDropsSpawner = GameManager.instance.relicDropsSpawner;
        playerData = GameManager.instance.playerData;
        information = GameManager.instance.information;
        var root = GetComponent<UIDocument>().rootVisualElement;
        eventButton1 = root.Q<Button>("eventButton1");
        eventButton2 = root.Q<Button>("eventButton2");
        eventButton3 = root.Q<Button>("eventButton3");
        eventRoot = root.Q<VisualElement>("eventRoot");
        portraitRelic1 = root.Q<VisualElement>("portraitRelic1");
        portraitRelic2 = root.Q<VisualElement>("portraitRelic2");
        portraitRelic3 = root.Q<VisualElement>("portraitRelic3");
        nameLabel1 = root.Q<Label>("nameLabel1");
        nameLabel2 = root.Q<Label>("nameLabel2");
        nameLabel3 = root.Q<Label>("nameLabel3");
        gradeLabel1 = root.Q<Label>("gradeLabel1");
        gradeLabel2 = root.Q<Label>("gradeLabel2");
        gradeLabel3 = root.Q<Label>("gradeLabel3");
        infoLabel1 = root.Q<Label>("infoLabel1");
        infoLabel2 = root.Q<Label>("infoLabel2");
        infoLabel3 = root.Q<Label>("infoLabel3");

        //클릭이벤트
        eventButton1.RegisterCallback<ClickEvent>(EventButtonClicked);
        eventButton2.RegisterCallback<ClickEvent>(EventButtonClicked);
        eventButton3.RegisterCallback<ClickEvent>(EventButtonClicked);
        
    }
    public void ActivateEventUI(){
        RandomizeEvent();

        eventRoot.style.display = DisplayStyle.Flex;
        Time.timeScale = 0.0f;
    }
    public void RandomizeEvent(){
        if((playerData.level-1) % 5  == 0){
            for(int i = 0; i< 3; i++){
                relicIndex[i] = relicDropsSpawner.GetRandomRelic(Data.RelicGrade.rare);
            }
            SetRelic();
            return;
        }else if((playerData.level-1) % 2 == 0){
            for(int i = 0; i< 3; i++){
                relicIndex[i] = relicDropsSpawner.GetRandomRelic(Data.RelicGrade.uncommon);
            }
            SetRelic();
            return;
        }else{
            for(int i = 0; i< 3; i++){
                relicIndex[i] = relicDropsSpawner.GetRandomRelic(Data.RelicGrade.common);
            }
            SetRelic();
            return;
        }
    }

    public void SetRelic(){
        portraitRelic1.style.backgroundImage = new StyleBackground(information.relicPortrait[3]);
        portraitRelic2.style.backgroundImage = new StyleBackground(information.relicPortrait[4]);
        portraitRelic3.style.backgroundImage = new StyleBackground(information.relicPortrait[5]);

        nameLabel1.text = data.relicDatas[relicIndex[0]].name;
        nameLabel2.text = data.relicDatas[relicIndex[1]].name;
        nameLabel3.text = data.relicDatas[relicIndex[2]].name;
        /*
        for(int i = 0; i < 3; i++){
            if(data.relicDatas[relicIndex[0]].grade == 0){

            }
        }*/

        string tmp = data.relicDatas[3].name + "\n" + data.relicDatas[3].info;
        infoLabel1.text = tmp;
        tmp = data.relicDatas[4].name + "\n" + data.relicDatas[4].info;
        infoLabel2.text = tmp;
        tmp = data.relicDatas[5].name + "\n" + data.relicDatas[5].info;
        infoLabel3.text = tmp;
    }

    private void EventButtonClicked(ClickEvent evt)
    {
        if (evt.target == eventButton1){
            //1번버튼
            eventRoot.style.display = DisplayStyle.None;
            Time.timeScale = 1.0f;
        }
        else if (evt.target == eventButton2){
            //2번버튼
            eventRoot.style.display = DisplayStyle.None;
            Time.timeScale = 1.0f;
        }
        else if (evt.target == eventButton3){
            //3번버튼
            eventRoot.style.display = DisplayStyle.None;
            Time.timeScale = 1.0f;
        }   
    }
}
