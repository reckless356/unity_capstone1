using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Information : MonoBehaviour
{
    public VisualElement infoRoot, eventRoot1, eventRoot2, eventRoot3, relicRoot1, relicRoot2, relicRoot3;
    private List<GameEvent> events = new List<GameEvent>();
    private List<GameRelic> relics = new List<GameRelic>();

    private VisualElement currentInfoBox; // 현재 활성화된 정보 상자
    public Sprite[] eventPortrait = new Sprite[21];
    public Sprite[] relicPortrait = new Sprite[21];
    public Sprite panel;

    void Start()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        infoRoot = root.Q<VisualElement>("infoRoot");
        eventRoot1 = root.Q<VisualElement>("eventRoot1");
        eventRoot2 = root.Q<VisualElement>("eventRoot2");
        eventRoot3 = root.Q<VisualElement>("eventRoot3");
        relicRoot1 = root.Q<VisualElement>("relicRoot1");
        relicRoot2 = root.Q<VisualElement>("relicRoot2");
        relicRoot3 = root.Q<VisualElement>("relicRoot3");

        // 테스트 이벤트 추가
        for(int i = 0; i < 24; i++){
            events.Add(new GameEvent(0, "이벤트\n징동은 어떻게 강팀이 되었는가\n징동은 어떻게 강팀이 되었는가\n징동은 어떻게 강팀이 되었는가"));
            relics.Add(new GameRelic(0, "이벤트\n징동은 어떻게 강팀이 되었는가\n징동은 어떻게 강팀이 되었는가\n징동은 어떻게 강팀이 되었는가"));
        }
        
        

        MakePortraitAddress();
        UpdateEventUI();
        UpdateRelicUI();
    }

    void Update()
{
    // E 키를 누르면 ToggleUI 함수 호출
    if (Input.GetKeyDown(KeyCode.E))
    {
        ToggleUI();
    }
}

void ToggleUI()
{
    // infoRoot의 현재 표시 스타일에 따라 토글
    if (infoRoot.style.display == DisplayStyle.Flex)
    {
        infoRoot.style.display = DisplayStyle.None;
        Time.timeScale = 1.0f; // 게임 시간을 정상 속도로 재개
    }
    else
    {
        infoRoot.style.display = DisplayStyle.Flex;
        Time.timeScale = 0.0f; // 게임 시간을 멈춤
    }
}

    void UpdateEventUI()
    {
        eventRoot1.Clear();
        int i = 0;
        foreach (var gameEvent in events)
        {   
            var eventElement = new VisualElement();
            eventElement.AddToClassList("eventItem"); // 스타일 클래스 추가
            eventElement.style.width = Length.Percent(10);
            eventElement.style.backgroundImage = new StyleBackground(eventPortrait[gameEvent.eventIndex]);

            // 정보창 추가
            var infoBox = new Label(gameEvent.eventDescription);
            infoBox.AddToClassList("infoBox");
            infoBox.style.display = DisplayStyle.None;
            infoBox.style.width = Length.Percent(400);
            //infoBox.style.height = Length.Percent(300);
            
            infoBox.style.unitySliceScale= 2;
            infoBox.style.paddingLeft = Length.Percent(10);
            infoBox.style.paddingRight = Length.Percent(10);
            infoBox.style.paddingTop = Length.Percent(10);
            infoBox.style.paddingBottom = Length.Percent(10);
            infoBox.style.color = Color.white;
            infoBox.style.backgroundImage = new StyleBackground(panel);
            infoBox.style.position = Position.Absolute;
            infoBox.style.top = eventElement.resolvedStyle.height;
            var neoDgmFont = Resources.Load<Font>("Fonts/neodgm"); // 폰트가 있는 경로를 정확하게 입력하세요.
            if (neoDgmFont != null)
            {
                Debug.Log("!#!@#!@#!@#");
                // infoBox 스타일 설정
                infoBox.style.unityFont = neoDgmFont;
            }

            eventElement.Add(infoBox);

            // 마우스 이벤트 추가
            eventElement.RegisterCallback<MouseEnterEvent>(e => ShowInfoBox(infoBox));
            eventElement.RegisterCallback<MouseLeaveEvent>(e => HideInfoBox(infoBox));

            if(i < 10){
                eventRoot1.Add(eventElement);
            }else if(i < 20){
                eventRoot2.Add(eventElement);
            }else if(i < 30){
                eventRoot3.Add(eventElement);
            }
            i++;
            
        }
    }

    void UpdateRelicUI()
    {
        relicRoot1.Clear();
        int i = 0;
        foreach (var gameRelic in relics)
        {   
            var relicElement = new VisualElement();
            relicElement.AddToClassList("eventItem"); // 스타일 클래스 추가
            relicElement.style.width = Length.Percent(10);
            relicElement.style.backgroundImage = new StyleBackground(eventPortrait[gameRelic.relicIndex]);

            // 정보창 추가
            var infoBox = new Label(gameRelic.relicDescription);
            infoBox.AddToClassList("infoBox");
            infoBox.style.display = DisplayStyle.None;
            infoBox.style.width = Length.Percent(400);
            //infoBox.style.height = Length.Percent(300);
            
            infoBox.style.unitySliceScale= 2;
            infoBox.style.paddingLeft = Length.Percent(10);
            infoBox.style.paddingRight = Length.Percent(10);
            infoBox.style.paddingTop = Length.Percent(10);
            infoBox.style.paddingBottom = Length.Percent(10);
            infoBox.style.color = Color.white;
            infoBox.style.backgroundImage = new StyleBackground(panel);
            infoBox.style.position = Position.Absolute;
            infoBox.style.top = relicElement.resolvedStyle.height;
            relicElement.Add(infoBox);

            // 마우스 이벤트 추가
            relicElement.RegisterCallback<MouseEnterEvent>(e => ShowInfoBox(infoBox));
            relicElement.RegisterCallback<MouseLeaveEvent>(e => HideInfoBox(infoBox));

            if(i < 10){
                relicRoot1.Add(relicElement);
            }else if(i < 20){
                relicRoot2.Add(relicElement);
            }else if(i < 30){
                relicRoot3.Add(relicElement);
            }
            i++;
            
        }
    }

    private void ShowInfoBox(VisualElement infoBox)
    {
        if (currentInfoBox != null)
            currentInfoBox.style.display = DisplayStyle.None;

        infoBox.style.display = DisplayStyle.Flex;
        currentInfoBox = infoBox;
    }

    private void HideInfoBox(VisualElement infoBox)
    {
        infoBox.style.display = DisplayStyle.None;
    }
    private void MakePortraitAddress(){
        panel = Resources.Load<Sprite>("UI/event/cardpanel003");
        eventPortrait[0] = Resources.Load<Sprite>("UI/event/heart");
        eventPortrait[1] = Resources.Load<Sprite>("UI/summon/Skeleton");
        eventPortrait[2] = Resources.Load<Sprite>("UI/summon/Slime");
        eventPortrait[3] = Resources.Load<Sprite>("UI/summon/Crab");
        eventPortrait[4] = Resources.Load<Sprite>("UI/summon/Mushroom");
        eventPortrait[5] = Resources.Load<Sprite>("UI/summon/Bat");
        eventPortrait[6] = Resources.Load<Sprite>("UI/summon/GhostWolf");
        eventPortrait[7] = Resources.Load<Sprite>("UI/summon/GroundFrog");
        eventPortrait[8] = Resources.Load<Sprite>("UI/summon/Golem");
        eventPortrait[9] = Resources.Load<Sprite>("UI/summon/FireWorm");
        eventPortrait[10] = Resources.Load<Sprite>("UI/summon/Huntress");
        eventPortrait[11] = Resources.Load<Sprite>("UI/summon/Demon");
        eventPortrait[12] = Resources.Load<Sprite>("UI/summon/Arachne");
        eventPortrait[13] = Resources.Load<Sprite>("UI/summon/DarkKnight");
        eventPortrait[14] = Resources.Load<Sprite>("UI/summon/Minotaur");
        eventPortrait[15] = Resources.Load<Sprite>("UI/summon/FireDemon");
        eventPortrait[16] = Resources.Load<Sprite>("UI/summon/DemonMage");
        eventPortrait[17] = Resources.Load<Sprite>("UI/summon/BabyDragon");
        eventPortrait[18] = Resources.Load<Sprite>("UI/summon/RhinoTroll");
        eventPortrait[19] = Resources.Load<Sprite>("UI/summon/Mage");
        eventPortrait[20] = Resources.Load<Sprite>("UI/summon/AncientWeapon");
    }
}

public class GameEvent
{
    public int eventIndex;
    public string eventDescription;

    public GameEvent(int index, string description)
    {
        eventIndex = index;
        eventDescription = description;
    }
}

public class GameRelic
{
    public int relicIndex;
    public string relicDescription;

    public GameRelic(int index, string description)
    {
        relicIndex = index;
        relicDescription = description;
    }
}