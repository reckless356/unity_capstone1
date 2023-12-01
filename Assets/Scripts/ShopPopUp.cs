using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ShopPopUp : MonoBehaviour
{
    public GameObject relicNamePanel, combinePanel, relicInfoPanel;
    public TextMeshProUGUI relicName, relicGrade, info, combineText;

    GameManager GM;


    public void ShopPopUpRefresh(bool isRerlic, int index){
        GM = GameManager.instance;
        if(isRerlic == true){
            
            relicNamePanel.SetActive(true);
            relicInfoPanel.SetActive(true);
            combinePanel.SetActive(true);

            relicName.text = GM.data.relicDatas[index].name;
            if(GM.data.relicDatas[index].grade == Data.RelicGrade.common){
                relicGrade.text = "Common";
                relicGrade.color = GM.lvEvent.commonColor;
            }else if(GM.data.relicDatas[index].grade == Data.RelicGrade.uncommon){
                relicGrade.text = "Uncommon";
                relicGrade.color = GM.lvEvent.uncommonColor;
            }else if(GM.data.relicDatas[index].grade == Data.RelicGrade.rare){
                relicGrade.text = "Rare";
                relicGrade.color = GM.lvEvent.rareColor;
            }else if(GM.data.relicDatas[index].grade == Data.RelicGrade.epic){
                relicGrade.text = "Epic";
                relicGrade.color = GM.lvEvent.epicColor;
            }else if(GM.data.relicDatas[index].grade == Data.RelicGrade.legendary){
                relicGrade.text = "Legendary";
                relicGrade.color = GM.lvEvent.legendaryColor;
            }
            info.text = GM.data.relicDatas[index].info;
            var combineList = GM.relicManager.GetCombineFormula((Data.RelicIndex)index);
            if(combineList != null){
                combineText.text = GM.data.relicDatas[combineList[0]].name;
                for(int i = 1; i < combineList.Count - 1; i++){
                    combineText.text += "+" + GM.data.relicDatas[combineList[i]].name;
                }
                combineText.text += " = " + GM.data.relicDatas[combineList[combineList.Count-1]].name;
            }else{
                combineText.text = "";
            }
        }else{
            relicNamePanel.SetActive(false);
            relicInfoPanel.SetActive(false);
            combinePanel.SetActive(false);

        }
    }
}
