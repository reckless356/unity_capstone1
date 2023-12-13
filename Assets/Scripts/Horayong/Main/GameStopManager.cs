using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStopManager : MonoBehaviour
{
    public int uiStack;
    public float defaultSpeed = 1.0f;
  
    public void AddStopUI(){
        uiStack++;
        Time.timeScale = 0.0f;
    }

    public void MinusStopUI(){
        uiStack--;
        if(uiStack == 0){
            Time.timeScale = defaultSpeed;
        }
    }
}
