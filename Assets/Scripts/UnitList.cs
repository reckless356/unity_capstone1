using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.ShaderKeywordFilter;
using UnityEngine;
using UnityEngine.UIElements;

public class UnitList : MonoBehaviour
{
    public int[,] num = new int[21, 3];
    public bool[] unitFlag = new bool[21];
    private int index = 0;
    private int[] curIdx = new int[12];
    public int totalnum = 0;
    private VisualElement main;
    private VisualElement[] list = new VisualElement[12];
    private VisualElement[,] sImage = new VisualElement[12, 3];
    private VisualElement infoMsg;
    private Label infoName;
    private VisualElement infoImg;
    private Label infoHp;
    private Label infoDef;
    private Label infoAtk;
    private Label infoAtkspd;
    private Label infoRange;
    private Label infoCrit;
    private Sprite[] summonPortrait = new Sprite[21];
    public List<Summon>[,] summonList = new List<Summon>[21, 3];
    PlayerData playerData;
    PlayerSummon playerSummon;
    Data data;
    Level level;
    ShopController shopController;
    private bool leftbutton = false;
    private bool rightbutton = false;
    private int pressedCur;
    private int pressedIdx;
    private int pressedStar;
    public float sellPercent = 0.5f;
    public bool flagUpgrade = false;
    public int flagReroll = 0;
    public float attM = 0.0f;

    // Start is called before the first frame update
    void Start()
    {
        int i, j;
        string s;

        for (i = 0; i < 21; i++)
        {
            for (j = 0; j < 3; j++)
            {
                summonList[i, j] = new List<Summon>();
                num[i, j] = 0;
            }
            unitFlag[i] = false;
        }

        playerData = GameManager.instance.playerData;
        playerSummon = GameManager.instance.playerSummon;
        data = GameManager.instance.data;
        shopController = GameManager.instance.shopController;

        var root = GetComponent<UIDocument>().rootVisualElement;
        main = root.Q<VisualElement>("main");
        for (i = 0; i < 12; i++)
        {
            curIdx[i] = -1;
            s = "list" + (i + 1);
            list[i] = root.Q<VisualElement>(s);
            s = "summonImage" + (i * 3 + 1);
            sImage[i, 0] = root.Q<VisualElement>(s);
            s = "summonImage" + (i * 3 + 2);
            sImage[i, 1] = root.Q<VisualElement>(s);
            s = "summonImage" + (i * 3 + 3);
            sImage[i, 2] = root.Q<VisualElement>(s);
        }

        for (i = 0; i < 12; i++)
        {
            for (j = 0; j < 3; j++)
            {
                sImage[i, j].style.backgroundImage = null;
            }
        }

        totalnum = 0;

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

        root.RegisterCallback<MouseDownEvent>(OnMouseDown, TrickleDown.TrickleDown);
        root.RegisterCallback<MouseUpEvent>(OnMouseUp, TrickleDown.TrickleDown);
        root.RegisterCallback<MouseOverEvent>(OnMouseOver, TrickleDown.TrickleDown);

        refresh();
    }

    public int ReturnThreeUnitNum() {
        int i, unitNum=0;
        for(i=0;i<21;i++) {
            unitNum += num[i,2];
        }

        return unitNum;
    }

    public void SellRandomUnit() {
        int i, j, k, randomValue;
        Summon summon;
        randomValue = Random.Range(0,playerSummon.summons.Count-1);
        summon = playerSummon.summons[randomValue];

        for (i = 0; i < 21; i++)
        {
            for (j = 0; j < 3; j++)
            {
                if (summonList[i, j] != null)
                {
                    for (k = 0; k < summonList[i, j].Count; k++)
                    {
                        if (summonList[i, j][k] == summon)
                        {
                            int sellPrice = (int)(data.summonDatas[i].star[j].price * sellPercent);
                            summonList[i, j][k].Sell(sellPrice);
                            shopController.Refresh();
                        }
                    }
                }
            }
        }
    }

    public void GetRandomUnit() {
        int randomValue;

        randomValue = Random.Range(18, 20);
        playerSummon.AddSummon((Data.SummonIndex)randomValue, 0);
    }

    public void SellAllUnit() {
        int i, j, k;

        for (i = 0; i < 21; i++)
        {
            for (j = 0; j < 3; j++)
            {
                if (summonList[i, j] != null)
                {
                    for (k = summonList[i,j].Count-1; k >= 0; k--)
                    {
                        int sellPrice = (int)(data.summonDatas[i].star[j].price * 2);
                        summonList[i, j][k].Sell(sellPrice);
                        playerData.gold += sellPrice;
                    }
                }
            }
        }
        shopController.Refresh();
    }

    public Data.SummonIndex MostHavingUnit() {
        int i, j;
        int mostUnit = -1;
        int mostNum = 0;
        int tempNum = 0;

        for(i=0;i<21;i++) {
            for(j=0;j<3;j++) {
                tempNum += num[i,j];
            }
            if (mostNum < tempNum) {
                mostUnit = i;
                mostNum = tempNum;
            }
            else if (mostNum == tempNum) {
                if (true) {

                }
            }
            tempNum = 0;
        }

        return (Data.SummonIndex) mostUnit;
    }

    private void UpgradeUnit(int i, int j)
    {
        var upgradeSummon = summonList[i, j][0];
        summonList[i, j][2].Upgrade(upgradeSummon.transform);
        summonList[i, j][1].Upgrade(upgradeSummon.transform);

        StartCoroutine(playerSummon.UpgradeSummon(upgradeSummon, j));

        /*summonList[i, j].RemoveRange(0,3);
        num[i,j] -= 3;
        if (num[i,0]+num[i,1]+num[i,2] == 0) {
            totalnum--;
        }*/

        if (flagUpgrade && j == 1) {
            playerData.gold += data.summonDatas[i].star[1].price;
            if (flagReroll == 0) {
                shopController.Refresh();
            }
        }

        if (flagReroll > 0) {
            shopController.freeReroll += flagReroll;
            shopController.Refresh();
        }
    }

    private void SellUnit(int i, int j)
    {
        int sellPrice = (int)(data.summonDatas[i].star[j].price * sellPercent);
        summonList[i, j][0].Sell(sellPrice);
        shopController.Refresh();
        /*summonList[i, j].RemoveAt(0);
        num[i,j]--;
        if (num[i,0]+num[i,1]+num[i,2] == 0) {
            totalnum--;
        }*/
        refresh();
    }

    public void DeathUnit(Summon summon)
    {
        int i, j, k;
        for (i = 0; i < 21; i++)
        {
            for (j = 0; j < 3; j++)
            {
                if (summonList[i, j] != null)
                {
                    for (k = 0; k < summonList[i, j].Count; k++)
                    {
                        if (summonList[i, j][k] == summon)
                        {
                            //PaintUnit(summonList[i,j][k]);
                            summonList[i, j].RemoveAt(k);
                            num[i, j]--;
                            if (num[i, 0] + num[i, 1] + num[i, 2] == 0)
                            {
                                totalnum--;
                            }
                            if (num[i, 0] * num[i, 1] * num[i, 2] == 0)
                            {
                                unitFlag[i] = false;
                            }
                            refresh();
                        }
                    }
                }
            }
        }
    }

    private void OnMouseDown(MouseDownEvent evt)
    {
        bool leftMouseButtonPressed = 0 != (evt.pressedButtons & (1 << (int)MouseButton.LeftMouse));
        bool rightMouseButtonPressed = 0 != (evt.pressedButtons & (1 << (int)MouseButton.RightMouse));

        int i, j;
        string s;

        VisualElement targetElement = (VisualElement)evt.target;
        for (i = 0; i < 12; i++)
        {
            for (j = 0; j < 3; j++)
            {
                s = "summonImage" + (i * 3 + j + 1);
                if (targetElement.name == s)
                {
                    if (curIdx[i] > -1)
                    {
                        if (leftMouseButtonPressed && num[curIdx[i], j] > 2 && j < 2)
                        {
                            leftbutton = true;
                            pressedCur = i;
                            pressedIdx = curIdx[i];
                            pressedStar = j;
                            // summonList[curIdx[i], j][0].liststate = 1;
                            // summonList[curIdx[i], j][1].liststate = 1;
                            // summonList[curIdx[i], j][2].liststate = 1;
                            //UpgradeUnit(curIdx[i], j);
                        }

                        if (rightMouseButtonPressed && num[curIdx[i], j] > 0)
                        {
                            rightbutton = true;
                            pressedCur = i;
                            pressedIdx = curIdx[i];
                            pressedStar = j;
                            summonList[curIdx[i], j][0].liststate = 2;
                            //SellUnit(curIdx[i], j);
                        }
                    }
                }
            }
        }
    }

    private void OnMouseUp(MouseUpEvent evt)
    {
        string s;

        VisualElement targetElement = (VisualElement)evt.target;
        s = "summonImage" + (pressedCur * 3 + pressedStar + 1);
        if (targetElement.name == s)
        {
            if (leftbutton == true && num[pressedIdx, pressedStar] > 2 && pressedStar < 2)
            {
                UpgradeUnit(pressedIdx, pressedStar);
            }

            if (rightbutton == true && num[pressedIdx, pressedStar] > 0)
            {
                SellUnit(pressedIdx, pressedStar);
            }
        }
        else
        {
            if (leftbutton && num[pressedIdx, pressedStar] > 2 && pressedStar < 2)
            {
                leftbutton = false;
                summonList[pressedIdx, pressedStar][0].liststate = 0;
                summonList[pressedIdx, pressedStar][1].liststate = 0;
                summonList[pressedIdx, pressedStar][2].liststate = 0;
            }
            if (rightbutton && num[pressedIdx, pressedStar] > 0)
            {
                rightbutton = false;
                summonList[pressedIdx, pressedStar][0].liststate = 0;
            }
        }
    }

    private void OnMouseOver(MouseOverEvent evt)
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        VisualElement targetElement = (VisualElement)evt.target;


        int i, j;
        string s, buttonS, nameS, imageS;
        string hpS, defS, atkS, atkspdS, rangeS, critS;

        for (i = 0; i < 12; i++)
        {
            for (j = 0; j < 3; j++)
            {
                s = "summonImage" + (i * 3 + j + 1);
                if (targetElement.name == s && curIdx[i] > -1)
                {
                    if (num[curIdx[i], j] > 0)
                    {
                        buttonS = "button" + (i * 3 + j + 1);
                        nameS = "infoName" + (i * 3 + j + 1);
                        imageS = "infoImage" + (i * 3 + j + 1);
                        hpS = "hptxt" + (i * 3 + j + 1);
                        defS = "deftxt" + (i * 3 + j + 1);
                        atkS = "atktxt" + (i * 3 + j + 1);
                        atkspdS = "atkspdtxt" + (i * 3 + j + 1);
                        rangeS = "rangetxt" + (i * 3 + j + 1);
                        critS = "crittxt" + (i * 3 + j + 1);
                        infoMsg = root.Q<VisualElement>(buttonS);
                        infoName = root.Q<Label>(nameS);
                        infoImg = root.Q<VisualElement>(imageS);
                        infoHp = root.Q<Label>(hpS);
                        infoDef = root.Q<Label>(defS);
                        infoAtk = root.Q<Label>(atkS);
                        infoAtkspd = root.Q<Label>(atkspdS);
                        infoRange = root.Q<Label>(rangeS);
                        infoCrit = root.Q<Label>(critS);
                        infoMsg.style.display = DisplayStyle.Flex;
                        infoName.text = data.summonDatas[curIdx[i]].star[0].name;
                        infoHp.text = data.summonDatas[curIdx[i]].star[j].hp.ToString();
                        infoDef.text = data.summonDatas[curIdx[i]].star[j].defense.ToString();
                        infoAtk.text = data.summonDatas[curIdx[i]].star[j].damage.ToString();
                        infoAtkspd.text = data.summonDatas[curIdx[i]].star[j].attackSpeed.ToString();
                        infoRange.text = data.summonDatas[curIdx[i]].star[j].range.ToString();
                        infoCrit.text = data.summonDatas[curIdx[i]].star[j].crit.ToString();
                        infoImg.style.backgroundImage = new StyleBackground(summonPortrait[curIdx[i]]);
                    }
                }
            }
        }

        /*
        if (targetElement.name == "summonImage2" && num[0,1] > 0) {
            infoMsg = root.Q<VisualElement>("button2Info");
            infoMsg.style.display = DisplayStyle.Flex;
            //Debug.Log("crab Lv2");
        }
        if (targetElement.name == "summonImage3" && num[0,2] > 0) {
            infoMsg = root.Q<VisualElement>("button3Info");
            infoMsg.style.display = DisplayStyle.Flex;
            //Debug.Log("crab Lv3");
        }*/

        root.RegisterCallback<MouseOutEvent>(OnMouseOut, TrickleDown.TrickleDown);
    }

    private void OnMouseOut(MouseOutEvent evt)
    {
        VisualElement targetElement = (VisualElement)evt.target;
        if (infoMsg != null)
        {
            infoMsg.style.display = DisplayStyle.None;
        }
    }

    public void refresh()
    {
        int i, j;

        if (totalnum == 0)
        {
            for (i = 0; i < 12; i++)
            {
                for (j = 0; j < 3; j++)
                {
                    sImage[i, j].style.backgroundImage = null;
                }
            }
            return;
        }
        if (totalnum < 13)
        {
            index = 0;
        }

        int idx = index, cur = 0;

        for (i = 0; i < 21; i++)
        {
            if (cur == 12)
            {
                break;
            }

            if (num[i, 0] == 0 && num[i, 1] == 0 && num[i, 2] == 0)
            {

            }
            else
            {
                if (idx > 0)
                {
                    idx--;
                }
                else
                {
                    for (j = 0; j < 3; j++)
                    {
                        if (num[i, j] > 0)
                        {
                            sImage[cur, j].style.backgroundImage = new StyleBackground(summonPortrait[i]);
                        }
                        else
                        {
                            sImage[cur, j].style.backgroundImage = null;
                        }
                    }
                    curIdx[cur] = i;

                    cur++;
                }
            }
        }
        if (totalnum < 12)
        {
            for (i = totalnum; i < 12; i++)
            {
                for (j = 0; j < 3; j++)
                {
                    sImage[i, j].style.backgroundImage = null;
                }
                curIdx[i] = -1;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 wheelInput = Input.mouseScrollDelta;
        Vector3 mousePos = Input.mousePosition;

        if (mousePos.x <= Screen.width * 0.15)
        {
            main.style.opacity = 1;
            if (wheelInput.y < 0 && totalnum > 12 && index + 12 < totalnum)
            {
                index++;
                refresh();
            }
            else if (wheelInput.y > 0 && totalnum > 12 && index > 0)
            {
                index--;
                refresh();
            }
        }
        else
        {
            if (leftbutton && num[pressedIdx, pressedStar] > 2 && pressedStar < 2)
            {
                leftbutton = false;
                summonList[pressedIdx, pressedStar][0].liststate = 0;
                summonList[pressedIdx, pressedStar][1].liststate = 0;
                summonList[pressedIdx, pressedStar][2].liststate = 0;
            }
            if (rightbutton && num[pressedIdx, pressedStar] > 0)
            {
                rightbutton = false;
                summonList[pressedIdx, pressedStar][0].liststate = 0;
            }
            main.style.opacity = 0.3f;
        }

        /*if(Input.GetKeyDown(KeyCode.M) && num > 0)
        {
            num--;
            Debug.Log(num);
        }*/
    }
}
