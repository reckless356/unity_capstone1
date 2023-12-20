using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LogManager : MonoBehaviour
{
    GameManager GM;

    public GameObject canvas;
    public GameObject logPanelPrefab;
    public Transform viewPortContent;
    public CanvasGroup canvasGroup;

    int logMax = 100;
    int logCount = 0;

    void Start()
    {
        GM = GameManager.instance;
    }

    void OnEnable()
    {
        Application.logMessageReceived += HandleLog;
    }

    void OnDisable()
    {
        Application.logMessageReceived -= HandleLog;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.BackQuote))
        {
            ToggleLog();
        }
    }

    public void ToggleLog()
    {
        if (canvasGroup.interactable == false)
        {
            canvasGroup.alpha = 1;
            canvasGroup.interactable = true;
            GM.gameStopManager.AddStopUI();
        }
        else
        {
            canvasGroup.alpha = 0;
            canvasGroup.interactable = false;
            GM.gameStopManager.MinusStopUI();
        }
    }

    private string logContent = "";
    void HandleLog(string logString, string stackTrace, LogType type)
    {
        if(logCount++ < logMax)
        {
            var newPanel = Instantiate(logPanelPrefab, viewPortContent);
            var logInputField = newPanel.GetComponentInChildren<TMP_InputField>();
            var logText = logInputField.textComponent;

            logContent = "";
            logContent += logString + "\n";
            if (type == LogType.Exception)
            {
                logContent += stackTrace + "\n";
            }
            if (type == LogType.Error || type == LogType.Exception)
                logText.color = Color.red;

            // Update the UI Text
            logInputField.text = logContent;
        }
    }
}
