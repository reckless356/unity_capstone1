using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SetAlphaMouseEvent : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public float myAlpha;
    public CanvasGroup rootCanvasGroup;
    public bool isShop;
    GameManager GM;
    
    void Start(){
        GM = GameManager.instance;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // 마우스가 이미지 위에 올라갔을 때 root의 알파값을 1.0으로 설정
        rootCanvasGroup.alpha = 1.0f;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        //rootCanvasGroup.alpha = myAlpha;
        if(isShop == true){
            rootCanvasGroup.alpha = GM.optionControl.alphaSliderShop.value;
        }else{
            rootCanvasGroup.alpha = GM.optionControl.alphaSliderList.value;
        }
    }
}
