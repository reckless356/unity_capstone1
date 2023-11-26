using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SetAlphaMouseEventInfo : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public float myAlpha;
    
    public GameObject popUp;

    public void OnPointerEnter(PointerEventData eventData)
    {
        // 마우스가 이미지 위에 올라갔을 때 root의 알파값을 1.0으로 설정
        popUp.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // 마우스가 이미지에서 내려갔을 때 root의 알파값을 0.5로 설정
        popUp.SetActive(false);
    }
}
