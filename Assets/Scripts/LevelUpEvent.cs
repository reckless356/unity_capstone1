using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class LevelUpEvent : MonoBehaviour
{
    private Button eventButton1, eventButton2, eventButton3;
    private VisualElement eventRoot;

    // Start is called before the first frame update
    void Start()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        eventButton1 = root.Q<Button>("eventButton1");
        eventButton2 = root.Q<Button>("eventButton2");
        eventButton3 = root.Q<Button>("eventButton3");
        eventRoot = root.Q<VisualElement>("eventRoot");

        //클릭이벤트
        eventButton1.RegisterCallback<ClickEvent>(EventButtonClicked);
        eventButton2.RegisterCallback<ClickEvent>(EventButtonClicked);
        eventButton3.RegisterCallback<ClickEvent>(EventButtonClicked);
        
    }
    public void ActivateEventUI(){
        RandomizeEvent();
        eventRoot.style.display = DisplayStyle.Flex;
        Time.timeScale = 0.0f;
    }
    public void RandomizeEvent(){
        Debug.Log("랜덤랜덤");
    }

    private void EventButtonClicked(ClickEvent evt)
    {
        if (evt.target == eventButton1){
            //1번버튼
            eventRoot.style.display = DisplayStyle.None;
            Time.timeScale = 1.0f;
        }
        else if (evt.target == eventButton2){
            //2번버튼
            eventRoot.style.display = DisplayStyle.None;
            Time.timeScale = 1.0f;
        }
        else if (evt.target == eventButton3){
            //3번버튼
            eventRoot.style.display = DisplayStyle.None;
            Time.timeScale = 1.0f;
        }   
    }
}
