using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Text.RegularExpressions;
using System;
using UnityEditor.SceneManagement;
using TMPro;

public class ButtonClicked : MonoBehaviour
{
    ListControl listControl;

    public void OnButtonClicked()
    {
        listControl = GameManager.instance.listControl;

        int n, i, j;
        GameObject clickedButton = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject;
        Button button = clickedButton.GetComponent<Button>();
        n = int.Parse(Regex.Replace(button.name, @"\D", "")) - 1;
        i = n / 3;
        j = n % 3;

        if (listControl.summonList[i, j].Count > 0)
        {
            listControl.SellUnit(i, j);
        }
    }    
}