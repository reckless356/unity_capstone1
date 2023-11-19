using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Information : MonoBehaviour
{
    public VisualElement infoRoot, eventRoot1, eventRoot2, eventRoot3, relicRoot1, relicRoot2, relicRoot3,relicRoot4, relicRoot5, relicRoot6, temp;
    private List<GameEvent> events = new List<GameEvent>();
    private List<GameRelic> relics = new List<GameRelic>();
    private List<CumulativeDamageSummon> damageList = new List<CumulativeDamageSummon>();
    
    private VisualElement currentInfoBox; // 현재 활성화된 정보 상자
    private ScrollView damageRoot;
    private VisualTreeAsset damagePanelTemplate;
    public Sprite[] eventPortrait = new Sprite[21];
    public Sprite[] relicPortrait = new Sprite[21];
    public Sprite panel;
    private float initialRootHeight = -1.0f;

    ShopController shopController;

    void Start()
    {
        shopController = GameManager.instance.shop_Controller;
        var root = GetComponent<UIDocument>().rootVisualElement;
        infoRoot = root.Q<VisualElement>("infoRoot");
        //eventRoot1 = root.Q<VisualElement>("eventRoot1");
        //eventRoot2 = root.Q<VisualElement>("eventRoot2");
        //eventRoot3 = root.Q<VisualElement>("eventRoot3");
        relicRoot1 = root.Q<VisualElement>("relicRoot1");
        relicRoot2 = root.Q<VisualElement>("relicRoot2");
        relicRoot3 = root.Q<VisualElement>("relicRoot3");
        relicRoot4 = root.Q<VisualElement>("relicRoot4");
        relicRoot5 = root.Q<VisualElement>("relicRoot5");
        relicRoot6 = root.Q<VisualElement>("relicRoot6");
        damageRoot = root.Q<ScrollView>("damageRoot");
        damagePanelTemplate = Resources.Load<VisualTreeAsset>("UI/damagePanel");
        damageRoot.verticalScroller.visible = false;

        // 테스트 이벤트 추가
        for(int i = 0; i < 55; i++){
            //events.Add(new GameEvent(0, "이벤트\n징동은 어떻게 강팀이 되었는가\n징동은 어떻게 강팀이 되었는가\n징동은 어떻게 강팀이 되었는가"));
            relics.Add(new GameRelic(0, "이벤트\n징동은 어떻게 강팀이 되었는가\n징동은 어떻게 강팀이 되었는가\n징동은 어떻게 강팀이 되었는가"));
        }
        //테스트 데미지
        for (int i = 0; i < 21; i++)
        {
            //damageList.Add(new CumulativeDamageSummon(i, Random.Range(0, 1000)));
            AddDamageToSummon(i, Random.Range(0, 1000));
        }
       
        
        MakePortraitAddress();
        //UpdateEventUI();
        UpdateRelicUI();
        StartCoroutine(WaitAndDoSomething());
        
    }

   
    //소환수가 데미지를 입히면 호출되서 데미지를 누적데미지에 더해주는 함수
    public void AddDamageToSummon(int index, int damage)
    {
        print(damage);
        // 해당 인덱스의 소환수를 찾아 데미지를 추가
        foreach (var summon in damageList)
        {
            if (summon.summonIndex == index)
            {
                summon.AddDamage(damage);
                return;
            }
        }
        damageList.Add(new CumulativeDamageSummon(index, damage));
    }

    public void SortSummonsByDamage()
    {
        // 데미지를 기준으로 내림차순 정렬
        damageList.Sort((x, y) => y.cumulativeDamage.CompareTo(x.cumulativeDamage));
    }
    public void CreateDamagePanels()
    {   
        if (initialRootHeight < 0)
        {
            initialRootHeight = damageRoot.resolvedStyle.height;
        }

        damageRoot.Clear();
        foreach (var summon in damageList)
        {
            AddDamagePanel(summon, initialRootHeight);
        }
    }

    public void AddDamagePanel(CumulativeDamageSummon summon, float rootHeight)
    {
        // damagePanel의 복사본 생성
        var newPanel = damagePanelTemplate.CloneTree();
        var damage = newPanel.Q<VisualElement>("damage");
        var portrait = newPanel.Q<VisualElement>("portrait");
        float damageScale;

        portrait.style.backgroundImage = new StyleBackground(shopController.summonPortrait[summon.summonIndex]);
        newPanel.style.height = rootHeight * 0.12f;
        Debug.Log(rootHeight);
        damageScale = (float)summon.cumulativeDamage / (float)damageList[0].cumulativeDamage;
        damage.transform.scale = new Vector3 (damageScale, 1.0f, 1.0f);

        // 복사된 패널에 소환수 정보 설정 (예: 레이블 추가, 이미지 설정 등)

        // 복사된 패널을 UI에 추가
        damageRoot.Add(newPanel);
        
    }
    IEnumerator WaitAndDoSomething()
    {
        // 0.1초 대기
        yield return new WaitForSeconds(0.001f);

    
        CreateDamagePanels();
        infoRoot.style.display = DisplayStyle.None;
        infoRoot.style.opacity = 1.0f;
        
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
            SortSummonsByDamage();
            CreateDamagePanels();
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
            }else if(i < 40){
                relicRoot4.Add(relicElement);
            }else if(i < 50){
                relicRoot5.Add(relicElement);
            }else if(i < 60){
                relicRoot6.Add(relicElement);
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

public class CumulativeDamageSummon
{
    public int summonIndex;
    public int cumulativeDamage;

    public CumulativeDamageSummon(int index, int damage)
    {
        summonIndex = index;
        cumulativeDamage = damage;
    }

    // 기존 딜량에 새로운 딜량을 더하는 메소드
    public void AddDamage(int damage)
    {
        cumulativeDamage += damage;
    }
}