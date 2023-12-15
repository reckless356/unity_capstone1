using UnityEngine;
using UnityEngine.EventSystems;

public class SetAlphaMouseEventInfo : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{

    GameManager gameManager;
    public int relicIndex;
    void Start(){
        gameManager = GameManager.instance;
    }
    

    public void OnPointerEnter(PointerEventData eventData){
        if(gameManager.popUp.lockPopUp == false){
            gameManager.popUp.ShowPopUp(relicIndex);
        }
    }

    public void OnPointerExit(PointerEventData eventData){
        if(gameManager.popUp.lockPopUp == false){
            gameManager.popUp.HidePopUp();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            gameManager.popUp.lockPopUp = !gameManager.popUp.lockPopUp;
        }
    }
}