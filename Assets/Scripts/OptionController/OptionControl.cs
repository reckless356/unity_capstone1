using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Dynamic;
using UnityEngine.UI;

public class OptionControl : MonoBehaviour
{
    GameManager GM;
    public GameObject canvas, infoCanvas, mainCanvas,mainScreenButton;
    public Slider overallVolume, backGroundVolume, effectVolume;
    public Slider scaleSliderShop, scaleSliderList;
    public Slider alphaSliderShop, alphaSliderList;
    public Toggle fullscreenToggle;
    public TMPro.TMP_Dropdown resolutionDropdown;
    public Transform shopTransform;
    public Transform listTransform;
    public Transform[] listTranform2;
    public CanvasGroup shopCanvas, listCanvas;

    void Start() {
        GM = GameManager.instance;

        UpdateOption();
    }

    void Update() {
        if (Input.GetKeyDown(KeyCode.Escape) && (Time.timeScale == 1.0f||canvas.activeSelf == true||infoCanvas.activeSelf == true||mainCanvas.activeSelf == true))
        {   
            if(infoCanvas.activeSelf == true){
                GM.infoManager.ToggleUI();
            }else{
                ControlOption();
            }
            
        }
    }

    public void ControlOption()
    {
        if (canvas != null) {
            canvas.SetActive(!canvas.activeSelf);
        }
        if (canvas.activeSelf == true) {
            UpdateOption();
            if(mainCanvas.activeSelf == true){
                mainScreenButton.SetActive(false);
            }else{
                mainScreenButton.SetActive(true);
            }
            GM.gameStopManager.AddStopUI();
        }
        else {
            UpdateOption();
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

        PlayerPrefs.SetFloat("OverallVolumeValue", overallVolume.value);
        PlayerPrefs.SetFloat("BackGroundVolumeValue", backGroundVolume.value);
        PlayerPrefs.SetFloat("EffectVolumeValue", effectVolume.value);

        PlayerPrefs.SetFloat("ShopAlphaValue", alphaSliderShop.value);
        PlayerPrefs.SetFloat("ListAlphaValue", alphaSliderList.value);

        // 변경사항 저장
        PlayerPrefs.Save();
        UpdateOption();
    }
    public void ChangeResolution(int dropdownIndex)
    {
        // 예시 해상도 목록
        Resolution[] resolutions = new Resolution[]
        {
            new Resolution { width = 4096, height = 2304 },
            new Resolution { width = 3840, height = 2160 },
            new Resolution { width = 2560, height = 1440 },
            new Resolution { width = 1920, height = 1080 },
            new Resolution { width = 1600, height = 900 },
            new Resolution { width = 1280, height = 720 },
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

        // 슬라이더 값 불러오기 및 설정
        float overallTmp = PlayerPrefs.GetFloat("OverallVolumeValue", 1.0f);
        overallVolume.value = overallTmp;

        float backGroundTmp = PlayerPrefs.GetFloat("BackGroundVolumeValue", 1.0f);
        backGroundVolume.value = backGroundTmp;

        GM.audioManager.SetBGMVolume(overallTmp * backGroundTmp);

    

        float effectTmp = PlayerPrefs.GetFloat("EffectVolumeValue", 1.0f);
        effectVolume.value = effectTmp;

        GM.audioManager.SetSFXVolume(overallTmp * effectTmp);


        

        float shopScale = PlayerPrefs.GetFloat("ShopScaleValue", 1.0f); // 기본값은 1.0f로 설정
        scaleSliderShop.value = shopScale;
        shopTransform.localScale = new Vector3(shopScale, shopScale, 1);
   

        float listScale = PlayerPrefs.GetFloat("ListScaleValue", 1.0f); // 기본값은 1.0f로 설정
        scaleSliderList.value = listScale;
        listTransform.localScale = new Vector3(listScale, 1, 1);
        foreach (var tf in listTranform2)
            tf.localScale = new Vector3(1, scaleSliderList.value, 1);

        float shopAlpha = PlayerPrefs.GetFloat("ShopAlphaValue", 0.3f); // 기본값은 1.0f로 설정
        alphaSliderShop.value = shopAlpha;
        shopCanvas.alpha = shopAlpha;
        

        float listAlpha = PlayerPrefs.GetFloat("ListAlphaValue", 0.3f); // 기본값은 1.0f로 설정
        alphaSliderList.value = listAlpha;
        listCanvas.alpha = listAlpha;
    }
}