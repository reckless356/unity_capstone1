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

public class ButtonOverScroll : MonoBehaviour
{

    void Start()
    {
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
    }

    public void OnPointerExitCallback(PointerEventData eventData)
    {
    }
}