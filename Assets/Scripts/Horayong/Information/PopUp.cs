using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PopUp : MonoBehaviour
{
    GameManager GM;
    public SetRelicPanel setRelicPanel;
    public bool lockPopUp = false;

    void Start(){
        GM = GameManager.instance;
    }
    public void HidePopUp(){
        gameObject.SetActive(false);

    } 
    public void ShowPopUp(int index){
        GM = GameManager.instance;
        setRelicPanel.SetSelf(index);

        gameObject.SetActive(true);
    }
}
