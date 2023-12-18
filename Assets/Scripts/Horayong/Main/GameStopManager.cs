using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStopManager : MonoBehaviour
{
    public int uiStack;
    public float defaultSpeed = 1.0f;

    public void AddStopUI()
    {
        uiStack++;
        Time.timeScale = 0.0f;
    }

    public void MinusStopUI()
    {
        uiStack--;
        if (uiStack == 0)
        {
            Time.timeScale = defaultSpeed;
        }
    }

    int flag = 0;
    int customCount = 0;
    private void Update()
    {
        // 히든 커맨드 J L 5번 게임 강제 재생
        if (Input.GetKeyDown(KeyCode.J))
        {
            if (flag == 0)
            {
                flag = 1;
                customCount++;
            }
            else customCount = 0;
        }

        if (Input.GetKeyDown(KeyCode.L))
        {
            if (flag == 1)
            {
                flag = 0;
                customCount++;
            }
            else customCount = 0;
        }

        if (customCount == 10)
        {
            print(uiStack);
            uiStack = 0;
            Time.timeScale = defaultSpeed;
            customCount = 0;
        }
    }
}
