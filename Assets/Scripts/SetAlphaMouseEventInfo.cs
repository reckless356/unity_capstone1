using UnityEngine;
using UnityEngine.EventSystems;

public class SetAlphaMouseEventInfo : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    
    GameManager gameManager;
    void Start(){
        gameManager = GameManager.instance;
    }

    public void OnPointerEnter(PointerEventData eventData){
        gameManager.popUp.ShowPopUp();
    }

    public void OnPointerExit(PointerEventData eventData){
         gameManager.popUp.HidePopUp();
    }
}