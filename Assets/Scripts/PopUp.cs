using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PopUp : MonoBehaviour
{
    public void HidePopUp(){
        gameObject.SetActive(false);

    } 
    public void ShowPopUp(){
        gameObject.SetActive(true);
    }
}
