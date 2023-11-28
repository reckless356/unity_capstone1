using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Dynamic;

public class OptionControl : MonoBehaviour
{
    GameManager GM;
    public GameObject canvas;

    void Start() {
        GM = GameManager.instance;
    }

    void Update() {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ControlOption();
        }
    }

    public void ControlOption()
    {
        if (canvas != null) {
            canvas.SetActive(!canvas.activeSelf);
        }
        if (canvas.activeSelf == true) {
            Time.timeScale = 0.0f;
            GM.optionSControl.SetSlider();
        }
        else {
            Time.timeScale = 1.0f;
        }
    }
}