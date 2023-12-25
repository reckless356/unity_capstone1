using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BuyButtonMouseOver : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public int curButton;
    public CanvasGroup summonPopUp, relicPopUp;
    public CanvasGroup curCanvas;
    public SetRelicPanel setRelicPanel;
    public SetSummonPopUp setSummonPopUp;
    public RectTransform summonPopUpTransform, relicPopUpTransform, shopTransform;

    GameManager GM;
    
    void Start(){
        GM = GameManager.instance;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if(curCanvas.alpha > 0.5f){
            bool isRerlic = false;
            int index = GM.shopManager.summonIndex[curButton];
            if(index >= 21){
                isRerlic = true;
                index -= 21;
            }
            if(isRerlic == true){
                //relicPopUp.SetActive(true);
                relicPopUp.alpha = 1;

                float temp = relicPopUpTransform.rect.width + (shopTransform.rect.width * shopTransform.localScale.x);
                relicPopUpTransform.anchoredPosition = new Vector3 (temp/2, 10, 0);

                setRelicPanel.SetSelf(index);
            }else{
                //summonPopUp.SetActive(true);
                summonPopUp.alpha = 1;

                float temp = summonPopUpTransform.rect.width + (shopTransform.rect.width * shopTransform.localScale.x);
                summonPopUpTransform.anchoredPosition = new Vector3 (temp/2, 10, 0);
                setSummonPopUp.SetSelf(index);
            }
            //GM.shopPopUp.ShopPopUpRefresh(isRerlic, index);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {   
        //relicPopUp.SetActive(false);
        //summonPopUp.SetActive(false);
        relicPopUp.alpha = 0;
        summonPopUp.alpha = 0;

        //popUp.SetActive(false);
    }
}
