using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TimerManager : MonoBehaviour
{
    GameManager GM;

    public Image bossHp;
    public Image timerEye;
    public Material eyeEffect;
    public TextMeshProUGUI timerText;

    public int curTime = 0;
    public bool isBossOn = false;
    public float temp;

    int minute;
    int second;
    void Start()
    {
        GM = GameManager.instance;
        StartCoroutine(StartTimer());
    }

    public void RefreshBossHp(int curHp, int maxHp){
        bossHp.fillAmount = (float)curHp / maxHp;
    }

    IEnumerator StartTimer()
    {
        while (curTime <= 1800)
        {
            if (curTime == 60) GM.bossSpawner.StartCoroutine(GM.bossSpawner.StartEliteRoutine());

            if (curTime != 0 && curTime % 600 == 0)
            {
                GM.bossSpawner.SpawnBoss(curTime / 600 - 1);
                isBossOn = true;
            }

            minute = (int)curTime / 60;
            second = (int)curTime % 60;
            timerText.text = minute.ToString("00") + ":" + second.ToString("00");
            if (isBossOn == false)
            {
                timerEye.material = null;
                temp = (float)curTime % 600.0f / 600.0f;
                bossHp.fillAmount = temp;
            }
            else
            {
                timerEye.material = eyeEffect;
            }
            yield return new WaitForSeconds(1.0f);
            curTime++;
        }
    }
}
