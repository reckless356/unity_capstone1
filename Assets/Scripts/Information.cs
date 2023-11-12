using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Information : MonoBehaviour
{
    public VisualElement infoRoot;

    void Start()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        infoRoot = root.Q<VisualElement>("infoRoot");
        if (Input.GetKeyDown(KeyCode.E))
        {
            ToggleUI();
        }
    }

    void Update()
    {
        // E 키를 누르면 ToggleUI 함수 호출
        if (Input.GetKeyDown(KeyCode.E))
        {
            ToggleUI();
        }
    }

    void ToggleUI()
    {
        if(infoRoot.style.display == DisplayStyle.Flex){
            infoRoot.style.display = DisplayStyle.None;
            Time.timeScale = 1.0f;
        }else{
            infoRoot.style.display = DisplayStyle.Flex;
            Time.timeScale = 0.0f;
        }
    }
}