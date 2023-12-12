using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Text.RegularExpressions;
using System;
using TMPro;

public class ButtonClicked : MonoBehaviour
{
    ListControl listControl;

    public void OnButtonClicked()
    {
        listControl = GameManager.instance.listControl;

        int i, j;
        GameObject clickedButton = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject;
        Button button = clickedButton.GetComponent<Button>();
        TextMeshProUGUI txtInChild = button.GetComponentInChildren<TextMeshProUGUI>();
        int num = int.Parse(txtInChild.text);
        i = num / 3;
        j = num % 3;

        if (listControl.summonList[i, j].Count > 0)
        {
            if (listControl.summonList[i, j].Count == 1) listControl.DisplaySellIcon(false);
            
            listControl.SellUnit(i, j);
        }
    }    
}