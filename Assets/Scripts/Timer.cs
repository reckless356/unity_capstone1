using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class Timer : MonoBehaviour
{
    GameManager GM;

    private VisualElement bossHp;
    private Label labelTimer;
    private float hpScale = 0.0f;

    public int curTime = 0;
    public bool isBossOn = false;
    
    int minute;
    int second;

    void Start()
    {
        GM = GameManager.instance;
        var root = GetComponent<UIDocument>().rootVisualElement;
        bossHp = root.Q<VisualElement>("bossHp");
        labelTimer = root.Q<Label>("labelTimer");
        StartCoroutine(StartTimer());
    }

     IEnumerator StartTimer(){
        bossHp.transform.scale = new Vector3(0.0f, 1.0f, 1.0f);
        while(curTime <= 1800){
            curTime++;
            minute = (int)curTime / 60;
            second = (int)curTime % 60;
            if(second == 0 && isBossOn == false){
                hpScale += 0.005f;
                bossHp.transform.scale = new Vector3(hpScale, 1.0f, 1.0f);
                if(hpScale >= 1.0f){
                    hpScale = 1.0f;
                    isBossOn = true;
                }
            }else if(second % 3 == 0 && isBossOn == false){
                hpScale += 0.005f;
                bossHp.transform.scale = new Vector3(hpScale, 1.0f, 1.0f);
                if(hpScale >= 1.0f){
                    hpScale = 1.0f;
                    isBossOn = true;
                }
            }
            labelTimer.text = minute.ToString("00") + ":" + second.ToString("00");

            if(curTime == 60) GM.bossSpawner.StartCoroutine(GM.bossSpawner.StartEliteRoutine());
            yield return new WaitForSeconds(1.0f);
        }
     }

    // Update is called once per frame
    void Update()
    {

    }
}
