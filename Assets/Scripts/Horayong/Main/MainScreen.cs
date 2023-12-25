using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainScreen : MonoBehaviour
{

    public CanvasGroup mainCanvas;
    public GameObject canvas;
    public CanvasGroup blackScreen;
    public Button startButton, optionButton, patchNoteButton, exitButton;
    public GameObject patchNotePanel;
    public Button[] difficultButton = new Button[3];
    public GameObject difficultPanel;
    GameManager GM;
    public float flag = 0;

    // Start is called before the first frame update
    void Start()
    {
        //Time.timeScale = 0.0f; 
        GM = GameManager.instance;
        GM.gameStopManager.AddStopUI();
        startButton.onClick.AddListener(() => OnStartButtonClick());
        optionButton.onClick.AddListener(() => OnOptionButtonClick());
        patchNoteButton.onClick.AddListener(() => OnPatchNoteButtonClick());
        exitButton.onClick.AddListener(() => OnExitButtonClick());
        startButton.interactable = false;
        optionButton.interactable = false;
        patchNoteButton.interactable = false;
        exitButton.interactable = false;

        for (int i = 0; i < 3; i++)
        {
            int index = i; 
            difficultButton[i].onClick.AddListener(() => OnDifficultButtonClick(index));
        }
    }

    public IEnumerator FadeOut1(){
        GM.audioManager.PlayBgm(AudioManager.BGM.mainScreenBGM);
        float screenAlpha = 1.0f;
        while (flag < 1){
            yield return new WaitForSecondsRealtime(0.01f);
   
            screenAlpha -= 0.01f;
            flag += 0.01f;
            
            blackScreen.alpha = screenAlpha;
        }
        startButton.interactable = true;
        optionButton.interactable = true;
        patchNoteButton.interactable = true;
        exitButton.interactable = true;
        flag = 0;
    }
    IEnumerator FadeOut2(){
        float screenAlpha = 0.0f;
        while (flag < 2)
        {
            yield return new WaitForSecondsRealtime(0.01f);
            if (flag < 1)
            {
                screenAlpha += 0.01f;
                flag += 0.01f;
            }
            else if (flag < 2)
            {
                mainCanvas.alpha = 0.0f;
                screenAlpha -= 0.01f;
                flag += 0.01f;
            }
            blackScreen.alpha = screenAlpha;
        }
        GM.gameStopManager.MinusStopUI();
        canvas.SetActive(false);
    }
    public void OnStartButtonClick()
    {
        startButton.interactable = false;
        difficultPanel.SetActive(true);
    }
    public void OnOptionButtonClick(){
        GM.optionControl.ControlOption();
    }

    public void OnExitButtonClick(){
        Application.Quit();
    }

    public void OnDifficultButtonClick(int difficult)
    {
        GM.audioManager.PlayBgm(AudioManager.BGM.ingameBGM);
        GM.timeDataManager.difficultSelect = difficult;
        StartCoroutine(FadeOut2());
    }

    public void OnPatchNoteButtonClick()
    {
        patchNotePanel.SetActive(true);
    }
}
