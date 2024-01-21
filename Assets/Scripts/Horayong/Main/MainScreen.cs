using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainScreen : MonoBehaviour
{

    public CanvasGroup mainCanvas;
    public GameObject canvas;
    public CanvasGroup blackScreen;
    public Button optionButton, patchNoteButton, exitButton;
    public GameObject patchNotePanel;
    public Button[] difficultButton = new Button[3];

    GameManager GM;
    public float flag = 0;

    // Start is called before the first frame update
    void Start()
    {
        //Time.timeScale = 0.0f; 
        GM = GameManager.instance;
        GM.gameStopManager.AddStopUI();
        optionButton.onClick.AddListener(() => OnOptionButtonClick());
        patchNoteButton.onClick.AddListener(() => OnPatchNoteButtonClick());
        exitButton.onClick.AddListener(() => OnExitButtonClick());
        optionButton.interactable = false;
        patchNoteButton.interactable = false;
        exitButton.interactable = false;
        difficultButton[1].interactable = false;

        difficultButton[0].onClick.AddListener(() => OnPrevButtonClick());
        difficultButton[1].onClick.AddListener(() => OnStartButtonClick());
        difficultButton[2].onClick.AddListener(() => OnNextButtonClick());

    }

    int ascHidden = 0;
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            ascHidden++;
            if (ascHidden == 5)
            {
                ascHidden = 0;
                PlayerPrefs.SetInt("Ascension", curAscension + 1);
                UnityEngine.SceneManagement.SceneManager.LoadScene(gameObject.scene.name);
            }
        }
    }

    public IEnumerator FadeOut1()
    {
        //승천 정보 불러오기
        if (!PlayerPrefs.HasKey("Ascension")) myAscension = 0;
        else myAscension = PlayerPrefs.GetInt("Ascension");

        if (!PlayerPrefs.HasKey("CurAscension")) curAscension = 0;
        else curAscension = PlayerPrefs.GetInt("CurAscension");

        SetAscensionInfo(curAscension);
        if (curAscension == myAscension) difficultButton[2].interactable = false;

        GM.audioManager.PlayBgm(AudioManager.BGM.mainScreenBGM);
        float screenAlpha = 1.0f;
        while (flag < 1)
        {
            yield return new WaitForSecondsRealtime(0.01f);

            screenAlpha -= 0.01f;
            flag += 0.01f;

            blackScreen.alpha = screenAlpha;
        }
        optionButton.interactable = true;
        patchNoteButton.interactable = true;
        exitButton.interactable = true;
        difficultButton[1].interactable = true;

        flag = 0;
    }
    IEnumerator FadeOut2()
    {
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

    public void OnOptionButtonClick()
    {
        GM.optionControl.ControlOption();
    }

    public void OnExitButtonClick()
    {
        Application.Quit();
    }

    public int myAscension = 0; // 현재 나의 최대 승천
    public int curAscension = 0; // 플레이할 승천
    public Color[] ascColors = new Color[Data.maxAscension + 1];
    public Color[] pallete = new Color[Data.maxAscension + 1];
    public void OnStartButtonClick()
    {
        difficultButton[1].interactable = false;

        GM.audioManager.PlayBgm(AudioManager.BGM.ingameBGM);

        PlayerPrefs.SetInt("CurAscension", curAscension);

        GM.timeDataManager.SetAscension(curAscension); // 승천 난이도 적용
        StartCoroutine(FadeOut2()); // 게임 시작
    }

    public TextMeshProUGUI ascNum, ascPanelNum, ascPanelInfo;
    public GameObject ascPanel;
    void SetAscensionInfo(int ascension)
    {
        if (ascension == 0)
        {
            ascPanel.SetActive(false);
            difficultButton[0].gameObject.SetActive(false);
            ascNum.text = "시작";
            ascNum.color = ascColors[ascension];
        }
        else
        {
            if (ascension == Data.maxAscension) difficultButton[2].gameObject.SetActive(false);
            ascPanel.SetActive(true);
            ascNum.text = ascension.ToString() + "단계";
            ascNum.color = ascColors[ascension];
            ascPanelNum.text = "승천 " + ascension.ToString() + "단계";
            ascPanelNum.color = ascColors[ascension];
            ascPanelInfo.text = GM.data.acsensionDatas[ascension].info;
        }
    }

    public void OnPrevButtonClick()
    {
        curAscension--;
        if (curAscension == 0) difficultButton[0].gameObject.SetActive(false);
        if (curAscension == Data.maxAscension - 1) difficultButton[2].gameObject.SetActive(true);
        difficultButton[2].interactable = true;
        SetAscensionInfo(curAscension);
    }

    public void OnNextButtonClick()
    {
        curAscension++;
        if (curAscension == 1) difficultButton[0].gameObject.SetActive(true);
        if (curAscension == myAscension) difficultButton[2].interactable = false;
        if (curAscension == Data.maxAscension) difficultButton[2].gameObject.SetActive(false);
        SetAscensionInfo(curAscension);
    }

    public void OnPatchNoteButtonClick()
    {
        patchNotePanel.SetActive(true);
    }
}
