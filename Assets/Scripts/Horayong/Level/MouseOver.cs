using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MouseOver : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public int curButton;
    public GameObject popUp;
    public Transform popUpTransform;
    public CanvasGroup curCanvas;
    public TextMeshProUGUI nameText;
    public SetRelicPanel setRelicPanel;
    GameManager GM;
    void Start()
    {
        GM = GameManager.instance;
        //popUp.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        popUp.SetActive(true);
        nameText.text = GM.data.relicDatas[setRelicPanel.combineIndex[curButton]].name;
        if(curButton == 0){
            popUpTransform.localPosition = new Vector3 (-10, 50, 0);
        }else if(curButton == 1){
            popUpTransform.localPosition = new Vector3 (30, 50, 0);
        }else if(curButton == 2){
            popUpTransform.localPosition = new Vector3 (100, 50, 0);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        popUp.SetActive(false);
    }
}
