using UnityEngine;
using UnityEngine.EventSystems;

public class SetAlphaMouseEventInfo : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    GameManager gameManager;
    public int relicIndex;
    void Start(){
        gameManager = GameManager.instance;
    }

    public void OnPointerEnter(PointerEventData eventData){
        gameManager.popUp.ShowPopUp(relicIndex);
    }

    public void OnPointerExit(PointerEventData eventData){
         gameManager.popUp.HidePopUp();
    }
}