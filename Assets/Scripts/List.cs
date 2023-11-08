using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class List : MonoBehaviour
{
    private int[] num = {5,5,3};
    private VisualElement[] list = new VisualElement[21];
    private VisualElement[,] sImage = new VisualElement[21,3];
    private VisualElement infoMsg;
    private Sprite[] sResource1, sResource2, sResource3, sResource4, sResource5;
    private Sprite[] sResource6, sResource7, sResource8, sResource9, sResource10;
    private Sprite[] sResource11, sResource12, sResource13, sResource14, sResource15;
    private Sprite[] sResource16, sResource17, sResource18, sResource19, sResource20, sResource21;
    private Sprite summon1, summon2, summon3, summon4, summon5, summon6, summon7;
    private Sprite summon8, summon9, summon10, summon11, summon12, summon13, summon14;
    private Sprite summon15, summon16, summon17, summon18, summon19, summon20, summon21;
    

    // Start is called before the first frame update
    void Start()
    {
        int i, j;
        string s;

        var root = GetComponent<UIDocument>().rootVisualElement;
        for (i=0;i<21;i++) {
            s = "list" + (i+1);
            list[i] = root.Q<VisualElement>(s);
            s = "summonImage" + (i*3+1);
            sImage[i,0] = root.Q<VisualElement>(s);
            s = "summonImage" + (i*3+2);
            sImage[i,1] = root.Q<VisualElement>(s);
            s = "summonImage" + (i*3+3);
            sImage[i,2] = root.Q<VisualElement>(s);
        }
        
        for(i=0;i<21;i++) {
            for(j=0;j<3;j++) {
                sImage[i,j].style.backgroundImage = null;
            }
        }

        sResource1 = Resources.LoadAll<Sprite>("01Goblin");
        summon1 = sResource1[0];
        sResource2 = Resources.LoadAll<Sprite>("02Skeleton");
        summon2 = sResource2[0];
        sResource3 = Resources.LoadAll<Sprite>("03Slime");
        summon3 = sResource3[0];
        sResource4 = Resources.LoadAll<Sprite>("04Crab");
        summon4 = sResource4[0];
        sResource5 = Resources.LoadAll<Sprite>("05Mushroom");
        summon5 = sResource5[0];
        sResource6 = Resources.LoadAll<Sprite>("06Bat");
        summon6 = sResource6[0];
        sResource7 = Resources.LoadAll<Sprite>("07GhostWolf");
        summon7 = sResource7[0];
        sResource8 = Resources.LoadAll<Sprite>("08GroundFrog");
        summon8 = sResource8[0];
        sResource9 = Resources.LoadAll<Sprite>("09GroundGolem");
        summon9 = sResource9[0];
        sResource10 = Resources.LoadAll<Sprite>("10FireWorm");
        summon10 = sResource10[0];
        sResource11 = Resources.LoadAll<Sprite>("11Huntress");
        summon11 = sResource11[0];
        sResource12 = Resources.LoadAll<Sprite>("12Demon");
        summon12 = sResource12[0];
        sResource13 = Resources.LoadAll<Sprite>("13Arachne");
        summon13 = sResource13[0];
        sResource14 = Resources.LoadAll<Sprite>("14DarkKnight");
        summon14 = sResource14[0];
        sResource15 = Resources.LoadAll<Sprite>("15Minotaur");
        summon15 = sResource15[0];
        sResource16 = Resources.LoadAll<Sprite>("16FireDemon");
        summon16 = sResource16[0];
        sResource17 = Resources.LoadAll<Sprite>("17DemonMage");
        summon17 = sResource17[0];
        sResource18 = Resources.LoadAll<Sprite>("18BabyDragon");
        summon18 = sResource18[0];
        sResource19 = Resources.LoadAll<Sprite>("19RhinoTroll");
        summon19 = sResource19[0];
        sResource20 = Resources.LoadAll<Sprite>("20Mage");
        summon20 = sResource20[0];
        sResource21 = Resources.LoadAll<Sprite>("21AncientWeapon");
        summon21 = sResource21[0];

        root.RegisterCallback<MouseDownEvent>(OnMouseDown, TrickleDown.TrickleDown);
        root.RegisterCallback<MouseOverEvent>(OnMouseOver, TrickleDown.TrickleDown);
    }

    private void OnMouseDown(MouseDownEvent evt)
    {
        bool leftMouseButtonPressed = 0 != (evt.pressedButtons & (1 << (int)MouseButton.LeftMouse));
        bool rightMouseButtonPressed = 0 != (evt.pressedButtons & (1 << (int)MouseButton.RightMouse));

        VisualElement targetElement = (VisualElement)evt.target;
        if (targetElement.name == "summonImage1") {
            if(num[0] >= 3 && leftMouseButtonPressed) {
                num[0] -= 3;
                num[1]++;
                Debug.Log("Upgrade crab Lv1 to Lv2");
            }
            if(num[0] > 0 && rightMouseButtonPressed) {
                num[0]--;
                Debug.Log("Sell crab Lv1");
            }
        }
        if (targetElement.name == "summonImage2") {
            if(num[1] >= 3 && leftMouseButtonPressed) {
                num[1] -= 3;
                num[2]++;
                Debug.Log("Upgrade crab Lv2 to Lv3");
            }
            if(num[1] > 0 && rightMouseButtonPressed) {
                num[1]--;
                Debug.Log("Sell crab Lv2");
            }
        }
        if (targetElement.name == "summonImage3") {
            if(num[2] > 0 && rightMouseButtonPressed) {
                num[2]--;
                Debug.Log("Sell crab Lv3");
            }
        }
    }

    private void OnMouseOver(MouseOverEvent evt)
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        VisualElement targetElement = (VisualElement)evt.target;
        if (targetElement.name == "summonImage1" && num[0] > 0) {
            infoMsg = root.Q<VisualElement>("button1Info");
            infoMsg.style.display = DisplayStyle.Flex;
            //Debug.Log("crab Lv1");
        }
        if (targetElement.name == "summonImage2" && num[1] > 0) {
            infoMsg = root.Q<VisualElement>("button2Info");
            infoMsg.style.display = DisplayStyle.Flex;
            //Debug.Log("crab Lv2");
        }
        if (targetElement.name == "summonImage3" && num[2] > 0) {
            infoMsg = root.Q<VisualElement>("button3Info");
            infoMsg.style.display = DisplayStyle.Flex;
            //Debug.Log("crab Lv3");
        }

        root.RegisterCallback<MouseOutEvent>(OnMouseOut, TrickleDown.TrickleDown);
    }

    private void OnMouseOut(MouseOutEvent evt)
    {
        VisualElement targetElement = (VisualElement)evt.target;
        if (infoMsg != null) {
            infoMsg.style.display = DisplayStyle.None;
        }
    }

    public void refresh() {

    }

    // Update is called once per frame
    void Update()
    {
        sImage[1,0].style.backgroundImage = new StyleBackground(summon2);
        sImage[2,0].style.backgroundImage = new StyleBackground(summon3);
        sImage[3,0].style.backgroundImage = new StyleBackground(summon4);
        sImage[4,0].style.backgroundImage = new StyleBackground(summon5);
        sImage[5,0].style.backgroundImage = new StyleBackground(summon6);
        sImage[6,0].style.backgroundImage = new StyleBackground(summon7);
        sImage[7,0].style.backgroundImage = new StyleBackground(summon8);
        sImage[8,0].style.backgroundImage = new StyleBackground(summon9);
        sImage[9,0].style.backgroundImage = new StyleBackground(summon10);
        sImage[10,0].style.backgroundImage = new StyleBackground(summon11);
        sImage[11,0].style.backgroundImage = new StyleBackground(summon12);
        sImage[12,0].style.backgroundImage = new StyleBackground(summon13);
        sImage[13,0].style.backgroundImage = new StyleBackground(summon14);
        sImage[14,0].style.backgroundImage = new StyleBackground(summon15);
        sImage[15,0].style.backgroundImage = new StyleBackground(summon16);
        sImage[16,0].style.backgroundImage = new StyleBackground(summon17);
        sImage[17,0].style.backgroundImage = new StyleBackground(summon18);
        sImage[18,0].style.backgroundImage = new StyleBackground(summon19);
        sImage[19,0].style.backgroundImage = new StyleBackground(summon20);
        sImage[20,0].style.backgroundImage = new StyleBackground(summon21);

        //PlayerSummon temp = GameObject.Find("Player").GetComponent<PlayerSummon>();

        if(num[2] > 0) {
            sImage[0,2].style.backgroundImage = new StyleBackground(summon1);
        }
        else {
            sImage[0,2].style.backgroundImage = null;
        }

        if(num[1] > 0) {
            sImage[0,1].style.backgroundImage = new StyleBackground(summon1);
        }
        else {
            sImage[0,1].style.backgroundImage = null;
        }

        if(num[0] > 0) {
            sImage[0,0].style.backgroundImage = new StyleBackground(summon1);
        }
        else {
            sImage[0,0].style.backgroundImage = null;
        }

        if(Input.GetKeyDown(KeyCode.N))
        {
            num[0]++;
            Debug.Log(num[0]);
        }

        /*if(Input.GetKeyDown(KeyCode.M) && num > 0)
        {
            num--;
            Debug.Log(num);
        }*/
    }
}
