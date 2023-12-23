using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Text.RegularExpressions;
using System;
using TMPro;
using System.Dynamic;

public class ButtonOver : MonoBehaviour
{
    ListControl listControl;
    Data data;
    private GameObject canvasContent;
    public GameObject ifPanel;
    public CanvasGroup canvasPanel;
    public TextMeshProUGUI[] textInChild = new TextMeshProUGUI[10];

    public Image summonImage;
    private int index, star;
    private Sprite[] summonPortrait = new Sprite[21];
    public RectTransform panelRect;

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
        ifPanel = listControl.ifPanel;
        canvasPanel = listControl.canvasPanel;
        panelRect = ifPanel.GetComponent<RectTransform>();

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
        Vector3 mousePos = Input.mousePosition;
        GameObject buttonObj = eventData.pointerEnter;
        RectTransform buttonRect = buttonObj.GetComponent<RectTransform>();
        RectTransform rectTransform = canvasContent.GetComponent<RectTransform>();
        Vector3 buttonPosition = rectTransform.InverseTransformPoint(buttonObj.transform.position);
        Vector3 buttonWorldPos = buttonObj.transform.position;

        TextMeshProUGUI txtInChild;
        Button button = buttonObj.GetComponent<Button>();
        if (button == null)
        {
            txtInChild = buttonObj.transform.parent.GetComponentInChildren<TextMeshProUGUI>();
        }
        else
        {
            txtInChild = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
        }
        int num = int.Parse(txtInChild.text);
        index = num / 3;
        star = num % 3;
        listControl.ButtonOver(index, star);

        if (listControl.summonList[index, star].Count > 0)
        {
            double attackSpeedF = Math.Round(data.summonDatas[index].star[star].attackSpeed, 2);
            listControl.textInChild[0].text = (star + 1).ToString();
            listControl.textInChild[1].text = data.summonDatas[index].star[star].name;
            listControl.textInChild[2].text = data.summonDatas[index].star[star].hp.ToString();
            listControl.textInChild[3].text = data.summonDatas[index].star[star].defense.ToString();
            listControl.textInChild[4].text = data.summonDatas[index].star[star].damage.ToString();
            listControl.textInChild[5].text = attackSpeedF.ToString();
            listControl.textInChild[6].text = data.summonDatas[index].star[star].moveSpeed.ToString("F2");
            var _crit = data.summonDatas[index].star[star].crit;
            if (_crit < 0) _crit = 0;
            listControl.textInChild[7].text = _crit.ToString();
            listControl.textInChild[8].text = data.summonDatas[index].star[star].info.Replace("\\n", "\n");
            listControl.textInChild[9].text = data.summonDatas[index].star[star].starBonus.Replace("\\n", "\n");
            if (star == 2) listControl.SetStarBonus(true);
            else listControl.SetStarBonus(false);

            listControl.summonImage.sprite = summonPortrait[index];

            // if (mousePos.y > Screen.height * 0.3)
            // {
            //     if (button) panelRect.anchoredPosition = new Vector3(buttonPosition.x + buttonRect.rect.width*1.8f, buttonPosition.y - buttonRect.rect.height*1.5f, 0);
            //     else panelRect.anchoredPosition = new Vector3(buttonPosition.x + buttonRect.rect.width*4.0f, buttonPosition.y - buttonRect.rect.height*2.5f, 0);
            // }
            // else
            // {
            //     if (button) panelRect.GetComponent<RectTransform>().anchoredPosition = new Vector3(buttonPosition.x + buttonRect.rect.width*1.8f, buttonPosition.y + buttonRect.rect.height*1.5f, 0);
            //     else panelRect.anchoredPosition = new Vector3(buttonPosition.x + buttonRect.rect.width*4.2f, buttonPosition.y + buttonRect.rect.height*4.8f, 0);
            // }
            float panelX = listControl.listPanelRect.localScale.x;
            float posX = listControl.listPanelRect.rect.width * panelX + panelRect.rect.width * 0.5f + infoDistance * panelX;
            float posY = Mathf.Clamp(buttonPosition.y, -280, 280);
            panelRect.anchoredPosition = new Vector3(posX, posY, 0);
            canvasPanel.alpha = 1.0f;

            var sellSummon = listControl.summonList[index, star][0];
            listControl.DisplaySellIcon(true, Mathf.RoundToInt(sellSummon.boughtPrice * listControl.sellPercent), buttonWorldPos);

            if (star == 2)
                listControl.DisplayStarBonus(index);
        }
    }
    const float infoDistance = 5;

    public void OnPointerExitCallback(PointerEventData eventData)
    {
        listControl.DisplaySellIcon(false);
        listControl.ButtonOut(index, star);
        canvasPanel.alpha = 0.0f;
    }
}