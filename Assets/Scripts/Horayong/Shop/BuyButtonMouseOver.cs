using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BuyButtonMouseOver : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public int curButton;
    public GameObject summonPopUp, relicPopUp;
    public CanvasGroup curCanvas;
    public SetRelicPanel setRelicPanel;
    public SetSummonPopUp setSummonPopUp;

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
                relicPopUp.SetActive(true);
                setRelicPanel.SetSelf(index);
            }else{
                summonPopUp.SetActive(true);
                setSummonPopUp.SetSelf(index);
            }
            //GM.shopPopUp.ShopPopUpRefresh(isRerlic, index);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {   
        relicPopUp.SetActive(false);
        summonPopUp.SetActive(false);
        //popUp.SetActive(false);
    }
}
