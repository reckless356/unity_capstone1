using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Text.RegularExpressions;
using System;
using UnityEditor.SceneManagement;
using TMPro;

public class ButtonOver : MonoBehaviour
{
    ListControl listControl;
    private GameObject infoPanel;
    private GameObject canvasContent;
    public GameObject ifPanel;
    private int index, star;

    void Start()
    {
        listControl = GameManager.instance.listControl;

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
        if (listControl.summonList[index, star].Count > 0)
        {/*
            ifPanel = Instantiate(infoPanel, canvasContent.transform);
            Debug.Log(ifPanel.transform.position.x);
            if (mousePos.y > Screen.height * 0.3)
            {
                ifPanel.transform.position = new Vector3(-300, 50, 0);
            }
            else
            {
                ifPanel.transform.position = new Vector3(buttonObj.transform.position.x + buttonRect.rect.width, buttonObj.transform.position.y, 0);
            }*/
        }
    }

    public void OnPointerExitCallback(PointerEventData eventData) {
        listControl.ButtonOut(index,star);

        if (ifPanel != null) {
            Destroy(ifPanel);
        }
    }
}