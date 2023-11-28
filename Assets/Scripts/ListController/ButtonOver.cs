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
        int i, j, n;
        Vector3 mousePos = Input.mousePosition;
        string s = Regex.Replace(eventData.pointerEnter.name, @"\D", "");
        GameObject buttonObj = eventData.pointerEnter;
        if (s == "") return;
        n = int.Parse(s) - 1;
        i = n / 3;
        j = n % 3;
        listControl.ButtonOver(i,j);
/*
        Button button;
        TextMeshProUGUI textInChild;
        button = buttonObj.GetComponent<Button>();
        textInChild = button.GetComponentInChildren<TextMeshProUGUI>();
        int num = int.Parse(textInChild.text);
*/
        if (listControl.summonList[i, j].Count > 0)
        {
            /*ifPanel = Instantiate(infoPanel, canvasContent.transform);
            if (mousePos.y > Screen.height * 0.3)
            {
                ifPanel.transform.position = new Vector3(buttonObj.transform.position.x + 70, buttonObj.transform.position.y - 60, 0);
            }
            else
            {
                ifPanel.transform.position = new Vector3(buttonObj.transform.position.x + 70, buttonObj.transform.position.y + 70, 0);
            }*/
        }
    }

    public void OnPointerExitCallback(PointerEventData eventData) {
        int i, j, n;
        Vector3 mousePos = Input.mousePosition;
        string s = Regex.Replace(eventData.pointerEnter.name, @"\D", "");
        GameObject buttonObj = eventData.pointerEnter;
        if (s == "") return;
        n = int.Parse(s) - 1;
        i = n / 3;
        j = n % 3;
        listControl.ButtonOut(i,j);

        if (ifPanel != null) {
            Destroy(ifPanel);
        }
    }
}