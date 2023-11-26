using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class InfoManager : MonoBehaviour
{
    public GameObject relicPortrait;
    public Transform scrollViewContent;
    public GameObject canvas;
    

    void SetImage(){
        GameObject newImage = Instantiate(relicPortrait, scrollViewContent);
    }
    public void RemoveImage(Transform content){
        foreach(Transform child in content){
            Destroy(child.gameObject);
        }
    }

    void Update(){
        if (Input.GetKeyDown(KeyCode.E)){
            ToggleUI();
        }
    }
    public void ToggleUI(){
        canvas.SetActive(!canvas.activeSelf);
        if(canvas.activeSelf == true){
            Time.timeScale = 0.0f;
        }else{
            Time.timeScale = 1.0f;
        }
    }
}
