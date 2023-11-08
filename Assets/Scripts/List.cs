using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class List : MonoBehaviour
{
    private int[,] num = new int[21,3];
    private int index = 0;
    private int totalnum = 0;
    private VisualElement main;
    private VisualElement[] list = new VisualElement[12];
    private VisualElement[,] sImage = new VisualElement[12,3];
    private VisualElement infoMsg;
    private Sprite[] sResource1, sResource2, sResource3, sResource4, sResource5;
    private Sprite[] sResource6, sResource7, sResource8, sResource9, sResource10;
    private Sprite[] sResource11, sResource12, sResource13, sResource14, sResource15;
    private Sprite[] sResource16, sResource17, sResource18, sResource19, sResource20, sResource21;
    private Sprite[] summon = new Sprite[21];
    

    // Start is called before the first frame update
    void Start()
    {
        int i, j;
        string s;

        var root = GetComponent<UIDocument>().rootVisualElement;
        main = root.Q<VisualElement>("main");
        for (i=0;i<12;i++) {
            s = "list" + (i+1);
            list[i] = root.Q<VisualElement>(s);
            s = "summonImage" + (i*3+1);
            sImage[i,0] = root.Q<VisualElement>(s);
            s = "summonImage" + (i*3+2);
            sImage[i,1] = root.Q<VisualElement>(s);
            s = "summonImage" + (i*3+3);
            sImage[i,2] = root.Q<VisualElement>(s);
        }
        
        for(i=0;i<12;i++) {
            for(j=0;j<3;j++) {
                sImage[i,j].style.backgroundImage = null;
            }
        }
        
        for(i=0;i<21;i++) {
            for(j=0;j<3;j++) {
                num[i,j] = 1;
            }
        }
        totalnum = 21;

        sResource1 = Resources.LoadAll<Sprite>("01Goblin");
        summon[0] = sResource1[0];
        sResource2 = Resources.LoadAll<Sprite>("02Skeleton");
        summon[1] = sResource2[0];
        sResource3 = Resources.LoadAll<Sprite>("03Slime");
        summon[2] = sResource3[0];
        sResource4 = Resources.LoadAll<Sprite>("04Crab");
        summon[3] = sResource4[0];
        sResource5 = Resources.LoadAll<Sprite>("05Mushroom");
        summon[4] = sResource5[0];
        sResource6 = Resources.LoadAll<Sprite>("06Bat");
        summon[5] = sResource6[0];
        sResource7 = Resources.LoadAll<Sprite>("07GhostWolf");
        summon[6] = sResource7[0];
        sResource8 = Resources.LoadAll<Sprite>("08GroundFrog");
        summon[7] = sResource8[0];
        sResource9 = Resources.LoadAll<Sprite>("09GroundGolem");
        summon[8] = sResource9[0];
        sResource10 = Resources.LoadAll<Sprite>("10FireWorm");
        summon[9] = sResource10[0];
        sResource11 = Resources.LoadAll<Sprite>("11Huntress");
        summon[10] = sResource11[0];
        sResource12 = Resources.LoadAll<Sprite>("12Demon");
        summon[11] = sResource12[0];
        sResource13 = Resources.LoadAll<Sprite>("13Arachne");
        summon[12] = sResource13[0];
        sResource14 = Resources.LoadAll<Sprite>("14DarkKnight");
        summon[13] = sResource14[0];
        sResource15 = Resources.LoadAll<Sprite>("15Minotaur");
        summon[14] = sResource15[0];
        sResource16 = Resources.LoadAll<Sprite>("16FireDemon");
        summon[15] = sResource16[0];
        sResource17 = Resources.LoadAll<Sprite>("17DemonMage");
        summon[16] = sResource17[0];
        sResource18 = Resources.LoadAll<Sprite>("18BabyDragon");
        summon[17] = sResource18[0];
        sResource19 = Resources.LoadAll<Sprite>("19RhinoTroll");
        summon[18] = sResource19[0];
        sResource20 = Resources.LoadAll<Sprite>("20Mage");
        summon[19] = sResource20[0];
        sResource21 = Resources.LoadAll<Sprite>("21AncientWeapon");
        summon[20] = sResource21[0];

        root.RegisterCallback<MouseDownEvent>(OnMouseDown, TrickleDown.TrickleDown);
        root.RegisterCallback<MouseOverEvent>(OnMouseOver, TrickleDown.TrickleDown);
    }

    private void OnMouseDown(MouseDownEvent evt)
    {
        bool leftMouseButtonPressed = 0 != (evt.pressedButtons & (1 << (int)MouseButton.LeftMouse));
        bool rightMouseButtonPressed = 0 != (evt.pressedButtons & (1 << (int)MouseButton.RightMouse));

        VisualElement targetElement = (VisualElement)evt.target;
        if (targetElement.name == "summonImage1") {
            if(num[0,0] >= 3 && leftMouseButtonPressed) {
                num[0,0] -= 3;
                num[0,1]++;
                Debug.Log("Upgrade crab Lv1 to Lv2");
            }
            if(num[0,0] > 0 && rightMouseButtonPressed) {
                num[0,0]--;
                Debug.Log("Sell crab Lv1");
            }
        }
        if (targetElement.name == "summonImage2") {
            if(num[0,1] >= 3 && leftMouseButtonPressed) {
                num[0,1] -= 3;
                num[0,2]++;
                Debug.Log("Upgrade crab Lv2 to Lv3");
            }
            if(num[0,1] > 0 && rightMouseButtonPressed) {
                num[0,1]--;
                Debug.Log("Sell crab Lv2");
            }
        }
        if (targetElement.name == "summonImage3") {
            if(num[0,2] > 0 && rightMouseButtonPressed) {
                num[0,2]--;
                Debug.Log("Sell crab Lv3");
            }
        }
    }

    private void OnMouseOver(MouseOverEvent evt)
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        VisualElement targetElement = (VisualElement)evt.target;

        if (targetElement.name == "summonImage1" && num[0,0] > 0) {
            infoMsg = root.Q<VisualElement>("button1Info");
            infoMsg.style.display = DisplayStyle.Flex;
            //Debug.Log("crab Lv1");
        }
        if (targetElement.name == "summonImage2" && num[0,1] > 0) {
            infoMsg = root.Q<VisualElement>("button2Info");
            infoMsg.style.display = DisplayStyle.Flex;
            //Debug.Log("crab Lv2");
        }
        if (targetElement.name == "summonImage3" && num[0,2] > 0) {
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
        if(totalnum == 0) {
            return;
        }
        if(totalnum < 13) {
            index = 0;
        }

        int i, j, idx = index, cur = 0;

        for(i=0;i<21;i++) {
            if (cur == 12) {
                break;
            }

            if(num[i,0] == 0 && num[i,1] == 0 && num[i,2] == 0) {

            }
            else {
                if (idx > 0) {
                    idx--;
                }
                else {
                    for(j=0;j<3;j++) {
                        if(num[i,j] > 0) {
                            sImage[cur,j].style.backgroundImage = new StyleBackground(summon[i]);
                        }
                        else {
                            sImage[cur,j].style.backgroundImage = null;
                        }
                    }

                    cur++;
                }
            }
        }
        if (totalnum < 12) {
            for(i=totalnum;i<12;i++) {
                for(j=0;j<3;j++) {
                    sImage[i,0].style.backgroundImage = null;
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 wheelInput = Input.mouseScrollDelta;
        Vector3 mousePos = Input.mousePosition;

        if (mousePos.x <= Screen.width * 0.15) {
            main.style.opacity = 1;
            if(wheelInput.y > 0 && totalnum > 12 && index+12 < totalnum) {
                index++;
            }
            else if (wheelInput.y < 0 && totalnum > 12 && index > 0) {
                index--;
            }
        }
        else {
            main.style.opacity = 0.3f;
        }

        refresh();

        if(Input.GetKeyDown(KeyCode.N))
        {
            num[0,0]++;
            Debug.Log(num[0,0]);
        }

        /*if(Input.GetKeyDown(KeyCode.M) && num > 0)
        {
            num--;
            Debug.Log(num);
        }*/
    }
}
