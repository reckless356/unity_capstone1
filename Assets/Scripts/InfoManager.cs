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
    
    GameManager gameManager;

    void Start(){
        gameManager = GameManager.instance;
    }
    

    void SetImage(){
        for(int i = 0; i < Data.relicIndexCount; i++){
            for(int j = 0; j < gameManager.relicManager.ownedRelic[i]; j++){
                GameObject newImage = Instantiate(relicPortrait, scrollViewContent);
                Transform childTransform = newImage.transform.Find("Image");
                Image portrait = childTransform.GetComponent<Image>();
                portrait.sprite = gameManager.relicDropsSpawner.sprites[i];
                SetAlphaMouseEventInfo relicInfo = newImage.AddComponent<SetAlphaMouseEventInfo>();
                relicInfo.relicIndex = i;
                
                if(gameManager.data.relicDatas[i].grade == Data.RelicGrade.common){
                     portrait.material = gameManager.lvEvent.commonMaterial;
                }else if(gameManager.data.relicDatas[i].grade == Data.RelicGrade.uncommon){
                     portrait.material = gameManager.lvEvent.uncommonMaterial;
                }else if(gameManager.data.relicDatas[i].grade == Data.RelicGrade.rare){
                     portrait.material = gameManager.lvEvent.rareMaterial;
                }else if(gameManager.data.relicDatas[i].grade == Data.RelicGrade.epic){
                     portrait.material = gameManager.lvEvent.epicMaterial;
                }else if(gameManager.data.relicDatas[i].grade == Data.RelicGrade.legendary){
                     portrait.material = gameManager.lvEvent.legendaryMaterial;
                } 
            }
        }
        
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
            SetImage();
            Time.timeScale = 0.0f;
        }else{
            RemoveImage(scrollViewContent);
            Time.timeScale = 1.0f;
        }
    }
}
