using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainScreen : MonoBehaviour
{

    public CanvasGroup mainCanvas;
    public GameObject canvas;
    public CanvasGroup blackScreen;
    public Button startButton;
    public float flag = 0;

    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 0.0f; 
        //StartCoroutine(FadeOut1());
        startButton.onClick.AddListener(() => OnStartButtonClick());
        startButton.interactable = false;
    }

    public IEnumerator FadeOut1(){
        float screenAlpha = 1.0f;
        while (flag < 1){
            yield return new WaitForSecondsRealtime(0.01f);
   
            screenAlpha -= 0.01f;
            flag += 0.01f;
            
            blackScreen.alpha = screenAlpha;
        }
        startButton.interactable = true;
        flag = 0;
    }
    IEnumerator FadeOut2(){
        float screenAlpha = 0.0f;
        while (flag < 2)
        {
            yield return new WaitForSeconds(0.01f);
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

        canvas.SetActive(false);
    }
    public void OnStartButtonClick()
    {
        Time.timeScale = 1.0f;
        startButton.interactable = false;
        StartCoroutine(FadeOut2());
    }

}
