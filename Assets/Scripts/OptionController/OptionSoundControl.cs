using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class OptionSoundControl : MonoBehaviour
{
    public bool flagMV = true;
    public bool flagMVolume;
    public float volumeSize = 0.5f;
    GameManager gameManager;
    GameObject sliderPanel;
    Slider slider;

    void Start() {
        gameManager = GameManager.instance;
    }

    public void SetSlider()
    {
        flagMVolume = flagMV;
        sliderPanel = GameObject.Find("MVolumeSlider");
        if (sliderPanel != null) {
            slider = sliderPanel.GetComponent<Slider>();
            slider.value = volumeSize;
        }
    }

    public void SetVolume(float volume)
    {
    }

    public void SetDefault()
    {
        flagMV = flagMVolume;
        volumeSize = slider.value;
    }
}