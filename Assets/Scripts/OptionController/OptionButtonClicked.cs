using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Dynamic;

public class OptionButtonClicked : MonoBehaviour
{
    GameManager GM;

    void Start()
    {
        GM = GameManager.instance;
    }

    public void OnOptionButtonClicked()
    {
        GameObject clickedButton = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject;

        if (clickedButton.name == "MVolumeButton")
        {
            GM.optionSControl.flagMVolume = !GM.optionSControl.flagMVolume;
        }
        if (clickedButton.name == "Save")
        {
            GM.optionControl.SaveOptionValue();
            GM.optionControl.ControlOption();
        }
        if (clickedButton.name == "Back")
        {
            GM.optionControl.UpdateOption();
            GM.optionControl.ControlOption();
        }
        if (clickedButton.name == "MainMenu" || clickedButton.name == "Exit")
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(gameObject.scene.name);
        }
    }
}