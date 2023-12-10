using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Dynamic;
using UnityEngine.UI;

public class OptionControl : MonoBehaviour
{
    GameManager GM;
    public GameObject canvas;
    public Slider scaleSliderShop, scaleSliderList;
    public Slider alphaSliderShop, alphaSliderList;
    public Toggle fullscreenToggle;
    public TMPro.TMP_Dropdown resolutionDropdown;

    void Start() {
        GM = GameManager.instance;

        UpdateOption();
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
            GM.gameStopManager.AddStopUI();
        }
        else {
             GM.gameStopManager.MinusStopUI();
        }
    }

    public void SaveOptionValue()
    {
        // 드롭다운 선택 저장
        PlayerPrefs.SetInt("ResolutionDropdownValue", resolutionDropdown.value);
        PlayerPrefs.SetInt("FullscreenMode", fullscreenToggle.isOn ? 1 : 0);

        // 슬라이더 값 저장
        PlayerPrefs.SetFloat("ShopScaleValue", scaleSliderShop.value);
        PlayerPrefs.SetFloat("ListScaleValue", scaleSliderList.value);

        // 변경사항 저장
        PlayerPrefs.Save();
        UpdateOption();
    }
    public void ChangeResolution(int dropdownIndex)
    {
        // 예시 해상도 목록
        Resolution[] resolutions = new Resolution[]
        {
            new Resolution { width = 1920, height = 1080 },
            new Resolution { width = 1600, height = 900 },
            new Resolution { width = 1280, height = 1024 },
            new Resolution { width = 1280, height = 720 },
            new Resolution { width = 1024, height = 768 },
            new Resolution { width = 800, height = 600 },
            new Resolution { width = 720, height = 480 },
        };

        // 선택된 해상도로 변경
        Resolution selectedResolution = resolutions[dropdownIndex];
        Screen.SetResolution(selectedResolution.width, selectedResolution.height, Screen.fullScreen);
    }
    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }
    public void UpdateOption(){
        int savedResolutionIndex = PlayerPrefs.GetInt("ResolutionDropdownValue", 0); // 기본값은 0으로 설정
        ChangeResolution(savedResolutionIndex);
        resolutionDropdown.value = savedResolutionIndex;
        bool isFullscreen = PlayerPrefs.GetInt("FullscreenMode", 1) == 1; // 기본값은 true(풀스크린)로 설정
        SetFullscreen(isFullscreen);
        fullscreenToggle.isOn = isFullscreen;
    }
}