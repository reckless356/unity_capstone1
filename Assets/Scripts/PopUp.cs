using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PopUp : MonoBehaviour
{
    GameManager gameManager;
    public TextMeshProUGUI relicName, grade, info;

    void Start(){
        gameManager = GameManager.instance;
    }
    public void HidePopUp(){
        gameObject.SetActive(false);

    } 
    public void ShowPopUp(int relicIndex){
        gameManager = GameManager.instance;
        
        relicName.text = gameManager.data.relicDatas[relicIndex].name;
        if(gameManager.data.relicDatas[relicIndex].grade == Data.RelicGrade.common){
            grade.text = "Common";
            grade.color = gameManager.lvEvent.commonColor;
        }else if(gameManager.data.relicDatas[relicIndex].grade == Data.RelicGrade.uncommon){
            grade.text = "Uncommon";
            grade.color = gameManager.lvEvent.uncommonColor;
        }else if(gameManager.data.relicDatas[relicIndex].grade == Data.RelicGrade.rare){
            grade.text = "Rare";
            grade.color = gameManager.lvEvent.rareColor;
        }else if(gameManager.data.relicDatas[relicIndex].grade == Data.RelicGrade.epic){
            grade.text = "Epic";
            grade.color = gameManager.lvEvent.epicColor;
        }else if(gameManager.data.relicDatas[relicIndex].grade == Data.RelicGrade.legendary){
            grade.text = "Legendary";
            grade.color = gameManager.lvEvent.legendaryColor;
        }
        info.text = gameManager.data.relicDatas[relicIndex].info;
        gameObject.SetActive(true);
       

    }
}
