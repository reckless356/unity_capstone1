using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LoginManager : MonoBehaviour
{
    public TMP_InputField inputField;

    public string userName;

    void Start()
    {
        // 이미 이름을 입력했었다면
        if (PlayerPrefs.HasKey("UserName"))
        {
            userName = PlayerPrefs.GetString("UserName");
            gameObject.SetActive(false);
        }
    }

    // 엔터 키검사
    public void HandleInput(string input)
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            PlayerPrefs.SetString("UserName", inputField.text);
            PlayerPrefs.Save();
            userName = inputField.text;
            gameObject.SetActive(false);
        }
    }

    [ContextMenu("ClearUserName")]
    public void ClearUserName()
    {
        PlayerPrefs.DeleteKey("UserName");
    }
}
