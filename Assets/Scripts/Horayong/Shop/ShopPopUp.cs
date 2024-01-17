using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ShopPopUp : MonoBehaviour
{
    public GameObject relicNamePanel, combinePanel, relicInfoPanel;
    public GameObject summonNamePanel, summonInfoPanel;
    public TextMeshProUGUI relicName, relicGrade, info, combineText;
    public TextMeshProUGUI summonName, summonType, hp, defense, atk, atkSpeed, range, crit;
    public Color green, purple, yellow;
    GameManager GM;


    public void ShopPopUpRefresh(bool isRerlic, int index){
        GM = GameManager.instance;
        if(isRerlic == true){
            if(relicNamePanel.activeSelf == false)
            {
            relicNamePanel.SetActive(true);
            relicInfoPanel.SetActive(true);
            combinePanel.SetActive(true);
            summonNamePanel.SetActive(false);
            summonInfoPanel.SetActive(false);
            }
           
            relicName.text = GM.data.relicDatas[index].Name;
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
            info.text = GM.data.relicDatas[index].GetInfoN();
            var combineList = GM.relicManager.GetCombineFormula((Data.RelicIndex)index);
            if(combineList != null){
                combineText.text = GM.data.relicDatas[combineList[0]].Name;
                for(int i = 1; i < combineList.Count - 1; i++){
                    combineText.text += "+" + GM.data.relicDatas[combineList[i]].Name;
                }
                combineText.text += " = " + GM.data.relicDatas[combineList[combineList.Count-1]].Name;
            }else{
                combineText.text = "";
            }
        }else{
            if(summonNamePanel.activeSelf == false)
            {
                summonNamePanel.SetActive(true);
                summonInfoPanel.SetActive(true);
                relicNamePanel.SetActive(false);
                relicInfoPanel.SetActive(false);
                combinePanel.SetActive(false);
            }

            summonName.text = GM.data.summonDatas[index].star[0].name;
            if(GM.data.summonDatas[index].star[0].cost == 1){
                summonName.color = Color.white;
            }else if(GM.data.summonDatas[index].star[0].cost == 2){
                summonName.color = green;
            }else if(GM.data.summonDatas[index].star[0].cost == 3){
                summonName.color = purple;
            }else{
                summonName.color = yellow;
            }
            if(GM.data.summonDatas[index].star[0].type == Data.SummonType.melee){
                summonType.text = "근접";
            }else if(GM.data.summonDatas[index].star[0].type == Data.SummonType.ranger){
                summonType.text = "원거리";
            }else{
                summonType.text = "비행";
            }

            hp.text = GM.data.summonDatas[index].star[0].hp.ToString();
            defense.text = GM.data.summonDatas[index].star[0].defense.ToString();
            atk.text = GM.data.summonDatas[index].star[0].damage.ToString();
            float _attackSpeed = 1 / GM.data.summonDatas[index].star[0].attackSpeed;
            atkSpeed.text = _attackSpeed.ToString("F2");
            range.text = GM.data.summonDatas[index].star[0].range.ToString("F2");
            crit.text = GM.data.summonDatas[index].star[0].crit.ToString();
        }
    }
}
