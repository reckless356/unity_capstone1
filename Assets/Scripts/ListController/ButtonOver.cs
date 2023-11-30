using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Text.RegularExpressions;
using System;
using UnityEditor.SceneManagement;
using TMPro;
using System.Dynamic;

public class ButtonOver : MonoBehaviour
{
    ListControl listControl;
    Data data;
    private GameObject infoPanel;
    private GameObject canvasContent;
    public GameObject ifPanel;
    private int index, star;
    private Sprite[] summonPortrait = new Sprite[21];

    void Start()
    {
        listControl = GameManager.instance.listControl;
        data = GameManager.instance.data;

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

        canvasContent = GameObject.Find("ListCanvas");
        infoPanel = Resources.Load<GameObject>("InfoPanel");

        EventTrigger trigger = gameObject.AddComponent<EventTrigger>();

        // PointerEnter 이벤트에 반응할 Entry 생성
        EventTrigger.Entry entry = new EventTrigger.Entry();
        EventTrigger.Entry exitEntry = new EventTrigger.Entry();
        entry.eventID = EventTriggerType.PointerEnter; // 마우스 오버 이벤트
        exitEntry.eventID = EventTriggerType.PointerExit;

        // 이벤트가 발생했을 때 호출될 함수 지정
        entry.callback.AddListener((eventData) => { OnPointerEnterCallback((PointerEventData)eventData); });
        exitEntry.callback.AddListener((eventData) => { OnPointerExitCallback((PointerEventData)eventData); });

        // Entry를 EventTrigger 컴포넌트에 추가
        trigger.triggers.Add(entry);
        trigger.triggers.Add(exitEntry);
    }

    public void OnPointerEnterCallback(PointerEventData eventData)
    {
        int n;
        Vector3 mousePos = Input.mousePosition;
        string s = Regex.Replace(eventData.pointerEnter.name, @"\D", "");
        GameObject buttonObj = eventData.pointerEnter;
        RectTransform buttonRect = buttonObj.GetComponent<RectTransform>();
        RectTransform rectTransform = canvasContent.GetComponent<RectTransform>();
        Vector3 buttonPosition = rectTransform.InverseTransformPoint(buttonObj.transform.position);
        TextMeshProUGUI[] textInChild;
        Image summonImage;
        if (s == "") return;
        n = int.Parse(s) - 1;
        index = n / 3;
        star = n % 3;
        listControl.ButtonOver(index, star);
/*
        Button button;
        TextMeshProUGUI textInChild;
        button = buttonObj.GetComponent<Button>();
        textInChild = button.GetComponentInChildren<TextMeshProUGUI>();
        int num = int.Parse(textInChild.text);
*/
        ifPanel = GameObject.Find("InfoPanel(Clone)");
        if (listControl.summonList[index, star].Count > 0 && ifPanel == null)
        {
            ifPanel = Instantiate(infoPanel, canvasContent.transform);
            textInChild = ifPanel.GetComponentsInChildren<TextMeshProUGUI>();
            summonImage = ifPanel.transform.Find("InfoImage").GetComponent<Image>();
            textInChild[0].text = (star+1).ToString();
            textInChild[1].text = data.summonDatas[index].star[star].name;
            textInChild[2].text = data.summonDatas[index].star[star].hp.ToString();
            textInChild[3].text = data.summonDatas[index].star[star].defense.ToString();
            textInChild[4].text = data.summonDatas[index].star[star].damage.ToString();
            textInChild[5].text = data.summonDatas[index].star[star].attackSpeed.ToString();
            textInChild[6].text = data.summonDatas[index].star[star].range.ToString();
            if (data.summonDatas[index].star[star].crit > 100) {
                textInChild[7].text = 100.ToString();
            }
            else {
                textInChild[7].text = data.summonDatas[index].star[star].crit.ToString();
            }
            summonImage.sprite = summonPortrait[index];

            if (mousePos.y > Screen.height * 0.3)
            {
                ifPanel.GetComponent<RectTransform>().anchoredPosition = new Vector3(buttonPosition.x + buttonRect.rect.width*1.8f, buttonPosition.y - buttonRect.rect.height*1.5f, 0);
            }
            else
            {
                ifPanel.GetComponent<RectTransform>().anchoredPosition = new Vector3(buttonPosition.x + buttonRect.rect.width*1.8f, buttonPosition.y + buttonRect.rect.height*1.5f, 0);
            }
        }
    }

    public void OnPointerExitCallback(PointerEventData eventData) {
        listControl.ButtonOut(index,star);

        if (ifPanel != null) {
            Destroy(ifPanel);
        }
    }
}